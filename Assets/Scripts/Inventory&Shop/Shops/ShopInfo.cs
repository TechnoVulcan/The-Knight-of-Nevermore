using UnityEngine;
using TMPro;

public class ShopInfo : MonoBehaviour
{
    public static ShopInfo Instance { get; private set; }

    [Header("Popup Canvas Group")]
    [SerializeField] private CanvasGroup infoPanel;

    [Header("Item Info UI")]
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemDescriptionText;
    [SerializeField] private TMP_Text[] statText;

    [Header("Follow Cursor")]
    [SerializeField] private bool followCursor = true;
    [SerializeField] private Vector2 cursorOffset = new Vector2(20f, -20f);

    private RectTransform popupRect;
    private RectTransform parentRect;
    private Canvas parentCanvas;
    private bool isShowing;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (infoPanel == null)
        {
            infoPanel = GetComponent<CanvasGroup>();
        }

        popupRect = infoPanel != null ? infoPanel.GetComponent<RectTransform>() : GetComponent<RectTransform>();
        parentRect = popupRect != null ? popupRect.parent as RectTransform : null;
        parentCanvas = GetComponentInParent<Canvas>();

        HideItemInfo();
    }

    private void Update()
    {
        if (!followCursor || !isShowing || popupRect == null) return;

        Vector2 screenPos = (Vector2)Input.mousePosition + cursorOffset;

        if (parentCanvas == null || parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            popupRect.position = screenPos;
        }
        else if (parentRect != null)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect, screenPos, parentCanvas.worldCamera, out Vector2 localPoint))
            {
                popupRect.localPosition = localPoint;
            }
        }
    }

    public void ShowItemInfo(ItemSO item)
    {
        if (item == null)
        {
            HideItemInfo();
            return;
        }

        if (itemNameText != null)
        {
            itemNameText.text = item.itemName;
        }

        if (itemDescriptionText != null)
        {
            itemDescriptionText.text = item.itemDescription;
        }

        PopulateStatTexts(item);

        isShowing = true;
        if (infoPanel != null)
        {
            infoPanel.alpha = 1f;
            infoPanel.interactable = false;
            infoPanel.blocksRaycasts = false;
        }
    }

    public void HideItemInfo()
    {
        isShowing = false;
        if (infoPanel != null)
        {
            infoPanel.alpha = 0f;
            infoPanel.interactable = false;
            infoPanel.blocksRaycasts = false;
        }
    }

    private void PopulateStatTexts(ItemSO item)
    {
        if (statText == null || statText.Length == 0) return;

        string[] lines = new string[]
        {
            item.damage != 0 ? $"Damage: {FormatSigned(item.damage)}" : null,
            item.critChance != 0 ? $"Crit: {FormatSigned(item.critChance)}%" : null,
            item.knockforce != 0 ? $"Knockback: {FormatSigned(item.knockforce)}" : null,
            item.stunTime != 0 ? $"Stun: {FormatSigned(item.stunTime)}s" : null,
            item.attackCooldown != 0 ? $"Cooldown: {FormatSigned(item.attackCooldown)}s" : null,
            item.speed != 0 ? $"Speed: {FormatSigned(item.speed)}" : null,
            item.jumpforce != 0 ? $"Jump: {FormatSigned(item.jumpforce)}" : null,
            item.maxhealth != 0 ? $"Max HP: {FormatSigned(item.maxhealth)}" : null,
            item.currenthealth != 0 ? $"Heal: {FormatSigned(item.currenthealth)}" : null,
            item.duaration > 0 ? $"Duration: {item.duaration}s" : null
        };

        int lineIndex = 0;
        for (int i = 0; i < statText.Length; i++)
        {
            if (statText[i] == null) continue;

            while (lineIndex < lines.Length && lines[lineIndex] == null)
            {
                lineIndex++;
            }

            if (lineIndex < lines.Length)
            {
                statText[i].text = lines[lineIndex];
                statText[i].gameObject.SetActive(true);
                lineIndex++;
            }
            else
            {
                statText[i].text = "";
                statText[i].gameObject.SetActive(false);
            }
        }
    }

    private string FormatSigned(int value) => value > 0 ? $"+{value}" : value.ToString();
    private string FormatSigned(float value) => value > 0 ? $"+{value}" : value.ToString();
}