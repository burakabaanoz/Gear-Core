using UnityEngine;

public class GemRunManager : MonoBehaviour
{
    public static GemRunManager Instance;

    [Header("Gem Reward")]
    [SerializeField] private GemData redGemData;
    [SerializeField] private GemData blueGemData;
    [SerializeField] private GameObject gemPickupPrefab;
    [SerializeField] private Transform gemSpawnParent;

    [Header("Kill Range")]
    [SerializeField] private int minKillsForGem = 4;
    [SerializeField] private int maxKillsForGem = 8;

    private int currentKills;
    private int nextGemKillTarget;

    private GemPickup activeGemPickup;

    public bool HasActiveGem => activeGemPickup != null;
    public int CurrentKills => currentKills;
    public int NextGemKillTarget => nextGemKillTarget;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        RollNextTarget();
    }

    private void RollNextTarget()
    {
        nextGemKillTarget = Random.Range(minKillsForGem, maxKillsForGem + 1);
    }

    public void RegisterEnemyKilled()
    {
        if (HasActiveGem)
            return;

        currentKills++;

        if (currentKills >= nextGemKillTarget)
        {
            SpawnGem();
        }
    }

    private void SpawnGem()
    {
        if (HasActiveGem) return;
        if (gemPickupPrefab == null || gemSpawnParent == null) return;

        GemData selectedGem = GetRandomGemData();
        if (selectedGem == null) return;

        GameObject gemObj = Instantiate(gemPickupPrefab, gemSpawnParent);
        activeGemPickup = gemObj.GetComponent<GemPickup>();
        activeGemPickup.Initialize(selectedGem);

        currentKills = 0;
    }

    private GemData GetRandomGemData()
    {
        bool hasRed = redGemData != null;
        bool hasBlue = blueGemData != null;

        if (hasRed && hasBlue)
        {
            return Random.value < 0.5f ? redGemData : blueGemData;
        }

        if (hasRed) return redGemData;
        if (hasBlue) return blueGemData;

        return null;
    }

    public void ConsumeActiveGem(GemPickup usedGem)
    {
        if (activeGemPickup != usedGem)
            return;

        activeGemPickup = null;
        RollNextTarget();
    }

    public void RemoveActiveGemWithoutReward()
    {
        if (activeGemPickup != null)
        {
            Destroy(activeGemPickup.gameObject);
            activeGemPickup = null;
            RollNextTarget();
            currentKills = 0;
        }
    }
}