using UnityEngine;
using System;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }
    public static event Action OnDataSaved;
    [Header("Saved Data")]
    [SerializeField] private int totalDiamonds = 0;
    [SerializeField] private int attackDamageUpgradeLevel = 0;

    [Header("Attack Upgrade Settings")]
    [SerializeField] private int baseAttackUpgradeCost = 5;
    [SerializeField] private int attackUpgradeCostIncrease = 3;
    [SerializeField] private float attackDamagePerLevel = 2f;

    private const string DiamondsKey = "PLAYER_TOTAL_DIAMONDS";
    private const string AttackLevelKey = "PLAYER_ATTACK_DAMAGE_LEVEL";


    public int TotalDiamonds => totalDiamonds;
    public int AttackDamageUpgradeLevel => attackDamageUpgradeLevel;
    public float AttackDamageBonus => attackDamageUpgradeLevel * attackDamagePerLevel;
    public int CurrentAttackUpgradeCost => baseAttackUpgradeCost + (attackDamageUpgradeLevel * attackUpgradeCostIncrease);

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
        return;
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt(DiamondsKey, totalDiamonds);
        PlayerPrefs.SetInt(AttackLevelKey, attackDamageUpgradeLevel);
        PlayerPrefs.Save();
    }

    public void LoadData()
    {
        totalDiamonds = PlayerPrefs.GetInt(DiamondsKey, 0);
        attackDamageUpgradeLevel = PlayerPrefs.GetInt(AttackLevelKey, 0);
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
        if (LevelProgressManager.Instance != null)
        {
            LevelProgressManager.Instance.ResetLevelProgress();
        }
        SaveData();
        RefreshDiamondUI();

        
        OnDataSaved?.Invoke();

    }
}