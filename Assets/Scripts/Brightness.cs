using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class BrightnessSettings : MonoBehaviour
{
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private Volume globalVolume;

    private ColorAdjustments colorAdjustments;

    private void Start()
    {
        // Try to get ColorAdjustments from the Volume profile
        if (globalVolume.profile.TryGet(out colorAdjustments))
        {
            // Load saved brightness, default 0
            float savedBrightness = PlayerPrefs.GetFloat("SavedBrightness", 0f);
            SetBrightness(savedBrightness);

            // Hook slider to brightness control
            brightnessSlider.onValueChanged.AddListener(SetBrightness);

            // Initialize slider display
            brightnessSlider.SetValueWithoutNotify(savedBrightness);
        }
        else
        {
            Debug.LogError("Color Adjustments not found in Global Volume profile!");
        }
    }

    private void SetBrightness(float value)
    {
        // Apply post exposure (EV units)
        colorAdjustments.postExposure.value = value;

        // Save setting
        PlayerPrefs.SetFloat("SavedBrightness", value);
    }
}
