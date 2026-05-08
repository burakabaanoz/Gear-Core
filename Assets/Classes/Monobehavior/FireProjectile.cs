using UnityEngine;

public class FireProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float explosionRadius = 1.5f;   // patlamanýn etki alaný
    public float explosionDamage = 25f;    // alan hasarý
    public float speed = 10f;              // merminin hýzý
    public GameObject explosionEffect;     // patlama efekti prefab
    private GameObject impactAreaPrefab;
    private Vector3 targetPosition;
    private bool initialized = false;
    public void SetImpactArea(GameObject prefab)
    {
        impactAreaPrefab = prefab;
    }
    /// <summary>
    /// Hedef pozisyon ve mermi hýzý ayarlanýr
    /// </summary>
    public void SetTargetPosition(Vector3 position, float projectileSpeed)
    {
        targetPosition = position;
        speed = projectileSpeed;
        initialized = true;
    }

    void Update()
    {
        if (!initialized) return;

        // Düz bir çizgide hedef pozisyona git
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        // Hedefe bakacak þekilde dön (opsiyonel)
        Vector2 direction = targetPosition - transform.position;
        if (direction != Vector2.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        // Hedefe ulaþtýysa patla
        if (Vector2.Distance(transform.position, targetPosition) < 0.05f)
        {
            Explode();
        }
    }

    void Explode()
    {
        Debug.Log("Patlama gerçekleþti!");

        if (explosionEffect != null)
        {
            GameObject patlama = Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Destroy(patlama, 1f);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            EnemyBehavior enemy = hit.GetComponent<EnemyBehavior>();
            if (enemy != null)
            {
                enemy.TakeDamage(explosionDamage, true);
            }
        }

        if (impactAreaPrefab != null)
        {
            Instantiate(impactAreaPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        // Patlama alanýný editörde görmek için
        Gizmos.color = new Color(1, 0.5f, 0, 0.4f);
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}