using TMPro;
using UnityEngine;

public class GoldUI : MonoBehaviour
{
    public TextMeshProUGUI goldText;

    void Start()
    {
        GoldManager.Instance.onGoldChanged.AddListener(UpdateUI);
        UpdateUI(GoldManager.Instance.currentGold);
    }

    void UpdateUI(int amount)
    {
        goldText.text = amount.ToString();
    }
}
