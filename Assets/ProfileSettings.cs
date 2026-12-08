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

    void Start()
    {
        if (nameField != null)
            nameField.SetTextWithoutNotify(
                PlayerPrefs.GetString("PlayerName", "")
            );

        if (colorDropdown != null)
            colorDropdown.SetValueWithoutNotify(
                PlayerPrefs.GetInt("PlayerColor", 0)
            );

        fullscreenToggle.SetIsOnWithoutNotify(
            PlayerPrefs.GetInt("Fullscreen", 1) == 1
        );

        musicToggle.SetIsOnWithoutNotify(
            PlayerPrefs.GetInt("Music", 1) == 1
        );

        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 1f);

        if (SaveManager.Instance != null)
        {
            volume = SaveManager.Instance.data.musicVolume;
            sfx = SaveManager.Instance.data.soundVolume;
        }

        volumeSlider.SetValueWithoutNotify(volume);

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(sfx);

        Screen.fullScreen = fullscreenToggle.isOn;

        ApplyMusicVolume(volume);
        ApplySFXVolume(sfx);
    }

    public void SaveName(string value)
    {
        PlayerPrefs.SetString("PlayerName", value);
        PlayerPrefs.Save();
    }

    public void SaveColor(int index)
    {
        PlayerPrefs.SetInt("PlayerColor", index);
        PlayerPrefs.Save();
    }

    public void SetFullscreen(bool isOn)
    {
        Screen.fullScreen = isOn;
        PlayerPrefs.SetInt("Fullscreen", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetMusic(bool isOn)
    {
        PlayerPrefs.SetInt("Music", isOn ? 1 : 0);
        PlayerPrefs.Save();

        ApplyMusicVolume(volumeSlider.value);
    }

    public void SetVolume(float value)
    {
        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();

        ApplyMusicVolume(value);

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveSettings(
                value,
                SaveManager.Instance.data.soundVolume
            );
        }
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat("SFXVolume", value);
        PlayerPrefs.Save();

        ApplySFXVolume(value);

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveSettings(
                SaveManager.Instance.data.musicVolume,
                value
            );
        }
    }

    void ApplyMusicVolume(float value)
    {
        bool musicOn = PlayerPrefs.GetInt("Music", 1) == 1;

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
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("Main menu");
    }
}