
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectMenu : MonoBehaviour
{
    public GameObject resetConfirmPanel;

    public Button level1Button;
    public Button level2Button;
    public Button level3Button;
    public Button level4Button;
    public Button level5Button;

    public Color unlockedColor = Color.white;
    public Color lockedColor = new Color(0.4f, 0.4f, 0.4f, 1f);

    void Start()
    {
        UpdateButtons();
    }

    void OnEnable()
    {
        UpdateButtons();
    }

    public void UpdateButtons()
    {
        bool level2Open = false;
        bool level3Open = false;

        if (SaveManager.Instance != null)
        {
            var unlocked =
                SaveManager.Instance.data.unlockedLevels;

            if (unlocked != null)
            {
                level2Open = unlocked.Contains(2);
                level3Open = unlocked.Contains(3);
            }
        }

        SetButtonState(level1Button, true);
        SetButtonState(level2Button, level2Open);
        SetButtonState(level3Button, level3Open);
        SetButtonState(level4Button, false);
        SetButtonState(level5Button, false);
    }

    void SetButtonState(Button button, bool isUnlocked)
    {
        if (button == null) return;

        button.transition = Selectable.Transition.None;
        button.interactable = isUnlocked;

        Image image = button.GetComponent<Image>();

        if (image != null)
        {
            image.color = isUnlocked
                ? unlockedColor
                : lockedColor;
        }
    }

    public void PlayLevel1()
    {
        SceneManager.LoadScene("Forest_Level1_A11");
    }

    public void PlayLevel2()
    {
        if (SaveManager.Instance != null &&
            SaveManager.Instance.data.unlockedLevels.Contains(2))
        {
            SceneManager.LoadScene("Forest_Level2_A11");
        }
    }

    public void PlayLevel3()
    {
        if (SaveManager.Instance != null &&
            SaveManager.Instance.data.unlockedLevels.Contains(3))
        {
            SceneManager.LoadScene("Forest_Data_A11");
        }
    }

    public void AskReset()
    {
        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(true);
    }

    public void ConfirmReset()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.ResetProgress();
            UpdateButtons();
        }

        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(false);
    }

    public void CancelReset()
    {
        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(false);
    }
}
