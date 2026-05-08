using UnityEngine;

public class PausePanelUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panel;

    private bool isPaused = false;

    private void Start()
    {
        if (panel != null)
            panel.SetActive(false);

        Time.timeScale = 1f;
    }

    private void Update()
    {
        
    }

    public void TogglePanel()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        if (panel != null)
            panel.SetActive(true);

        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        if (panel != null)
            panel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (panel != null)
            panel.SetActive(false);

        GameManagerSingleton.Instance.LoadSceneWithLoading("GameplayScene");
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (panel != null)
            panel.SetActive(false);

        GameManagerSingleton.Instance.LoadSceneWithLoading("MainMenuScene");
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}