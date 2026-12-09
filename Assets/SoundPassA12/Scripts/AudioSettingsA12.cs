using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsA12 : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    void Start()
    {
        // RK2: volume is stored in save.json (SaveManager)
        float music = SaveManager.Instance.data.musicVolume;
        float sfx = SaveManager.Instance.data.soundVolume;

        ApplyVolume("MusicVolume", music);
        ApplyVolume("SFXVolume", sfx);

        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(music);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }
        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfx);
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);
        }
    }

    void ApplyVolume(string parameter, float value)
    {
        if (mixer == null) return;
        float safeValue = Mathf.Clamp(value, 0.0001f, 1f);
        float decibels = Mathf.Log10(safeValue) * 20f;
        mixer.SetFloat(parameter, decibels);
    }

    public void SetMusicVolume(float value)
    {
        ApplyVolume("MusicVolume", value);
        SaveManager.Instance.SaveSettings(
            value, SaveManager.Instance.data.soundVolume);
    }

    public void SetSfxVolume(float value)
    {
        ApplyVolume("SFXVolume", value);
        SaveManager.Instance.SaveSettings(
            SaveManager.Instance.data.musicVolume, value);
    }

    void OnDestroy()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);
    }
}
