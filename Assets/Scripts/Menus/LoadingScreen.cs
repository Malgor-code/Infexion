using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] Slider bar;
    [SerializeField] float minTime = 1.5f;

    IEnumerator Start()
    {
        string scene = string.IsNullOrEmpty(SceneLoader.Target)
            ? SceneLoader.MainMenu : SceneLoader.Target;

        AsyncOperation op = SceneManager.LoadSceneAsync(scene);
        op.allowSceneActivation = false;

        float shown = 0f;
        while (shown < 1f)
        {
            float goal = Mathf.Clamp01(op.progress / 0.9f);
            shown = Mathf.MoveTowards(shown, goal, Time.deltaTime / minTime);
            bar.value = shown;
            yield return null;
        }
        op.allowSceneActivation = true;
    }
}