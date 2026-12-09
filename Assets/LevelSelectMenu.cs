
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelSelectMenu : MonoBehaviour
{
    public GameObject resetConfirmPanel;

    public Button level1Button;
    public Button level2Button;
    public Button level3Button;
    // RK2: the game has only 3 levels.
    // These two old buttons are hidden at runtime.
    public Button level4Button;
    public Button level5Button;

    public Color unlockedColor = Color.white;
    public Color lockedColor = new Color(0.55f, 0.5f, 0.55f, 0.85f);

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
        HideButton(level4Button);
        HideButton(level5Button);
    }

    void HideButton(Button button)
    {
        if (button != null)
            button.gameObject.SetActive(false);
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

        // RK2: level card — darker picture and a lock on locked levels
        Transform thumb = button.transform.Find("Thumb");
        if (thumb != null)
        {
            thumb.GetComponent<Image>().color = isUnlocked
                ? Color.white
                : new Color(0.45f, 0.42f, 0.5f, 1f);
        }

        Transform lockIcon = button.transform.Find("Lock");
        if (lockIcon != null)
        {
            bool hasPicture = lockIcon.GetComponent<Image>().sprite != null;
            lockIcon.gameObject.SetActive(!isUnlocked && hasPicture);
        }

        // RK2: locked level = grey plaque + faded text
        TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);

        if (text != null)
        {
            Color c = text.color;
            c.a = isUnlocked ? 1f : 0.45f;
            text.color = c;
        }
    }

    public void PlayLevel1()
    {
        SceneFader.LoadScene("Forest_Level1_A11");
    }

    public void PlayLevel2()
    {
        if (SaveManager.Instance != null &&
            SaveManager.Instance.data.unlockedLevels.Contains(2))
        {
            SceneFader.LoadScene("Forest_Level2_A11");
        }
    }

    public void PlayLevel3()
    {
        if (SaveManager.Instance != null &&
            SaveManager.Instance.data.unlockedLevels.Contains(3))
        {
            SceneFader.LoadScene("Forest_Data_A11");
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
