using UnityEngine;
using UnityEngine.UI;

public class GemPickup : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private GemData gemData;

    public GemData GemData => gemData;

    public void Initialize(GemData data)
    {
        gemData = data;

        if (icon != null && gemData != null)
            icon.sprite = gemData.gemSprite;
    }
}