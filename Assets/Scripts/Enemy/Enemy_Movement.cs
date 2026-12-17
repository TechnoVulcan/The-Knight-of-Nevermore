using UnityEngine;

public class Enemy_Movement : MonoBehaviour
{
    public float speed = 3f;

    [Header("Enemy Type")]
    public bool IsBoss;

    [Header("Patrol Points")]
    public Transform leftPoint;
    public Transform rightPoint;

    [Header("Combat Ranges")]
    public float AttackRange = 1.5f;
    
    [Header("Detection Setup")]
    public LayerMask playerlayer;

    private EnemyState enemystate;
    private bool isChasing;
    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;
    private Enemy_Combat enemyCombat;

    private float facingDirection = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        enemyCombat = GetComponent<Enemy_Combat>();

        if (IsBoss)
        {
            ChangeState(EnemyState.Idle);
        }
        else
        {
            ChangeState(EnemyState.Walking);
        }
    }

    void Update()
    {
        if (enemystate == EnemyState.Knockback) return;

        // Freeze horizontal movement while performing attack animation
        if (enemystate == EnemyState.Attacking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        if (isChasing && player != null)
        {
            Chase();
        }
        else if (!IsBoss)
        {
            Patrol();
        }
        else
        {
            ChangeState(EnemyState.Idle);
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    // --- AGRO DETECTION (CIRCLE TRIGGER COLLIDER) ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & playerlayer) != 0)
        {
            player = other.transform;
            isChasing = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & playerlayer) != 0)
        {
            player = null;
            isChasing = false;

            // Reset state back to walking or idling when player exits agro circle entirely
            ChangeState(IsBoss ? EnemyState.Idle : EnemyState.Walking);
        }
    }

    // --- MOVEMENT & CHASE LOGIC ---
    void Chase()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Turn towards player
        if (player.position.x > transform.position.x && facingDirection < 0)
        {
            Flip();
        }
        else if (player.position.x < transform.position.x && facingDirection > 0)
        {
            Flip();
        }

        // --- CONDITION 1: Player is WITHIN Attack Range ---
        if (distanceToPlayer <= AttackRange)
        {
            if (enemyCombat != null && enemyCombat.CanAttack())
            {
                enemyCombat.StartCooldown();
                ChangeState(EnemyState.Attacking);
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
            else
            {
                // Cooldown active -> Pause in Idle while waiting
                ChangeState(EnemyState.Idle);
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
        }
        // --- CONDITION 2: Player is OUTSIDE Attack Range (Keep Chasing) ---
        else
        {
            ChangeState(EnemyState.Walking);
            rb.linearVelocity = new Vector2(facingDirection * speed, rb.linearVelocity.y);
        }
    }

    void Patrol()
    {
        ChangeState(EnemyState.Walking);

        rb.linearVelocity = new Vector2(facingDirection * speed, rb.linearVelocity.y);

        if (transform.position.x >= rightPoint.position.x && facingDirection > 0)
        {
            Flip();
        }

        if (transform.position.x <= leftPoint.position.x && facingDirection < 0)
        {
            Flip();
        }
    }

    // Called by Enemy_Combat via Animation Event at the VERY LAST frame of the attack clip
    public void ResetAttackState()
    {
        if (isChasing && player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            if (distanceToPlayer > AttackRange)
            {
                ChangeState(EnemyState.Walking);
            }
            else if (enemyCombat != null && !enemyCombat.CanAttack())
            {
                ChangeState(EnemyState.Idle);
            }
        }
        else
        {
            ChangeState(IsBoss ? EnemyState.Idle : EnemyState.Walking);
        }
    }

    void Flip()
    {
        facingDirection *= -1;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public void ChangeState(EnemyState newState)
    {
        if (enemystate == newState) return;

        // Turn OFF old animation parameters
        anim.SetBool("IsIdle", false);
        anim.SetBool("IsWalking", false);
        anim.SetBool("IsAttacking", false);

        enemystate = newState;

        // Turn ON new animation parameter
        if (enemystate == EnemyState.Idle) anim.SetBool("IsIdle", true);
        else if (enemystate == EnemyState.Walking) anim.SetBool("IsWalking", true);
        else if (enemystate == EnemyState.Attacking) anim.SetBool("IsAttacking", true);
    }
}

// --- PUBLIC ENUM AT THE END OUTSIDE OF ENEMY_MOVEMENT ---
public enum EnemyState
{
    Idle,
    Walking,
    Attacking,
    Knockback
}