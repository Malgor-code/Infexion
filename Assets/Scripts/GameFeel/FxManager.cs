using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class FxManager : MonoBehaviour
{
    [SerializeField] ParticleSystem infectBurst; 
    [SerializeField] TrailRenderer dashTrail; 
    [SerializeField] CinemachineCamera vcam; 
    [SerializeField] CinemachineImpulseSource impulse; 
    [SerializeField] CanvasGroup vignette;
    [SerializeField] CanvasGroup waveBanner; 
    [SerializeField] CanvasGroup flash; 
    [SerializeField] AudioSource sfx;
    [SerializeField] AudioClip infectClip, dashClip, waveClip, clearClip, loseClip, winClip;

    readonly List<ParticleSystem> pool = new List<ParticleSystem>();
    int next;
    float baseFov;

    void Awake()
    {
        if (vcam == null) vcam = FindFirstObjectByType<CinemachineCamera>();
        baseFov = vcam.Lens.FieldOfView;
        if (infectBurst == null) return;
        for (int i = 0; i < 8; i++) pool.Add(Instantiate(infectBurst, transform));
    }

    void OnEnable()
    {
        GameManager.InfectedAt += OnInfected;
        GameManager.DashStarted += OnDash;
        GameManager.WaveChanged += OnWave;
        GameManager.WaveCleared += OnCleared;
        GameManager.PauseChanged += OnPause;
        GameManager.Won += OnWon;
        GameManager.Lost += OnLost;
    }

    void OnDisable()
    {
        GameManager.InfectedAt -= OnInfected;
        GameManager.DashStarted -= OnDash;
        GameManager.WaveChanged -= OnWave;
        GameManager.WaveCleared -= OnCleared;
        GameManager.PauseChanged -= OnPause;
        GameManager.Won -= OnWon;
        GameManager.Lost -= OnLost;
        StopRumble();
    }

    void OnInfected(Vector3 p)
    {
        if (pool.Count > 0)
        {
            ParticleSystem ps = pool[next];
            next = (next + 1) % pool.Count;
            ps.transform.position = p + Vector3.up;
            ps.Play(true);
        }
        Sound(infectClip, 0.85f, 1.2f);
        Rumble(0.2f, 0.3f, 0.1f);
        Shake(0.3f);
    }

    void OnDash()
    {
        Sound(dashClip, 0.95f, 1.1f);
        Rumble(0.1f, 0.4f, 0.15f);
        StartCoroutine(FovPunch(8f, 0.25f));
        if (dashTrail != null) StartCoroutine(Trail());
    }

    void OnWave(int wave, int count)
    {
        Sound(waveClip, 1f, 1f);
        if (waveBanner != null) StartCoroutine(Banner());
    }

    void OnCleared()
    {
        Sound(clearClip, 1f, 1f);
        Rumble(0.5f, 0.8f, 0.25f);
        Shake(0.8f);
        StartCoroutine(FovPunch(14f, 0.4f, true));
        if (flash != null) StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        yield return Fade(flash, 0.8f, 0.08f, true);
        yield return Fade(flash, 0f, 0.5f, true);
    }

    void OnWon() { Sound(winClip, 1f, 1f); Rumble(0.3f, 0.6f, 0.4f); }

    void OnLost()
    {
        Sound(loseClip, 1f, 1f);
        Rumble(1f, 1f, 0.5f);
        Shake(2f);
        StartCoroutine(Fade(vignette, 0.7f, 0.4f, true));
    }

    void OnPause(bool paused)
    {
        foreach (ParticleSystem ps in pool)
        {
            if (paused) ps.Pause(true);
            else if (ps.isPaused) ps.Play(true);
        }
    }

    IEnumerator Trail()
    {
        dashTrail.emitting = true;
        yield return GameManager.Wait(0.3f);
        dashTrail.emitting = false;
    }

    IEnumerator Banner()
    {
        yield return Fade(waveBanner, 1f, 0.25f, false);
        yield return GameManager.Wait(1.2f);
        yield return Fade(waveBanner, 0f, 0.4f, false);
    }

    void Shake(float force)
    {
        if (impulse != null) impulse.GenerateImpulseWithForce(force);
    }

    void SetFov(float fov)
    {
        var lens = vcam.Lens;
        lens.FieldOfView = fov;
        vcam.Lens = lens;
    }

    IEnumerator FovPunch(float add, float dur, bool ignorePause = false)
    {
        yield return Tween(dur, k => SetFov(baseFov + add * Mathf.Sin(k * Mathf.PI)), ignorePause);
        SetFov(baseFov);
    }

    IEnumerator Fade(CanvasGroup g, float to, float dur, bool ignorePause)
    {
        if (g == null) yield break;
        float from = g.alpha;
        yield return Tween(dur, k => g.alpha = Mathf.Lerp(from, to, k), ignorePause);
    }
    IEnumerator Tween(float dur, Action<float> step, bool ignorePause)
    {
        for (float t = 0f; t < dur;)
        {
            if (ignorePause || !GameManager.Paused) t += Time.deltaTime;
            step(Mathf.Clamp01(t / dur));
            yield return null;
        }
        step(1f);
    }

    void Sound(AudioClip clip, float pitchMin, float pitchMax)
    {
        if (clip == null || sfx == null) return;
        sfx.pitch = UnityEngine.Random.Range(pitchMin, pitchMax);
        sfx.PlayOneShot(clip);
    }

    void Rumble(float low, float high, float dur)
    {
        if (Gamepad.current == null) return;
        Gamepad.current.SetMotorSpeeds(low, high);
        CancelInvoke(nameof(StopRumble));
        Invoke(nameof(StopRumble), dur);
    }

    void StopRumble() => Gamepad.current?.SetMotorSpeeds(0f, 0f);
}