using UnityEngine;
using TMPro;

public class Player_Health : MonoBehaviour
{
    public TMP_Text healthText;
    public Animator healthtextanim;
    public Animator anim; // Assign the Player's Animator in the Inspector

    private Player_Combat playerCombat;

    private void Awake()
    {
        playerCombat = GetComponent<Player_Combat>();
        if (anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    private void Start()
    {
        healthText.text = "HP: " + StatsManager.Instance.currenthealth + "/" + StatsManager.Instance.maxhealth;
    }

    public void changehealth(int amount)
    {
        StatsManager.Instance.currenthealth = Mathf.Clamp(
            StatsManager.Instance.currenthealth + amount,
            0,
            StatsManager.Instance.maxhealth
        );

        healthtextanim.Play("HP_Animation");
        healthText.text = "HP: " + StatsManager.Instance.currenthealth + "/" + StatsManager.Instance.maxhealth;

        if (StatsManager.Instance.currenthealth <= 0)
        {
            gameObject.SetActive(false);
            return;
        }

        if (amount < 0)
        {
            if (playerCombat != null)
            {
                playerCombat.InterruptAttack();
            }

            if (anim != null)
            {
                anim.SetTrigger("Hurt");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Spiky"))
        {
            changehealth(-1);
        }
    }
}