using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelButtonUI : MonoBehaviour
{
    [SerializeField] private TMP_Text levelNameText;
    [SerializeField] private TMP_Text rewardText;
    [SerializeField] private Button button;
    [SerializeField] private GameObject lockObject;
    public Image buttonBackground;

    private int levelIndex;

    public void Setup(int index)
    {
        levelIndex = index;

        RuntimeLevelData data = LevelGenerator.Generate(index);
        bool unlocked = LevelProgressManager.Instance.IsLevelUnlocked(index);

        levelNameText.text = data.levelName;
        rewardText.text = "Elmas: " + (data.baseDiamondReward + data.bonusDiamondReward);

        button.onClick.RemoveAllListeners();
        button.interactable = unlocked;
        lockObject.SetActive(!unlocked);

        if (unlocked)
        {
            button.onClick.AddListener(OnClicked);
        }
    }
    public void SetBackground(Sprite sprite)
    {
        if (buttonBackground != null && sprite != null)
        {
            buttonBackground.sprite = sprite;
        }
    }

    private void OnClicked()
    {
        LevelProgressManager.Instance.SelectLevel(levelIndex);
        GameManagerSingleton.Instance.LoadSceneWithLoading("GameplayScene");
    }
}