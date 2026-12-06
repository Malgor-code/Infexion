using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Hunter : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float repathTime = 0.2f;

    NavMeshAgent agent;

    void Awake() => agent = GetComponent<NavMeshAgent>();

    void OnEnable() => GameManager.PauseChanged += OnPause;
    void OnDisable() => GameManager.PauseChanged -= OnPause;

    void Start()
    {
        if (target == null)
            target = FindFirstObjectByType<PlayerZombie>().transform;
        StartCoroutine(Chase());
    }

    void OnPause(bool paused)
    {
        if (agent.isOnNavMesh) agent.isStopped = paused;
    }

    IEnumerator Chase()
    {
        while (true)
        {
            yield return new WaitUntil(() => !GameManager.Paused);
            if (agent.isOnNavMesh) agent.SetDestination(target.position);
            yield return GameManager.Wait(repathTime);
        }
    }
}