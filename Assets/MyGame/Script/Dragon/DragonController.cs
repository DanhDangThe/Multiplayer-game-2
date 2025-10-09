using UnityEngine;
using UnityEngine.AI;

public class DragonController : MonoBehaviour
{
    public Transform[] patrolPoints;
    public float chaseRange = 10f;
    public float attackRange = 2f;
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    private bool triedFindPlayer = false;

    [HideInInspector] public int currentPatrolIndex;
    [HideInInspector] public NavMeshAgent agent;
    [HideInInspector] public Transform player;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        currentPatrolIndex = 0;
        agent.stoppingDistance = attackRange - 0.1f;
    }

    private void Update()
    {
        // Nếu player chưa được gán, thử tìm lại 1 lần mỗi frame cho đến khi tìm thấy
        if (player == null && !triedFindPlayer)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                player = p.transform;
                triedFindPlayer = true;
            }
        }
    }

    public bool CanSeePlayer()
    {
        if (player == null) return false;
        float distance = Vector3.Distance(transform.position, player.position);
        return distance <= chaseRange;
    }

    public bool InAttackRange()
    {
        if (player == null) return false;
        float distance = Vector3.Distance(transform.position, player.position);
        return distance <= attackRange;
    }
}
