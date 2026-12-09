using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Components;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class AutoLocalizeUI : MonoBehaviour
{
    public static AutoLocalizeUI Instance;

    [Header("Victory backgrounds")]
    public Sprite winEN;
    public Sprite winRU;
    public Sprite winKK;

    [Header("Game Over backgrounds")]
    public Sprite loseEN;
    public Sprite loseRU;
    public Sprite loseKK;

    private Dictionary<TMP_Text, string> registeredTexts =
        new Dictionary<TMP_Text, string>();

    private Dictionary<string, string> keys =
        new Dictionary<string, string>()
    {
        { "PLAY", "play" },
        { "PLAY GAME", "play" },
        { "LEVELS", "levels" },
        { "SETTINGS", "settings" },
        { "QUIT", "quit" },
        { "EXIT", "quit" },
        { "BACK", "back" },
        { "RESET", "reset" },
        { "MUSIC", "music" },
        { "MUSIC VOLUME", "volume" },
        { "SOUND EFFECTS", "sfx" },
        { "SFX", "sfx" },
        { "SFX VOLUME", "sfx" },
        { "LANGUAGE", "language" },
        { "RESUME", "resume" },
        { "CONTINUE", "resume" },
        { "RESTART", "restart" },
        { "MENU", "menu" },
        { "MAIN MENU", "menu" },
        { "YOU WIN!", "win" },
        { "GAME OVER", "lose" },
        { "JUMP", "jump" },
        { "PRIVACY POLICY", "privacy" },
        { "WATCH AD +1 HP", "reward" },
        { "FULLSCREEN", "fullscreen" },
        { "RESET ALL PROGRESS?", "reset_confirm" },
        { "YES, RESET", "yes_reset" },
        { "CANCEL", "cancel" },
        { "PLAY AGAIN", "play_again" },
        { "TRY AGAIN", "try_again" },
        { "PAUSE", "pause" },

        // RK2: new keys
        { "HOW TO PLAY", "how_to_play" },
        { "RESET PROGRESS", "reset_progress" },
        { "LEVEL 1", "level_1" },
        { "LEVEL 2", "level_2" },
        { "LEVEL 3", "level_3" },
        { "PLAYER NAME", "player_name" },
        { "ENTER NAME...", "name_placeholder" },
        { "ENTER TEXT...", "name_placeholder" },
        { "SOUND", "sfx" }
    };

    private Coroutine translation;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        LocalizationSettings.SelectedLocaleChanged
            += OnLanguageChanged;

        SceneManager.sceneLoaded += OnSceneLoaded;

        RefreshUI();
    }

    void OnLanguageChanged(Locale locale)
    {
        RefreshUI();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        registeredTexts.Clear();
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (translation != null)
            StopCoroutine(translation);

        translation = StartCoroutine(TranslateUI());
    }

    IEnumerator TranslateUI()
    {
        yield return LocalizationSettings.InitializationOperation;

        UpdateBackgrounds();

        TMP_Text[] allTexts = FindObjectsByType<TMP_Text>(
            FindObjectsInactive.Include
        );

        foreach (TMP_Text text in allTexts)
        {
            if (text == null)
                continue;

            // RK2: never translate what the player typed,
            // but the placeholder ("Enter name...") is translated
            TMP_InputField input =
                text.GetComponentInParent<TMP_InputField>(true);

            if (input != null && text == input.textComponent)
                continue;

            string key;

            if (!registeredTexts.TryGetValue(text, out key))
            {
                string original =
                    text.text.Trim().ToUpperInvariant();

                if (!keys.TryGetValue(original, out key))
                    continue;

                registeredTexts.Add(text, key);

                SetupTextSize(text);
            }

            var request = LocalizationSettings.StringDatabase
                .GetLocalizedStringAsync("UI_Texts", key);

            yield return request;

            if (text != null &&
                !string.IsNullOrEmpty(request.Result))
            {
                text.text = request.Result.ToUpperInvariant();
            }
        }

        translation = null;

        // RK2: same font size on similar buttons
        ButtonTextFitter.RefitAll();

        Debug.Log("UI Localization complete");
    }

    // RK2: text stays inside the decorative button and does not
    // cover the flowers on the left and right side of the plaque.
    void SetupTextSize(TMP_Text text)
    {
        Button button = text.GetComponentInParent<Button>(true);

        if (button == null ||
            text.rectTransform.parent != button.transform)
        {
            // titles and labels: shrink only if the text is too long
            text.fontSizeMax = text.fontSize;
            text.fontSizeMin = text.fontSize * 0.5f;
            text.enableAutoSizing = true;
            return;
        }

        RectTransform textRect = text.rectTransform;

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;

        // 22% of the width on each side = space for the flowers
        Rect buttonRect =
            ((RectTransform)button.transform).rect;

        textRect.offsetMin = new Vector2(
            buttonRect.width * 0.22f,
            buttonRect.height * 0.18f);

        textRect.offsetMax = new Vector2(
            -buttonRect.width * 0.22f,
            -buttonRect.height * 0.18f);

        text.margin = Vector4.zero;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;

        // the final size is chosen by ButtonTextFitter for the group
        if (button.transform.parent != null &&
            button.transform.parent.GetComponent<ButtonTextFitter>() == null)
        {
            button.transform.parent.gameObject
                .AddComponent<ButtonTextFitter>();
        }
    }

    void UpdateBackgrounds()
    {
        string language =
            LocalizationSettings.SelectedLocale != null
            ? LocalizationSettings.SelectedLocale.Identifier.Code
            : "en";

        Sprite selectedWin = winEN;
        Sprite selectedLose = loseEN;

        if (language == "ru")
        {
            selectedWin = winRU;
            selectedLose = loseRU;
        }
        else if (language == "kk")
        {
            selectedWin = winKK;
            selectedLose = loseKK;
        }

        Image[] images = FindObjectsByType<Image>(
            FindObjectsInactive.Include
        );

        foreach (Image image in images)
        {
            if (image.gameObject.name != "WinPanel" &&
                image.gameObject.name != "LosePanel")
                continue;

            LocalizeSpriteEvent oldLocalization =
                image.GetComponent<LocalizeSpriteEvent>();

            if (oldLocalization != null)
                oldLocalization.enabled = false;

            if (image.gameObject.name == "WinPanel" &&
                selectedWin != null)
            {
                image.sprite = selectedWin;
            }

            if (image.gameObject.name == "LosePanel" &&
                selectedLose != null)
            {
                image.sprite = selectedLose;
            }
        }
    }

    void OnDestroy()
    {
        if (Instance != this)
            return;

        LocalizationSettings.SelectedLocaleChanged
            -= OnLanguageChanged;

        SceneManager.sceneLoaded -= OnSceneLoaded;

        Instance = null;
    }
}