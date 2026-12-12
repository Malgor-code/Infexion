using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Hunter : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float repathTime = 0.2f;

    public static readonly List<Hunter> All = new List<Hunter>(); 

    NavMeshAgent agent;

    public NavMeshAgent Agent => agent;

    void Awake() => agent = GetComponent<NavMeshAgent>();

    void OnEnable() { GameManager.PauseChanged += OnPause; All.Add(this); }
    void OnDisable() { GameManager.PauseChanged -= OnPause; All.Remove(this); }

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