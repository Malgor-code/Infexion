using System.Collections;
using UnityEngine;

public class DangerFx : MonoBehaviour
{
    [SerializeField] CanvasGroup dangerVignette;
    [SerializeField] AudioSource heartbeat; 
    [SerializeField] float dangerRadius = 14f;
    [SerializeField] float maxAlpha = 0.45f;
    Transform player;
    float level; 

    IEnumerator Start()
    {
        player = FindFirstObjectByType<PlayerZombie>().transform;
        if (heartbeat != null) { heartbeat.volume = 0f; heartbeat.Play(); }

        while (true)
        {
            float target = GameManager.Ended ? 0f : Danger();
            level = Mathf.MoveTowards(level, target, Time.deltaTime * 1.5f);

            if (dangerVignette != null)
                dangerVignette.alpha = level * maxAlpha * (0.8f + 0.2f * Mathf.Sin(Time.time * Mathf.Lerp(3f, 9f, level)));

            if (heartbeat != null)
            {
                heartbeat.volume = level;
                heartbeat.pitch = 0.9f + level * 0.5f;
                if (GameManager.Paused && !GameManager.Ended) heartbeat.Pause(); else heartbeat.UnPause();
            }
            yield return null;
        }
    }

    float Danger()
    {
        float best = float.MaxValue;
        foreach (Hunter h in Hunter.All)
        {
            if (h == null) continue;
            float d = (h.transform.position - player.position).sqrMagnitude;
            if (d < best) best = d;
        }
        float k = 1f - Mathf.Clamp01(Mathf.Sqrt(best) / dangerRadius);
        return k * k;
    }
}