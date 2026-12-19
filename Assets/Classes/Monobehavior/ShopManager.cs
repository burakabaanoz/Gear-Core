using UnityEngine;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class WaveUnlockGear
{
    public int unlockWave;
    public GearData gearData;
}

public class ShopManager : MonoBehaviour
{

    [Header("Wave Unlock Gears")]
    [SerializeField] private List<WaveUnlockGear> waveUnlockGears = new List<WaveUnlockGear>();

    private HashSet<GearData> addedGears = new HashSet<GearData>();

    [Header("Grid Settings")]
    public static int rows = 1;
    public static int columns = 3;
    public Vector2 spacing = new Vector2(10f, 10f);


    [Header("Prefab Settings")]
    public GameObject slotPrefab;
    public GameObject gearPrefab;
    public TextMeshProUGUI[] goldTexts;// Normal gear prefab

    public static Slot[,] slots;
    [Header("Master Gear List")]
    public List<GearData> allAvailableGears = new List<GearData>();
    [SerializeField]
    private List<GearData> gearDatas = new List<GearData>();
    [Header("Starter Gears (Ýlk Wave)")]
    [SerializeField] private List<GearData> startingGears = new List<GearData>();
    private void Awake()
    {
    }

    private void Start()
    {
        BuildShopPoolForCurrentLevel();

        if (GameManager.Instance != null)
            GameManager.Instance.OnWaveEnded += OnWaveEnded;

        CreateGrid();

        foreach (GearData data in gearDatas)
        {
            data.isGameStarted = false;
        }
        SpawnOtherGears(3);
    }

    private void CreateGrid()
    {
        if (slotPrefab == null)
        {
            Debug.LogError("Slot Prefab is not assigned!");
            return;
        }

        slots = new Slot[rows, columns];

        RectTransform prefabRect = slotPrefab.GetComponent<RectTransform>();
        Vector2 prefabSize = prefabRect != null ? prefabRect.sizeDelta : new Vector2(100f, 100f);

        Vector2 startOffset = new Vector2(
            -(columns - 1) * (prefabSize.x + spacing.x) / 2f,
            (rows - 1) * (prefabSize.y + spacing.y) / 2f
        );

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                GameObject slotObj = Instantiate(slotPrefab, transform);
                RectTransform rect = slotObj.GetComponent<RectTransform>();

                float posX = startOffset.x + x * (prefabSize.x + spacing.x);
                float posY = startOffset.y - y * (prefabSize.y + spacing.y);
                rect.anchoredPosition = new Vector2(posX, posY);

                Slot slotScript = slotObj.GetComponent<Slot>();
                if (slotScript != null)
                {
                    slotScript.gridX = x;
                    slotScript.gridY = y;
                    slots[y, x] = slotScript;
                }
            }
        }
    }
    public void RegenerateGears()
    {
        if(GoldManager.Instance.currentGold>= GoldManager.Instance.reRollGold)
        {
            GoldManager.Instance.SpendGold(GoldManager.Instance.reRollGold);
            foreach (var slot in slots)
            {
                if (slot != null)
                {
                    slot.ResetSlot();
                }
            }
            SpawnOtherGears(3);
        }  
    }
    private void TryAddWaveUnlockGears()
    {
        if (GameManager.Instance == null) return;

        int currentWave = GameManager.Instance.currentWave;

        foreach (var unlock in waveUnlockGears)
        {
            if (unlock.gearData == null) continue;

            if (currentWave >= unlock.unlockWave && !addedGears.Contains(unlock.gearData))
            {
                gearDatas.Add(unlock.gearData);
                addedGears.Add(unlock.gearData);

                Debug.Log($"{unlock.gearData.gearName} wave {unlock.unlockWave} sonrasý açýldý.");
            }
        }
    }


    public void OnWaveEnded()
    {
        TryAddWaveUnlockGears();

        foreach (var slot in slots)
            {
                if (slot != null)
                {
                    slot.ResetSlot();
                }
            }
            SpawnOtherGears(3);
        
    }




    private void SpawnOtherGears(int count)
    {
        if (gearPrefab == null)
        {
            Debug.LogError("Gear Prefab is not assigned!");
            return;
        }

        int placed = 0;

        foreach (Slot slot in slots)
        {
            if (slot == null || slot.hasGear)
                continue;

            if (placed >= count)
                break;

            GameObject gear = Instantiate(gearPrefab, slot.transform);
            Gear gearComp = gear.GetComponent<Gear>();

            GearData selectedData;

            bool isFirstWave = GameManager.Instance != null && GameManager.Instance.currentWave == 0;

            // YENÝ VE TEMÝZ MANTIK
            if (isFirstWave && placed < startingGears.Count)
            {
                // Artýk listede kaçýncý sýraya denk geldiðini bulmaya çalýþmýyoruz.
                // Editörden verdiðimiz çarký doðrudan alýyoruz.
                selectedData = startingGears[placed];
            }
            else
            {
                selectedData = GetRandomGearByChance();
            }

            gearComp.gearData = selectedData;
            gearComp.BindPriceText(goldTexts[placed]);
            gear.transform.localPosition = Vector3.zero;
            slot.SetGear(gear);

            // Slot indexine göre price text
            goldTexts[placed].text = selectedData.price.ToString();

            placed++;
        }
    }


    public Slot GetSlotAt(int x, int y)
    {
        if (x < 0 || x >= columns || y < 0 || y >= rows)
        {
            Debug.LogWarning($"Invalid slot coordinates: ({x}, {y})");
            return null;
        }
        return slots[y, x];
    }

    private GearData GetRandomGearByChance()
    {
        if (gearDatas == null || gearDatas.Count == 0)
        {
            Debug.LogError("gearDatas listesi boþ!");
            return null;
        }

        int totalChance = 0;

        foreach (GearData gear in gearDatas)
        {
            if (gear != null && gear.chanceOfAppear > 0)
                totalChance += gear.chanceOfAppear;
        }

        if (totalChance <= 0)
        {
            Debug.LogWarning("Toplam chance 0 veya daha küçük. Rastgele normal seçim yapýlacak.");
            return gearDatas[Random.Range(0, gearDatas.Count)];
        }

        int randomValue = Random.Range(0, totalChance);
        int currentChance = 0;

        foreach (GearData gear in gearDatas)
        {
            if (gear == null || gear.chanceOfAppear <= 0)
                continue;

            currentChance += gear.chanceOfAppear;

            if (randomValue < currentChance)
                return gear;
        }

        return gearDatas[gearDatas.Count - 1];
    }

    private void BuildShopPoolForCurrentLevel()
    {
        gearDatas.Clear();

        // Oyuncunun ulaþtýðý en yüksek bölümü al (Örn: 5. bölümdeyse 1,2,3,4,5'teki tüm çarklar açýlýr)
        int highestLevel = LevelProgressManager.Instance != null ? LevelProgressManager.Instance.HighestUnlockedLevel : 1;

        foreach (GearData gear in allAvailableGears)
        {
            if (gear != null && highestLevel >= gear.unlockAtLevel)
            {
                gearDatas.Add(gear);
            }
        }

        Debug.Log($"Shop havuzu oluþturuldu. Aktif çark sayýsý: {gearDatas.Count}");
    }
}
