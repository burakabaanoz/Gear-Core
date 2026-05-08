using UnityEngine;

public class SellZone : MonoBehaviour
{
    [SerializeField] private float sellPercent = 0.5f;

    public bool TrySell(Gear gear)
    {
        if (gear == null) return false;
        if (!gear.isPurchased) return false;
        if (gear.CompareTag("MainGear")) return false;
        if (gear.gearData == null) return false;

        Slot slot = gear.transform.parent.GetComponent<Slot>();
        if (slot != null)
            slot.RemoveGear();

        int sellPrice = Mathf.RoundToInt(gear.gearData.price * sellPercent);
        GoldManager.Instance.AddGold(sellPrice);

        Destroy(gear.gameObject);
        return true;
    }
}