using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManagerSingleton : MonoBehaviour
{
    public static GameManagerSingleton Instance { get; private set; }

    private CanvasGroup fadeCanvas;
    [SerializeField] private float fadeSpeed = 2f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegisterFadeCanvas(CanvasGroup canvas)
    {
        fadeCanvas = canvas;
    }

    public void UnregisterFadeCanvas(CanvasGroup canvas)
    {
        if (fadeCanvas == canvas)
            fadeCanvas = null;
    }

    public void StartGame()
    {
        LoadSceneWithLoading("LevelSelectScene");
    }
    public void LoadSceneWithLoading(string targetSceneName)
    {
        LoadingManager.TargetSceneName = targetSceneName;
        StartCoroutine(FadeAndLoad("LoadingScene"));
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        if (fadeCanvas != null)
        {
            float t = 0f;
            while (t < 1f)
            {
                fadeCanvas.alpha = 1-t;
                t += Time.deltaTime * fadeSpeed;
                yield return null;
            }

            fadeCanvas.alpha = 0f;
        }

        SceneManager.LoadScene(sceneName);
    }
}