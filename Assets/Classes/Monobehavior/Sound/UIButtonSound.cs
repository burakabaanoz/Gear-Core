using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonSound : MonoBehaviour
{
   

    public void PlayClick()
    {
        AudioManager.Instance?.PlayClick();
    }

    public void PlayGearRotate()
    {
        AudioManager.Instance?.PlayGearRotate();
    }
}