using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMainMenuButton : MonoBehaviour
{
    public void GoBack()
    {
        AudioManager.Instance.PlayClick();
        GameManagerSingleton.Instance.LoadSceneWithLoading("MainMenuScene");
    }
}