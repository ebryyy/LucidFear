using UnityEngine;
using UnityEngine.AI;

public class SimpleMazeAI : MonoBehaviour
{
    public Transform player;
    public float chaseRange = 10f;
    NavMeshAgent agent;
    Animator anim;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float mesafe = Vector3.Distance(transform.position, player.position);

        if (mesafe < chaseRange)
        {
            
            agent.SetDestination(player.position);
        }

        anim.SetBool("isWalking", agent.velocity.magnitude > 0.1f);
    }
}  