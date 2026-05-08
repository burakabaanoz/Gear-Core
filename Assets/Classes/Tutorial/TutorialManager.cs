using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;

public enum TutorialState
{
    None,
    BuyFirstGear,
    PlaceFirstGear,
    BuySecondGear,
    PlaceSecondGear,
    BuyThirdGear,
    PlaceThirdGear,
    StartWave1,
    WaitWave1,
    BuyMergeGear,
    MergeGear,
    StartWave2,
    WaitWave2,       // 2. Wave savaþýný izleme
    PickGem,         // Gem'i alma
    PlaceGem,        // Gem'i 3. çarka koyma
    Finished
}

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    [Header("UI Referanslarý")]
    public GameObject tutorialOverlay;
    public RectTransform pointerHand;
    public Button waveStartButton;

    [Header("Gem Eðitimi (Inspector'dan Ata)")]
    public GameObject gemPickupPrefab; // Projendeki GemPickup objesi
    public Transform gemSpawnParent;   // Gem'lerin doðduðu Canvas paneli (GemSpawnParent)
    public GemData tutorialGemData;    // Oyuncuya vermek istediðin gem (örn: Kýrmýzý Gem Data)

    [Header("Durum")]
    public TutorialState currentState = TutorialState.None;

    private GameObject currentFocusedObject = null;
    private GameObject tutorialGear = null;
    private GearData mergeableGearData = null;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnWaveStarted += HandleWaveStarted;
            GameManager.Instance.OnWaveEnded += HandleWaveEnded;
        }

        if (LevelProgressManager.Instance != null && LevelProgressManager.Instance.SelectedLevel == 1)
        {
            StartCoroutine(InitTutorialRoutine());
            return;
            if (PlayerPrefs.GetInt("TUTORIAL_COMPLETED", 0) == 0)
            {
                
            }
        }

        EndTutorial();
    }

    private void OnEnable()
    {
        GearDragHandler.OnAnyGearMoved += HandleGearMoved;
        GemDragHandler.OnAnyGemMoved += HandleGemMoved; // GEM EVENTÝ EKLENDÝ
    }

    private void OnDisable()
    {
        GearDragHandler.OnAnyGearMoved -= HandleGearMoved;
        GemDragHandler.OnAnyGemMoved -= HandleGemMoved; // GEM EVENTÝ EKLENDÝ
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnWaveStarted -= HandleWaveStarted;
            GameManager.Instance.OnWaveEnded -= HandleWaveEnded;
        }
    }

    private IEnumerator InitTutorialRoutine()
    {
        tutorialOverlay.SetActive(true);
        pointerHand.gameObject.SetActive(true);
        waveStartButton.interactable = false;

        yield return null;

        SetState(TutorialState.BuyFirstGear);
    }

    public void SetState(TutorialState newState)
    {
        currentState = newState;
        RemoveFocusFromCurrent();

        switch (currentState)
        {
            // --- 1. ÇARK ---
            case TutorialState.BuyFirstGear:
                FocusAndSetShopGear(0);
                break;
            case TutorialState.PlaceFirstGear:
                FocusBoardSlot(0);
                break;

            // --- 2. ÇARK ---
            case TutorialState.BuySecondGear:
                FocusAndSetShopGear(1);
                if (tutorialGear != null && mergeableGearData == null)
                {
                    mergeableGearData = tutorialGear.GetComponent<Gear>().gearData;
                }
                break;
            case TutorialState.PlaceSecondGear:
                FocusBoardSlot(1);
                break;

            // --- 3. ÇARK ---
            case TutorialState.BuyThirdGear:
                FocusAndSetShopGear(2);
                break;
            case TutorialState.PlaceThirdGear:
                FocusBoardSlot(2);
                break;

            // --- SAVAÞ (WAVE 1) ---
            case TutorialState.StartWave1:
                waveStartButton.interactable = true;
                FocusOnObject(waveStartButton.gameObject);
                PositionPointerAt(waveStartButton.transform.position);
                break;

            case TutorialState.WaitWave1:
                tutorialOverlay.SetActive(false);
                pointerHand.gameObject.SetActive(false);
                break;

            // --- MERGE EÐÝTÝMÝ ---
            case TutorialState.BuyMergeGear:
                if (mergeableGearData != null)
                    GoldManager.Instance.AddGold(mergeableGearData.price);

                ForceShopGearClean(0, mergeableGearData);
                FocusAndSetShopGear(0);
                break;

            case TutorialState.MergeGear:
                FocusBoardSlot(1);
                break;

            // --- SAVAÞ (WAVE 2) ---
            case TutorialState.StartWave2:
                waveStartButton.interactable = true;
                FocusOnObject(waveStartButton.gameObject);
                PositionPointerAt(waveStartButton.transform.position);
                break;

            case TutorialState.WaitWave2:
                tutorialOverlay.SetActive(false);
                pointerHand.gameObject.SetActive(false);
                break;

            // --- GEM (MÜCEVHER) EÐÝTÝMÝ ---
            case TutorialState.PickGem:
                // Sahnede gem var mý bakýyoruz, yoksa zorla bir tane spawn ediyoruz
                GemPickup gemPickup = FindFirstObjectByType<GemPickup>();
                if (gemPickup == null && gemPickupPrefab != null && gemSpawnParent != null)
                {
                    GameObject gemObj = Instantiate(gemPickupPrefab, gemSpawnParent);
                    gemPickup = gemObj.GetComponent<GemPickup>();
                    if (tutorialGemData != null)
                    {
                        gemPickup.Initialize(tutorialGemData);
                    }
                }

                if (gemPickup != null)
                {
                    FocusOnObject(gemPickup.gameObject);
                    PositionPointerAt(gemPickup.transform.position);
                }
                break;

            case TutorialState.PlaceGem:
                // 3. Çarkýn bulunduðu slota odaklan (Index 2)
                FocusBoardSlot(2);
                break;

            case TutorialState.Finished:
                EndTutorial();
                break;
        }
    }

    // --- EVENT DÝNLEYÝCÝLERÝ ---

    private void HandleGearMoved()
    {
        if (currentState == TutorialState.BuyFirstGear || currentState == TutorialState.PlaceFirstGear)
        {
            Slot targetSlot = GetBoardTargetSlot(0);
            if (targetSlot != null && targetSlot.hasGear && targetSlot.currentGear == tutorialGear)
                SetState(TutorialState.BuySecondGear);
            else if (currentState == TutorialState.BuyFirstGear)
                SetState(TutorialState.PlaceFirstGear);
            else
                SetState(TutorialState.BuyFirstGear);
        }
        else if (currentState == TutorialState.BuySecondGear || currentState == TutorialState.PlaceSecondGear)
        {
            Slot targetSlot = GetBoardTargetSlot(1);
            if (targetSlot != null && targetSlot.hasGear && targetSlot.currentGear == tutorialGear)
                SetState(TutorialState.BuyThirdGear);
            else if (currentState == TutorialState.BuySecondGear)
                SetState(TutorialState.PlaceSecondGear);
            else
                SetState(TutorialState.BuySecondGear);
        }
        else if (currentState == TutorialState.BuyThirdGear || currentState == TutorialState.PlaceThirdGear)
        {
            Slot targetSlot = GetBoardTargetSlot(2);
            if (targetSlot != null && targetSlot.hasGear && targetSlot.currentGear == tutorialGear)
                SetState(TutorialState.StartWave1);
            else if (currentState == TutorialState.BuyThirdGear)
                SetState(TutorialState.PlaceThirdGear);
            else
                SetState(TutorialState.BuyThirdGear);
        }
        else if (currentState == TutorialState.BuyMergeGear || currentState == TutorialState.MergeGear)
        {
            Slot targetSlot = GetBoardTargetSlot(1);

            if (targetSlot != null && targetSlot.hasGear && mergeableGearData != null)
            {
                Gear mergedGear = targetSlot.currentGear.GetComponent<Gear>();
                if (mergedGear != null && mergedGear.gearData == mergeableGearData.nextLevelData)
                {
                    SetState(TutorialState.StartWave2);
                    return;
                }
            }

            if (currentState == TutorialState.BuyMergeGear)
                SetState(TutorialState.MergeGear);
            else
                SetState(TutorialState.BuyMergeGear);
        }
    }

    private void HandleGemMoved()
    {
        if (currentState == TutorialState.PickGem || currentState == TutorialState.PlaceGem)
        {
            Slot targetSlot = GetBoardTargetSlot(2); // 3. Çarkýmýz

            if (targetSlot != null && targetSlot.hasGear)
            {
                Gear thirdGear = targetSlot.currentGear.GetComponent<Gear>();

                // Eðer çarkýn içinde gem varsa iþlem baþarýlýdýr, tutorial'ý tamamen bitir!
                if (thirdGear != null && thirdGear.HasGem)
                {
                    SetState(TutorialState.Finished);
                    return;
                }
            }

            // Eðer gem yerine takýlmadýysa / boþa düþtüyse geri sar
            if (currentState == TutorialState.PickGem)
                SetState(TutorialState.PlaceGem);
            else
                SetState(TutorialState.PickGem);
        }
    }

    private void HandleWaveStarted()
    {
        if (currentState == TutorialState.StartWave1)
            SetState(TutorialState.WaitWave1);
        else if (currentState == TutorialState.StartWave2)
            SetState(TutorialState.WaitWave2);
    }

    private void HandleWaveEnded()
    {
        if (currentState == TutorialState.WaitWave1)
        {
            StartCoroutine(PrepareTutorialRoutine(TutorialState.BuyMergeGear));
        }
        else if (currentState == TutorialState.WaitWave2)
        {
            // 2. Wave bittiðinde Gem Tutorial'ýna geç!
            StartCoroutine(PrepareTutorialRoutine(TutorialState.PickGem));
        }
    }

    private IEnumerator PrepareTutorialRoutine(TutorialState nextState)
    {
        yield return null;

        tutorialOverlay.SetActive(true);
        pointerHand.gameObject.SetActive(true);
        waveStartButton.interactable = false;

        SetState(nextState);
    }

    // --- DÝNAMÝK HEDEF BULUCU YARDIMCI METOTLAR ---

    private void ForceShopGearClean(int shopIndexX, GearData dataToForce)
    {
        if (dataToForce == null) return;

        ShopManager shopManager = FindFirstObjectByType<ShopManager>();
        if (shopManager != null && shopManager.gearPrefab != null)
        {
            Slot shopSlot = shopManager.GetSlotAt(shopIndexX, 0);
            if (shopSlot != null)
            {
                shopSlot.ResetSlot();

                GameObject newGearObj = Instantiate(shopManager.gearPrefab, shopSlot.transform);
                Gear newGear = newGearObj.GetComponent<Gear>();

                newGear.gearData = dataToForce;
                newGearObj.transform.localPosition = Vector3.zero;
                shopSlot.SetGear(newGearObj);

                if (shopManager.goldTexts != null && shopManager.goldTexts.Length > shopIndexX)
                {
                    shopManager.goldTexts[shopIndexX].text = dataToForce.price.ToString();
                }
            }
        }
    }

    private void FocusAndSetShopGear(int shopIndexX)
    {
        ShopManager shopManager = FindFirstObjectByType<ShopManager>();
        if (shopManager != null)
        {
            Slot shopSlot = shopManager.GetSlotAt(shopIndexX, 0);
            if (shopSlot != null && shopSlot.hasGear)
            {
                tutorialGear = shopSlot.currentGear;
                FocusOnObject(tutorialGear);
                PositionPointerAt(tutorialGear.transform.position);
            }
        }
    }

    private void FocusBoardSlot(int boardTargetIndex)
    {
        Slot targetSlot = GetBoardTargetSlot(boardTargetIndex);
        if (targetSlot != null)
        {
            GameObject objectToFocus = targetSlot.hasGear ? targetSlot.currentGear : targetSlot.gameObject;

            FocusOnObject(objectToFocus);
            PositionPointerAt(targetSlot.transform.position);
        }
    }

    private Slot GetBoardTargetSlot(int targetIndex)
    {
        MainGear mainGear = FindFirstObjectByType<MainGear>();
        if (mainGear != null && mainGear.mySlot != null)
        {
            int targetX = mainGear.mySlot.gridX;
            int targetY = mainGear.mySlot.gridY;

            if (targetIndex == 0)      // 1. Hedef
                targetX += 1;
            else if (targetIndex == 1) // 2. Hedef
            {
                targetX += 1;
                targetY += 1;
            }
            else if (targetIndex == 2) // 3. Hedef
                targetY += 1;

            SlotManager slotManager = FindFirstObjectByType<SlotManager>();
            if (slotManager != null)
            {
                return slotManager.GetSlotAt(targetX, targetY);
            }
        }
        return null;
    }

    // --- GÖRSEL YARDIMCI METOTLAR ---

    private void FocusOnObject(GameObject target)
    {
        if (target == null) return;
        currentFocusedObject = target;

        Canvas canvas = target.GetComponent<Canvas>();
        if (canvas == null) canvas = target.AddComponent<Canvas>();

        canvas.overrideSorting = true;
        canvas.sortingOrder = 100;

        GraphicRaycaster raycaster = target.GetComponent<GraphicRaycaster>();
        if (raycaster == null) target.AddComponent<GraphicRaycaster>();
    }

    private void RemoveFocusFromCurrent()
    {
        if (currentFocusedObject != null)
        {
            GraphicRaycaster raycaster = currentFocusedObject.GetComponent<GraphicRaycaster>();
            if (raycaster != null) Destroy(raycaster);

            Canvas canvas = currentFocusedObject.GetComponent<Canvas>();
            if (canvas != null) Destroy(canvas);

            currentFocusedObject = null;
        }
    }

    private void PositionPointerAt(Vector3 worldPosition)
    {
        Vector3 targetPosition = worldPosition + new Vector3(50f, -50f, 0f);
        pointerHand.DOKill();
        pointerHand.DOMove(targetPosition, 0.4f).SetEase(Ease.OutQuad);
    }

    private void EndTutorial()
    {
        RemoveFocusFromCurrent();
        pointerHand.DOKill();

        tutorialOverlay.SetActive(false);
        pointerHand.gameObject.SetActive(false);

        if (waveStartButton != null)
            waveStartButton.interactable = true;

        PlayerPrefs.SetInt("TUTORIAL_COMPLETED", 1);
        PlayerPrefs.Save();

        currentState = TutorialState.None;
    }
}