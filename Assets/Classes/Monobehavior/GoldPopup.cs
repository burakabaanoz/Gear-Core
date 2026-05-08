using UnityEngine;
using TMPro;
using DG.Tweening;

public class GoldPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Sequence seq;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Setup(int amount)
    {
        text.text = "+" + amount.ToString();

        rectTransform.localScale = Vector3.zero;
        canvasGroup.alpha = 1f;

        PlayAnimation();
    }

    private void PlayAnimation()
    {
        float startY = rectTransform.anchoredPosition.y;

        seq?.Kill();

        seq = DOTween.Sequence()
            .SetLink(gameObject);

        seq.Append(rectTransform.DOScale(1f, 0.2f).SetEase(Ease.OutBack));

        seq.Join(
            rectTransform.DOAnchorPosY(startY + 80f, 0.8f)
                .SetEase(Ease.OutQuad)
        );

        seq.Join(
            canvasGroup.DOFade(0f, 0.8f)
                .SetEase(Ease.Linear)
        );

        seq.OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }

    private void OnDestroy()
    {
        seq?.Kill();
    }
}