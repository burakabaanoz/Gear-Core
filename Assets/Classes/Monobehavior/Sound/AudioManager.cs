using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    private AudioSource audioSource;
    [Header("UI Sounds")]
    public AudioClip buttonClick;
    public AudioClip gearRotate;
    public AudioClip gemApplied;
    public AudioClip attackSound;
    public AudioClip mergeSound;
    public AudioClip fireballWhooshSound;
    [Header("VolumeSettings")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;
    public bool isMuted = false;


    private const string VolumeKey = "MASTER_VOLUME";
    private const string MuteKey = "MASTER_MUTE";
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();
        LoadAudioSettings();
    }

    public void PlayClick()
    {
        if (buttonClick == null || audioSource == null) return;

        audioSource.pitch = Random.Range(0.90f, 1.1f);
        audioSource.PlayOneShot(buttonClick, GetFinalVolume());
    }

    public void PlayGearRotate()
    {
        if (gearRotate == null || audioSource == null) return;

        audioSource.pitch = Random.Range(0.90f, 1.1f);
        audioSource.PlayOneShot(gearRotate, GetFinalVolume());
    }

    public void PlayGemApplied()
    {
        if (gemApplied == null || audioSource == null) return;
        audioSource.pitch = Random.Range(0.90f, 1.1f);
        audioSource.PlayOneShot(gemApplied, masterVolume);
    }

    public void PlayAttackSound()
    {
        if (attackSound == null || audioSource == null) return;
        audioSource.pitch = Random.Range(0.95f, 1.05f);
        audioSource.PlayOneShot(attackSound, masterVolume);
    }

    public void PlayMergeSound()
    {
        if (mergeSound == null || audioSource == null) return;
        audioSource.PlayOneShot(mergeSound, masterVolume);
    }
    public void PlayFireballWhooshSound()
    {
        if (fireballWhooshSound == null || audioSource == null) return;
        audioSource.PlayOneShot(fireballWhooshSound, masterVolume);
    }

    public void SetVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        SaveAudioSettings();
    }

    public void SetMute(bool value)
    {
        isMuted = value;
        SaveAudioSettings();
    }

    public float GetFinalVolume()
    {
        return isMuted ? 0f : masterVolume;
    }

    public void SaveAudioSettings()
    {
        PlayerPrefs.SetFloat(VolumeKey, masterVolume);
        PlayerPrefs.SetInt(MuteKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void LoadAudioSettings()
    {
        masterVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        isMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
    }
}
