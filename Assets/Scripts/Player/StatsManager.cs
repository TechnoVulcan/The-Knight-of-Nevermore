using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class StatsManager : MonoBehaviour
{
    public static StatsManager Instance;
    public TMP_Text healthText;
    public StatsUI statsUI;

    [Header("Combat Stats")]
    public int damage;
    public float critChance;       // Percentage (e.g. 10 = 10%)
    public float critMultiplier = 1.5f;
    public float weaponrange;
    public float knockforce;
    public float knockbackDuration;
    public float stunTime;
    public float attackCooldown;

    [Header("Movement Stats")]
    public int speed;
    public float jumpforce = 5f;

    [Header("Health")]
    public int maxhealth;
    public int currenthealth;


    public void Awake(){
        if(Instance==null)
        {
            Instance=this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void UpdateMaxHealth(int amount)
    {
        maxhealth+=amount;
        healthText.text="HP: "+currenthealth+"/"+maxhealth;
    }
    public void UpdateCurrentHealth(int amount)
    {
        currenthealth+=amount;
        if(currenthealth>=maxhealth) currenthealth=maxhealth;
        healthText.text="HP: "+currenthealth+"/"+maxhealth;
    }
    public void Updatespeed(int amount)
    {
        speed+=amount;
        statsUI.UpdateAllStats();
    }
    public void UpdateJumpforce(float amount)
    {
        jumpforce+=amount;
        statsUI.UpdateAllStats();
    }
    public void Updatedamage(int amount)
    {
        damage+=amount;
        statsUI.UpdateAllStats();
    }
    public void UpdateCritChance(float amount)
    {
        critChance = Mathf.Clamp(critChance + amount, 0f, 100f);
        statsUI.UpdateAllStats();
    }
    public void UpdateKnockback(float amount)
    {
        knockforce+=amount;
        statsUI.UpdateAllStats();
    }
    public void UpdateStuntime(float amount)
    {
        stunTime+=amount;
        statsUI.UpdateAllStats();
    }
    public void UpdateCooldown(float amount)
    {
        attackCooldown-=amount;
        statsUI.UpdateAllStats();
    }
}