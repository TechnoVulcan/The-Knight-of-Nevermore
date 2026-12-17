using System.Collections;
using UnityEngine;

public class UseItem : MonoBehaviour
{
    public void ApplyItemEffects(ItemSO itemSO)
    {
        if (itemSO.currenthealth > 0)
            StatsManager.Instance.UpdateCurrentHealth(itemSO.currenthealth);
        if (itemSO.maxhealth > 0)
            StatsManager.Instance.UpdateMaxHealth(itemSO.maxhealth);
        if (itemSO.speed > 0)
            StatsManager.Instance.Updatespeed(itemSO.speed);
        if (itemSO.jumpforce > 0)
            StatsManager.Instance.UpdateJumpforce(itemSO.jumpforce);
        if (itemSO.damage > 0)
            StatsManager.Instance.Updatedamage(itemSO.damage);
        if (itemSO.critChance > 0)
            StatsManager.Instance.UpdateCritChance(itemSO.critChance);
        if (itemSO.knockforce > 0)
            StatsManager.Instance.UpdateKnockback(itemSO.knockforce);
        if (itemSO.stunTime > 0)
            StatsManager.Instance.UpdateStuntime(itemSO.stunTime);
        if (itemSO.attackCooldown > 0)
            StatsManager.Instance.UpdateCooldown(itemSO.attackCooldown);

        if (itemSO.duaration > 0)
        {
            StartCoroutine(EffectTimer(itemSO, itemSO.duaration));
        }
    }

    private IEnumerator EffectTimer(ItemSO itemSO, float duaration)
    {
        yield return new WaitForSeconds(duaration);

        // Instant healing (currenthealth) is not reverted when the buff timer expires
        if (itemSO.maxhealth > 0)
            StatsManager.Instance.UpdateMaxHealth(-itemSO.maxhealth);
        if (itemSO.speed > 0)
            StatsManager.Instance.Updatespeed(-itemSO.speed);
        if (itemSO.jumpforce > 0)
            StatsManager.Instance.UpdateJumpforce(-itemSO.jumpforce);
        if (itemSO.damage > 0)
            StatsManager.Instance.Updatedamage(-itemSO.damage);
        if (itemSO.critChance > 0)
            StatsManager.Instance.UpdateCritChance(-itemSO.critChance);
        if (itemSO.knockforce > 0)
            StatsManager.Instance.UpdateKnockback(-itemSO.knockforce);
        if (itemSO.stunTime > 0)
            StatsManager.Instance.UpdateStuntime(-itemSO.stunTime);
        if (itemSO.attackCooldown > 0)
            StatsManager.Instance.UpdateCooldown(-itemSO.attackCooldown);
    }
}