using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using TMPro;

public class ProfileSettings : MonoBehaviour
{
    public TMP_InputField nameField;
    public TMP_Dropdown colorDropdown;
    public Toggle fullscreenToggle;
    public Toggle musicToggle;
    public Slider volumeSlider;
    public Slider sfxSlider;
    public AudioSource bgSound;
    public AudioMixer audioMixer;

    // RK2: all settings are read from and written to save.json
    // through SaveManager (no PlayerPrefs any more)
    ForestSaveData Data
    {
        get { return SaveManager.Instance.data; }
    }

    void Start()
    {
        if (nameField != null)
            nameField.SetTextWithoutNotify(Data.playerName);

        if (colorDropdown != null)
            colorDropdown.SetValueWithoutNotify(Data.playerColor);

        if (musicToggle != null)
            musicToggle.SetIsOnWithoutNotify(Data.musicOn);

        volumeSlider.SetValueWithoutNotify(Data.musicVolume);

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(Data.soundVolume);

        ApplyMusicVolume(Data.musicVolume);
        ApplySFXVolume(Data.soundVolume);
    }

    public void SaveName(string value)
    {
        SaveManager.Instance.SavePlayerName(value);
    }

    public void SaveColor(int index)
    {
        SaveManager.Instance.SavePlayerColor(index);
    }

    public void SetFullscreen(bool isOn)
    {
        // mobile game: always full screen, nothing to save
        Screen.fullScreen = isOn;
    }

    public void SetMusic(bool isOn)
    {
        SaveManager.Instance.SaveMusicOn(isOn);
        ApplyMusicVolume(volumeSlider.value);
    }

    public void SetVolume(float value)
    {
        ApplyMusicVolume(value);
        SaveManager.Instance.SaveSettings(value, Data.soundVolume);
    }

    public void SetSFXVolume(float value)
    {
        ApplySFXVolume(value);
        SaveManager.Instance.SaveSettings(Data.musicVolume, value);
    }

    void ApplyMusicVolume(float value)
    {
        bool musicOn = Data.musicOn;

        float db = 20f * Mathf.Log10(
            Mathf.Max(value, 0.0001f)
        );

        if (audioMixer != null)
            audioMixer.SetFloat(
                "MusicVolume", musicOn ? db : -80f
            );

        if (bgSound != null)
        {
            bgSound.volume = value;
            bgSound.mute = !musicOn;
        }
    }

    void ApplySFXVolume(float value)
    {
        float db = 20f * Mathf.Log10(
            Mathf.Max(value, 0.0001f)
        );

        if (audioMixer != null)
            audioMixer.SetFloat("SFXVolume", db);
    }

    public void ResetAll()
    {
        SaveManager.Instance.ResetProfile();
        SceneManager.LoadScene("Main menu");
    }
}