using UnityEngine;

public class FireGearBehavior : GearBehavior
{
    public GameObject fireEffectPrefab; // mermi prefabý
    public float projectileSpeed = 10f; // merminin hýzý

    public override void Execute(Gear gear)
    {
        AudioManager.Instance.PlayFireballWhooshSound();    
        Debug.Log($"{gear.name} ateþ etti!");

        EnemyBehavior target = EnemyManager.Instance?.GetNearestEnemyToBase(-7f);
        if (target == null)
        {
            Debug.Log("Hiç düþman bulunamadý!");
            return;
        }

        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, gear.GetComponent<RectTransform>().position);
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));

        GameObject projectile = Instantiate(fireEffectPrefab, worldPos, Quaternion.identity);

        FireProjectile fireProjectile = projectile.GetComponent<FireProjectile>();
        if (fireProjectile != null)
        {
            Vector3 fireTargetPos = target.transform.position;
            fireProjectile.SetTargetPosition(fireTargetPos, projectileSpeed);

            GemData gem = gear.SocketedGem;
            if (gem != null && gem.addImpactArea && gem.impactAreaPrefab != null)
            {
                fireProjectile.SetImpactArea(gem.impactAreaPrefab);
            }
        }
        else
        {
            Debug.LogWarning("FireProjectile scripti fireEffectPrefab'ta bulunamadý!");
        }
    }
}