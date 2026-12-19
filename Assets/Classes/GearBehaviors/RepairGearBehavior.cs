using UnityEngine;

public class RepairGearBehavior : GearBehavior
{
    [Header("Tamir Ayarlarý")]
    public int iyilesmeMiktari = 1; // Her tetiklendiðinde base'e verilecek can

    public override void Execute(Gear gear)
    {
        // EnemySpawner sahnede var mý kontrol et
        if (EnemySpawner.Instance != null)
        {
            // DamageBase metoduna EKSÝ (-) bir deðer göndererek caný artýrýyoruz (Heal iþlemi)
            EnemySpawner.Instance.DamageBase(-iyilesmeMiktari);

            Debug.Log($"{gear.name} tamir çarký çalýþtý! Base'e {iyilesmeMiktari} can eklendi.");

            // Oyuncuya tamir edildiðine dair tatlý bir ses verelim (Gem sesi buna çok uyar)
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayGemApplied();
            }
        }
    }
}