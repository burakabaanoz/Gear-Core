using UnityEngine;

public class MerchantGearBehavior : GearBehavior
{
    [Header("Ekonomi Ayarlarý")]
    public int verilecekAltin = 1;

    public override void Execute(Gear gear)
    {
        // GoldManager zaten projenizde Singleton olarak var.
        if (GoldManager.Instance != null)
        {
            GoldManager.Instance.AddGold(verilecekAltin);

            // Debug log ile çalýþtýðýný konsoldan görebiliriz
            Debug.Log($"{gear.name} tüccar çarký {verilecekAltin} altýn üretti!");

            // Görsel geri bildirim istersen AudioManager üzerinden bir klik sesi çalabilirsin
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayClick();
        }
    }
} 