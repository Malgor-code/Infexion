using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PanelFx : MonoBehaviour
{
    [SerializeField] float duration = 0.25f;
    [SerializeField] float slide = 40f; 
    [SerializeField] bool fadeOutOnEnable;

    CanvasGroup group;
    RectTransform rt;
    Vector2 basePos;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        rt = (RectTransform)transform;
        basePos = rt.anchoredPosition;
    }

    void OnEnable() => StartCoroutine(Play());

    void OnDisable()
    {
        rt.anchoredPosition = basePos;
        group.alpha = 1f;
    }

    IEnumerator Play()
    {
        bool outMode = fadeOutOnEnable;
        group.blocksRaycasts = !outMode;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / duration);
            group.alpha = outMode ? 1f - k : k;
            if (!outMode) rt.anchoredPosition = basePos + Vector2.down * slide * (1f - k);
            yield return null;
        }
        group.alpha = outMode ? 0f : 1f;
        rt.anchoredPosition = basePos;
        if (outMode) gameObject.SetActive(false);
    }
}