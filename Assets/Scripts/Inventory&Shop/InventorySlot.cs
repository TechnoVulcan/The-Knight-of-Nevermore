using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public ItemSO itemSO;
    public int quantity;
    public Image itemImage;
    public TMP_Text quantitytext;

    private InventoryManager inventoryManager;
    private static ShopManger activeShop;
    private bool isHovered;

    private void Start()
    {
        inventoryManager = GetComponentInParent<InventoryManager>();
    }

    private void OnEnable()
    {
        ShopKeeper.OnShopStateChanged += HandleShopStateChanged;
    }

    private void OnDisable()
    {
        isHovered = false;
        ShopKeeper.OnShopStateChanged -= HandleShopStateChanged;

        if (ShopInfo.Instance != null)
        {
            ShopInfo.Instance.HideItemInfo();
        }
    }

    private void HandleShopStateChanged(ShopManger shopManager, bool isOpen)
    {
        activeShop = isOpen ? shopManager : null;
    }

    private void Update()
    {
        if (isHovered && quantity > 0 && itemSO != null && Input.GetKeyDown(KeyCode.G))
        {
            inventoryManager.DropedItem(this);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;

        if (itemSO != null && quantity > 0 && ShopInfo.Instance != null)
        {
            ShopInfo.Instance.ShowItemInfo(itemSO);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;

        if (ShopInfo.Instance != null)
        {
            ShopInfo.Instance.HideItemInfo();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (quantity <= 0 || itemSO == null) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (activeShop != null)
            {
                activeShop.SellItem(itemSO);
                quantity--;
                UpdateUI();
            }
            else
            {
                if (itemSO.currenthealth > 0 && StatsManager.Instance.currenthealth >= StatsManager.Instance.maxhealth) return;
                inventoryManager.UseItem(this);
            }
        }
    }

    public void UpdateUI()
    {
        if (quantity <= 0)
        {
            itemSO = null;
            if (isHovered && ShopInfo.Instance != null)
            {
                ShopInfo.Instance.HideItemInfo();
            }
        }

        if (itemSO != null)
        {
            itemImage.sprite = itemSO.icon;
            itemImage.gameObject.SetActive(true);
            quantitytext.text = quantity.ToString();
        }
        else
        {
            itemImage.gameObject.SetActive(false);
            quantitytext.text = "";
        }
    }
}