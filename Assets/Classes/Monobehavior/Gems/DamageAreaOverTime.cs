using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

public class DamageAreaOverTime : MonoBehaviour
{
    [SerializeField] private float lifeTime = 4f;
    [SerializeField] private float tickInterval = 1f;
    [SerializeField] private float damagePerTick = 5f;
    private Tween pulseTween;
    private readonly List<EnemyBehavior> enemiesInside = new List<EnemyBehavior>();
    private float timer;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
        pulseTween = transform
        .DOScale(transform.localScale * 1.05f, 0.5f)
        .SetEase(Ease.InOutSine)
        .SetLoops(-1, LoopType.Yoyo)
        .SetLink(gameObject);
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= tickInterval)
        {
            timer = 0f;

            for (int i = enemiesInside.Count - 1; i >= 0; i--)
            {
                EnemyBehavior enemy = enemiesInside[i];

                if (enemy == null)
                {
                    enemiesInside.RemoveAt(i);
                    continue;
                }

                enemy.TakeDamage(damagePerTick, true);
                
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyBehavior enemy = other.GetComponent<EnemyBehavior>();
        if (enemy != null && !enemiesInside.Contains(enemy))
        {
            enemiesInside.Add(enemy);
            

        }
            
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        EnemyBehavior enemy = other.GetComponent<EnemyBehavior>();
        if (enemy != null)
        {
            enemiesInside.Remove(enemy);
            
        }
            
    }
    private void OnDestroy()
    {
        pulseTween?.Kill();
    }
}