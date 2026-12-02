using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public enum WeaponType
{
    Sword = 0,
    Gun = 1,
    Bow = 2,
    Spear = 3,
    None = 4,
}

public class PlayerAttackSystem : MonoBehaviour
{
    Animator PlayerAni;
    bool isPusing;

    [Header("공격 판정")]
    public float attackDirection;
    public GameObject WeaponDirection;

    [Header("공격 형태")]
    public WeaponData[] PrefabData;
    private Weapon weapon;

    Coroutine AttackState;

    private void Awake()
    {
        TryGetComponent(out PlayerAni);
        GetWeaponType();
    }

    private void OnEnable()
    {
        if (true)
        {
            InputManager.Instance.inputActions.Player.Attack.started += StartAttack;
            InputManager.Instance.inputActions.Player.Attack.canceled += EndAttack;
        }
        else
        {
            InputManager.Instance.inputActions.Player.Aim.performed += OnAim;
            InputManager.Instance.inputActions.Player.Aim.canceled += EndAttack;
        }
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.EquipEvent += AddEquipWeapon;
            InventoryManager.Instance.UnEquipEvent += MinusEquipWeapon;
            InventoryManager.Instance.ChangeEvent += ChangeEquipWeapon;
        }
    }

    private void OnDisable()
    {
        if (true)
        {
            InputManager.Instance.inputActions.Player.Attack.started -= StartAttack;
            InputManager.Instance.inputActions.Player.Attack.canceled -= EndAttack;
        }
        else
        {
            InputManager.Instance.inputActions.Player.Aim.started -= OnAim;
            InputManager.Instance.inputActions.Player.Aim.canceled -= EndAttack;
        }
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.EquipEvent -= AddEquipWeapon;
            InventoryManager.Instance.UnEquipEvent -= MinusEquipWeapon;
            InventoryManager.Instance.ChangeEvent -= ChangeEquipWeapon;
        }
    }

    private void Start()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.ReEquip();
    }

    public void OnFireMode()
    {
        if (isPusing)
            return;
        isPusing = true;
        StartCoroutine(waitPusing());
    }

    IEnumerator waitPusing()
    {
        yield return new WaitForSeconds(.5f);
        isPusing = false;
    }

    private void StartAttack(InputAction.CallbackContext callback)
    {
        if (weapon != null)
        {
            weapon.isPushing = true;
            weapon.StartCoroutine(LookPointer());
        }
    }

    private void EndAttack(InputAction.CallbackContext callback)
    {
        if (weapon == null)
            return;
        weapon.isPushing = false;
        weapon.EndAttack();
    }

    public void OnAim(InputAction.CallbackContext ctx)
    {
        if (weapon != null)
        {
            weapon.isPushing = true;
            LookPointer(ctx.ReadValue<Vector2>());
        }
    }

    IEnumerator LookPointer()
    {
        while (weapon.isPushing)
        {
            weapon.MoveWeapon();
            weapon.Attack();
            yield return null;
        }
    }

    void LookPointer(Vector3 inputValue)
    {
        weapon.MoveWeapon(inputValue);
        weapon.Attack();
    }

    private void GetWeaponType()
    {
        if (WeaponDirection.transform.childCount > 0)
        {
            weapon = WeaponDirection.GetComponentInChildren<Weapon>();
        }
    }

    /// <summary>
    /// 무기 추가 함수
    /// </summary>
    /// <param name="item">추가할 무기의 Item 및 Guid</param>
    private void AddEquipWeapon(InvenItem item)
    {
        if (item == null || item.item.Equips == null)
            return;

        if (GameManager.Instance.allWeaponGuid.Contains(item.weaponGuid))
        {
            Weapon existingWeapon = null;

            foreach (Weapon w in WeaponDirection.GetComponentsInChildren<Weapon>(true))
            {
                if (w.Data.guid != item.weaponGuid)
                    continue;

                // 같은 레벨의 무기가 이미 있으면 그대로 사용합니다.
                if (w.Level == item.item.level)
                    return;

                existingWeapon = w;
                break;
            }

            foreach (var prefabData in PrefabData)
            {
                if (prefabData.Type != item.item.Equips.Type)
                    continue;

                GameObject weaponObject = Instantiate(
                    prefabData.GetPrefabByLevel(item.item.level),
                    WeaponDirection.transform
                );

                Weapon newWeapon = weaponObject.GetComponent<Weapon>();
                newWeapon.InitializeWeapon(GameManager.Instance.allWeaponData[item.weaponGuid]);

                bool shouldActivate =
                    weapon == null || (existingWeapon != null && existingWeapon == weapon);

                if (existingWeapon != null)
                {
                    existingWeapon.isPushing = false;
                    existingWeapon.gameObject.SetActive(false);
                    Destroy(existingWeapon.gameObject);
                }

                if (shouldActivate)
                {
                    weapon = newWeapon;
                    weaponObject.SetActive(true);
                }

                return;
            }

            Debug.LogError($"무기 프리팹을 찾을 수 없습니다: {item.item.Equips.Type}");
            return;
        }

        foreach (var w in PrefabData)
        {
            if (w.Type == item.item.Equips.Type)
            {
                GameObject weaponObject = Instantiate(
                    w.GetPrefabByLevel(item.item.level),
                    WeaponDirection.transform
                );
                item.weaponGuid = System.Guid.NewGuid();
                weaponObject.GetComponent<Weapon>().Data.guid = item.weaponGuid;
                GameManager.Instance.allWeaponGuid.Add(item.weaponGuid);
                if (weapon == null)
                {
                    weaponObject.SetActive(true);
                    GetWeaponType();
                }
            }
        }
    }

    /// <summary>
    /// 무기 장착 해제 함수
    /// </summary>
    /// <param name="targetItem">장착 해제할 무기</param>
    /// <param name="OtherEquipItem">다른 장착된 무기</param>
    /// <returns>장착 해제 성공 여부</returns>
    private bool MinusEquipWeapon(InvenItem targetItem, InvenItem OtherEquipItem)
    {
        if (
            targetItem.item == null
            || targetItem.item.Equips == null
            || OtherEquipItem.item == null
            || OtherEquipItem.item.Equips == null
        )
        {
            Debug.Log("실행 안됨");
            return false;
        }
        var w = WeaponDirection.GetComponentInChildren<Weapon>();
        if (w.Data.guid == targetItem.weaponGuid)
            return ChangeEquipWeapon(OtherEquipItem.item, OtherEquipItem.weaponGuid);
        return false;
    }

    /// <summary>
    /// 무기 교체 함수
    /// </summary>
    /// <param name="item">교체 될 무기</param>
    /// <param name="guid">교체 될 무기의 GUID</param>
    /// <returns>교체 성공 여부</returns>
    private bool ChangeEquipWeapon(Item item, System.Guid guid)
    {
        if (
            item == null
            || item.Equips == null
            || (weapon != null && weapon.cooltimeCoroutine != null)
        )
        {
            Debug.Log("실행 안됨");
            return false;
        }
        if (WeaponDirection.transform.childCount > 1)
        {
            GameObject targetObject = null;
            foreach (var w in WeaponDirection.GetComponentsInChildren<Weapon>(true))
            {
                w.gameObject.SetActive(false);
                if (w.Data.guid == guid)
                {
                    targetObject = w.gameObject;
                }
            }
            if (targetObject != null)
            {
                targetObject.SetActive(true);
                GetWeaponType();
                return true;
            }
        }
        return false;
    }
}
