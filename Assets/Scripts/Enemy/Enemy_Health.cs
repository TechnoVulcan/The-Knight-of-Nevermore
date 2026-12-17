using System.Collections;
using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    public int expReward = 3;
    public delegate void MonsterDefeated(int exp);
    public static event MonsterDefeated OnMonsterDefeated;

    public int currentHealth;
    public int maxHealth;
    public int deathFrames = 26;

    private Animator anim;
    private bool isDead;

    private void Awake() => anim = GetComponentInChildren<Animator>();
    private void Start() => currentHealth = maxHealth;

    public void ChangeHealth(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        if (currentHealth <= 0)
        {
            isDead = true;
            OnMonsterDefeated?.Invoke(expReward);
            anim?.SetTrigger("Death");
            StartCoroutine(DestroyAfterFrames());
        }
    }

    private IEnumerator DestroyAfterFrames()
    {
        for (int i = 0; i < deathFrames; i++)
            yield return null;

        Destroy(gameObject);
    }
}