
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public GameObject settingsPanel;
    public AudioSource bgSound;
    public GameObject levelPanel;

    public void OpenLevels()
    {
        levelPanel.SetActive(true);
    }

    public void CloseLevels()
    {
        levelPanel.SetActive(false);
    }

    public void Play()
    {
        Time.timeScale = 1f;
        // RK2: old scene "Forest_Level1" is not in the build
        SceneFader.LoadScene("Forest_Level1_A11");
    }

    public void Settings()
    {
        settingsPanel.SetActive(true);
    }

    public void Back()
    {
        settingsPanel.SetActive(false);
    }

    public void OpenPanel(GameObject panel)
    {
        panel.SetActive(true);
    }

    public void ClosePanel(GameObject panel)
    {
        panel.SetActive(false);
    }

    public void SetVolume(float value)
    {
        bgSound.volume = value;
        SaveManager.Instance.SaveSettings(
            value, SaveManager.Instance.data.soundVolume);
    }

    public void Quit()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
