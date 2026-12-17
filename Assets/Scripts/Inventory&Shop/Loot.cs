using System;
using System.Collections;
using UnityEngine;

public class Loot : MonoBehaviour
{
    public ItemSO itemSO;
    public SpriteRenderer sr;
    public Animator anim;
    public Rigidbody2D rb;
    public bool CanBePickedUp = true;

    public int quantity;
    public static event Action<ItemSO, int> OnItemLooted;

    private bool isCollected;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();

        if (rb != null)
        {
            rb.freezeRotation = true;
        }
    }

    private void OnValidate()
    {
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();
        if (itemSO == null || sr == null) return;
        UpdateApperarence();
    }

    public void Initialize(ItemSO itemSO, int quantity)
    {
        this.itemSO = itemSO;
        this.quantity = quantity;
        isCollected = false;
        CanBePickedUp = false;
        UpdateApperarence();
        StartCoroutine(EnablePickupAfterDelay(0.5f));
    }

    private IEnumerator EnablePickupAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        CanBePickedUp = true;
    }

    private void UpdateApperarence()
    {
        if (sr != null && itemSO != null)
        {
            sr.sprite = itemSO.icon;
            this.name = itemSO.itemName;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isCollected && CanBePickedUp && collision.CompareTag("Player"))
        {
            isCollected = true;
            CanBePickedUp = false;

            if (anim != null)
            {
                anim.Play("ItemPickup");
            }

            OnItemLooted?.Invoke(itemSO, quantity);
            Destroy(gameObject, 0.5f);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!isCollected && collision.CompareTag("Player"))
        {
            CanBePickedUp = true;
        }
    }
}