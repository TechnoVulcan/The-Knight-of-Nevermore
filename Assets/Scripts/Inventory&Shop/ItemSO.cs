using UnityEngine;

[CreateAssetMenu(fileName = "New Item")]
public class ItemSO : ScriptableObject
{
    public string itemName;
    [TextArea] public string itemDescription;
    public Sprite icon;

    public bool isGold;
    public int stacksize = 3;

    [Header("Economy")]
    [Tooltip("Fixed sell value when the shopkeeper does not sell this item.")]
    public int sellValue = 1;

    [Header("Loot Scale")]
    public float lootScaleX = 1f;
    public float lootScaleY = 1f;

    [Header("Stats")]
    public int damage;
    public float critChance;
    public float knockforce;
    public float stunTime;
    public float attackCooldown;
    public int speed;
    public float jumpforce;
    public int maxhealth;
    public int currenthealth;

    [Header("For Temporary Item")]
    public float duaration;
}