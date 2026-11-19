
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ProfileSettings : MonoBehaviour
{
    public TMP_InputField nameField;
    public TMP_Dropdown colorDropdown;
    public Toggle fullscreenToggle;
    public Toggle musicToggle;
    public Slider volumeSlider;
    public AudioSource bgSound;

    void Start()
    {
        nameField.SetTextWithoutNotify(
            PlayerPrefs.GetString("PlayerName", "")
        );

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

        if (SaveManager.Instance != null)
        {
            volume = SaveManager.Instance.data.musicVolume;
        }

        volumeSlider.SetValueWithoutNotify(volume);

        Screen.fullScreen = fullscreenToggle.isOn;

        if (bgSound != null)
        {
            bgSound.volume = volume;
            bgSound.mute = !musicToggle.isOn;
        }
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
        if (bgSound != null)
            bgSound.mute = !isOn;

        PlayerPrefs.SetInt("Music", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetVolume(float value)
    {
        if (bgSound != null)
            bgSound.volume = value;

        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveSettings(
                value,
                SaveManager.Instance.data.soundVolume
            );
        }
    }

    public void ResetAll()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("Main menu");
    }
}
