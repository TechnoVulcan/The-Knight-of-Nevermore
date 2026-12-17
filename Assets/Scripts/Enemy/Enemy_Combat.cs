using UnityEngine;

public class Enemy_Combat : MonoBehaviour
{
    [Header("Damage & Cooldown")]
    public int damage = 10;
    public float weaponrange = 0.5f;
    public float attackCooldown = 2f;
    private float cooldownTimer;

    [Header("Knockback Settings")]
    public float knockbackForce = 8f;
    public float knockbackDuration = 0.2f;

    [Header("References")]
    public Transform attackpoint;
    public LayerMask playerlayer;

    private Enemy_Movement enemyMovement;

    private void Start()
    {
        enemyMovement = GetComponent<Enemy_Movement>();
    }

    private void Update()
    {
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    public bool CanAttack()
    {
        return cooldownTimer <= 0;
    }

    public void StartCooldown()
    {
        cooldownTimer = attackCooldown;
    }

    // Call via Animation Event on the hit frame of attack animation clip
    public void attack()
    {
        if (attackpoint == null) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackpoint.position, weaponrange, playerlayer);

        foreach (Collider2D hit in hits)
        {
            // Ignore Trigger colliders on player
            if (hit.isTrigger) continue;

            if (hit.TryGetComponent<Player_Health>(out Player_Health playerHealth))
            {
                playerHealth.changehealth(-damage);
            }

            if (hit.TryGetComponent<Player_Knockback>(out Player_Knockback playerKnockback))
            {
                playerKnockback.ApplyKnockback(transform, knockbackForce, knockbackDuration);
            }
        }
    }

    // Call via Animation Event on the VERY LAST frame of attack animation clip
    public void ResetAttackState()
    {
        if (enemyMovement != null)
        {
            enemyMovement.ResetAttackState();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackpoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackpoint.position, weaponrange);
        }
    }
}