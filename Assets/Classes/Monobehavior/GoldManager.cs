using UnityEngine;
using UnityEngine.Events;

public class GoldManager : MonoBehaviour
{
    public static GoldManager Instance;

    public int currentGold { get; private set; }
    public int reRollGold = 5;
    public UnityEvent<int> onGoldChanged;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
        onGoldChanged?.Invoke(currentGold);
    }

    public bool SpendGold(int amount)
    {
        if (currentGold < amount)
            return false;

        currentGold -= amount;
        onGoldChanged?.Invoke(currentGold);
        return true;
    }

    public void ResetGold(int amount)
    {
        currentGold = amount;
        onGoldChanged?.Invoke(currentGold);
    }
}
