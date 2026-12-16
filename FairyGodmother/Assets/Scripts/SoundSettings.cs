using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSettings : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider sliderVolumeCtrl;

    public static float volumeLevel = 1.0f;

    void Start()
    {
        sliderVolumeCtrl.value = volumeLevel;
        SetLevel(volumeLevel);
    }

    public void SetLevel(float sliderValue)
    {
        sliderValue = Mathf.Max(sliderValue, 0.0001f);

        mixer.SetFloat("MusicVolume", Mathf.Log10(sliderValue) * 20);

        volumeLevel = sliderValue;
    }
}