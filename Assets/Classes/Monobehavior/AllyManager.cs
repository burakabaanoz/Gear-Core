using System.Collections.Generic;
using UnityEngine;

public class AllyManager : MonoBehaviour
{
    public static AllyManager Instance;

    private readonly List<AllyBehavior> allies = new List<AllyBehavior>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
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
        ClearAllies();
        Debug.Log("Wave bitti: Tüm ally'lar silindi.");
    }

    public void RegisterAlly(AllyBehavior ally)
    {
        if (!allies.Contains(ally))
            allies.Add(ally);
    }

    public void UnregisterAlly(AllyBehavior ally)
    {
        if (allies.Contains(ally))
            allies.Remove(ally);
    }

    public List<AllyBehavior> GetAllies()
    {
        return allies;
    }

    public AllyBehavior GetNearestAlly(Vector3 position, float maxRange = Mathf.Infinity)
    {
        AllyBehavior nearest = null;
        float shortestDistance = Mathf.Infinity;

        foreach (var ally in allies)
        {
            if (ally == null) continue;

            float distance = Vector3.Distance(position, ally.transform.position);
            if (distance < shortestDistance && distance <= maxRange)
            {
                shortestDistance = distance;
                nearest = ally;
            }
        }

        return nearest;
    }

    public void ClearAllies()
    {
        List<AllyBehavior> toClear = new List<AllyBehavior>(allies);

        foreach (var ally in toClear)
        {
            if (ally != null)
                Destroy(ally.gameObject);
        }

        allies.Clear();
    }
}
