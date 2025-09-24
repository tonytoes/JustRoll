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
        // Basic reference checks
        if (volumeSlider == null || soundIcon == null || masterMixer == null || muteButton == null)
        {
            Debug.LogError("[SoundSettings] One or more references not assigned in the Inspector.");
            enabled = false;
            return;
        }

        // Hook up listeners
        volumeSlider.onValueChanged.AddListener(SetVolume);
        muteButton.onClick.AddListener(ToggleMute);

        // Load saved data
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 100f);
        lastVolume = PlayerPrefs.GetFloat(LastVolumeKey, savedVolume);
        isMuted = PlayerPrefs.GetInt(IsMutedKey, 0) == 1;

        // Initialize UI and audio
        float initial = isMuted ? 0f : savedVolume;
        volumeSlider.SetValueWithoutNotify(initial); // set visual without calling SetVolume twice
        SetVolume(initial);

        // check mixer parameter exists
        float tmp;
        if (!masterMixer.GetFloat("MasterVolume", out tmp))
        {
            Debug.LogWarning("[SoundSettings] AudioMixer does not have an exposed parameter named 'MasterVolume'. Make sure you exposed a parameter with that exact name.");
        }

        Debug.Log($"[SoundSettings] Initialized. savedVolume={savedVolume}, lastVolume={lastVolume}, isMuted={isMuted}");
    }

    private void SetVolume(float value)
    {
        // Save slider value (0..100 expected)
        PlayerPrefs.SetFloat(VolumeKey, value);

        // If slider value is exactly 0 -> mute (use -80 dB). Otherwise use logarithmic conversion.
        if (value <= 0f)
        {
            masterMixer.SetFloat("MasterVolume", -80f); // effectively silence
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

        // persist state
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
            // Unmute: restore lastVolume (ensure >0)
            float toRestore = (lastVolume <= 0f) ? PlayerPrefs.GetFloat(LastVolumeKey, 100f) : lastVolume;
            if (toRestore <= 0f) toRestore = 100f; // fallback
            Debug.Log($"[SoundSettings] Unmuting. Restoring to {toRestore}");
            volumeSlider.value = toRestore; // will trigger SetVolume via listener
        }
        else
        {
            // Mute: save current slider value then snap to 0
            lastVolume = volumeSlider.value;
            if (lastVolume <= 0f) lastVolume = PlayerPrefs.GetFloat(LastVolumeKey, 100f);
            PlayerPrefs.SetFloat(LastVolumeKey, lastVolume);
            Debug.Log($"[SoundSettings] Muting. Saving lastVolume={lastVolume}");
            volumeSlider.value = 0f; // will trigger SetVolume via listener
        }
    }

    private void OnDestroy()
    {
        // cleanup listeners
        if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(SetVolume);
        if (muteButton != null) muteButton.onClick.RemoveListener(ToggleMute);
    }
}
