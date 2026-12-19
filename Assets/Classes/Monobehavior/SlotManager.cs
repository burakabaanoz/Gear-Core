using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SlotManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public static int rows = 4;
    public static int columns = 5;
    public Vector2 spacing = new Vector2(10f, 10f);

    [Header("Prefab Settings")]
    public GameObject slotPrefab;
    public GameObject mainGearPrefab;

    public static Slot[,] slots;
    private void Awake()
    {
        GoldManager.Instance.ResetGold(PlayerDataManager.Instance.StartingGoldAmount);
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
    }
    private void Start()
    {
        CreateGrid();
        SpawnMainGear();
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

    private void SpawnMainGear()
    {
        if (mainGearPrefab == null)
        {
            Debug.LogError("MainGear Prefab is not assigned!");
            return;
        }

        // Kenarlar hariç rastgele bir slot seç
        int x = Random.Range(1, columns - 1);
        int y = Random.Range(1, rows - 1);

        Slot slot = GetSlotAt(x, y);
        if (slot != null)
        {
            GameObject gear = Instantiate(mainGearPrefab, slot.transform);
            gear.transform.localPosition = Vector3.zero;

            MainGear mainGearScript = gear.GetComponent<MainGear>();
            mainGearScript.mySlot = slot;
            

            slot.SetGear(gear);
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


}
