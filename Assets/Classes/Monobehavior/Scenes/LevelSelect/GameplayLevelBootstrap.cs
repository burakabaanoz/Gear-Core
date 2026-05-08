using UnityEngine;
using TMPro;

public class GameplayLevelBootstrap : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private TMP_Text levelNameText;

    public static RuntimeLevelData CurrentLevelData { get; private set; }

    private void Start()
    {
        int selectedLevel = 1;

        if (LevelProgressManager.Instance != null)
            selectedLevel = LevelProgressManager.Instance.SelectedLevel;

        CurrentLevelData = LevelGenerator.Generate(selectedLevel);

        ApplyLevelData();
    }

    private void ApplyLevelData()
    {
        if (gameManager != null)
        {
            gameManager.currentWave = 0;
            gameManager.maxWaves = CurrentLevelData.waveCount;
        }

        if (enemySpawner != null)
        {
            enemySpawner.enemiesPerWave = Mathf.RoundToInt(5 * CurrentLevelData.enemyCountMultiplier);
            enemySpawner.spawnInterval = Mathf.Clamp(1.5f / CurrentLevelData.spawnSpeedMultiplier, 0.35f, 1.5f);
        }

        if (levelNameText != null)
        {
            levelNameText.text = CurrentLevelData.levelName;
        }
    }
}