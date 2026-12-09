using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Events;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine.TextCore.LowLevel;

// RK2 (Assignments 8-15): one-click setup of scenes, translations and Android.
// Menu: Tools > Magic Forest > Apply RK2 Setup (All)
// The script can be run many times: it only creates objects that are missing.
// Nothing is deleted: old objects (Level 4/5, old reward button) are hidden.
public static class MagicForestSetupRK2
{
    const string MainMenuScene = "Assets/Scenes/Main menu.unity";
    const string Level1Scene = "Assets/Scenes/Forest_Level1_A11.unity";
    const string Level2Scene = "Assets/Scenes/Forest_Level2_A11.unity";
    const string Level3Scene = "Assets/Scenes/Forest_Data_A11.unity";

    const string ControlsSheet =
        "Assets/UI/ChatGPT Image 23 сент. 2026 г., 13_17_40 (3).png";

    // the same valley as the main menu, but without the big logo
    const string MenuBackgroundPath =
        "Assets/Art/Долина водопадов под старым деревом (1).png";

    const string HeartSpritePath = "Assets/Resources/image-Photoroom (2).png";

    // Magic Forest palette
    static readonly Color LabelColor = new Color(0.45f, 0.18f, 0.28f, 1f);
    static readonly Color PinkFill = new Color(1f, 0.55f, 0.72f, 1f);
    static readonly Color VeilColor = new Color(0.14f, 0.06f, 0.14f, 0.3f);
    static readonly Color TextBrown = new Color(0.29f, 0.16f, 0.16f, 1f);
    static readonly Color LabelCream = new Color(1f, 0.96f, 0.88f, 1f);
    static readonly Color OutlineBrown = new Color(0.33f, 0.14f, 0.12f, 1f);

    // one font for EN / RU / KK (Arsenal Bold has all Kazakh letters)
    const string FontSource = "Assets/Fonts/Arsenal-Bold.ttf";
    const string FontAssetPath = "Assets/Fonts/Arsenal-Bold SDF.asset";
    const string OutlineMaterialPath = "Assets/Fonts/Arsenal-Bold SDF Outline.mat";
    const string FontCharacters =
        " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
        "[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
        "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ" +
        "абвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
        "ӘәҒғҚқҢңӨөҰұҮүҺһІі«»–—…№";

    static TMP_FontAsset mainFont;
    static Material outlineMaterial;
    static readonly Color DarkVeil = new Color(0.16f, 0.07f, 0.15f, 0.65f);

    static Sprite heartSprite;

    // ------------------------------------------------------------------
    // Menu items
    // ------------------------------------------------------------------

    [MenuItem("Tools/Magic Forest/Apply RK2 Setup (All)")]
    public static void ApplyAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        string openScene = SceneManager.GetActiveScene().path;

        UpdateTranslations();
        SetupFont();
        SetupLevelScene(Level3Scene);   // first: we take the heart sprite here
        SetupLevelScene(Level1Scene);
        SetupLevelScene(Level2Scene);
        SetupMainMenu();
        SetupAndroid();

        if (!string.IsNullOrEmpty(openScene))
            EditorSceneManager.OpenScene(openScene);

        Debug.Log("RK2: setup finished. Check the Console for warnings.");
    }

    [MenuItem("Tools/Magic Forest/1. Update Translations")]
    public static void UpdateTranslations()
    {
        StringTableCollection collection =
            LocalizationEditorSettings.GetStringTableCollection("UI_Texts");

        if (collection == null)
        {
            Debug.LogError("RK2: table UI_Texts not found");
            return;
        }

        // key, English, Russian, Kazakh
        SetText(collection, "reward", "Watch Ad +1 HP",
            "Реклама +1 жизнь", "Жарнама +1 өмір");
        SetText(collection, "ad_not_ready", "Ad not ready",
            "Реклама не готова", "Жарнама дайын емес");
        SetText(collection, "how_to_play", "How to play",
            "Как играть", "Қалай ойнау керек");
        SetText(collection, "reset_progress", "Reset progress",
            "Сбросить прогресс", "Прогресті өшіру");
        SetText(collection, "level_1", "Level 1", "Уровень 1", "1-деңгей");
        SetText(collection, "level_2", "Level 2", "Уровень 2", "2-деңгей");
        SetText(collection, "level_3", "Level 3", "Уровень 3", "3-деңгей");
        SetText(collection, "player_name", "Player name",
            "Имя игрока", "Ойыншы аты");
        SetText(collection, "name_placeholder", "Enter name...",
            "Введите имя...", "Атыңызды жазыңыз...");
        SetText(collection, "sfx", "Sound effects",
            "Звуковые эффекты", "Дыбыс әсерлері");
        SetText(collection, "volume", "Music volume",
            "Громкость музыки", "Музыка дыбысы");

        EditorUtility.SetDirty(collection.SharedData);
        AssetDatabase.SaveAssets();
        Debug.Log("RK2: translations updated");
    }

    static void SetText(StringTableCollection collection, string key,
        string en, string ru, string kk)
    {
        SetLocale(collection, "en", key, en);
        SetLocale(collection, "ru", key, ru);
        SetLocale(collection, "kk", key, kk);
    }

    static void SetLocale(StringTableCollection collection, string code,
        string key, string value)
    {
        StringTable table =
            collection.GetTable(new LocaleIdentifier(code)) as StringTable;

        if (table == null)
        {
            Debug.LogWarning("RK2: no table for " + code);
            return;
        }

        StringTableEntry entry = table.GetEntry(key);

        if (entry == null)
            table.AddEntry(key, value);
        else
            entry.Value = value;

        EditorUtility.SetDirty(table);
    }

    [MenuItem("Tools/Magic Forest/2. Setup Main Menu (Settings + Levels)")]
    public static void SetupMainMenuMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        SetupFont();
        SetupMainMenu();
    }

    [MenuItem("Tools/Magic Forest/3. Setup Levels (Hearts + Revive + Pause)")]
    public static void SetupLevelsMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        SetupFont();
        SetupLevelScene(Level3Scene);
        SetupLevelScene(Level1Scene);
        SetupLevelScene(Level2Scene);
    }

    [MenuItem("Tools/Magic Forest/4. Android Player Settings")]
    public static void SetupAndroid()
    {
        PlayerSettings.companyName = "Amanova";
        PlayerSettings.productName = "Magic Forest";

        PlayerSettings.SetApplicationIdentifier(
            NamedBuildTarget.Android, "com.amanova.magicforest");

        PlayerSettings.SetScriptingBackend(
            NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);

        PlayerSettings.Android.targetArchitectures =
            AndroidArchitecture.ARM64;

        AssetDatabase.SaveAssets();
        Debug.Log("RK2: Android settings: com.amanova.magicforest, IL2CPP, ARM64");
    }

    // ------------------------------------------------------------------
    // One font for all languages
    // ------------------------------------------------------------------

    [MenuItem("Tools/Magic Forest/5. Create Font (Arsenal Bold)")]
    public static void SetupFont()
    {
        mainFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);

        if (mainFont == null)
        {
            Font source = AssetDatabase.LoadAssetAtPath<Font>(FontSource);
            if (source == null)
            {
                Debug.LogError("RK2: " + FontSource + " not found");
                return;
            }

            mainFont = TMP_FontAsset.CreateFontAsset(source, 72, 8,
                GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic, true);
            mainFont.name = "Arsenal-Bold SDF";
            mainFont.atlasTextures[0].name = "Arsenal-Bold SDF Atlas";
            mainFont.material.name = "Arsenal-Bold SDF Material";

            AssetDatabase.CreateAsset(mainFont, FontAssetPath);
            AssetDatabase.AddObjectToAsset(mainFont.atlasTextures[0], mainFont);
            AssetDatabase.AddObjectToAsset(mainFont.material, mainFont);

            // all English, Russian and Kazakh letters are put in the atlas now
            string missing;
            mainFont.TryAddCharacters(FontCharacters, out missing);
            if (!string.IsNullOrEmpty(missing))
                Debug.LogWarning("RK2: font has no glyphs for: " + missing);
        }

        // keep the prepared letters in the build
        SerializedObject fontData = new SerializedObject(mainFont);
        fontData.FindProperty("m_ClearDynamicDataOnBuild").boolValue = false;
        fontData.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(mainFont);

        // light labels with a brown outline (like the "Magic Forest" logo)
        outlineMaterial = AssetDatabase.LoadAssetAtPath<Material>(OutlineMaterialPath);
        if (outlineMaterial == null)
        {
            outlineMaterial = new Material(mainFont.material);
            AssetDatabase.CreateAsset(outlineMaterial, OutlineMaterialPath);
        }

        outlineMaterial.name = "Arsenal-Bold SDF Outline";
        outlineMaterial.SetTexture(ShaderUtilities.ID_MainTex,
            mainFont.atlasTextures[0]);
        outlineMaterial.EnableKeyword(ShaderUtilities.Keyword_Outline);
        outlineMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.22f);
        outlineMaterial.SetColor(ShaderUtilities.ID_OutlineColor, OutlineBrown);
        outlineMaterial.SetFloat(ShaderUtilities.ID_FaceDilate, 0.1f);
        EditorUtility.SetDirty(outlineMaterial);

        // new texts in the project also get this font
        TMP_Settings settings = Resources.Load<TMP_Settings>("TMP Settings");
        if (settings != null)
        {
            SerializedObject so = new SerializedObject(settings);
            so.FindProperty("m_defaultFontAsset").objectReferenceValue = mainFont;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // prefabs with text
        UnifyPrefab("Assets/Prefabs/PausePanel.prefab");
        UnifyPrefab("Assets/Prefabs/Bomb.prefab");

        AssetDatabase.SaveAssets();
        Debug.Log("RK2: font Arsenal-Bold SDF ready");
    }

    static void UnifyPrefab(string path)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) return;

        GameObject root = PrefabUtility.LoadPrefabContents(path);
        foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            ApplyFont(text, null);
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    // every text in the open scene: same font, same brown on plaques
    static void UnifySceneFonts(Sprite plaque)
    {
        if (mainFont == null) SetupFont();
        if (mainFont == null) return;

        foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(
                     FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            ApplyFont(text, plaque);
        }
    }

    static void ApplyFont(TMP_Text text, Sprite plaque)
    {
        bool outlined = text.fontSharedMaterial == outlineMaterial &&
                        outlineMaterial != null;

        text.font = mainFont;
        text.fontSharedMaterial = outlined ? outlineMaterial : mainFont.material;

        // the font is already bold: no extra "fake bold"
        text.fontStyle &= ~FontStyles.Bold;

        Button button = text.GetComponentInParent<Button>(true);
        Image image = button != null ? button.GetComponent<Image>() : null;

        if (plaque != null && image != null && image.sprite == plaque)
            text.color = TextBrown;

        EditorUtility.SetDirty(text);
    }

    // ------------------------------------------------------------------
    // Main menu: Settings and Levels in the Magic Forest style
    // ------------------------------------------------------------------

    static void SetupMainMenu()
    {
        EditorSceneManager.OpenScene(MainMenuScene);

        Transform mainPanel = Find("MainPanel");
        Transform settings = Find("SettingsPanel");
        Transform levels = Find("LevelPanel");
        Transform btnStart = Find("Btn_Start");

        if (mainPanel == null || settings == null ||
            levels == null || btnStart == null)
        {
            Debug.LogError("RK2: Main menu objects not found");
            return;
        }

        // the main menu is the visual reference
        Sprite background = LoadFirstSprite(MenuBackgroundPath);
        if (background == null)
            background = mainPanel.GetComponent<Image>().sprite;
        Sprite plaque = btnStart.GetComponent<Image>().sprite;
        TMP_Text buttonText = btnStart.GetComponentInChildren<TMP_Text>(true);

        Sprite track = LoadSubSprite(ControlsSheet, "_9");
        Sprite knob = LoadSubSprite(ControlsSheet, "_2");

        SetupSettingsPanel(settings, background, plaque, buttonText,
            track, knob);

        SetupLevelPanel(levels, background, plaque, buttonText);

        UnifySceneFonts(plaque);
        Save();
    }

    static void SetupSettingsPanel(Transform panel, Sprite background,
        Sprite plaque, TMP_Text buttonText, Sprite track, Sprite knob)
    {
        StyleFullScreenPanel(panel, background);

        // no green frame: the panel looks like the main menu
        Transform card = panel.Find("SettingsBackground");
        if (card != null) card.gameObject.SetActive(false);

        MakeTitle(panel, plaque, buttonText, "Title_Settings",
            "Settings", new Vector2(0f, 385f));

        // left column: labels, right column: controls
        TMP_Text template = FindChildText(panel, "Music volume");

        if (template == null)
        {
            Debug.LogError("RK2: label 'Music volume' not found");
            return;
        }

        // rows: label on the left, control on the right of the centre
        StyleLabel(template, new Vector2(-300f, RowY(0)));
        MakeLabel(panel, template, "Label_SFX", "Sound effects",
            new Vector2(-300f, RowY(1)));
        MakeLabel(panel, template, "Label_Music", "Music",
            new Vector2(-300f, RowY(2)));
        MakeLabel(panel, template, "Label_Language", "Language",
            new Vector2(-300f, RowY(3)));

        StyleSlider(panel.Find("MusicSlider"), new Vector2(300f, RowY(0)),
            track, knob);
        StyleSlider(panel.Find("SFXSlider"), new Vector2(300f, RowY(1)),
            track, knob);

        WireSettings(panel);

        // Music on/off: only the checkbox, the label is on the left
        Transform toggle = panel.Find("Toggle_Music");
        if (toggle != null)
        {
            Place(toggle, new Vector2(80f, RowY(2)), new Vector2(80f, 80f));

            Transform box = toggle.Find("Background");
            if (box != null)
            {
                Stretch(box as RectTransform);
                Transform check = box.Find("Checkmark");
                if (check != null) Stretch(check as RectTransform);
            }

            Transform toggleText = toggle.Find("Toggle_Music");
            if (toggleText != null) toggleText.gameObject.SetActive(false);
        }

        // language buttons: small flower plaques
        StyleLanguageButton(panel.Find("Btn_EN"), plaque, 130f);
        StyleLanguageButton(panel.Find("Btn_RU"), plaque, 310f);
        StyleLanguageButton(panel.Find("Btn_KZ"), plaque, 490f);

        LanguageSwitcher switcher =
            Object.FindFirstObjectByType<LanguageSwitcher>(
                FindObjectsInactive.Include);

        if (switcher != null)
        {
            switcher.enButton = GetButton(panel, "Btn_EN");
            switcher.ruButton = GetButton(panel, "Btn_RU");
            switcher.kkButton = GetButton(panel, "Btn_KZ");
            EditorUtility.SetDirty(switcher);
        }

        // the player name is not needed in this game: hidden, not deleted
        Transform nameField = panel.Find("Field_Name_NEW");
        if (nameField != null) nameField.gameObject.SetActive(false);

        Transform nameLabel = panel.Find("Label_Name");
        if (nameLabel != null) nameLabel.gameObject.SetActive(false);

        StylePlaqueButton(panel.Find("Btn_Back"), plaque,
            new Vector2(-260f, -300f), new Vector2(480f, 150f));
        StylePlaqueButton(panel.Find("Btn_Reset"), plaque,
            new Vector2(260f, -300f), new Vector2(480f, 150f));

        Transform privacy = panel.Find("Btn_PrivacyPolicy");
        if (privacy != null)
        {
            Place(privacy, new Vector2(0f, -420f), new Vector2(560f, 56f));
            TMP_Text t = privacy.GetComponentInChildren<TMP_Text>(true);
            if (t != null)
            {
                t.color = LabelCream;
                t.fontSize = 30f;
                t.fontStyle = FontStyles.Underline;
                t.alignment = TextAlignmentOptions.Center;
            }
        }

        AddPopIn(panel);
    }

    static void SetupLevelPanel(Transform panel, Sprite background,
        Sprite plaque, TMP_Text buttonText)
    {
        StyleFullScreenPanel(panel, background);

        // no green frame: the panel looks like the main menu
        Transform card = panel.Find("LevelBackground");
        if (card != null) card.gameObject.SetActive(false);

        MakeTitle(panel, plaque, buttonText, "Title_Levels",
            "Levels", new Vector2(0f, 385f));

        // only 3 levels, one column like in the main menu
        StyleLevelButton(panel.Find("Btn_Level1"), plaque, "Level 1", 195f);
        StyleLevelButton(panel.Find("Btn_Level2"), plaque, "Level 2", 15f);
        StyleLevelButton(panel.Find("Btn_Level3"), plaque, "Level 3", -165f);

        // Level 4 and 5 do not exist in the game: hidden, not deleted
        Transform level4 = panel.Find("Btn_Level4");
        Transform level5 = panel.Find("Btn_Level5");
        if (level4 != null) level4.gameObject.SetActive(false);
        if (level5 != null) level5.gameObject.SetActive(false);

        StylePlaqueButton(panel.Find("Btn_BackLevels"), plaque,
            new Vector2(-300f, -360f), new Vector2(480f, 150f));
        StylePlaqueButton(panel.Find("Btn_ResetProgress"), plaque,
            new Vector2(300f, -360f), new Vector2(480f, 150f));

        Transform resetText = panel.Find("Btn_ResetProgress");
        if (resetText != null)
        {
            TMP_Text t = resetText.GetComponentInChildren<TMP_Text>(true);
            if (t != null) t.text = "Reset progress";
        }

        // confirmation window
        Transform confirm = panel.Find("ResetConfirmPanel");
        if (confirm != null)
        {
            confirm.SetAsLastSibling();

            TMP_Text question = null;
            foreach (Transform child in confirm)
            {
                if (child.GetComponent<Button>() == null)
                    question = child.GetComponent<TMP_Text>();
            }

            if (question != null)
            {
                Place(question.transform, new Vector2(0f, 100f),
                    new Vector2(760f, 110f));
                question.alignment = TextAlignmentOptions.Center;
                question.fontSize = 54f;
            }

            StylePlaqueButton(confirm.Find("Btn_YesReset"), plaque,
                new Vector2(-260f, -60f), new Vector2(480f, 150f));
            StylePlaqueButton(confirm.Find("Btn_NoReset"), plaque,
                new Vector2(260f, -60f), new Vector2(480f, 150f));

            AddPopIn(confirm);
        }

        AddPopIn(panel);
    }

    // ------------------------------------------------------------------
    // Levels: 3 hearts, Game Over with Rewarded Ad, Pause, panel animation
    // ------------------------------------------------------------------

    static void SetupLevelScene(string scenePath)
    {
        EditorSceneManager.OpenScene(scenePath);

        Player2D player = Object.FindFirstObjectByType<Player2D>(
            FindObjectsInactive.Include);

        if (player == null)
        {
            Debug.LogError("RK2: Player2D not found in " + scenePath);
            return;
        }

        Health health = player.GetComponent<Health>();
        GameManager2D manager = player.gameManager;

        if (health == null || manager == null)
        {
            Debug.LogError("RK2: Health or GameManager2D missing in " +
                scenePath);
            return;
        }

        // one health system: hearts on every level
        player.useThreeLives = true;
        health.gameManager = manager;
        EditorUtility.SetDirty(player);

        SetupHearts(health, manager);
        SetupLosePanel(manager, health, player);
        SetupWinPanel(manager);
        SetupPause(manager);

        Transform playAgainButton = manager.losePanel != null
            ? manager.losePanel.transform.Find("PlayAgainButton") : null;
        UnifySceneFonts(playAgainButton != null
            ? playAgainButton.GetComponent<Image>().sprite : null);

        // the old in-game "WATCH AD +1 HP" button is moved to Game Over
        Transform oldReward = Find("Btn_Rewarded");
        if (oldReward != null)
            oldReward.gameObject.SetActive(false);

        EditorUtility.SetDirty(health);
        EditorUtility.SetDirty(manager);
        Save();

        Debug.Log("RK2: level ready: " + scenePath);
    }

    static void SetupHearts(Health health, GameManager2D manager)
    {
        if (health.heart1 != null)
        {
            // level 3 already has hearts: remember the sprite
            Image image = health.heart1.GetComponent<Image>();
            if (image != null && heartSprite == null)
                heartSprite = image.sprite;
            return;
        }

        if (heartSprite == null)
            heartSprite = LoadFirstSprite(HeartSpritePath);

        if (manager.gameHUD == null)
        {
            Debug.LogError("RK2: GameHUD is not assigned");
            return;
        }

        Transform hud = manager.gameHUD.transform;

        // same positions as on level 3
        health.heart1 = MakeHeart(hud, "Heart1", 31f);
        health.heart2 = MakeHeart(hud, "Heart2", 71f);
        health.heart3 = MakeHeart(hud, "Heart3", 112f);
    }

    static GameObject MakeHeart(Transform hud, string name, float x)
    {
        Transform old = hud.Find(name);
        if (old != null) return old.gameObject;

        Image heart = MakeImage(hud, name, heartSprite, Color.white);
        heart.preserveAspect = true;
        heart.raycastTarget = false;

        RectTransform rect = heart.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -40f);
        rect.sizeDelta = new Vector2(35f, 35f);

        return heart.gameObject;
    }

    static void SetupLosePanel(GameManager2D manager, Health health,
        Player2D player)
    {
        if (manager.losePanel == null) return;

        Transform panel = manager.losePanel.transform;
        Transform playAgain = panel.Find("PlayAgainButton");
        Transform mainMenu = panel.Find("MainMenuButton");

        if (playAgain == null || mainMenu == null)
        {
            Debug.LogWarning("RK2: Lose panel buttons not found");
            return;
        }

        Transform revive = panel.Find("Btn_ReviveAd");

        if (revive == null)
        {
            revive = Object.Instantiate(playAgain.gameObject, panel).transform;
            revive.name = "Btn_ReviveAd";
            ClearListeners(revive.GetComponent<Button>());

            TMP_Text text = revive.GetComponentInChildren<TMP_Text>(true);
            if (text != null) text.text = "WATCH AD +1 HP";
        }

        ReviveWithAd reviveScript = revive.GetComponent<ReviveWithAd>();
        if (reviveScript == null)
            reviveScript = revive.gameObject.AddComponent<ReviveWithAd>();

        reviveScript.player = player;
        reviveScript.playerHealth = health;
        reviveScript.button = revive.GetComponent<Button>();
        reviveScript.label = revive.GetComponentInChildren<TMP_Text>(true);
        EditorUtility.SetDirty(reviveScript);

        Button reviveButton = revive.GetComponent<Button>();
        if (!HasListener(reviveButton.onClick, "WatchAd"))
        {
            UnityEventTools.AddPersistentListener(
                reviveButton.onClick,
                new UnityAction(reviveScript.WatchAd));
        }

        // soft golden tint: the "special" button
        Image reviveImage = revive.GetComponent<Image>();
        if (reviveImage != null)
            reviveImage.color = new Color(1f, 0.95f, 0.8f, 1f);

        SoftTint(reviveButton);
        SoftTint(playAgain.GetComponent<Button>());
        SoftTint(mainMenu.GetComponent<Button>());

        // below the "GAME OVER" title, between the girl and the waterfall:
        // the main action (revive) first, then two smaller buttons
        Place(revive, new Vector2(0f, -30f), new Vector2(300f, 68f));
        Place(playAgain, new Vector2(0f, -94f), new Vector2(260f, 58f));
        Place(mainMenu, new Vector2(0f, -150f), new Vector2(260f, 58f));

        AddPopIn(panel);
    }

    static void SetupWinPanel(GameManager2D manager)
    {
        if (manager.winPanel == null) return;

        Transform panel = manager.winPanel.transform;
        Transform loseButton = manager.losePanel != null
            ? manager.losePanel.transform.Find("PlayAgainButton") : null;

        Sprite plaque = loseButton != null
            ? loseButton.GetComponent<Image>().sprite : null;

        // the localized picture already has the title "Victory!"
        Image background = panel.GetComponent<Image>();
        if (background != null)
        {
            background.color = Color.white;
            background.type = Image.Type.Simple;
        }

        Transform winText = panel.Find("WinText");
        if (winText != null) winText.gameObject.SetActive(false);

        Vector2 size = new Vector2(260f, 58f);

        StylePlaqueButton(panel.Find("PlayAgainButton"), plaque,
            new Vector2(0f, -94f), size);
        StylePlaqueButton(panel.Find("MainMenuButton"), plaque,
            new Vector2(0f, -150f), size);

        AddPopIn(panel);
    }

    static void SetupPause(GameManager2D manager)
    {
        if (manager.gameHUD == null || manager.losePanel == null) return;

        Transform hud = manager.gameHUD.transform;
        Transform losePanel = manager.losePanel.transform;
        Transform template = losePanel.Find("PlayAgainButton");
        if (template == null) return;

        Sprite plaque = template.GetComponent<Image>().sprite;
        Sprite box = LoadSubSprite(ControlsSheet, "_4");

        // pause button: top right corner
        Transform pauseButton = hud.Find("Btn_Pause");
        if (pauseButton == null)
        {
            Image image = MakeImage(hud, "Btn_Pause", box, Color.white);
            image.preserveAspect = true;
            pauseButton = image.transform;
            pauseButton.gameObject.AddComponent<Button>();

            TMP_Text text = Object.Instantiate(
                template.GetComponentInChildren<TMP_Text>(true).gameObject,
                pauseButton).GetComponent<TMP_Text>();

            text.name = "Text (TMP)";
            text.text = "II";
            text.fontStyle = FontStyles.Bold;
            text.color = new Color(0.25f, 0.4f, 0.15f, 1f);
            Stretch(text.rectTransform);

            // only a NEW button gets this place; the existing
            // Btn_Pause prefab keeps its own position
            RectTransform pauseRect = (RectTransform)pauseButton;
            pauseRect.anchorMin = new Vector2(1f, 1f);
            pauseRect.anchorMax = new Vector2(1f, 1f);
            pauseRect.anchoredPosition = new Vector2(-42f, -42f);
            pauseRect.sizeDelta = new Vector2(58f, 58f);
        }

        Button pause = pauseButton.GetComponent<Button>();
        if (!HasListener(pause.onClick, "PauseGame"))
        {
            UnityEventTools.AddPersistentListener(
                pause.onClick, new UnityAction(manager.PauseGame));
        }

        // pause panel, next to the Game Over panel
        Transform panel = losePanel.parent.Find("PausePanel");
        if (panel == null)
        {
            Image veil = MakeImage(losePanel.parent, "PausePanel",
                null, DarkVeil);
            panel = veil.transform;
            Stretch(veil.rectTransform);

            Image title = MakeImage(panel, "Title_Pause", plaque, Color.white);
            Place(title.transform, new Vector2(0f, 110f),
                new Vector2(330f, 110f));

            TMP_Text titleText = Object.Instantiate(
                template.GetComponentInChildren<TMP_Text>(true).gameObject,
                title.transform).GetComponent<TMP_Text>();
            titleText.text = "PAUSE";
            Stretch(titleText.rectTransform);
            titleText.rectTransform.offsetMin = new Vector2(75f, 22f);
            titleText.rectTransform.offsetMax = new Vector2(-75f, -22f);

            MakePauseButton(panel, template, "Btn_Resume", "RESUME",
                new Vector2(0f, 25f),
                new UnityAction(manager.ContinueGame));
            MakePauseButton(panel, template, "Btn_Restart", "RESTART",
                new Vector2(0f, -45f),
                new UnityAction(manager.PlayAgain));
            MakePauseButton(panel, template, "Btn_MainMenu", "MAIN MENU",
                new Vector2(0f, -115f),
                new UnityAction(manager.MainMenu));
        }

        StylePausePanel(panel, plaque,
            template.GetComponentInChildren<TMP_Text>(true));

        panel.SetAsLastSibling();
        panel.gameObject.SetActive(false);
        AddPopIn(panel);

        manager.pausePanel = panel.gameObject;

        // the scene can have a second (old) GameManager2D
        foreach (GameManager2D other in Object.FindObjectsByType<GameManager2D>(
                     FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            other.pausePanel = panel.gameObject;
            EditorUtility.SetDirty(other);
        }
    }

    // the old pause buttons were pictures with English text:
    // now they are flower plaques with translated text
    static void StylePausePanel(Transform panel, Sprite plaque,
        TMP_Text textTemplate)
    {
        Image veil = panel.GetComponent<Image>();
        if (veil != null)
        {
            veil.sprite = null;
            veil.color = DarkVeil;
        }

        string[] names = { "Btn_Continue", "Btn_Restart", "Btn_MainMenu",
                           "Btn_Resume" };
        string[] labels = { "RESUME", "RESTART", "MAIN MENU", "RESUME" };
        float y = 30f;

        for (int i = 0; i < names.Length; i++)
        {
            Transform button = panel.Find(names[i]);
            if (button == null) continue;

            TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);
            if (text == null)
            {
                text = Object.Instantiate(textTemplate.gameObject, button)
                    .GetComponent<TMP_Text>();
                text.name = "Text (TMP)";
            }

            text.text = labels[i];
            StylePlaqueButton(button, plaque, new Vector2(0f, y),
                new Vector2(260f, 58f));
            y -= 64f;
        }

        // title: light letters with a brown outline, like in Settings
        foreach (TMP_Text text in panel.GetComponentsInChildren<TMP_Text>(true))
        {
            if (text.GetComponentInParent<Button>(true) != null) continue;

            text.text = "PAUSE";
            Place(text.transform, new Vector2(0f, 95f), new Vector2(400f, 70f));
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = 46f;
            text.enableAutoSizing = false;
            text.color = LabelCream;
            if (mainFont != null)
            {
                text.font = mainFont;
                text.fontSharedMaterial = outlineMaterial;
            }
        }

        // PausePanel is a prefab in the scene: Unity must be told
        // that these changes are scene overrides, or they are lost
        foreach (Component c in panel.GetComponentsInChildren<Component>(true))
        {
            if (c != null && PrefabUtility.IsPartOfPrefabInstance(c))
                PrefabUtility.RecordPrefabInstancePropertyModifications(c);
        }
    }

    static void MakePauseButton(Transform panel, Transform template,
        string name, string label, Vector2 position, UnityAction action)
    {
        GameObject copy = Object.Instantiate(template.gameObject, panel);
        copy.name = name;

        Button button = copy.GetComponent<Button>();
        ClearListeners(button);
        UnityEventTools.AddPersistentListener(button.onClick, action);

        TMP_Text text = copy.GetComponentInChildren<TMP_Text>(true);
        if (text != null) text.text = label;

        Place(copy.transform, position, new Vector2(270f, 64f));
    }

    // ------------------------------------------------------------------
    // Small helpers
    // ------------------------------------------------------------------

    static void StyleFullScreenPanel(Transform panel, Sprite background)
    {
        Image image = panel.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = background;
            image.color = Color.white;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
        }

        Transform veilTransform = panel.Find("BG_Veil");
        Image veil = veilTransform != null
            ? veilTransform.GetComponent<Image>()
            : MakeImage(panel, "BG_Veil", null, VeilColor);

        // soft dark veil: buttons and light labels are easy to read
        veil.color = VeilColor;
        veil.raycastTarget = false;
        Stretch(veil.rectTransform);
        veil.transform.SetSiblingIndex(0);
    }

    static void MakeTitle(Transform panel, Sprite plaque, TMP_Text template,
        string name, string text, Vector2 position)
    {
        Transform title = panel.Find(name);

        if (title == null)
        {
            Image image = MakeImage(panel, name, plaque, Color.white);
            image.raycastTarget = false;
            title = image.transform;

            TMP_Text label = Object.Instantiate(template.gameObject, title)
                .GetComponent<TMP_Text>();
            label.name = "Text (TMP)";
            label.text = text;
            label.fontSize = 64f;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;

            Stretch(label.rectTransform);
            label.rectTransform.offsetMin = new Vector2(140f, 45f);
            label.rectTransform.offsetMax = new Vector2(-140f, -45f);
        }

        Place(title, position, new Vector2(600f, 196f));
        title.SetSiblingIndex(2);
    }

    static TMP_Text MakeLabel(Transform panel, TMP_Text template,
        string name, string text, Vector2 position)
    {
        Transform old = panel.Find(name);
        TMP_Text label = old != null
            ? old.GetComponent<TMP_Text>()
            : Object.Instantiate(template.gameObject, panel)
                .GetComponent<TMP_Text>();

        label.name = name;
        label.text = text;
        StyleLabel(label, position);
        return label;
    }

    static void StyleLabel(TMP_Text label, Vector2 position)
    {
        Place(label.transform, position, new Vector2(520f, 80f));
        label.alignment = TextAlignmentOptions.Right;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.fontSize = 48f;
        label.fontStyle = FontStyles.UpperCase;
        label.color = LabelCream;
        label.raycastTarget = false;

        if (outlineMaterial != null)
        {
            label.font = mainFont;
            label.fontSharedMaterial = outlineMaterial;
        }
    }

    static void StyleSlider(Transform slider, Vector2 position,
        Sprite track, Sprite knob)
    {
        if (slider == null) return;

        Place(slider, position, new Vector2(520f, 60f));

        Image background = FindImage(slider, "Background");
        if (background != null)
        {
            background.sprite = track;
            background.color = Color.white;
            background.type = Image.Type.Simple;
            RectTransform r = background.rectTransform;
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }

        Transform fillArea = slider.Find("Fill Area");
        if (fillArea != null)
        {
            RectTransform r = (RectTransform)fillArea;
            r.anchorMin = new Vector2(0f, 0.3f);
            r.anchorMax = new Vector2(1f, 0.7f);
            r.offsetMin = new Vector2(18f, 0f);
            r.offsetMax = new Vector2(-18f, 0f);
        }

        Image fill = FindImage(slider, "Fill");
        if (fill != null)
        {
            fill.sprite = track;
            fill.color = PinkFill;
            fill.type = Image.Type.Simple;
        }

        Image handle = FindImage(slider, "Handle");
        if (handle != null)
        {
            handle.sprite = knob;
            handle.color = Color.white;
            handle.preserveAspect = true;
            handle.rectTransform.sizeDelta = new Vector2(66f, 16f);
        }
    }

    static void StyleLanguageButton(Transform button, Sprite plaque, float x)
    {
        if (button == null) return;

        Place(button, new Vector2(x, RowY(3)), new Vector2(170f, 84f));

        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = plaque;
            image.color = Color.white;
        }

        TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);
        if (text != null)
        {
            Stretch(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(40f, 14f);
            text.rectTransform.offsetMax = new Vector2(-40f, -14f);
            text.alignment = TextAlignmentOptions.Center;
            text.enableAutoSizing = true;
            text.fontSizeMin = 14f;
            text.fontSizeMax = 34f;
            text.color = TextBrown;
        }
    }

    static void StyleLevelButton(Transform button, Sprite plaque,
        string label, float y)
    {
        if (button == null) return;

        StylePlaqueButton(button, plaque, new Vector2(0f, y),
            new Vector2(600f, 168f));

        TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);
        if (text != null)
        {
            text.text = label;
            text.fontSize = 60f;
        }
    }

    static void StylePlaqueButton(Transform button, Sprite plaque,
        Vector2 position, Vector2 size)
    {
        if (button == null) return;

        Place(button, position, size);

        Image image = button.GetComponent<Image>();
        if (image != null && plaque != null)
        {
            image.sprite = plaque;
            image.color = Color.white;
            image.type = Image.Type.Simple;
        }

        SoftTint(button.GetComponent<Button>());

        TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);
        if (text != null)
        {
            // text over the whole button: AutoLocalizeUI adds the padding
            Stretch(text.rectTransform);
            text.alignment = TextAlignmentOptions.Center;
            text.color = TextBrown;

            if (text.fontSize < size.y * 0.35f)
                text.fontSize = size.y * 0.35f;
        }
    }

    // the plaque keeps its own colours; pressed = a little darker
    static void SoftTint(Button button)
    {
        if (button == null) return;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.96f, 0.98f, 1f);
        colors.selectedColor = Color.white;
        colors.pressedColor = new Color(0.85f, 0.78f, 0.8f, 1f);
        colors.disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.6f);
        button.colors = colors;
        EditorUtility.SetDirty(button);
    }

    // A12 fix: the music slider had no listener and the SFX slider
    // changed music AND sound. Now: one slider = one setting.
    static void WireSettings(Transform panel)
    {
        ProfileSettings profile = Object.FindFirstObjectByType<ProfileSettings>(
            FindObjectsInactive.Include);
        if (profile == null) return;

        Slider music = panel.Find("MusicSlider") != null
            ? panel.Find("MusicSlider").GetComponent<Slider>() : null;
        Slider sfx = panel.Find("SFXSlider") != null
            ? panel.Find("SFXSlider").GetComponent<Slider>() : null;
        Toggle toggle = panel.Find("Toggle_Music") != null
            ? panel.Find("Toggle_Music").GetComponent<Toggle>() : null;

        if (music != null)
        {
            RemoveProfileCalls(music.onValueChanged, profile);
            UnityEventTools.AddPersistentListener(music.onValueChanged,
                new UnityAction<float>(profile.SetVolume));
            profile.volumeSlider = music;
            EditorUtility.SetDirty(music);
        }

        if (sfx != null)
        {
            RemoveProfileCalls(sfx.onValueChanged, profile);
            UnityEventTools.AddPersistentListener(sfx.onValueChanged,
                new UnityAction<float>(profile.SetSFXVolume));
            profile.sfxSlider = sfx;
            EditorUtility.SetDirty(sfx);
        }

        if (toggle != null)
        {
            RemoveProfileCalls(toggle.onValueChanged, profile);
            UnityEventTools.AddPersistentListener(toggle.onValueChanged,
                new UnityAction<bool>(profile.SetMusic));
            profile.musicToggle = toggle;
            EditorUtility.SetDirty(toggle);
        }

        EditorUtility.SetDirty(profile);
    }

    static void RemoveProfileCalls(UnityEventBase unityEvent,
        ProfileSettings profile)
    {
        for (int i = unityEvent.GetPersistentEventCount() - 1; i >= 0; i--)
        {
            if (unityEvent.GetPersistentTarget(i) == profile)
                UnityEventTools.RemovePersistentListener(unityEvent, i);
        }
    }

    // Settings rows from top to bottom
    static float RowY(int row)
    {
        return 200f - row * 115f;
    }

    static void AddPopIn(Transform panel)
    {
        if (panel.GetComponent<CanvasGroup>() == null)
            panel.gameObject.AddComponent<CanvasGroup>();

        if (panel.GetComponent<PanelPopIn>() == null)
            panel.gameObject.AddComponent<PanelPopIn>();
    }

    static Image MakeImage(Transform parent, string name, Sprite sprite,
        Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        return image;
    }

    static void Place(Transform t, Vector2 position, Vector2 size)
    {
        RectTransform rect = t as RectTransform;
        if (rect == null) return;

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }

    static void Stretch(RectTransform rect)
    {
        if (rect == null) return;

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
    }

    static void ClearListeners(Button button)
    {
        if (button == null) return;

        while (button.onClick.GetPersistentEventCount() > 0)
            UnityEventTools.RemovePersistentListener(button.onClick, 0);
    }

    static bool HasListener(UnityEventBase unityEvent, string method)
    {
        for (int i = 0; i < unityEvent.GetPersistentEventCount(); i++)
        {
            if (unityEvent.GetPersistentMethodName(i) == method)
                return true;
        }

        return false;
    }

    static Button GetButton(Transform panel, string name)
    {
        Transform t = panel.Find(name);
        return t != null ? t.GetComponent<Button>() : null;
    }

    static Image FindImage(Transform root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == name)
                return t.GetComponent<Image>();
        }

        return null;
    }

    static TMP_Text FindChildText(Transform root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == name)
                return t.GetComponent<TMP_Text>();
        }

        return null;
    }

    static Transform Find(string name)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == name)
                    return t;
            }
        }

        return null;
    }

    static Sprite LoadSubSprite(string path, string suffix)
    {
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Sprite sprite && sprite.name.EndsWith(suffix))
                return sprite;
        }

        Debug.LogWarning("RK2: sprite " + suffix + " not found in " + path);
        return null;
    }

    static Sprite LoadFirstSprite(string path)
    {
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Sprite sprite)
                return sprite;
        }

        return null;
    }

    static void Save()
    {
        Scene scene = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
