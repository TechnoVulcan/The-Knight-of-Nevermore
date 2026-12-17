using System.Collections;
using UnityEngine;

public class Player_Knockback : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isKnockedBack;

    public bool IsKnockedBack => isKnockedBack;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void ApplyKnockback(Transform attackerTransform, float force, float duration)
    {
        if (isKnockedBack) return;

        StartCoroutine(KnockbackRoutine(attackerTransform, force, duration));
    }

    private IEnumerator KnockbackRoutine(Transform attackerTransform, float force, float duration)
    {
        isKnockedBack = true;

        // Vector direction away from enemy
        Vector2 dir = (transform.position - attackerTransform.position).normalized;
        dir.y = Mathf.Clamp(dir.y, 0.3f, 1f); // Ensures slight upward pop

        rb.linearVelocity = Vector2.zero; // Clear existing velocity
        rb.AddForce(dir * force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(duration);

        isKnockedBack = false;
    }
}