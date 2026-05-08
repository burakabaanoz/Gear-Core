using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Her baðýmsýz çark kümesini temsil eder
public class GearSystem
{
    public int systemID;
    public MainGear mainGear;
    public List<Slot> slots = new List<Slot>();
    public float systemMultiplier = 1;
    public int triggerCountPerCycle = 0;
}

public class MainGear : MonoBehaviour
{


    private List<GearSystem> systemPool = new List<GearSystem>();
    public List<GearSystem> systems = new List<GearSystem>();
    private int nextSystemID = 0;


    public Slot mySlot;

    private void Start()
    {
        StartCoroutine(AutoTrigger());
    }
    IEnumerator AutoTrigger()
    {
        while (true)
        {
            TriggerSystemsFromAllSides();
            yield return new WaitForSeconds(4f);
        }
    }

    public void FindAllSystems()
    {
        // Önce tüm sistemleri havuza ekle ve listeleri temizle
        foreach (var system in systems)
            system.slots.Clear();
        systemPool.AddRange(systems);
        systems.Clear();
        nextSystemID = 0;

        if (mySlot == null) return;

        HashSet<Slot> visited = new HashSet<Slot>();
        Queue<Slot> queue = new Queue<Slot>();

        // Main gear'ýn kendi slotundan baþla
        queue.Enqueue(mySlot);
        visited.Add(mySlot);

        while (queue.Count > 0)
        {
            Slot current = queue.Dequeue();

            // Komþularý kontrol et
            foreach (Slot neighbor in GetNeighbors(current))
            {
                if (neighbor.hasGear && !visited.Contains(neighbor))
                {
                    // Yeni sistem oluþtur
                    GearSystem system = new GearSystem
                    {
                        systemID = nextSystemID++,
                        mainGear = this
                    };
                    system.slots.Add(neighbor);

                    // Sistemin geri kalanýný BFS ile bul
                    Queue<Slot> systemQueue = new Queue<Slot>();
                    systemQueue.Enqueue(neighbor);
                    visited.Add(neighbor);

                    while (systemQueue.Count > 0)
                    {
                        Slot s = systemQueue.Dequeue();

                        foreach (Slot n in GetNeighbors(s))
                        {
                            if (n.hasGear && !visited.Contains(n))
                            {
                                system.slots.Add(n);
                                systemQueue.Enqueue(n);
                                visited.Add(n);
                            }
                        }
                    }

                    systems.Add(system);
                }
            }
        }
        
        foreach (GearSystem system in systems)
        {
            bool changed = false;
            float totalLevel = 1;
            foreach (Slot tempSlot in system.slots)
            {

                Gear gear = tempSlot.GetComponentInChildren<Gear>();
                if (gear != null && gear.gearData.gearEffect!=0)
                {
                    changed = true;
                    totalLevel += gear.gearData.gearEffect - 1f;

                }
                //1x = 1,2
                //2x = 1.5
                //4x = 2,3
                //8x = 5,5
            }
            if (changed)
            {
                system.systemMultiplier = 1 + (totalLevel);
            }
            else
            {
                system.systemMultiplier = 1;
            }
            system.triggerCountPerCycle = GetTriggerCountForSystem(system);



        }

        UpdateAllGearTexts();

    }




    private List<Slot> GetNeighbors(Slot slot)
    {
        List<Slot> neighbors = new List<Slot>();
        int x = slot.gridX;
        int y = slot.gridY;

        if (y > 0 && SlotManager.slots[y - 1, x] != null) neighbors.Add(SlotManager.slots[y - 1, x]);
        if (y < SlotManager.rows - 1 && SlotManager.slots[y + 1, x] != null) neighbors.Add(SlotManager.slots[y + 1, x]);
        if (x > 0 && SlotManager.slots[y, x - 1] != null) neighbors.Add(SlotManager.slots[y, x - 1]);
        if (x < SlotManager.columns - 1 && SlotManager.slots[y, x + 1] != null) neighbors.Add(SlotManager.slots[y, x + 1]);

        return neighbors;
    }
    private void OnEnable()
    {
        GearDragHandler.OnAnyGearMoved += FindAllSystems;
    }

    private void OnDisable()
    {
        GearDragHandler.OnAnyGearMoved -= FindAllSystems;
    }

    public void PrintSystems()
    {
        foreach (GearSystem system in systems)
        {
            string s = $"SystemID: {system.systemID} Slots: ";
            foreach (Slot slot in system.slots)
                s += $"({slot.gridX},{slot.gridY}) ";
            Debug.Log(s);
        }
    }
    public void TriggerSystemsFromAllSides()
    {
        StartCoroutine(TriggerSystemsInOrder());
        StartCoroutine(RotateOnce(transform));
    }

    private IEnumerator TriggerSystemsInOrder()
    {
        int mx = mySlot.gridX;
        int my = mySlot.gridY;

        string[] directions = { "Up", "Left", "Down", "Right" };
        bool toggleAngle = true; // 22.5 ve 45 arasýnda geçiþ için

        for (int i = 0; i < directions.Length; i++)
        {
            string dir = directions[i];

            // O yöne baðlý sistemleri bul
            List<GearSystem> connectedSystems = new List<GearSystem>();

            foreach (GearSystem system in systems)
            {
                foreach (Slot slot in system.slots)
                {
                    bool connected = false;

                    if (dir == "Up" && slot.gridX == mx && slot.gridY == my - 1)
                        connected = true;
                    else if (dir == "Right" && slot.gridX == mx + 1 && slot.gridY == my)
                        connected = true;
                    else if (dir == "Down" && slot.gridX == mx && slot.gridY == my + 1)
                        connected = true;
                    else if (dir == "Left" && slot.gridX == mx - 1 && slot.gridY == my)
                        connected = true;

                    if (connected)
                    {
                        connectedSystems.Add(system);
                        break; // ayný sistemde birden fazla slot varsa bile tek kez ekle
                    }
                }
            }
            

            // O yöndeki tüm sistemleri ayný anda çalýþtýr
            foreach (GearSystem system in connectedSystems)
            {

                AudioManager.Instance.PlayGearRotate();
                foreach (Slot tempSlot in system.slots)
                {
                    Gear gear = tempSlot.GetComponentInChildren<Gear>();
                    if (gear != null)
                        gear.RotateStep(system.systemMultiplier);
                }

                Debug.Log($"System {system.systemID} triggered from {dir}");
            }

            toggleAngle = !toggleAngle; // her yön arasýnda açý deðiþtir

            // Sadece son yön deðilse 1 saniye bekle
            if (i < directions.Length - 1)
                yield return new WaitForSeconds(1f);
        }
    }

    public IEnumerator RotateOnce(Transform target)
    {
        float duration = 4f;
        float elapsed = 0f;
        float startAngle = target.eulerAngles.z;
        float endAngle = startAngle + 360f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float angle = Mathf.Lerp(startAngle, endAngle, t);
            target.rotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }

        // Tam hizalama için son açýyý sabitle
        target.rotation = Quaternion.Euler(0f, 0f, endAngle);
    }
    private int GetTriggerCountForSystem(GearSystem system)
    {
        int mx = mySlot.gridX;
        int my = mySlot.gridY;

        bool touchesUp = false;
        bool touchesRight = false;
        bool touchesDown = false;
        bool touchesLeft = false;

        foreach (Slot slot in system.slots)
        {
            if (slot.gridX == mx && slot.gridY == my - 1)
                touchesUp = true;
            else if (slot.gridX == mx + 1 && slot.gridY == my)
                touchesRight = true;
            else if (slot.gridX == mx && slot.gridY == my + 1)
                touchesDown = true;
            else if (slot.gridX == mx - 1 && slot.gridY == my)
                touchesLeft = true;
        }

        int count = 0;
        if (touchesUp) count++;
        if (touchesRight) count++;
        if (touchesDown) count++;
        if (touchesLeft) count++;

        return count;
    }

    private void UpdateAllGearTexts()
    {
        const float cycleDuration = 4f;

        foreach (GearSystem system in systems)
        {
            foreach (Slot slot in system.slots)
            {
                Gear gear = slot.GetComponentInChildren<Gear>();
                if (gear == null || gear.gearData == null)
                    continue;

              

                // Sadece karakter üreten gear'larda göster
                

                float unitsPerSecond;

                if (!gear.gearData.useChargeSystem)
                {
                    unitsPerSecond = system.triggerCountPerCycle / cycleDuration;
                }
                else
                {
                    unitsPerSecond =
                        (system.triggerCountPerCycle * gear.chargePerStep * system.systemMultiplier) / cycleDuration;
                }

                string text = unitsPerSecond.ToString("0.00") + "/sn";
                gear.SetProductionText(true, text);
            }
        }
    }
}

