using System.Collections;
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
    [SerializeField] Color personColor = Color.white;
    [SerializeField] Color zombieColor = new Color(0.3f, 0.8f, 0.3f);

    static readonly Collider[] buffer = new Collider[32];

    NavMeshAgent agent;
    Renderer rend;

    public bool IsZombie { get; private set; }

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rend = GetComponentInChildren<Renderer>();
    }

    void OnEnable() => GameManager.PauseChanged += OnPause;
    void OnDisable() => GameManager.PauseChanged -= OnPause;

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
        Apply();
        GameManager.ReportInfected(transform.position);
    }

    void Apply()
    {
        agent.speed = IsZombie ? zombieSpeed : personSpeed;
        rend.material.color = IsZombie ? zombieColor : personColor;
    }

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