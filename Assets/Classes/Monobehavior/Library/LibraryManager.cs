using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

public class LibraryManager : MonoBehaviour
{
    public enum TabType { Gears, Enemies, Allies }
    private TabType currentTab;
    private int currentIndex = 0;

    [Header("Data Lists")]
    public List<GearData> allGears;
    public List<EnemyData> allEnemies;
    public List<AllyData> allAllies;

    [Header("UI References")]
    public Transform gridParent; // Slotlarýn spawn olacaðý yer (Grid Layout Group)
    public GameObject slotPrefab; // LibrarySlotUI içeren prefab
    public TMP_Text toastMessageText; // "Þu seviyede açýlacak" yazýsý

    [Header("Popup References")]
    public GameObject detailPopupPanel;
    public Image popupIcon;
    public TMP_Text popupTitle;
    public TMP_Text popupDescription;

    private void Start()
    {
        // Baþlangýçta paneli gizle ve mesajý þeffaf yap
        detailPopupPanel.SetActive(false);
        if (toastMessageText != null) toastMessageText.alpha = 0;

        // Varsayýlan olarak Çarklarý aç
        OpenTab(0);
    }

    // Tab butonlarýndan çaðrýlacak (0: Gears, 1: Enemies, 2: Allies)
    public void OpenTab(int tabIndex)
    {
        currentTab = (TabType)tabIndex;
        AudioManager.Instance?.PlayClick();
        PopulateGrid();
    }

    private void PopulateGrid()
    {
        // Önceki slotlarý temizle
        foreach (Transform child in gridParent)
        {
            Destroy(child.gameObject);
        }

        int highestLevel = LevelProgressManager.Instance != null ? LevelProgressManager.Instance.HighestUnlockedLevel : 1;

        int count = 0;
        if (currentTab == TabType.Gears) count = allGears.Count;
        else if (currentTab == TabType.Enemies) count = allEnemies.Count;
        else if (currentTab == TabType.Allies) count = allAllies.Count;

        for (int i = 0; i < count; i++)
        {
            GameObject slotObj = Instantiate(slotPrefab, gridParent);
            LibrarySlotUI slotUI = slotObj.GetComponent<LibrarySlotUI>();

            // Sekmeye göre datayý al ve slotu kur
            if (currentTab == TabType.Gears)
                slotUI.Setup(allGears[i].gearSprite, highestLevel >= allGears[i].unlockAtLevel, allGears[i].unlockAtLevel, i, this, allGears[i].gearName);
            else if (currentTab == TabType.Enemies)
                slotUI.Setup(allEnemies[i].sprite, highestLevel >= allEnemies[i].unlockAtLevel, allEnemies[i].unlockAtLevel, i, this , allEnemies[i].enemyName);
            else if (currentTab == TabType.Allies)
                slotUI.Setup(allAllies[i].sprite, highestLevel >= allAllies[i].unlockAtLevel, allAllies[i].unlockAtLevel, i, this, allAllies[i].allyName);
        }
    }

    // Týklanan öðenin detayýný açar
    public void OpenDetailPopup(int index)
    {
        currentIndex = index;
        detailPopupPanel.SetActive(true);
        RefreshPopupData();

        // Ufak bir büyüme animasyonu (cilalama)
        detailPopupPanel.transform.localScale = Vector3.one * 0.8f;
        detailPopupPanel.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
    }

    // Sað-Sol ok tuþlarýndan çaðrýlacak
    public void ChangePopupIndex(int direction)
    {
        AudioManager.Instance?.PlayClick();
        int highestLevel = LevelProgressManager.Instance != null ? LevelProgressManager.Instance.HighestUnlockedLevel : 1;
        int maxCount = currentTab == TabType.Gears ? allGears.Count : (currentTab == TabType.Enemies ? allEnemies.Count : allAllies.Count);

        // Kilitli olmayan bir sonraki/önceki öðeyi bulana kadar döngü
        int loopFailsafe = 0;
        do
        {
            currentIndex += direction;

            // Liste sýnýrlarýný baþa/sona sar
            if (currentIndex >= maxCount) currentIndex = 0;
            else if (currentIndex < 0) currentIndex = maxCount - 1;

            bool isUnlocked = false;
            if (currentTab == TabType.Gears) isUnlocked = highestLevel >= allGears[currentIndex].unlockAtLevel;
            else if (currentTab == TabType.Enemies) isUnlocked = highestLevel >= allEnemies[currentIndex].unlockAtLevel;
            else if (currentTab == TabType.Allies) isUnlocked = highestLevel >= allAllies[currentIndex].unlockAtLevel;

            if (isUnlocked) break; // Kilitli deðilse döngüden çýk

            loopFailsafe++;
        } while (loopFailsafe < maxCount); // Sonsuz döngüyü engelle

        RefreshPopupData();
    }

    private void RefreshPopupData()
    {
        // DOTween ile yazýyý ve resmi yumuþak geçiþle deðiþtir
        popupIcon.transform.DOPunchScale(new Vector3(0.1f, 0.1f, 0f), 0.2f);

        if (currentTab == TabType.Gears)
        {
            popupIcon.sprite = allGears[currentIndex].gearSprite;
            popupTitle.text = allGears[currentIndex].gearName;
            popupDescription.text = allGears[currentIndex].description + "Etki Çarpaný: " + allGears[currentIndex].gearEffect; // Eðer Data içine description eklersen onu yazdýr.
        }
        else if (currentTab == TabType.Enemies)
        {
            popupIcon.sprite = allEnemies[currentIndex].sprite;
            popupTitle.text = allEnemies[currentIndex].enemyName;
            popupDescription.text = allEnemies[currentIndex].description + "Can: " + allEnemies[currentIndex].enemyMaxHealth + "\nHasar: " + allEnemies[currentIndex].attackDamage;
        }
        else if (currentTab == TabType.Allies)
        {
            popupIcon.sprite = allAllies[currentIndex].sprite;
            popupTitle.text = allAllies[currentIndex].allyName;
            popupDescription.text = allAllies[currentIndex].description + "\nCan: " + allAllies[currentIndex].allyMaxHealth + "\nHasar: " + allAllies[currentIndex].attackDamage;
        }
    }

    public void CloseDetailPopup()
    {
        AudioManager.Instance?.PlayClick();
        detailPopupPanel.SetActive(false);
    }

    // Kilitli öðeye týklanýnca altta çýkan uyarý mesajý (Toast)
    public void ShowLockedMessage(string message)
    {
        if (toastMessageText == null) return;

        toastMessageText.text = message;
        toastMessageText.DOKill(); // Eski animasyon varsa iptal et
        toastMessageText.alpha = 1f;
        toastMessageText.transform.DOPunchScale(Vector3.one * 0.1f, 0.2f);
        toastMessageText.DOFade(0f, 1f).SetDelay(1.5f); // 1.5 saniye bekle, sonra yavaþça kaybol
    }
}