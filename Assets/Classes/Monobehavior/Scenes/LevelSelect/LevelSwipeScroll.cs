using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelSwipeScroll : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [Header("References")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform content;
    [SerializeField] private RectTransform viewport;

    [Header("Settings")]
    [SerializeField] private float swipeThreshold = 80f;
    [SerializeField] private float snapSpeed = 12f;

    private readonly List<RectTransform> items = new List<RectTransform>();

    private Vector2 dragStartPosition;
    private Coroutine snapCoroutine;

    private int currentIndex = 0;

    private const string LastViewedLevelIndexKey = "LAST_VIEWED_LEVEL_INDEX";
    private const string HighestUnlockedLevelKey = "HIGHEST_UNLOCKED_LEVEL";

    public int CurrentIndex => currentIndex;

    private void Start()
    {
        CollectItems();

        int savedIndex = PlayerPrefs.GetInt(HighestUnlockedLevelKey, 0);
        currentIndex = Mathf.Clamp(savedIndex-1, 0, items.Count - 1);

        JumpToIndex(currentIndex);
    }

    private void CollectItems()
    {
        items.Clear();

        for (int i = 0; i < content.childCount; i++)
        {
            RectTransform child = content.GetChild(i) as RectTransform;
            if (child != null)
                items.Add(child);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        dragStartPosition = eventData.position;

        if (snapCoroutine != null)
            StopCoroutine(snapCoroutine);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Vector2 dragEndPosition = eventData.position;
        float deltaX = dragEndPosition.x - dragStartPosition.x;

        if (Mathf.Abs(deltaX) >= swipeThreshold)
        {
            if (deltaX < 0f)
                GoNext();
            else
                GoPrevious();
        }
        else
        {
            SnapToIndex(currentIndex);
        }
    }

    public void GoNext()
    {
        if (items.Count == 0) return;

        currentIndex = Mathf.Min(currentIndex + 1, items.Count - 1);
        SaveCurrentIndex();
        SnapToIndex(currentIndex);
    }

    public void GoPrevious()
    {
        if (items.Count == 0) return;

        currentIndex = Mathf.Max(currentIndex - 1, 0);
        SaveCurrentIndex();
        SnapToIndex(currentIndex);
    }

    public void SetIndexFromLevelNumber(int levelNumber)
    {
        int index = Mathf.Max(levelNumber - 1, 0);
        index = Mathf.Clamp(index, 0, items.Count - 1);

        currentIndex = index;
        SaveCurrentIndex();
        JumpToIndex(currentIndex);
    }

    public void RefreshItems()
    {
        CollectItems();

        currentIndex = Mathf.Clamp(currentIndex, 0, items.Count - 1);
        JumpToIndex(currentIndex);
    }

    private void SnapToIndex(int index)
    {
        if (items.Count == 0) return;

        index = Mathf.Clamp(index, 0, items.Count - 1);

        if (snapCoroutine != null)
            StopCoroutine(snapCoroutine);

        snapCoroutine = StartCoroutine(SmoothMoveTo(items[index]));
    }

    private void JumpToIndex(int index)
    {
        if (items.Count == 0) return;

        index = Mathf.Clamp(index, 0, items.Count - 1);

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);

        content.anchoredPosition = GetTargetPosition(items[index]);
    }

    private IEnumerator SmoothMoveTo(RectTransform target)
    {
        Vector2 targetPos = GetTargetPosition(target);

        while (Vector2.Distance(content.anchoredPosition, targetPos) > 0.1f)
        {
            content.anchoredPosition = Vector2.Lerp(
                content.anchoredPosition,
                targetPos,
                Time.unscaledDeltaTime * snapSpeed
            );

            yield return null;
        }

        content.anchoredPosition = targetPos;
    }

    private Vector2 GetTargetPosition(RectTransform target)
    {
        Vector2 contentPos = content.anchoredPosition;

        float viewportCenterX = viewport.rect.width * 0.5f;
        float itemCenterX = target.anchoredPosition.x + (target.rect.width * 0.5f);

        float targetX = -(itemCenterX - viewportCenterX);

        return new Vector2(targetX, contentPos.y);
    }

    private void SaveCurrentIndex()
    {
        PlayerPrefs.SetInt(LastViewedLevelIndexKey, currentIndex);
        PlayerPrefs.Save();
    }
}