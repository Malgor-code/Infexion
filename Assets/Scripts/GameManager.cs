using System;
using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static bool Paused { get; private set; }
    public static bool Ended { get; private set; }
    public static int Infected { get; private set; }
    public static int Total { get; private set; }
    public static int Wave { get; private set; }
    public static int WaveCount { get; private set; }

    public static event Action<bool> PauseChanged;
    public static event Action<int, int> ProgressChanged;
    public static event Action<int, int> WaveChanged;  
    public static event Action WaveCleared, Won, Lost;
    public static event Action<Vector3> InfectedAt;
    public static event Action DashStarted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        PauseChanged = null; ProgressChanged = null; WaveChanged = null;
        WaveCleared = null; Won = null; Lost = null;
        InfectedAt = null; DashStarted = null;
    }

    void Awake()
    {
        Paused = false; Ended = false;
        Infected = 0; Total = 0; Wave = 0; WaveCount = 0;
    }

    public static void SetPaused(bool value)
    {
        if (Ended) return;
        Paused = value;
        PauseChanged?.Invoke(value);
    }
    public static void StartWave(int wave, int waveCount, int total)
    {
        Wave = wave; WaveCount = waveCount;
        Infected = 0; Total = total;
        WaveChanged?.Invoke(Wave, WaveCount);
        ProgressChanged?.Invoke(Infected, Total);
    }

    public static void RaiseDash() => DashStarted?.Invoke();

    public static void ReportInfected(Vector3 pos)
    {
        if (Ended) return;
        Infected++;
        InfectedAt?.Invoke(pos);
        ProgressChanged?.Invoke(Infected, Total);
        if (Infected >= Total) WaveCleared?.Invoke();
    }

    public static void Win()
    {
        if (!Ended) End(true);
    }

    public static void GameOver()
    {
        if (!Ended) End(false);
    }

    static void End(bool won)
    {
        Ended = true;
        Paused = true; 
        PauseChanged?.Invoke(true);
        if (won) Won?.Invoke(); else Lost?.Invoke();
    }

    public static IEnumerator Wait(float seconds)
    {
        while (seconds > 0f)
        {
            yield return null;
            if (!Paused) seconds -= Time.deltaTime;
        }
    }
}