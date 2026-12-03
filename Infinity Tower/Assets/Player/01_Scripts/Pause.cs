using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    static bool isOn = true;

    [SerializeField]
    private GameObject PauseUI;

    [SerializeField]
    private GameObject[] StartOffUI;

    [SerializeField, Space(10f)]
    private TextMeshProUGUI VibeSetText;

    [SerializeField, Space(10f)]
    private AudioMixer mixer;

    [SerializeField, Header("BGM")]
    private Image[] BGM_BlockImage;

    [SerializeField]
    private TextMeshProUGUI BGM_Text;

    [SerializeField, Header("SFX")]
    private Image[] SFX_BlockImage;

    [SerializeField]
    private TextMeshProUGUI SFX_Text;

    bool isPaused = false;
    int BGMLevel = 10;
    int SFXLevel = 10;

    private void Awake()
    {
        InputManager.Instance.inputActions.Player.Pause.started += PauseGame;
        VibeSetText.text = isOn ? "<ON>" : "<OFF>";
    }

    private void OnDestroy()
    {
        InputManager.Instance.inputActions.Player.Pause.started -= PauseGame;
    }

    public void PauseGame(InputAction.CallbackContext ctx)
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        PauseUI.SetActive(isPaused);
        foreach (var ui in StartOffUI)
        {
            ui.SetActive(false);
        }
    }

    public void PauseGameButton() => PauseGame(new InputAction.CallbackContext());

    public void Giveup()
    {
        PauseGame(new InputAction.CallbackContext());
        FindAnyObjectByType<PlayerHealth>().Die();
    }

    public void VibeToggle()
    {
        isOn = !isOn;
        VibeSetText.text = isOn ? "<ON>" : "<OFF>";
        if (isOn)
            Handheld.Vibrate();
    }

    public void SFXVolumeSet(int i) => SetVolume(true, i);

    public void BGMVolumeSet(int i) => SetVolume(false, i);

    public void SFXVolumeUp() => SetVolume(true, SFXLevel + 1);

    public void SFXVolumeDown() => SetVolume(true, SFXLevel - 1);

    public void BGMVolumeUp() => SetVolume(false, BGMLevel + 1);

    public void BGMVolumeDown() => SetVolume(false, BGMLevel - 1);

    private void SetVolume(bool isSFX, int currentLevel)
    {
        if (isSFX)
        {
            SFXLevel = Mathf.Clamp(currentLevel, 0, 10);
            float sfxdb = currentLevel == 0 ? -80f : Mathf.Log10(currentLevel / 10f) * 20f;
            mixer.SetFloat("SFXVolume", sfxdb);
            SFX_Text.text = $"효과음\n<color=yellow>{SFXLevel * 10}%</color>";
            for (int i = 0; i < SFX_BlockImage.Length; i++)
            {
                SFX_BlockImage[i].color = i < SFXLevel ? Color.softRed : Color.gray;
            }
        }
        else
        {
            BGMLevel = Mathf.Clamp(currentLevel, 0, 10);
            float bgmdb = currentLevel == 0 ? -80f : Mathf.Log10(currentLevel / 10f) * 20f;
            mixer.SetFloat("BGMVolume", bgmdb);
            BGM_Text.text = $"BGM\n<color=yellow>{BGMLevel * 10}%</color>";
            for (int i = 0; i < BGM_BlockImage.Length; i++)
            {
                BGM_BlockImage[i].color = i < BGMLevel ? Color.softRed : Color.gray;
            }
        }
    }
}
