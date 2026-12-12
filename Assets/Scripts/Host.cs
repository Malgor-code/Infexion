using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Host : MonoBehaviour
{
    [SerializeField] float wanderRadius = 8f;
    [SerializeField] float chaseRadius = 10f;
    [SerializeField] float infectRadius = 1.3f;
    [SerializeField] float personSpeed = 2.5f;
    [SerializeField] float zombieSpeed = 3.2f;
    [SerializeField] Transform model;
    [SerializeField] GameObject zombieModel;

    public static readonly List<Host> All = new List<Host>();
    public static event System.Action<Host> Converted; 

    static readonly Collider[] buffer = new Collider[32];

    NavMeshAgent agent;

    public bool IsZombie { get; private set; }
    public Transform Model => model;
    public NavMeshAgent Agent => agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (model == null && transform.childCount > 0) model = transform.GetChild(0);
    }

    void OnEnable() { GameManager.PauseChanged += OnPause; All.Add(this); }
    void OnDisable() { GameManager.PauseChanged -= OnPause; All.Remove(this); }

    void Start()
    {
        Apply();
        StartCoroutine(Brain());
    }

    void OnPause(bool paused)
    {
        if (agent.isOnNavMesh) agent.isStopped = paused;
    }

    public void Infect()
    {
        if (IsZombie || GameManager.Ended) return;
        IsZombie = true;
        SwapModel();
        Apply();
        Converted?.Invoke(this);
        GameManager.ReportInfected(transform.position);
    }

    void SwapModel()
    {
        if (zombieModel == null) return;
        Vector3 pos = Vector3.zero;
        Quaternion rot = Quaternion.identity;
        if (model != null) { pos = model.localPosition; rot = model.localRotation; Destroy(model.gameObject); }
        model = Instantiate(zombieModel, transform).transform;
        model.SetLocalPositionAndRotation(pos, rot);
    }

    void Apply() => agent.speed = IsZombie ? zombieSpeed : personSpeed;

    IEnumerator Brain()
    {
        yield return GameManager.Wait(Random.value);
        while (true)
        {
            yield return new WaitUntil(() => !GameManager.Paused);
            if (!agent.isOnNavMesh) { yield return GameManager.Wait(0.3f); continue; }

            Host prey = IsZombie ? NearestPerson() : null;
            if (prey != null)
            {
                agent.SetDestination(prey.transform.position);
                if ((prey.transform.position - transform.position).sqrMagnitude
                    < infectRadius * infectRadius)
                    prey.Infect();
            }
            else if (!agent.pathPending && agent.remainingDistance < 0.5f)
            {
                Wander();
            }
            yield return GameManager.Wait(0.3f);
        }
    }

    void Wander()
    {
        Vector3 p = transform.position + Random.insideUnitSphere * wanderRadius;
        if (NavMesh.SamplePosition(p, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    Host NearestPerson()
    {
        int n = Physics.OverlapSphereNonAlloc(transform.position, chaseRadius, buffer);
        Host best = null;
        float bestSqr = float.MaxValue;
        for (int i = 0; i < n; i++)
        {
            if (!buffer[i].TryGetComponent(out Host h) || h.IsZombie) continue;
            float d = (h.transform.position - transform.position).sqrMagnitude;
            if (d < bestSqr) { bestSqr = d; best = h; }
        }
        return best;
    }
}