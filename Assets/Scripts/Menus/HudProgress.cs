using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudProgress : MonoBehaviour
{
    [SerializeField] Slider bar;
    [SerializeField] TMP_Text label, waveLabel;

    float target;
    Coroutine smoothing;

    void OnEnable()
    {
        GameManager.ProgressChanged += Refresh;
        GameManager.WaveChanged += RefreshWave;
        bar.value = 0f;
        Refresh(GameManager.Infected, GameManager.Total);
        RefreshWave(GameManager.Wave, GameManager.WaveCount);
    }

    void OnDisable()
    {
        GameManager.ProgressChanged -= Refresh;
        GameManager.WaveChanged -= RefreshWave;
        smoothing = null;
    }

    void Refresh(int infected, int total)
    {
        target = total == 0 ? 0f : (float)infected / total;
        label.text = infected + " / " + total;
        if (infected > 0) StartCoroutine(Punch(label.transform));
        if (smoothing == null) smoothing = StartCoroutine(Smooth());
    }

    void RefreshWave(int wave, int count)
    {
        waveLabel.text = wave + " / " + count;
        if (wave > 0) StartCoroutine(Punch(waveLabel.transform));
    }

    IEnumerator Smooth()
    {
        while (!Mathf.Approximately(bar.value, target))
        {
            bar.value = Mathf.MoveTowards(bar.value, target, Time.deltaTime * 1.5f);
            yield return null;
        }
        smoothing = null;
    }

    static IEnumerator Punch(Transform t)
    {
        for (float e = 0f; e < 0.2f; e += Time.deltaTime)
        {
            t.localScale = Vector3.one * (1f + 0.3f * (1f - e / 0.2f));
            yield return null;
        }
        t.localScale = Vector3.one;
    }
}