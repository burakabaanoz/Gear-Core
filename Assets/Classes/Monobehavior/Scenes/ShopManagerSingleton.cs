using TMPro;
using UnityEngine;

public class ShopManagerSingleton : MonoBehaviour
{
    

    private void Awake()
    {
      
    }

    // Oyuncunun sahip olduðu elmas miktarý
    private int diamonds = 0;

    public int Diamonds => diamonds; // read-only property

    // Elmas ekleme
    public void AddDiamonds(int amount)
    {
        diamonds += amount;
        UIManager.Instance.UpdateDiamondUI(diamonds);

    }

    public void BuyAttackDamageUpgrade()
    {
        PlayerDataManager.Instance.BuyAttackDamageUpgrade();
        UpdateLevelText();
    }
    // Elmas harcama
    public bool SpendDiamonds(int amount)
    {
        if (diamonds < amount) return false;
        diamonds -= amount;
        UIManager.Instance.UpdateDiamondUI(diamonds);
        return true;
    }

    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI attackDamageCost;

    private void Start()
    {
        UpdateLevelText();
    }

    public void UpdateLevelText()
    {
        if (PlayerDataManager.Instance == null) return;

        int level = PlayerDataManager.Instance.AttackDamageUpgradeLevel;
        levelText.text = "Lv. " + level;

        int cost = PlayerDataManager.Instance.CurrentAttackUpgradeCost;
        attackDamageCost.text = "" + cost;


    }
    private void OnEnable()
    {
        PlayerDataManager.OnDataSaved += HandleDataSaved;
    }

    private void OnDisable()
    {
        PlayerDataManager.OnDataSaved -= HandleDataSaved;
    }

    private void HandleDataSaved()
    {
        UpdateLevelText();
    }
}