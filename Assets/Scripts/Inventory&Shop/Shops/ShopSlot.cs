using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ShopSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public ItemSO itemso;
    public int price;
    public Image itemImage;
    public TMP_Text priceText;

    [SerializeField] private ShopManger shopManager;

    private void Awake()
    {
        if (shopManager == null)
        {
            shopManager = GetComponentInParent<ShopManger>();
        }
    }

    private void OnDisable()
    {
        if (ShopInfo.Instance != null)
        {
            ShopInfo.Instance.HideItemInfo();
        }
    }

    public void Initialize(ItemSO newItem, int itemPrice)
    {
        itemso = newItem;
        price = itemPrice;

        if (itemImage != null && itemso != null)
        {
            itemImage.sprite = itemso.icon;
            itemImage.gameObject.SetActive(true);
        }

        if (priceText != null)
        {
            priceText.text = price.ToString();
        }
    }

    public void OnBuyClicked()
    {
        if (shopManager != null && itemso != null)
        {
            shopManager.TryBuyItem(itemso, price);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemso != null && ShopInfo.Instance != null)
        {
            ShopInfo.Instance.ShowItemInfo(itemso);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (ShopInfo.Instance != null)
        {
            ShopInfo.Instance.HideItemInfo();
        }
    }
}