using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WaveSpawner : MonoBehaviour
{
    [Serializable]
    public struct Wave
    {
        public int persons;
        public int hunters; 
        public float interval;
    }

    [SerializeField] Wave[] waves;
    [SerializeField] GameObject personPrefab, hunterPrefab;
    [SerializeField] Transform player, center;
    [SerializeField] float radius = 25f;
    [SerializeField] float intermission = 3f;

    readonly List<GameObject> spawned = new List<GameObject>();
    int current;

    void OnEnable() => GameManager.WaveCleared += OnCleared;
    void OnDisable() => GameManager.WaveCleared -= OnCleared;

    void Start()
    {
        if (player == null) player = FindFirstObjectByType<PlayerZombie>().transform;
        if (center == null) center = transform;
        StartCoroutine(RunWave(0));
    }

    IEnumerator RunWave(int index)
    {
        current = index;
        Wave w = waves[index];
        GameManager.StartWave(index + 1, waves.Length, w.persons);

        for (int i = 0; i < w.hunters; i++) Spawn(hunterPrefab, 15f);
        for (int i = 0; i < w.persons; i++)
        {
            Spawn(personPrefab, 6f);
            yield return GameManager.Wait(w.interval);
        }
    }

    void OnCleared() => StartCoroutine(Cleared());

    IEnumerator Cleared()
    {
        foreach (GameObject go in spawned)
            if (go != null && go.TryGetComponent(out Hunter _)) Destroy(go);
        yield return GameManager.Wait(1.2f);
        Clear();
        if (current + 1 >= waves.Length) GameManager.Win();
        else StartCoroutine(NextWave());
    }

    IEnumerator NextWave()
    {
        yield return GameManager.Wait(intermission);
        StartCoroutine(RunWave(current + 1));
    }

    void Clear()
    {
        foreach (GameObject go in spawned)
            if (go != null) Destroy(go);
        spawned.Clear();
    }

    void Spawn(GameObject prefab, float minDistFromPlayer)
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 c = UnityEngine.Random.insideUnitCircle * radius;
            Vector3 p = center.position + new Vector3(c.x, 0f, c.y);
            if (NavMesh.SamplePosition(p, out NavMeshHit hit, 3f, NavMesh.AllAreas)
                && (hit.position - player.position).sqrMagnitude > minDistFromPlayer * minDistFromPlayer)
            {
                spawned.Add(Instantiate(prefab, hit.position, Quaternion.identity));
                return;
            }
        }
    }
}