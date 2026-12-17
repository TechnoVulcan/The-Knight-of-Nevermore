using UnityEngine;
using System.Collections;

public class Enemy_Knockback : MonoBehaviour
{
    private Rigidbody2D rb;
    private Enemy_Movement enemy_movement;

    public float knockbackDuration = 0.2f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemy_movement = GetComponent<Enemy_Movement>();
    }

    public void Knockback(Transform playerTransform, float knockforce, float stunTime)
    {
        enemy_movement.ChangeState(EnemyState.Knockback);

        Vector2 direction =
            (transform.position - playerTransform.position).normalized;

        rb.linearVelocity = direction * knockforce;

        StartCoroutine(EndKnockback(stunTime));
    }

    private IEnumerator EndKnockback(float stunTime)
    {
        yield return new WaitForSeconds(knockbackDuration);

        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(stunTime);

        enemy_movement.ChangeState(EnemyState.Idle);
    }
}