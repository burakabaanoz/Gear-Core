using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class Gear : MonoBehaviour
{
    private float currentRotation = 0f;
    private bool isRotating = false;
    private Tween cooldownTween;
    public GearData gearData;
    private GearBehavior behavior;
    public bool isPurchased;
    [Header("Cooldown UI Tween")]
    public float cooldownTweenDuration = 0.2f;
    public Ease cooldownEase = Ease.OutQuad;
    [Header("Visual References")]
    [SerializeField] private RectTransform rotatingVisual;
    [SerializeField] private Image gearImage;
    [SerializeField] private Image gearPanelImage;

    [Header("Info UI")]
    [SerializeField] private TMP_Text cooldownText;
    
    [Header("Charge System")]
    [Range(0f, 1f)]
    public float charge = 0f;
    public Image cooldownBg;
    public Image cooldownImage;

    public float chargePerStep = 0.33f;
    public float cooldownTime;
    private Tween pulseTween;
    private Tween colorTween;

    private Color originalColor;
    [Header("Shop UI")]
    [SerializeField] private TMP_Text priceText;

    public void BindPriceText(TMP_Text text)
    {
        priceText = text;
    }

    public void HidePriceText()
    {
        if (priceText != null)
            priceText.text = "";
    }
    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnWaveEnded += HandleWaveEnded;
            GameManager.Instance.OnWaveStarted += HandleWaveStarted;
        }
        chargePerStep = gearData.chargePerStep;
        gearData.ApplyToRenderer(gearImage);
        originalColor = gearImage.color;

        if (gearData.behaviorPrefab != null)
        {
            cooldownBg.sprite = gearData.cooldownIcon;
            cooldownImage.sprite = gearData.cooldownIcon;
            behavior = Instantiate(gearData.behaviorPrefab, transform);
            behavior.Initialize(this);
        }
        UpdateCooldownText();
    }

    public void RotateStep(float multiplier)
    {
        if (!isRotating)
            StartCoroutine(RotateByStep(multiplier));
    }

    private IEnumerator RotateByStep(float multiplier)
    {
        
        isRotating = true;

        float startRotation = currentRotation;
        float endRotation = (currentRotation - 22.5f) % 360f;

        float duration = 0.2f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float angle = Mathf.LerpAngle(startRotation, endRotation, t);
            rotatingVisual.localEulerAngles = new Vector3(0f, 0f, angle);

            yield return null;
        }

        rotatingVisual.localEulerAngles = new Vector3(0f, 0f, endRotation);
        currentRotation = endRotation;
        isRotating = false;

        if (gearData.isGameStarted)
        {
            OnRotationCompleted(multiplier);
        }
    }

    //  YENÝ MERKEZ
    private void OnRotationCompleted(float multiplier)
    {
        if (!gearData.useChargeSystem)
        {
            ExecuteBehavior();
            return;
        }


        charge += chargePerStep * multiplier;
        UpdateCooldownUI();
        while (charge >= 1f)
        {
            charge -= 1f;

            cooldownTween?.Kill();
            cooldownImage.fillAmount = 1f;

            cooldownImage
                .DOFillAmount(0f, cooldownTweenDuration * 0.6f)
                .SetEase(Ease.InOutQuad);
            UpdateCooldownUI();
            

            ExecuteBehavior();
        }

    }

    private void LateUpdate()
    {
        if (cooldownImage == null) return;

        Quaternion parentRotation = transform.parent.rotation;
        Quaternion inverse = Quaternion.Inverse(parentRotation);
        cooldownImage.rectTransform.rotation = inverse;
        cooldownBg.rectTransform.rotation = inverse;
        
    }

    public void ExecuteBehavior()
    {
        if(behavior == null) return;
        PlayTriggerFeedback();
        behavior?.Execute(this);
        
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnWaveEnded -= HandleWaveEnded;
            GameManager.Instance.OnWaveStarted -= HandleWaveStarted;
        }
        cooldownTween?.Kill();
        pulseTween?.Kill();
        colorTween?.Kill();
    }

    void HandleWaveStarted()
    {
        charge = 0f;
        gearData.isGameStarted = true;
        UpdateCooldownUI();
    }

    void HandleWaveEnded()
    {
        charge = 0f;
        gearData.isGameStarted = false;
        UpdateCooldownUI();
    }

    private void UpdateCooldownUI()
    {
        if (cooldownImage == null)
            return;

        float target = Mathf.Clamp01(charge);

        // Önce eski tween'i öldür
        cooldownTween?.Kill();

        cooldownTween = cooldownImage
            .DOFillAmount(target, cooldownTweenDuration)
            .SetEase(cooldownEase);
    }
    public void Init(GearData data)
    {
        gearData = data;

        // Görseli uygula
        gearData.ApplyToRenderer(gearImage);

        // Behavior prefab varsa instantiate et
        if (gearData.behaviorPrefab != null)
        {
            if (cooldownBg != null) cooldownBg.sprite = gearData.cooldownIcon;
            if (cooldownImage != null) cooldownImage.sprite = gearData.cooldownIcon;

            if (behavior != null) Destroy(behavior.gameObject); // varsa eskiyi temizle
            behavior = Instantiate(gearData.behaviorPrefab, transform);
            behavior.Initialize(this);
        }

        // Cooldown ve charge sýfýrla
        charge = 0f;
        UpdateCooldownUI();
        UpdateCooldownText();

    }

    [Header("Gem Socket")]
    [SerializeField] private GemData socketedGem;
    [SerializeField] private Image gemIcon;

    public GemData SocketedGem => socketedGem;
    public bool HasGem => socketedGem != null;

    public bool CanAcceptGem()
    {
        return socketedGem == null && gearData.canApplyGem;
    }

    public bool TrySocketGem(GemData gemData)
    {
        if (gemData == null) return false;
        if (socketedGem != null) return false;

        if (gearData.canApplyBlueGem == false && gemData.stunInfuseSpawnedAllies == true) return false;
        socketedGem = gemData;

        if (gemIcon != null)
        {
            AudioManager.Instance.PlayGemApplied();
            gemIcon.sprite = gemData.gemSprite;
            gemIcon.gameObject.SetActive(true);
        }

        return true;
    }

    public float GetApproxCooldownSeconds()
    {
        // MainGear toplam döngüsü 4 saniye
        // Dört yönden sýrayla tetikleme olduðu için yaklaþýk her yön arasý 1 saniye
        float baseTriggerInterval = 1f;

        if (!gearData.useChargeSystem)
            return baseTriggerInterval;

        if (chargePerStep <= 0f)
            return baseTriggerInterval;

        return baseTriggerInterval / chargePerStep;
    }

    public void UpdateCooldownText()
    {
        if (cooldownText == null)
            return;

        bool shouldShow = gearData != null && gearData.useChargeSystem != false;

        cooldownText.gameObject.SetActive(shouldShow);
        gearPanelImage.gameObject.SetActive(shouldShow);
        
        if (!shouldShow)
            return;

        float seconds = GetApproxCooldownSeconds();
        cooldownText.text = seconds.ToString("0.0") + "s";
    }

    public void SetProductionText(bool show, string text)
    {

        if (cooldownText != null)
            cooldownText.text = text;
    }
    public void PlayTriggerFeedback()
    {
        if (gearImage == null)
            return;

        pulseTween?.Kill();
        colorTween?.Kill();

        // SCALE PULSE
        pulseTween = transform
            .DOScale(transform.localScale * 1.15f, 0.08f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                transform.DOScale(2f, 0.12f).SetEase(Ease.OutBack);
            })
            .SetLink(gameObject);

        // COLOR FLASH (hafif sarý glow)
        Color flashColor;
        ColorUtility.TryParseHtmlString("#FFF176", out flashColor);

        colorTween = gearImage
            .DOColor(flashColor, 0.08f)
            .OnComplete(() =>
            {
                gearImage.DOColor(originalColor, 0.15f);
            })
            .SetLink(gameObject);
    }
}
