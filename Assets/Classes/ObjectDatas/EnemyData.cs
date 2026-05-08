using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemies/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public float enemyHealth;
    public float enemyMaxHealth;
    public float moveSpeed;
    public float attackRange;
    public float attackDamage;
    public float attackCooldown;
    public Sprite sprite;
    public AudioClip attackSound;
}
