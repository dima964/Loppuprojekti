
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Enemy Settings")]
    public float detectionRange = 10f;
    public float fieldOfView = 120f;
    public float chaseSpeed = 4f;
    public float attackDistance = 1.5f;
    public float loseSightTime = 3f;

    private NavMeshAgent agent;
    private bool isChasing = false;
    private float lastSeenTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = chaseSpeed;
    }

    void Update()
    {
        // Stop enemy if game is paused or finished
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

        // Check whether the monster can see Fred
        bool canSeePlayer = CanSeePlayer();

        if (canSeePlayer == true)
        {
            if (isChasing == false)
            {
                Debug.Log("Monster spotted Fred!");
            }

            isChasing = true;
            lastSeenTime = Time.time;

            agent.isStopped = false;

            // Follow Fred
            agent.SetDestination(player.position);
        }

        if (isChasing == true)
        {
            // Stop chasing after losing sight
            if (Time.time - lastSeenTime > loseSightTime)
            {
                isChasing = false;
                agent.isStopped = true;
                agent.ResetPath();

                Debug.Log("Monster lost Fred!");
            }
            else
            {
                agent.isStopped = false;

                float distance = Vector3.Distance(
                    transform.position,
                    player.position
                );

                // Attack Fred when close enough
                if (distance <= attackDistance &&
                    canSeePlayer == true)
                {
                    Debug.Log("Monster caught Fred!");

                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.LoseGame();
                    }
                }
            }
        }
        else
        {
            agent.isStopped = true;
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
