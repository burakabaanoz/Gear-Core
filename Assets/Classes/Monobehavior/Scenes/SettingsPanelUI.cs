using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panel;

    [Header("Audio UI")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle muteToggle;
    [SerializeField] private Image muteImage;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    private bool isInitializing = false;

    private void Start()
    {
        isInitializing = true;
        bool isMuted = AudioManager.Instance.isMuted;

        muteToggle.isOn = isMuted;
        UpdateMuteVisual(isMuted);
        if (AudioManager.Instance != null)
        {
            volumeSlider.value = AudioManager.Instance.masterVolume;
            muteToggle.isOn = AudioManager.Instance.isMuted;
        }

        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        muteToggle.onValueChanged.AddListener(OnMuteChanged);

        isInitializing = false;
    }

    public void OpenPanel()
    {
        panel.SetActive(true);
    }

    public void ClosePanel()
    {
        panel.SetActive(false);
    }

    public void TogglePanel()
    {
        panel.SetActive(!panel.activeSelf);
    }

    public void OnVolumeChanged(float value)
    {
        if (isInitializing) return;

        AudioManager.Instance?.SetVolume(value);
    }

    public void OnMuteChanged(bool isMuted)
    {
        AudioManager.Instance?.SetMute(isMuted);

        UpdateMuteVisual(isMuted);
    }
    private void UpdateMuteVisual(bool isMuted)
    {
        if (muteImage == null) return;

        muteImage.sprite = isMuted ? soundOffSprite : soundOnSprite;
    }
}