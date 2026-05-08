using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ResultsScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text diamondsText;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text levelText;

    private bool rewardGiven = false;

    private void Awake()
    {
        panel.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnAllWavesEnded += ShowResults;
            GameManager.Instance.OnGameOver += ShowResults;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnAllWavesEnded -= ShowResults;
            GameManager.Instance.OnGameOver -= ShowResults;
        }
    }

    private void ShowResults()
    {
        if (panel.activeSelf) return;

        panel.SetActive(true);

        int selectedLevel = 1;
        if (LevelProgressManager.Instance != null)
            selectedLevel = LevelProgressManager.Instance.SelectedLevel;

        RuntimeLevelData levelData = LevelGenerator.Generate(selectedLevel);

        if (levelText != null)
            levelText.text = levelData.levelName;

        if (GameManager.Instance.currentWave >= GameManager.Instance.maxWaves)
        {
            titleText.text = "KAZANDIN!";

            if (!rewardGiven)
            {
                int reward = levelData.baseDiamondReward + levelData.bonusDiamondReward;
                PlayerDataManager.Instance.AddDiamonds(reward);
                LevelProgressManager.Instance.CompleteLevel(selectedLevel);

                diamondsText.text = "Kazanýlan Elmas: " + reward;
                rewardGiven = true;
            }
        }
        else
        {
            titleText.text = "KAYBETTÝN!";
            diamondsText.text = "Bu bölüm geçilemedi.";
        }
    }

    public void OnRetryButton()
    {
        GameManagerSingleton.Instance.LoadSceneWithLoading("GameplayScene");
    }

    public void OnMainMenuButton()
    {
        GameManagerSingleton.Instance.LoadSceneWithLoading("MainMenuScene");
    }

    public void OnLevelSelectButton()
    {
        GameManagerSingleton.Instance.LoadSceneWithLoading("LevelSelectScene");
    }
}