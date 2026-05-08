using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance; // Singleton
    private List<EnemyBehavior> activeEnemies = new List<EnemyBehavior>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Sahne deðiþse bile koru
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    // Düþman ekleme
    public void RegisterEnemy(EnemyBehavior enemy)
    {
        if (!activeEnemies.Contains(enemy))
            activeEnemies.Add(enemy);
    }

    // Düþman çýkarma
    public void UnregisterEnemy(EnemyBehavior enemy)
    {
        if (activeEnemies.Contains(enemy))
            activeEnemies.Remove(enemy);
    }

    // En yakýn düþmaný bulma
    public EnemyBehavior GetNearestEnemyToBase(float baseX)
    {
        activeEnemies.RemoveAll(e => e == null);

        EnemyBehavior nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (EnemyBehavior enemy in activeEnemies)
        {
            float distance = Mathf.Abs(enemy.transform.position.x - baseX);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    // En yakýndaki düþmaný öldür
    public void KillNearestEnemyToBase(float baseX)
    {
        EnemyBehavior nearest = GetNearestEnemyToBase(baseX);
        if (nearest != null)
        {
            UnregisterEnemy(nearest);
            Destroy(nearest.gameObject);
            Debug.Log($" {nearest.data.enemyName} base'e en yakýn olduðu için öldürüldü!");
        }
    }

    // (Ýsteðe baðlý) tüm düþmanlarý döndür
    public List<EnemyBehavior> GetAllEnemies()
    {
        return activeEnemies;
    }

    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnWaveEnded += HandleWaveEnded;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnWaveEnded -= HandleWaveEnded;
    }



    void HandleWaveEnded()
    {
        // Null olanlarý temizle
        activeEnemies.RemoveAll(e => e == null);

        // Kopya liste üzerinden yok et
        List<EnemyBehavior> enemiesToKill = new List<EnemyBehavior>(activeEnemies);

        foreach (EnemyBehavior enemy in enemiesToKill)
        {
            if (enemy != null)
            {
                Destroy(enemy.gameObject);
            }
        }

        activeEnemies.Clear();

        Debug.Log("Wave bitti: Tüm düþmanlar yok edildi.");
    }

}
