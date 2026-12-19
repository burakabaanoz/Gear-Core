using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Ally/Ally Data")]
public class AllyData : ScriptableObject
{
    public string allyName;
    public float allyHealth;
    public float allyMaxHealth;
    public float moveSpeed;
    public float attackRange;
    public float attackDamage;
    public float attackCooldown;
    public Sprite sprite;
    public AudioClip attackSound;
    [Header("Progression Settings")]
    public int unlockAtLevel = 1; // Ansiklopedide kaçýncý seviyede açýlacak?
    public string description = "Bu ally hakkýnda kýsa bilgi..."; // Ýstersen açýklama da ekleyebilirsin
}
