using UnityEngine;

public class LevelProgressManager : MonoBehaviour
{
    public static LevelProgressManager Instance;

    private const string HighestUnlockedLevelKey = "HIGHEST_UNLOCKED_LEVEL";
    private const string SelectedLevelKey = "SELECTED_LEVEL";

    public int HighestUnlockedLevel { get; private set; } = 1;
    public int SelectedLevel { get; private set; } = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    public void SelectLevel(int levelIndex)
    {
        if (levelIndex <= 0) return;
        if (levelIndex > HighestUnlockedLevel) return;

        SelectedLevel = levelIndex;
        Save();
    }

    public bool IsLevelUnlocked(int levelIndex)
    {
        return levelIndex <= HighestUnlockedLevel;
    }

    public void CompleteLevel(int levelIndex)
    {
        if (levelIndex >= HighestUnlockedLevel)
        {
            HighestUnlockedLevel = levelIndex + 1;
            Save();
        }
    }

    public void Load()
    {
        HighestUnlockedLevel = PlayerPrefs.GetInt(HighestUnlockedLevelKey, 1);
        SelectedLevel = PlayerPrefs.GetInt(SelectedLevelKey, 1);

        if (SelectedLevel > HighestUnlockedLevel)
            SelectedLevel = HighestUnlockedLevel;
    }

    public void Save()
    {
        PlayerPrefs.SetInt(HighestUnlockedLevelKey, HighestUnlockedLevel);
        PlayerPrefs.SetInt(SelectedLevelKey, SelectedLevel);
        PlayerPrefs.Save();
    }

    public void ResetLevelProgress()
    {
        HighestUnlockedLevel = 1;
        SelectedLevel = 1;
        Save();
    }
}