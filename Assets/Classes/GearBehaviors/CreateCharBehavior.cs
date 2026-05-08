using UnityEngine;


public class CreateCharBehavior : GearBehavior
{
    [Header("Character Settings")]
    public GameObject characterPrefab;  // oluþturulacak karakter prefab'ý
    public float destroyAfter = -1f;    // opsiyonel: otomatik yok edilme süresi (-1 = kalýcý)

    public override void Execute(Gear gear)
    {
        if (characterPrefab == null)
        {
            Debug.LogWarning($"{gear.name} bir karakter prefab'ý atanmamýþ!");
            return;
        }

        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, gear.GetComponent<RectTransform>().position);
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));

        GameObject newChar = Object.Instantiate(characterPrefab, worldPos, Quaternion.identity);
        AllyBehavior ally = newChar.GetComponent<AllyBehavior>();
        ally.Initialize(gear.gearData.generatedAlly);

        GemData gem = gear.SocketedGem;
        if (gem != null)
        {
            if (gem.fireInfuseSpawnedAllies)
            {
                ally.SetFireInfusion(gem.burnDuration, gem.burnDamagePerSecond);
            }

            if (gem.stunInfuseSpawnedAllies)
            {
                ally.SetStunInfusion(gem.stunDuration, gem.stunTintColor);
            }
        }

        Debug.Log($"{gear.name} bir karakter oluþturdu: {newChar.name}");

        if (destroyAfter > 0)
        {
            Object.Destroy(newChar, destroyAfter);
        }
    }
}
