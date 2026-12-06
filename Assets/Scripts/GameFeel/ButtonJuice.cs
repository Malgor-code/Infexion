using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;

public class ButtonJuice : MonoBehaviour, ISelectHandler, IDeselectHandler,
    IPointerEnterHandler, ISubmitHandler, IPointerClickHandler
{
    [SerializeField] float selectedScale = 1.12f;

    static AudioSource src;
    static AudioClip tick, confirm;

    Vector3 baseScale;
    Coroutine anim;

    void Awake()
    {
        baseScale = transform.localScale;
        if (src == null) SetupAudio();
    }

    void OnEnable()
    {
        anim = null;
        transform.localScale = baseScale;
    }

    static void SetupAudio()
    {
        var go = new GameObject("UiAudio");
        DontDestroyOnLoad(go);
        src = go.AddComponent<AudioSource>();
        src.playOnAwake = false;
        tick = Resources.Load<AudioClip>("ui_tick");
        confirm = Resources.Load<AudioClip>("ui_confirm");
        var mixer = Resources.Load<AudioMixer>("MainMixer");
        if (mixer == null) return;
        var groups = mixer.FindMatchingGroups("SFX");
        if (groups.Length > 0) src.outputAudioMixerGroup = groups[0];
    }

    public void OnSelect(BaseEventData e) { ScaleTo(baseScale * selectedScale, 0.18f); Play(tick); }
    public void OnDeselect(BaseEventData e) => ScaleTo(baseScale, 0.12f);
    public void OnSubmit(BaseEventData e) => Click();
    public void OnPointerClick(PointerEventData e) => Click();

    public void OnPointerEnter(PointerEventData e)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(gameObject);
    }

    void Click()
    {
        Play(confirm);
        if (!isActiveAndEnabled) return;
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Punch());
    }

    IEnumerator Punch()
    {
        yield return Anim(baseScale * 0.92f, 0.06f);
        yield return Anim(baseScale * selectedScale, 0.15f);
    }

    void ScaleTo(Vector3 to, float dur)
    {
        if (!isActiveAndEnabled) return;
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Anim(to, dur));
    }

    IEnumerator Anim(Vector3 to, float dur)
    {
        Vector3 from = transform.localScale;
        for (float t = 0f; t < dur; t += Time.deltaTime)
        {
            transform.localScale = Vector3.LerpUnclamped(from, to, EaseOutBack(t / dur));
            yield return null;
        }
        transform.localScale = to;
    }

    static float EaseOutBack(float k)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        k -= 1f;
        return 1f + c3 * k * k * k + c1 * k * k;
    }

    static void Play(AudioClip clip)
    {
        if (clip != null && src != null) src.PlayOneShot(clip);
    }
}