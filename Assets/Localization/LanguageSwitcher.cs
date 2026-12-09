using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections;

public class LanguageSwitcher : MonoBehaviour
{
    // RK2: optional — the selected language button is highlighted
    public Button enButton;
    public Button ruButton;
    public Button kkButton;

    public Color selectedColor = Color.white;
    public Color normalColor = new Color(1f, 1f, 1f, 0.6f);

    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;

        // the language is saved in PlayerPrefs, so it is restored
        // after the game is restarted
        SetLanguage(PlayerPrefs.GetString("Language", "en"));
    }

    public void SetLanguage(string code)
    {
        StartCoroutine(ChangeLanguage(code));
    }

    IEnumerator ChangeLanguage(string code)
    {
        yield return LocalizationSettings.InitializationOperation;

        Locale locale = LocalizationSettings.AvailableLocales
            .GetLocale(new LocaleIdentifier(code));

        if (locale == null)
            yield break;

        LocalizationSettings.SelectedLocale = locale;

        PlayerPrefs.SetString("Language", code);
        PlayerPrefs.Save();

        HighlightButtons(code);

        Debug.Log("Language changed: " + code);
    }

    void HighlightButtons(string code)
    {
        Highlight(enButton, code == "en");
        Highlight(ruButton, code == "ru");
        Highlight(kkButton, code == "kk");
    }

    void Highlight(Button button, bool selected)
    {
        if (button == null) return;

        Image image = button.GetComponent<Image>();

        if (image != null)
            image.color = selected ? selectedColor : normalColor;
    }
}
