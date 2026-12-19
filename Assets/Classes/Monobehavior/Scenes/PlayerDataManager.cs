using UnityEngine;
using System;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }
    public static event Action OnDataSaved;

    [Header("Saved Data")]
    [SerializeField] private int totalDiamonds = 0;
    [SerializeField] private int attackDamageUpgradeLevel = 0;
    [SerializeField] private int startingGoldUpgradeLevel = 0; // Altýn yükseltme seviyesi eklendi

    [Header("Attack Upgrade Settings")]
    [SerializeField] private int baseAttackUpgradeCost = 5;
    [SerializeField] private int attackUpgradeCostIncrease = 3;
    [SerializeField] private float attackDamagePerLevel = 2f;

    [Header("Gold Upgrade Settings")]
    [SerializeField] private int baseStartingGold = 0; // Hiç upgrade yoksa 0 altýnla baþlar
    [SerializeField] private int goldPerUpgrade = 50; // Her upgrade seviyesinde +50 altýn eklenir
    [SerializeField] private int baseGoldUpgradeCost = 5; // Altýn yükseltmesi için baþlangýç bedeli eklendi
    [SerializeField] private int goldUpgradeCostIncrease = 3; // Her seviyede altýn bedelinin artýþ miktarý eklendi

    private const string DiamondsKey = "PLAYER_TOTAL_DIAMONDS";
    private const string AttackLevelKey = "PLAYER_ATTACK_DAMAGE_LEVEL";
    private const string GoldLevelKey = "PLAYER_GOLD_LEVEL"; // Yeni kayýt anahtarý

    public int TotalDiamonds => totalDiamonds;

    // Attack Properties
    public int AttackDamageUpgradeLevel => attackDamageUpgradeLevel;
    public float AttackDamageBonus => attackDamageUpgradeLevel * attackDamagePerLevel;
    public int CurrentAttackUpgradeCost => baseAttackUpgradeCost + (attackDamageUpgradeLevel * attackUpgradeCostIncrease);

    // Gold Properties
    public int StartingGoldUpgradeLevel => startingGoldUpgradeLevel;
    public int StartingGoldAmount => baseStartingGold + (startingGoldUpgradeLevel * goldPerUpgrade); // Seviye ile hesaplanan güncel altýn
    public int CurrentGoldUpgradeCost => baseGoldUpgradeCost + (startingGoldUpgradeLevel * goldUpgradeCostIncrease);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadData();
    }

    public void AddDiamonds(int amount)
    {
        if (amount <= 0) return;

        totalDiamonds += amount;
        SaveData();
        RefreshDiamondUI();
    }

    public bool SpendDiamonds(int amount)
    {
        if (amount <= 0) return false;
        if (totalDiamonds < amount) return false;

        totalDiamonds -= amount;
        SaveData();
        RefreshDiamondUI();
        return true;
    }

    public void BuyAttackDamageUpgrade()
    {
        int cost = CurrentAttackUpgradeCost;

        if (!SpendDiamonds(cost))
            return;

        attackDamageUpgradeLevel++;
        SaveData();
        RefreshDiamondUI();

        Debug.Log("Attack damage upgrade satýn alýndý. Yeni level: " + attackDamageUpgradeLevel);
    }

    // Baþlangýç altýný yükseltmesi için yeni satýn alma fonksiyonu
    public void BuyStartingGoldUpgrade()
    {
        int cost = CurrentGoldUpgradeCost;

        if (!SpendDiamonds(cost))
            return;

        startingGoldUpgradeLevel++;
        SaveData();
        RefreshDiamondUI();

        Debug.Log("Starting Gold upgrade satýn alýndý. Yeni level: " + startingGoldUpgradeLevel + " | Yeni Baþlangýç Altýný: " + StartingGoldAmount);
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt(DiamondsKey, totalDiamonds);
        PlayerPrefs.SetInt(AttackLevelKey, attackDamageUpgradeLevel);
        PlayerPrefs.SetInt(GoldLevelKey, startingGoldUpgradeLevel); // Altýn seviyesini kaydet
        PlayerPrefs.Save();
    }

    public void LoadData()
    {
        totalDiamonds = PlayerPrefs.GetInt(DiamondsKey, 0);
        attackDamageUpgradeLevel = PlayerPrefs.GetInt(AttackLevelKey, 0);
        startingGoldUpgradeLevel = PlayerPrefs.GetInt(GoldLevelKey, 0); // Altýn seviyesini yükle
    }

    public void RefreshDiamondUI()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateDiamondUI(totalDiamonds);
        }
    }

    public void ResetAllData()
    {
        totalDiamonds = 0;
        attackDamageUpgradeLevel = 0;
        startingGoldUpgradeLevel = 0; // Altýn seviyesini sýfýrla

        if (LevelProgressManager.Instance != null)
        {
            LevelProgressManager.Instance.ResetLevelProgress();
        }
        SaveData();
        RefreshDiamondUI();

        OnDataSaved?.Invoke();
    }
}