using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public Collider myRegion;
    public Animator anim;

    public float moveSpeed = 3f;
    public float chaseRange = 6f;
    public float attackRange = 1.5f;
    public LayerMask obstacleLayer; 
    Rigidbody rb;
    Vector3 patrolTarget;
    bool hasPatrolTarget;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.drag = 1f;

        if (anim != null) anim.applyRootMotion = false;
        PickNewPatrolPoint();
    }

    void FixedUpdate()
    {
        if (player == null || myRegion == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (!myRegion.bounds.Contains(player.position))
            dist = Mathf.Infinity;

        if (dist <= attackRange)
        {
            Attack();
        }
        else if (dist <= chaseRange)
        {
            MoveTowards(player.position, true); 
        }
        else
        {
            Patrol();
        }

        float horizontalSpeed = new Vector3(rb.velocity.x, 0, rb.velocity.z).magnitude;
        anim.SetBool("isWalking", horizontalSpeed > 0.15f);
    }

    void Patrol()
    {
        float distToTarget = Vector3.Distance(new Vector3(transform.position.x, 0, transform.position.z),
                                              new Vector3(patrolTarget.x, 0, patrolTarget.z));

        if (!hasPatrolTarget || distToTarget < 0.7f)
        {
            PickNewPatrolPoint();
        }

        MoveTowards(patrolTarget, false); 
    }

    void MoveTowards(Vector3 target, bool isChasing)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;

        if (dir.magnitude < 0.1f)
        {
            StopMove();
            return;
        }

        dir.Normalize();

        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, dir, out hit, 1.2f))
        {

            if (hit.transform != player)
            {
                StopMove();
                if (!isChasing) hasPatrolTarget = false;
                return;
            }
        }


        Vector3 moveVel = dir * moveSpeed;
        moveVel.y = rb.velocity.y;
        rb.velocity = moveVel;


        Quaternion lookRot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.fixedDeltaTime * 10f);
    }

    void PickNewPatrolPoint()
    {
        Bounds b = myRegion.bounds;
        patrolTarget = new Vector3(
            Random.Range(b.min.x, b.max.x),
            transform.position.y,
            Random.Range(b.min.z, b.max.z)
        );
        hasPatrolTarget = true;
    }

    void StopMove()
    {
        rb.velocity = new Vector3(0, rb.velocity.y, 0);
    }

    void Attack()
    {
        StopMove();
        Vector3 lookPos = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(lookPos);
        anim.SetTrigger("attack");
    }
}