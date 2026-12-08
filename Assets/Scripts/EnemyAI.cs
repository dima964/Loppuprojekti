
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Detection")]
    public float detectionRange = 10f;
    public float fieldOfView = 120f;
    public float attackDistance = 1.5f;
    public float loseSightTime = 3f;

    [Header("Movement")]
    public float chaseSpeed = 4f;
    public float patrolSpeed = 1.5f;

    [Header("Patrolling")]
    public float patrolRadius = 12f;
    public float patrolWaitTime = 2f;

    private NavMeshAgent agent;

    private bool isChasing = false;
    private float lastSeenTime;
    private float patrolTimer = 0f;

    [Header("Monster Sounds")]
    public AudioSource monsterAudio;
    public AudioClip detectionScream;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent.isOnNavMesh)
        {
            agent.speed = patrolSpeed;
        }
    }

    void Update()
    {
        // Stop when the game is paused or finished
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.IsPlaying == false)
            {
                if (agent.isOnNavMesh)
                {
                    agent.isStopped = true;
                }

                return;
            }
        }

        if (player == null || agent.isOnNavMesh == false)
        {
            return;
        }

        // Check if the monster can see Fred
        bool canSeePlayer = CanSeePlayer();

        if (canSeePlayer == true)
        {
            if (isChasing == false)
            {
                Debug.Log("Monster spotted Fred!");

                if (monsterAudio != null && detectionScream != null)
                {
                    monsterAudio.PlayOneShot(detectionScream);
                }
            }

            isChasing = true;
            lastSeenTime = Time.time;

            agent.speed = chaseSpeed;
            agent.isStopped = false;

            // Chase Fred
            agent.SetDestination(player.position);

            // Attack when close enough
            float distance = Vector3.Distance(
                transform.position,
                player.position
            );

            if (distance <= attackDistance)
            {
                Debug.Log("Monster caught Fred!");

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.LoseGame();
                }
            }

            return;
        }

        // Monster has lost sight of Fred
        if (isChasing == true)
        {
            if (Time.time - lastSeenTime < loseSightTime)
            {
                // Keep moving toward the last seen position
                agent.isStopped = false;
                return;
            }

            // Give up chasing
            isChasing = false;
            agent.ResetPath();
            patrolTimer = 0f;

            Debug.Log("Monster lost Fred! Returning to patrol.");
        }

        // Walk around when not chasing
        Patrol();
    }

    void Patrol()
    {
        agent.speed = patrolSpeed;
        agent.isStopped = false;

        // Wait while Unity calculates a path
        if (agent.pathPending == true)
        {
            return;
        }

        // Check if the monster reached its destination
        if (agent.hasPath == false ||
            agent.remainingDistance <= agent.stoppingDistance + 0.3f)
        {
            patrolTimer += Time.deltaTime;

            // Wait before walking somewhere else
            if (patrolTimer >= patrolWaitTime)
            {
                FindRandomPatrolPoint();
                patrolTimer = 0f;
            }
        }
        else
        {
            patrolTimer = 0f;
        }
    }

    void FindRandomPatrolPoint()
    {
        // Try finding a random reachable location
        for (int i = 0; i < 10; i++)
        {
            Vector3 randomDirection =
                Random.insideUnitSphere * patrolRadius;

            randomDirection.y = 0f;

            Vector3 randomPosition =
                transform.position + randomDirection;

            NavMeshHit hit;

            // Find the nearest walkable point
            if (NavMesh.SamplePosition(
                randomPosition,
                out hit,
                2f,
                NavMesh.AllAreas))
            {
                NavMeshPath path = new NavMeshPath();

                // Check if the monster can reach it
                if (agent.CalculatePath(hit.position, path))
                {
                    if (path.status == NavMeshPathStatus.PathComplete)
                    {
                        agent.SetDestination(hit.position);
                        return;
                    }
                }
            }
        }
    }

    bool CanSeePlayer()
    {
        Vector3 direction =
            player.position - transform.position;

        float distance = direction.magnitude;

        if (distance > detectionRange)
        {
            return false;
        }

        // Check if Fred is in front of the monster
        float angle = Vector3.Angle(
            transform.forward,
            direction
        );

        if (isChasing == false)
        {
            if (angle > fieldOfView / 2f)
            {
                return false;
            }
        }

        // Check if a wall blocks the view
        Vector3 monsterEyes =
            transform.position + Vector3.up * 1.5f;

        Vector3 playerTarget =
            player.position + Vector3.up * 0.8f;

        Vector3 rayDirection =
            playerTarget - monsterEyes;

        RaycastHit hit;

        if (Physics.Raycast(
            monsterEyes,
            rayDirection.normalized,
            out hit,
            rayDirection.magnitude,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            if (hit.transform == player ||
                hit.transform.IsChildOf(player))
            {
                return true;
            }
        }

        return false;
    }
}
