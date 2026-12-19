using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Gear", menuName = "Gear System/Gear Data", order = 0)]
public class GearData : ScriptableObject
{
    [Header("General Settings")]
    public string gearName = "New Gear";
    public Sprite gearSprite;
    public Sprite cooldownIcon;
    public bool useChargeSystem;
    public int chanceOfAppear;
    [Header("Mechanical Properties")]
    public float gearEffect;
    public float chargePerStep = 0.33f;
    [Header("Progression Settings")]
    public int unlockAtLevel = 1; // Ansiklopedide kaçýncý seviyede açýlacak?
    public string description = "Bu ally hakkýnda kýsa bilgi..."; // Ýstersen açýklama da ekleyebilirsin

    [Header("Gameplay Logic")]
    public bool canRotate = true;
    public bool isGameStarted=false;
    public bool canApplyGem = false;
    public bool canApplyBlueGem = true;

    [Header("ShopSettings")]
    public int price;
    [Header("Merge Settings")]
    public bool canMerge = false;
    public GearData nextLevelData; // merge sonucu oluþacak gear

    [Header("Davranýþ Scripti")]
    public GearBehavior behaviorPrefab;
    public AllyData generatedAlly;
    // Ýleride örnek olarak bir fonksiyon ekleyebilirsin
    public void ApplyToRenderer(Image renderer)
    {
        if (renderer == null) return;
        renderer.sprite = gearSprite;
    }
}
