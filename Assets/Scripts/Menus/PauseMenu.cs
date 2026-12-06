using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pausePanel, settingsPanel;
    [SerializeField] Selectable firstPause, firstSettings;

    bool open;

    public void OnPause(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && !GameManager.Ended) SetOpen(!open);
    }

    void SetOpen(bool value)
    {
        open = value;
        GameManager.SetPaused(value);
        if (value) ShowPause();
        else
        {
            pausePanel.SetActive(false);
            settingsPanel.SetActive(false);
        }
    }

    public void Resume() => SetOpen(false);

    public void ShowPause()
    {
        pausePanel.SetActive(true);
        settingsPanel.SetActive(false);
        UIFocus.Select(firstPause);
    }

    public void ShowSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
        UIFocus.Select(firstSettings);
    }

    public void ToMenu() => SceneLoader.Load(SceneLoader.MainMenu);
}