using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class LibrarySlotUI : MonoBehaviour
{
    public Image iconImage;
    public GameObject lockOverlay; // Üzerindeki yarý saydam siyah katman ve kilit ikonu
    public TMP_Text title_name;
    private int itemIndex;
    private bool isUnlocked;
    private int unlockLevel;
    private LibraryManager manager;

    public void Setup(Sprite icon, bool unlocked, int levelToUnlock, int index, LibraryManager libManager , string titletext)
    {
        iconImage.sprite = icon;
        isUnlocked = unlocked;
        unlockLevel = levelToUnlock;
        itemIndex = index;
        manager = libManager;
        title_name.text = titletext;
        // Kilitliyse ikonu karart ve kilit objesini aç
        iconImage.color = isUnlocked ? Color.white : new Color(0.3f, 0.3f, 0.3f, 1f);
        if (lockOverlay != null) lockOverlay.SetActive(!isUnlocked);
    }

    // Butona týklandýðýnda çalýþacak fonksiyon (Unity Editör'den Butonun OnClick event'ine baðla)
    public void OnClickSlot()
    {
        AudioManager.Instance?.PlayClick();

        if (isUnlocked)
        {
            manager.OpenDetailPopup(itemIndex);
        }
        else
        {
            manager.ShowLockedMessage($"Bu özellik Seviye {unlockLevel}'de açýlacak!");
        }
    }
}