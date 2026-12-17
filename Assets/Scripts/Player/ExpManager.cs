using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ExpManager : MonoBehaviour
{
    public int level;
    public int currentExp;
    public int expToLevel = 10;
    public float exptgrowthmultiplier = 1.2f;
    public Slider expSlider;
    public TMP_Text cuurentLevelText;

    private void Start()
    {
        if (expSlider != null)
        {
            expSlider.interactable = false;
            Navigation nav = expSlider.navigation;
            nav.mode = Navigation.Mode.None;
            expSlider.navigation = nav;
        }

        UpdateUI();
    }

    public void GainExperience(int amount)
    {
        currentExp += amount;
        while (currentExp >= expToLevel)
        {
            LevelUp();
        }
        UpdateUI();
    }

    private void OnEnable()
    {
        Enemy_Health.OnMonsterDefeated += GainExperience;
    }

    private void OnDisable()
    {
        Enemy_Health.OnMonsterDefeated -= GainExperience;
    }

    private void LevelUp()
    {
        level++;
        currentExp -= expToLevel;
        expToLevel = Mathf.RoundToInt(expToLevel * exptgrowthmultiplier);
    }

    [ContextMenu("Force Update UI")]
    public void UpdateUI()
    {
        if (expSlider != null)
        {
            expSlider.maxValue = expToLevel;
            expSlider.value = currentExp;
        }

        if (cuurentLevelText != null)
        {
            cuurentLevelText.text = "Level: " + level;
        }
    }
}