using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private TMP_Text diamondTMP;
    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    private void Start()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.RegisterDiamondText(diamondTMP);

        if (GameManagerSingleton.Instance != null)
            GameManagerSingleton.Instance.RegisterFadeCanvas(fadeCanvas);

        if (startButton != null && GameManagerSingleton.Instance != null)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(GameManagerSingleton.Instance.StartGame);
        }

        if (quitButton != null && GameManagerSingleton.Instance != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(GameManagerSingleton.Instance.QuitGame);
        }
    }

    private void OnDestroy()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.UnregisterDiamondText(diamondTMP);

        if (GameManagerSingleton.Instance != null)
            GameManagerSingleton.Instance.UnregisterFadeCanvas(fadeCanvas);
    }
}