using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public Animator anim;
    public Rigidbody2D rb;
    public float jumpforce;
    public Player_Combat player_Combat;
    public Player_Knockback playerKnockback;

    [Header("Grounding")]
    public Transform groundCheck;
    public float groundCheckradius;
    public LayerMask groundlayer;

    private float facingDirection = 1;
    private float horizontal;

    void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        if (playerKnockback == null)
        {
            playerKnockback = GetComponent<Player_Knockback>();
        }
    }

    void Update()
    {
        // Allow attacking even while knocked back / hurt so Attack can override Hurt
        if (Input.GetButtonDown("Slash"))
        {
            player_Combat.Attack();
        }

        if (playerKnockback != null && playerKnockback.IsKnockedBack)
        {
            horizontal = 0f;
            anim.SetFloat("Horizontal", 0f);
            return;
        }

        horizontal = Input.GetAxisRaw("Horizontal");
        anim.SetFloat("Horizontal", Mathf.Abs(horizontal));

        if ((horizontal > 0.1f && facingDirection < 0) || (horizontal < -0.1f && facingDirection > 0))
        {
            Flip();
        }

        float currentJumpForce = StatsManager.Instance != null ? StatsManager.Instance.jumpforce : jumpforce;

        if (Input.GetButtonDown("Jump") && isgrounded())
        {
            anim.SetTrigger("Jump");
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, currentJumpForce);
        }
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        if (playerKnockback != null && playerKnockback.IsKnockedBack)
            return;

        float speed = StatsManager.Instance != null ? StatsManager.Instance.speed : 5f;
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
    }

    bool isgrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckradius, groundlayer);
    }

    void Flip()
    {
        facingDirection *= -1;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}