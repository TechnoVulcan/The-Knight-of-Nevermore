using UnityEngine;

public class Player_Combat : MonoBehaviour
{
    public Transform attackpoint;
    public LayerMask enemyLayer;
    public Animator anim;

    [Header("Attack Cooldown")]
    private float attackCooldownTimer;

    void Update()
    {
        if (attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
    }

    public void Attack()
    {
        if (attackCooldownTimer > 0)
            return;

        attackCooldownTimer = StatsManager.Instance.attackCooldown;

        anim.SetBool("IsAttacking", true);

        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            attackpoint.position,
            StatsManager.Instance.weaponrange,
            enemyLayer
        );

        foreach (Collider2D hit in enemies)
        {
            // IGNORE TRIGGERS (Circle Agro Collider) and only hit solid colliders
            if (hit.isTrigger) continue;

            Enemy_Health enemyHealth = hit.GetComponentInParent<Enemy_Health>();
            Enemy_Knockback enemyKnockback = hit.GetComponentInParent<Enemy_Knockback>();

            if (enemyHealth != null)
            {
                int finalDamage = GetAttackDamage(out bool isCrit);
                enemyHealth.ChangeHealth(-finalDamage);
            }

            if (enemyKnockback != null)
            {
                enemyKnockback.Knockback(transform, StatsManager.Instance.knockforce, StatsManager.Instance.stunTime);
            }

            // Only apply damage to one target per swing
            break;
        }
    }

    private int GetAttackDamage(out bool isCrit)
    {
        float baseDamage = StatsManager.Instance.damage;
        float critChance = StatsManager.Instance.critChance;
        float critMultiplier = StatsManager.Instance.critMultiplier;

        isCrit = Random.Range(0f, 100f) < critChance;
        if (isCrit)
        {
            return Mathf.Max(1, Mathf.RoundToInt(baseDamage * critMultiplier));
        }

        return Mathf.Max(1, Mathf.RoundToInt(baseDamage));
    }

    public void FinishAttack()
    {
        anim.SetBool("IsAttacking", false);
    }

    public void InterruptAttack()
    {
        anim.SetBool("IsAttacking", false);
    }
}