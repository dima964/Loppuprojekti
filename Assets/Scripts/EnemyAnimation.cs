
using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimation : MonoBehaviour
{
    public Animator monsterAnimator;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (monsterAnimator == null || agent == null)
        {
            return;
        }

        float speed = agent.velocity.magnitude;

        // Idle when stopped, walking when moving
        monsterAnimator.SetFloat("Speed", speed);

        // Same walking animation, slightly faster when chasing
        if (speed > 2.5f)
        {
            monsterAnimator.speed = 1.3f;
        }
        else
        {
            monsterAnimator.speed = 1f;
        }
    }
}
