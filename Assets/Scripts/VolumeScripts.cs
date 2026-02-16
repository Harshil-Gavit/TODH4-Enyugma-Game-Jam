using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class VolumeSettings : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private AudioMixer myMixer;
    [SerializeField] private Slider volumeSlider;

    [Header("Keys")]
    private const string MIXER_VOLUME = "MasterVolume"; // Must match your Exposed Parameter name
    private const string PREF_VOLUME = "VolumeSave"; // Key for saving data

    private void Start()
    {
        // 1. Load saved volume or default to 1 (100%)
        float savedVolume = PlayerPrefs.GetFloat(PREF_VOLUME, 1f);
        
        // 2. Update the slider visual position
        volumeSlider.value = savedVolume;
        
        // 3. Apply the volume to the mixer immediately
        SetVolume(savedVolume);
    }

    public void SetVolume(float sliderValue)
    {
        // Logarithmic conversion (0-1 slider to -80db to 0db)
        float dbValue = Mathf.Log10(sliderValue) * 20;

        // Apply to Mixer
        myMixer.SetFloat(MIXER_VOLUME, dbValue);
        
        // Save the value for next time
        PlayerPrefs.SetFloat(PREF_VOLUME, sliderValue);
        PlayerPrefs.Save();
    }
}