using UnityEngine;
using TMPro;

public class StatsUI : MonoBehaviour
{
    public GameObject[] statsslot;  
    public CanvasGroup statscanvas;

    private bool statsOpen=false;

    public void Start()
    {
        UpdateAllStats();
    }

    private void Update()
    {
        if(Input.GetButtonDown("ToggleStats"))
        if(statsOpen)
        {
            Time.timeScale=1;
            statscanvas.alpha=0;
            statscanvas.blocksRaycasts=false;
            statsOpen=false;
        }
        else
        {
            Time.timeScale=0;
            statscanvas.alpha=1;
            statscanvas.blocksRaycasts=true;
            statsOpen=true;
        }
    }

    public void UpdateDamage()
    {
        statsslot[0].GetComponentInChildren<TMP_Text>().text="Damage: " + StatsManager.Instance.damage;
    }
    public void UpdateSpeed()
    {
        statsslot[1].GetComponentInChildren<TMP_Text>().text="Speed: " + StatsManager.Instance.speed;
    }
    public void UpdateHealth()
    {
        statsslot[2].GetComponentInChildren<TMP_Text>().text="Health: " + StatsManager.Instance.maxhealth;
    }
    public void UpdateStuntime()
    {
        statsslot[3].GetComponentInChildren<TMP_Text>().text="StunTime: " + StatsManager.Instance.stunTime;
    }
    public void UpdateKnockback()
    {
        statsslot[4].GetComponentInChildren<TMP_Text>().text="Knockback: " + StatsManager.Instance.knockforce;
    }
    public void UpdateCooldown()
    {
        statsslot[5].GetComponentInChildren<TMP_Text>().text="Cooldown: " + StatsManager.Instance.attackCooldown;
    }
    public void UpdateJumpforce()
    {
        if (statsslot.Length > 6 && statsslot[6] != null)
            statsslot[6].GetComponentInChildren<TMP_Text>().text="JumpForce: " + StatsManager.Instance.jumpforce;
    }
    public void UpdateCritChance()
    {
        if (statsslot.Length > 7 && statsslot[7] != null)
            statsslot[7].GetComponentInChildren<TMP_Text>().text="Critical: " + StatsManager.Instance.critChance + "%";
    }
    
    public void UpdateAllStats()
    {
        UpdateDamage();
        UpdateSpeed();
        UpdateHealth();
        UpdateStuntime();
        UpdateKnockback();
        UpdateCooldown();
        UpdateJumpforce();
        UpdateCritChance();
    }
}