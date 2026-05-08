using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class GemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private Vector3 originalPosition;
    private GemPickup gemPickup;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
        gemPickup = GetComponent<GemPickup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalPosition = rectTransform.position;

        rectTransform.SetParent(canvas.transform);
        rectTransform.SetAsLastSibling();
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        Gear targetGear = GetGearUnderPointer(eventData);

        if (targetGear != null && gemPickup != null && targetGear.CanAcceptGem())
        {
            bool success = targetGear.TrySocketGem(gemPickup.GemData);
            if (success)
            {
                GemRunManager.Instance?.ConsumeActiveGem(gemPickup);
                Destroy(gameObject);
                return;
            }
        }

        rectTransform.SetParent(originalParent);
        rectTransform.position = originalPosition;
    }

    private Gear GetGearUnderPointer(PointerEventData eventData)
    {
        foreach (var hovered in eventData.hovered)
        {
            Gear gear = hovered.GetComponent<Gear>();
            if (gear != null) return gear;

            gear = hovered.GetComponentInParent<Gear>();
            if (gear != null) return gear;
        }

        return null;
    }
}