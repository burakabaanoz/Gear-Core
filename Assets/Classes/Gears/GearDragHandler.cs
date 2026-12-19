using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class GearDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private Vector3 originalPosition;
    [SerializeField]
    private Slot currentSlot; // Gear'ın bağlı olduğu slot
    public static event Action OnAnyGearMoved;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalPosition = rectTransform.position;

        // Mevcut slotu kaydet ve slottan temizle
        currentSlot = transform.parent.GetComponent<Slot>();
        if (currentSlot != null)
            currentSlot.RemoveGear();

        // UI hiyerarşisinde en üste çıkar
        rectTransform.SetParent(canvas.transform);
        rectTransform.SetAsLastSibling();

        GetComponent<CanvasGroup>().blocksRaycasts = false;
        OnAnyGearMoved?.Invoke();
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        GetComponent<CanvasGroup>().blocksRaycasts = true;

        Gear draggedGear = GetComponent<Gear>();

        SellZone sellZone = GetSellZoneUnderFinger(eventData);

        if (sellZone != null)
        {
            if (draggedGear != null && sellZone.TrySell(draggedGear))
            {
                AudioManager.Instance.PlayClick();
                NotifyMovedWithDelay();
                return;
            }

            ReturnToOriginalSlot();
            return;
        }
        Slot targetSlot = GetSlotUnderFinger(eventData);

        if (targetSlot != null && targetSlot != currentSlot)
        {
            // SLOT DOLUYSA: sadece merge denenir
            if (targetSlot.currentGear != null)
            {
                // MainGear üstüne bırakma
                if (targetSlot.currentGear.CompareTag("MainGear"))
                {
                    ReturnToOriginalSlot();
                    return;
                }

                Gear existingGear = targetSlot.currentGear.GetComponent<Gear>();

                bool canMerge =
                    existingGear != null &&
                    existingGear.gearData.canMerge &&
                    draggedGear.gearData.canMerge &&
                    existingGear.gearData == draggedGear.gearData &&
                    existingGear.gearData.nextLevelData != null &&
                    existingGear.isPurchased;

                if (canMerge)
                {
                    // Shop'tan gelen gear satın alınmamışsa önce satın al
                    if (!draggedGear.isPurchased)
                    {
                        int price = draggedGear.gearData.price;
                        if (GoldManager.Instance.currentGold < price)
                        {
                            ReturnToOriginalSlot();
                            return;
                        }

                        GoldManager.Instance.SpendGold(price);
                        draggedGear.isPurchased = true;
                        draggedGear.HidePriceText();
                    }

                    Vector3 originalScale = existingGear.transform.localScale;
                    Vector3 targetScale = originalScale * 1.3f;

                    existingGear.transform.DOScale(targetScale, 0.15f)
                        .OnComplete(() => existingGear.transform.DOScale(originalScale, 0.15f));

                    existingGear.Init(existingGear.gearData.nextLevelData);
                    AudioManager.Instance.PlayMergeSound();

                    draggedGear.transform.DOScale(Vector3.zero, 0.2f)
                        .OnComplete(() =>
                        {
                            if (currentSlot != null)
                                currentSlot.RemoveGear();

                            Destroy(draggedGear.gameObject);
                        });

                    NotifyMovedWithDelay();
                    return;
                }

                // Dolu slot ama merge yoksa ASLA üstüne koyma
                ReturnToOriginalSlot();
                return;
            }

            // SLOT BOŞSA: normal taşıma / satın alma
            if (draggedGear.isPurchased)
            {
                currentSlot = targetSlot;
                targetSlot.SetGear(gameObject);
                rectTransform.SetParent(targetSlot.transform);
                rectTransform.localPosition = Vector3.zero;

                NotifyMovedWithDelay();
                return;
            }
            else
            {
                int price = draggedGear.gearData.price;

                if (GoldManager.Instance.currentGold >= price)
                {
                    GoldManager.Instance.SpendGold(price);
                    draggedGear.isPurchased = true;
                    draggedGear.HidePriceText();

                    currentSlot = targetSlot;
                    targetSlot.SetGear(gameObject);
                    rectTransform.SetParent(targetSlot.transform);
                    rectTransform.localPosition = Vector3.zero;

                    NotifyMovedWithDelay();
                    return;
                }
            }
        }

        ReturnToOriginalSlot();
    }

    private void ReturnToOriginalSlot()
    {
        rectTransform.position = originalPosition;

        if (currentSlot != null)
        {
            rectTransform.SetParent(currentSlot.transform);
            currentSlot.SetGear(gameObject);
            NotifyMovedWithDelay();
        }
    }

    private void NotifyMovedWithDelay()
    {
        StartCoroutine(DelayedNotify());
    }

    private System.Collections.IEnumerator DelayedNotify()
    {
        yield return null;// 1 frame bekle
        OnAnyGearMoved?.Invoke();
    }
    private Slot GetSlotUnderFinger(PointerEventData eventData)
    {
        foreach (var hovered in eventData.hovered)
        {
            Slot slot = hovered.GetComponent<Slot>();
            if (slot != null && slot!=currentSlot)
                return slot; // Altındaki ilk slotu döndür
        }
        return null; // Eğer slot yoksa null
    }

    private SellZone GetSellZoneUnderFinger(PointerEventData eventData)
    {
        foreach (var hovered in eventData.hovered)
        {
            SellZone sellZone = hovered.GetComponent<SellZone>();
            if (sellZone != null)
                return sellZone;
        }

        return null;
    }

}
