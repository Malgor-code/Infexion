using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

public class NpcFx : MonoBehaviour
{
    [SerializeField] float stunTime = 0.6f; 
    [SerializeField] string speedParam = "Speed"; 
    [SerializeField] AudioMixerGroup sfxGroup;   
    [SerializeField] AudioClip roarClip; 
    [SerializeField] AudioClip[] groanClips; 
    [SerializeField] float groanEvery = 3f;
    [SerializeField] float hearRadius = 25f; 

    readonly Dictionary<int, bool> hasParam = new Dictionary<int, bool>();
    AudioSource[] voices;
    Transform player;
    int speedHash, voice;

    void Awake()
    {
        speedHash = Animator.StringToHash(speedParam);
        player = FindFirstObjectByType<PlayerZombie>().transform;
        voices = new AudioSource[6];
        for (int i = 0; i < voices.Length; i++)
        {
            var go = new GameObject("Voice" + i);
            go.transform.SetParent(transform);
            AudioSource s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 1f;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.minDistance = 3f;
            s.maxDistance = 30f;
            s.outputAudioMixerGroup = sfxGroup;
            voices[i] = s;
        }
    }

    void OnEnable() => Host.Converted += OnConverted;
    void OnDisable() => Host.Converted -= OnConverted;

    void Start()
    {
        StartCoroutine(AnimLoop());
        StartCoroutine(GroanLoop());
    }

    void OnConverted(Host h) => StartCoroutine(Rise(h));

    IEnumerator Rise(Host h)
    {
        Play3D(roarClip, h.transform.position, 0.9f, 1.1f);
        NavMeshAgent a = h.Agent;
        if (a.isOnNavMesh) a.isStopped = true;
        Transform m = h.Model;
        Vector3 baseScale = m != null ? m.localScale : Vector3.one;
        Vector3 basePos = m != null ? m.localPosition : Vector3.zero;

        yield return Tween(stunTime, k =>
        {
            if (m == null) return;
            m.localScale = baseScale * Mathf.LerpUnclamped(0.6f, 1f, EaseOutBack(Mathf.Clamp01(k / 0.6f)));
            m.localPosition = basePos + Random.insideUnitSphere * 0.04f * (1f - k);
        });

        if (m != null) m.localPosition = basePos;
        if (h != null && a.isOnNavMesh) a.isStopped = GameManager.Paused;
    }

    IEnumerator AnimLoop()
    {
        var wait = new WaitForSeconds(0.1f);
        while (true)
        {
            foreach (Host h in Host.All) if (h != null) Feed(h.transform, h.Agent);
            foreach (Hunter u in Hunter.All) if (u != null) Feed(u.transform, u.Agent);
            yield return wait;
        }
    }

    void Feed(Transform root, NavMeshAgent agent)
    {
        Animator an = root.GetComponentInChildren<Animator>();
        if (an == null) return;
        an.speed = GameManager.Paused ? 0f : 1f;
        int id = an.GetInstanceID();
        if (!hasParam.TryGetValue(id, out bool ok)) hasParam[id] = ok = HasParam(an);
        if (ok) an.SetFloat(speedHash, agent.velocity.magnitude);
    }

    bool HasParam(Animator an)
    {
        if (an.runtimeAnimatorController == null) return false;
        foreach (AnimatorControllerParameter p in an.parameters)
            if (p.nameHash == speedHash && p.type == AnimatorControllerParameterType.Float) return true;
        return false;
    }

    IEnumerator GroanLoop()
    {
        while (true)
        {
            yield return GameManager.Wait(Random.Range(0.5f, 1.5f) * groanEvery);
            if (groanClips.Length == 0) continue;
            Host z = RandomZombieNear();
            if (z != null)
                Play3D(groanClips[Random.Range(0, groanClips.Length)], z.transform.position, 0.8f, 1.2f);
        }
    }

    Host RandomZombieNear()
    {
        Host pick = null;
        int seen = 0;
        foreach (Host h in Host.All)
        {
            if (h == null || !h.IsZombie) continue;
            if ((h.transform.position - player.position).sqrMagnitude > hearRadius * hearRadius) continue;
            if (Random.Range(0, ++seen) == 0) pick = h;
        }
        return pick;
    }

    void Play3D(AudioClip clip, Vector3 pos, float pitchMin, float pitchMax)
    {
        if (clip == null) return;
        AudioSource s = voices[voice];
        voice = (voice + 1) % voices.Length;
        s.transform.position = pos;
        s.pitch = Random.Range(pitchMin, pitchMax);
        s.PlayOneShot(clip);
    }

    static IEnumerator Tween(float dur, System.Action<float> step)
    {
        for (float t = 0f; t < dur;)
        {
            if (GameManager.Ended || !GameManager.Paused) t += Time.deltaTime;
            step(Mathf.Clamp01(t / dur));
            yield return null;
        }
        step(1f);
    }

    static float EaseOutBack(float k)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        k -= 1f;
        return 1f + c3 * k * k * k + c1 * k * k;
    }
}