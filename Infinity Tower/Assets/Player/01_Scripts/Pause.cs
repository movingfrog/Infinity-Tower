using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    static bool isOn = true;

    [SerializeField]
    private GameObject PauseUI;

    [SerializeField]
    private GameObject[] StartOffUI;

    [SerializeField, Space(10f)]
    private TextMeshProUGUI VibeSetText;

    bool isPaused = false;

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
}
