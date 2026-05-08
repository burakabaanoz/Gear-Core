using UnityEngine;

public class SlidePanelUI : MonoBehaviour
{
    [Header("Panel Settings")]
    public RectTransform panel;
    public float slideSpeed = 800f;

    public Vector2 hiddenPos = new Vector2(1476f, 0);
    private Vector2 visiblePos;

    private bool isOpen = false;

    void Start()
    {
        visiblePos = Vector2.zero;

        panel.anchoredPosition = hiddenPos;
    }

    void Update()
    {
        Vector2 target = isOpen ? visiblePos : hiddenPos;

        panel.anchoredPosition = Vector2.MoveTowards(
            panel.anchoredPosition,
            target,
            slideSpeed * Time.deltaTime
        );
    }

    public void OpenPanel()
    {
        isOpen = true;
    }

    public void ClosePanel()
    {
        isOpen = false;
    }

    public void TogglePanel()
    {
        isOpen = !isOpen;
    }
}