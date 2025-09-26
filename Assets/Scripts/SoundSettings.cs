using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SoundSettings : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Image soundIcon;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;
    [SerializeField] private AudioMixer masterMixer;
    [SerializeField] private Button muteButton;

    private const string VolumeKey = "SavedMasterVolume";
    private const string LastVolumeKey = "LastMasterVolume";
    private const string IsMutedKey = "IsMuted";

    private bool isMuted = false;
    private float lastVolume = 100f;

    private void Start()
    {
       
        if (volumeSlider == null || soundIcon == null || masterMixer == null || muteButton == null)
        {
            enabled = false;
            return;
        }

        
        volumeSlider.onValueChanged.AddListener(SetVolume);
        muteButton.onClick.AddListener(ToggleMute);

        
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 100f);
        lastVolume = PlayerPrefs.GetFloat(LastVolumeKey, savedVolume);
        isMuted = PlayerPrefs.GetInt(IsMutedKey, 0) == 1;

        float initial = isMuted ? 0f : savedVolume;
        volumeSlider.SetValueWithoutNotify(initial); 
        SetVolume(initial);

        
        float tmp;
        if (!masterMixer.GetFloat("MasterVolume", out tmp))
        {
            Debug.LogWarning("[SoundSettings] AudioMixer does not have an exposed parameter named 'MasterVolume'. Make sure you exposed a parameter with that exact name.");
        }

        Debug.Log($"[SoundSettings] Initialized. savedVolume={savedVolume}, lastVolume={lastVolume}, isMuted={isMuted}");
    }

    private void SetVolume(float value)
    {
        
        PlayerPrefs.SetFloat(VolumeKey, value);

       
        if (value <= 0f)
        {
            masterMixer.SetFloat("MasterVolume", -80f); 
            isMuted = true;
        }
        else
        {
            float linear = Mathf.Clamp(value / 100f, 0.0001f, 1f);
            float dB = Mathf.Log10(linear) * 20f;
            masterMixer.SetFloat("MasterVolume", dB);
            isMuted = false;
        }

        UpdateIcon(value);

       
        PlayerPrefs.SetInt(IsMutedKey, isMuted ? 1 : 0);
        PlayerPrefs.SetFloat(LastVolumeKey, lastVolume);

        Debug.Log($"[SoundSettings] SetVolume called. value={value}, isMuted={isMuted}");
    }

    private void UpdateIcon(float value)
    {
        if (soundOnSprite == null || soundOffSprite == null) return;
        soundIcon.sprite = (value <= 0f) ? soundOffSprite : soundOnSprite;
    }

    private void ToggleMute()
    {
        if (isMuted)
        {
            
            float toRestore = (lastVolume <= 0f) ? PlayerPrefs.GetFloat(LastVolumeKey, 100f) : lastVolume;
            if (toRestore <= 0f) toRestore = 100f; 
            Debug.Log($"[SoundSettings] Unmuting. Restoring to {toRestore}");
            volumeSlider.value = toRestore; 
        }
        else
        {
            
            if (lastVolume <= 0f) lastVolume = PlayerPrefs.GetFloat(LastVolumeKey, 100f);
            PlayerPrefs.SetFloat(LastVolumeKey, lastVolume);
            Debug.Log($"[SoundSettings] Muting. Saving lastVolume={lastVolume}");
            volumeSlider.value = 0f; 
        }
    }

    private void OnDestroy()
    {
        
        if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(SetVolume);
        if (muteButton != null) muteButton.onClick.RemoveListener(ToggleMute);
    }
}
