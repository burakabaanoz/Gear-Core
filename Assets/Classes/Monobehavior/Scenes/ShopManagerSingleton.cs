using TMPro;
using UnityEngine;
using System;

public class ShopManagerSingleton : MonoBehaviour
{


    // Tüm upgrade panelleri için standart bir UI þablonu oluþturuyoruz
    [Serializable]
    public struct UpgradeUIElements
    {
        public TextMeshProUGUI levelText;
        public TextMeshProUGUI costText;
    }

    [Header("Upgrade UI Panels")]
    [SerializeField] private UpgradeUIElements attackUpgradeUI;
    [SerializeField] private UpgradeUIElements goldUpgradeUI;
    // Yeni bir yükseltme (örn: Base Health) eklediðinde sadece buraya yeni bir UpgradeUIElements ekleyeceksin.

    private void Start()
    {
        UpdateAllUpgradeTexts();
    }

    private void OnEnable()
    {
        // PlayerDataManager'da bir kayýt iþlemi olduðunda (örneðin veri sýfýrlandýðýnda) UI'ý otomatik güncelle
        PlayerDataManager.OnDataSaved += HandleDataSaved;
    }

    private void OnDisable()
    {
        PlayerDataManager.OnDataSaved -= HandleDataSaved;
    }

    private void HandleDataSaved()
    {
        UpdateAllUpgradeTexts();
    }

    #region BUTON FONKSÝYONLARI

    // Bu fonksiyonlarý Unity'de ilgili satýn alma butonlarýnýn OnClick() eventine baðlayacaksýn
    public void BuyAttackDamageUpgrade()
    {
        // Elmas yeterliliði ve düþme iþlemi zaten PlayerDataManager içinde yapýlýyor.
        PlayerDataManager.Instance.BuyAttackDamageUpgrade();
        UpdateAllUpgradeTexts(); // UI'ý tazele
    }

    public void BuyStartingGoldUpgrade()
    {
        PlayerDataManager.Instance.BuyStartingGoldUpgrade();
        UpdateAllUpgradeTexts(); 
    }

    #endregion

    #region UI GÜNCELLEME FONKSÝYONLARI

    public void UpdateAllUpgradeTexts()
    {
        if (PlayerDataManager.Instance == null) return;

        // Hasar Yükseltmesi UI Güncellemesi
        UpdateSingleUpgradeUI(
            attackUpgradeUI, 
            PlayerDataManager.Instance.AttackDamageUpgradeLevel, 
            PlayerDataManager.Instance.CurrentAttackUpgradeCost
        );

        // Altýn Yükseltmesi UI Güncellemesi
        UpdateSingleUpgradeUI(
            goldUpgradeUI, 
            PlayerDataManager.Instance.StartingGoldUpgradeLevel, 
            PlayerDataManager.Instance.CurrentGoldUpgradeCost
        );
        
        // Yeni upgrade eklendiðinde sadece buraya bir satýr daha UpdateSingleUpgradeUI yazman yetecek.
    }

    // Herhangi bir upgrade UI'ýný güncellemek için standart, tekrar kullanýlabilir fonksiyon
    private void UpdateSingleUpgradeUI(UpgradeUIElements uiElements, int level, int cost)
    {
        if (uiElements.levelText != null)
        {
            uiElements.levelText.text = "Lv. " + level;
        }

        if (uiElements.costText != null)
        {
            uiElements.costText.text = cost.ToString();
        }
    }

    #endregion
}