using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class LoadingManager : MonoBehaviour
{
    public static string TargetSceneName;

    private string[] tips = new string[]
{
    "Farklý gem kombinasyonlarý ally’larýný güçlendirir.",
    "Daha hýzlý spawn için gear yerleþimini iyi planla.",
    "Bazý gemler sadece belirli gear türlerinde çalýþýr.",
    "Zor bölümlerde savunma kadar zamanlama da önemlidir.",
    "Ayný ally’lardan fazla üretmek her zaman en iyi strateji deðildir.",
    "Gem’leri doðru gear’a takmak savaþýn kaderini deðiþtirir.",
    "Düþman sayýsý arttýkça alan kontrolü daha önemli olur.",
    "Yeni bölümlerde farklý stratejiler denemekten çekinme.",
    "Daha güçlü ally’lar için upgrade’leri ihmal etme.",
    "Zamanýnda yapýlan summon, savaþý kazanmanýn anahtarýdýr."
};

    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private float minimumLoadingTime = 0.75f;
    [SerializeField] private TMP_Text tipText;

    [Header("Spinner")]
    [SerializeField] private RectTransform spinner;
    [SerializeField] private float spinDuration = 0.2f;
    [SerializeField] private float waitBetweenSpins = 0.35f;

    private Sequence spinnerSequence;

    private void Start()
    {
        StartCoroutine(LoadTargetScene());

        if (spinner != null)
            StartSpinnerLoop();

        if (tipText != null)
        {
            int randomIndex = Random.Range(0, tips.Length);
            tipText.text = "Ýpucu: " + tips[randomIndex];
        }
    }

    private void StartSpinnerLoop()
    {
        spinnerSequence?.Kill();

        spinner.localRotation = Quaternion.identity;

        spinnerSequence = DOTween.Sequence();

        spinnerSequence.AppendCallback(() =>
        {
            spinner.localRotation = Quaternion.identity;
        });

        spinnerSequence.Append(
            spinner.DOLocalRotate(new Vector3(0, 0, -360f), spinDuration, RotateMode.FastBeyond360)
                   .SetEase(Ease.OutBack)
        );

        spinnerSequence.AppendInterval(waitBetweenSpins);

        spinnerSequence.SetLoops(-1, LoopType.Restart);
        spinnerSequence.SetLink(gameObject);
    }

    private IEnumerator LoadTargetScene()
    {
        if (string.IsNullOrEmpty(TargetSceneName))
        {
            Debug.LogError("TargetSceneName boþ!");
            yield break;
        }

        float timer = 0f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(TargetSceneName);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            if (progressBar != null)
                progressBar.value = progress;

            if (loadingText != null)
                loadingText.text = "Yükleniyor... %" + Mathf.RoundToInt(progress * 100f);

            if (operation.progress >= 0.9f && timer >= minimumLoadingTime)
            {
                if (progressBar != null)
                    progressBar.value = 1f;

                if (loadingText != null)
                    loadingText.text = "Yükleniyor... %100";

                yield return new WaitForSeconds(0.1f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    private void OnDestroy()
    {
        spinnerSequence?.Kill();
    }
}