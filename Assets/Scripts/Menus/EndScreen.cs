using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EndScreen : MonoBehaviour
{
    [SerializeField] GameObject winPanel, losePanel;
    [SerializeField] Selectable firstWin, firstLose;
    [SerializeField] float delay = 0.8f;

    void OnEnable()
    {
        GameManager.Won += OnWon;
        GameManager.Lost += OnLost;
    }

    void OnDisable()
    {
        GameManager.Won -= OnWon;
        GameManager.Lost -= OnLost;
    }

    void OnWon() => StartCoroutine(Show(winPanel, firstWin));
    void OnLost() => StartCoroutine(Show(losePanel, firstLose));

    IEnumerator Show(GameObject panel, Selectable first)
    {
        yield return new WaitForSeconds(delay);
        panel.SetActive(true);
        UIFocus.Select(first);
    }

    public void Retry() => SceneLoader.Load(SceneLoader.Game);
    public void ToMenu() => SceneLoader.Load(SceneLoader.MainMenu);
}