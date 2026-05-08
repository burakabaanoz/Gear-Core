using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Sahnedeki TMP Text referansý
    private TMP_Text diamondText;

    // Her sahnede farklý TMP Text objesini baðlamak için
    public void RegisterDiamondText(TMP_Text text)
    {
        diamondText = text;
        UpdateDiamondUI(PlayerDataManager.Instance.TotalDiamonds); // anýnda güncel göster
    }

    public void UpdateDiamondUI(int amount)
    {
        if (diamondText != null)
            diamondText.text = amount.ToString();
    }

    public void UnregisterDiamondText(TMP_Text text)
    {
        if (diamondText == text)
            diamondText = null;
    }
}