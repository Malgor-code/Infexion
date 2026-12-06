using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject mainPanel, settingsPanel, creditsPanel;
    [SerializeField] Selectable firstMain, firstSettings, firstCredits;

    void Start() => ShowMain();

    public void ShowMain() => Show(mainPanel, firstMain);
    public void ShowSettings() => Show(settingsPanel, firstSettings);
    public void ShowCredits() => Show(creditsPanel, firstCredits);

    public void Play() => SceneLoader.Load(SceneLoader.Game);

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Show(GameObject panel, Selectable first)
    {
        mainPanel.SetActive(panel == mainPanel);
        settingsPanel.SetActive(panel == settingsPanel);
        creditsPanel.SetActive(panel == creditsPanel);
        UIFocus.Select(first);
    }
}