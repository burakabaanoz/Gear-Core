using UnityEngine;

[CreateAssetMenu(fileName = "NewGem", menuName = "Gear System/Gem Data")]
public class GemData : ScriptableObject
{
    [Header("UI")]
    public string gemName;
    public Sprite gemSprite;

    [Header("Summon Effects")]
    public bool fireInfuseSpawnedAllies;
    public float burnDuration = 3f;
    public float burnDamagePerSecond = 5f;

    [Header("Freeze / Stun Effects")]
    public bool stunInfuseSpawnedAllies;
    public float stunDuration = 1.5f;
    public Color stunTintColor = Color.blue;

    [Header("Projectile Effects")]
    public bool addImpactArea;
    public GameObject impactAreaPrefab;
}