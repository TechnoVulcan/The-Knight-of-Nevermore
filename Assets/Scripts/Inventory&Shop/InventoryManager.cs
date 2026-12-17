using TMPro;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public InventorySlot[] itemSlots;
    public UseItem useItem;
    public int gold;
    public TMP_Text goldText;
    public GameObject LootPrefab;
    public Transform player;

    [Header("Loot Drop Transform & Physics")]
    public Vector3 dropOffset = new Vector3(0.6f, 0.25f, 0f);
    public Vector2 dropVelocity = new Vector2(1.5f, 2.5f);

    private void OnEnable()
    {
        Loot.OnItemLooted += AddItem;
    }

    private void OnDisable()
    {
        Loot.OnItemLooted -= AddItem;
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        foreach (var slot in itemSlots)
        {
            slot.UpdateUI();
        }
    }

    public void AddItem(ItemSO itemSO, int quantity)
    {
        if (itemSO.isGold)
        {
            gold += quantity;
            if (goldText != null) goldText.text = gold.ToString();
            return;
        }

        foreach (var slot in itemSlots)
        {
            if (slot.itemSO == itemSO && slot.quantity < itemSO.stacksize)
            {
                int availablespace = itemSO.stacksize - slot.quantity;
                int addamount = Mathf.Min(availablespace, quantity);
                slot.quantity += addamount;
                quantity -= addamount;
                slot.UpdateUI();

                if (quantity <= 0)
                {
                    return;
                }
            }
        }

        foreach (var slot in itemSlots)
        {
            if (slot.itemSO == null)
            {
                int addamount = Mathf.Min(itemSO.stacksize, quantity);
                slot.itemSO = itemSO;
                slot.quantity = addamount;
                quantity -= addamount;
                slot.UpdateUI();

                if (quantity <= 0)
                {
                    return;
                }
            }
        }

        if (quantity > 0)
        {
            DropItem(itemSO, quantity);
        }
    }

    public void DropedItem(InventorySlot slot)
    {
        if (slot == null || slot.itemSO == null || slot.quantity <= 0) return;

        DropItem(slot.itemSO, 1);
        slot.quantity--;

        if (slot.quantity <= 0)
        {
            slot.itemSO = null;
        }

        slot.UpdateUI();
    }

    private void DropItem(ItemSO itemSO, int quantity)
    {
        if (LootPrefab == null || player == null || itemSO == null) return;

        float facingSign = player.localScale.x < 0f ? -1f : 1f;
        Vector3 dropPosition = player.position + new Vector3(
            dropOffset.x * facingSign,
            dropOffset.y,
            dropOffset.z
        );

        GameObject droppedObj = Instantiate(LootPrefab, dropPosition, Quaternion.identity);

        // Set per-item visual size (defaults to 1, 1, 1)
        float scaleX = itemSO.lootScaleX != 0f ? itemSO.lootScaleX : 1f;
        float scaleY = itemSO.lootScaleY != 0f ? itemSO.lootScaleY : 1f;
        droppedObj.transform.localScale = new Vector3(scaleX, scaleY, 1f);

        // Initialize loot data
        Loot loot = droppedObj.GetComponent<Loot>();
        if (loot != null)
        {
            loot.Initialize(itemSO, quantity);
        }

        // Prevent falling/tilting sideways while allowing gravity & light toss
        if (droppedObj.TryGetComponent(out Rigidbody2D rb))
        {
            rb.freezeRotation = true;
            rb.linearVelocity = new Vector2(dropVelocity.x * facingSign, dropVelocity.y);
        }
    }

    public void UseItem(InventorySlot slot)
    {
        if (slot.itemSO != null && slot.quantity > 0)
        {
            useItem.ApplyItemEffects(slot.itemSO);
            slot.quantity--;

            if (slot.quantity <= 0)
            {
                slot.itemSO = null;
            }

            slot.UpdateUI();
        }
    }
}