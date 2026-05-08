using UnityEngine;

public class LevelSelectUI : MonoBehaviour
{
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject levelButtonPrefab;
    [SerializeField] private int totalLevelCount = 50;
    [SerializeField] private LevelSwipeScroll levelSwipeScroll;
    [Header("Level Backgrounds")]
    [SerializeField] private Sprite[] levelBackgrounds;

    private void Start()
    {
        BuildLevels();

        levelSwipeScroll.RefreshItems();

        int targetLevel = 1;

        if (LevelProgressManager.Instance != null)
            targetLevel = LevelProgressManager.Instance.SelectedLevel;

        levelSwipeScroll.SetIndexFromLevelNumber(targetLevel);
    }

    private void BuildLevels()
    {
        for (int i = 1; i <= totalLevelCount; i++)
        {
            GameObject obj = Instantiate(levelButtonPrefab, contentParent);
            LevelButtonUI buttonUI = obj.GetComponent<LevelButtonUI>();

            if (buttonUI != null && levelBackgrounds != null && levelBackgrounds.Length > 0)
            {
                int bgIndex = (i - 1) % levelBackgrounds.Length;
                buttonUI.SetBackground(levelBackgrounds[bgIndex]);
            }

            buttonUI.Setup(i);
        }
    }
}