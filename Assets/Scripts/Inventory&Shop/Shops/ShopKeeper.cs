using UnityEngine;
using System;
using System.Collections.Generic;

public class ShopKeeper : MonoBehaviour
{
    public Animator anim;
    public static ShopKeeper currentshopKeeper;
    public CanvasGroup shopCanvasGroup;
    public ShopManger shopManager;
    private bool PlayerinRange;
    private bool shopOpen;
    [SerializeField] private List<ShopItems> shopItems;
    [SerializeField] private List<ShopItems> shopPotions;
    [SerializeField] private List<ShopItems> shopScrolls;
    public static event Action<ShopManger,bool> OnShopStateChanged;


    // Update is called once per frame
    void Update()
    {
        if (PlayerinRange)
        {
            if (Input.GetButtonDown("Interact"))
            {
                if (!shopOpen)
                {
                    Time.timeScale = 0f;
                    currentshopKeeper = this;
                    shopOpen = true;
                    OnShopStateChanged?.Invoke(shopManager,true);
                    shopCanvasGroup.alpha = 1;
                    shopCanvasGroup.interactable = true;
                    shopCanvasGroup.blocksRaycasts = true;
                    openItemShop();
                }
                else
                {
                    Time.timeScale=1f;
                    currentshopKeeper = null;
                    shopOpen = false;
                    OnShopStateChanged?.Invoke(shopManager,false);
                    shopCanvasGroup.alpha = 0;
                    shopCanvasGroup.interactable = false;
                    shopCanvasGroup.blocksRaycasts = false;
                }
            }
        }
    }
    public void openItemShop()
    {
        shopManager.PopulatedShopItems(shopItems);
    }
    public void openPotionShop()
    {
        shopManager.PopulatedShopItems(shopPotions);
    }
    public void openScrollsShop()
    {
        shopManager.PopulatedShopItems(shopScrolls);
    }

    private void OnTriggerEnter2D (Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerInRange",true);
            PlayerinRange = true;
        }
    }
    private void OnTriggerExit2D (Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerInRange",false);
            PlayerinRange = false;
        }
    }
}
