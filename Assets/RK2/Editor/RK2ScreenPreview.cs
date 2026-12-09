using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using TMPro;

// RK2 helper for checking the design without Play Mode:
// renders menus and Game Over screens to PNG files (EN / RU / KK).
// Scenes are opened only in memory and are NOT saved.
public static class RK2ScreenPreview
{
    const int Width = 2532;   // iPhone landscape, like the Simulator
    const int Height = 1170;

    static string outputFolder;

    [MenuItem("Tools/Magic Forest/Debug: Render Preview Screens")]
    public static void RenderAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        outputFolder = Path.Combine(Directory.GetCurrentDirectory(),
            "Temp", "RK2Preview");
        Directory.CreateDirectory(outputFolder);

        string menu = "Assets/Scenes/Main menu.unity";
        string level = "Assets/Scenes/Forest_Level1_A11.unity";

        Shot(menu, "MainPanel", "kk", "menu_main_kk");
        Shot(menu, "MainPanel", "ru", "menu_main_ru");
        Shot(menu, "SettingsPanel", "en", "settings_en");
        Shot(menu, "SettingsPanel", "kk", "settings_kk");
        Shot(menu, "LevelPanel", "ru", "levels_ru");
        Shot(menu, "LevelPanel", "kk", "levels_kk");
        Shot(menu, "ResetConfirmPanel", "kk", "reset_kk");
        Shot(level, "lose", "en", "lose_en");
        Shot(level, "lose", "kk", "lose_kk");
        Shot(level, "win", "ru", "win_ru");
        Shot(level, "pause", "kk", "pause_kk");

        EditorSceneManager.OpenScene(menu);
        Debug.Log("RK2 preview saved to " + outputFolder);
    }

    static void Shot(string scenePath, string panel, string language,
        string fileName)
    {
        EditorSceneManager.OpenScene(scenePath);

        GameObject target = FindPanel(panel, language);
        if (target == null)
        {
            Debug.LogWarning("RK2 preview: panel not found: " + panel);
            return;
        }

        target.SetActive(true);
        for (Transform t = target.transform.parent; t != null; t = t.parent)
            t.gameObject.SetActive(true);

        Canvas canvas = target.GetComponentInParent<Canvas>(true).rootCanvas;

        Debug.Log("RK2 preview " + fileName + ": canvas " + canvas.name +
            " mode " + canvas.renderMode + " panel " + target.name);

        GameObject camObject = new GameObject("PreviewCamera");
        Camera cam = camObject.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.orthographic = true;
        cam.cullingMask = 1 << canvas.gameObject.layer;
        camObject.transform.position = new Vector3(0f, 0f, -5000f);

        RenderTexture rt = new RenderTexture(Width, Height, 24);
        cam.targetTexture = rt;

        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 5f;

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            typeof(CanvasScaler).GetMethod("Handle",
                    BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(scaler, null);
        }

        Canvas.ForceUpdateCanvases();
        Translate(language);
        Canvas.ForceUpdateCanvases();

        MethodInfo fit = typeof(ButtonTextFitter).GetMethod("Fit",
            BindingFlags.Instance | BindingFlags.NonPublic);
        foreach (ButtonTextFitter f in Object.FindObjectsByType<ButtonTextFitter>(
                     FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            fit.Invoke(f, null);
        }

        Canvas.ForceUpdateCanvases();
        cam.Render();

        RenderTexture.active = rt;
        Texture2D image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
        image.Apply();
        RenderTexture.active = null;

        File.WriteAllBytes(Path.Combine(outputFolder, fileName + ".png"),
            image.EncodeToPNG());

        cam.targetTexture = null;
        Object.DestroyImmediate(image);
        Object.DestroyImmediate(rt);
    }

    static GameObject FindPanel(string panel, string language)
    {
        if (panel == "lose" || panel == "win" || panel == "pause")
        {
            Player2D player = Object.FindFirstObjectByType<Player2D>(
                FindObjectsInactive.Include);
            GameManager2D manager = player != null ? player.gameManager : null;
            if (manager == null) return null;

            if (panel == "lose")
            {
                Image image = manager.losePanel.GetComponent<Image>();
                Sprite bg = LoadSprite("Assets/Art/Lose_" +
                    language.ToUpper() + ".png");
                if (image != null && bg != null) image.sprite = bg;
                return manager.losePanel;
            }

            if (panel == "win")
            {
                Image image = manager.winPanel.GetComponent<Image>();
                Sprite bg = LoadSprite("Assets/Art/Win_" +
                    language.ToUpper() + ".png");
                if (image != null && bg != null) image.sprite = bg;
                return manager.winPanel;
            }

            return manager.pausePanel;
        }

        foreach (Transform t in Object.FindObjectsByType<Transform>(
                     FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (t.name == panel) return t.gameObject;
        }

        return null;
    }

    static Sprite LoadSprite(string path)
    {
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (o is Sprite s) return s;
        }

        return null;
    }

    // same work as AutoLocalizeUI does in the game
    static void Translate(string language)
    {
        GameObject helper = new GameObject("PreviewLocalizer");
        AutoLocalizeUI localizer = helper.AddComponent<AutoLocalizeUI>();

        Dictionary<string, string> keys = (Dictionary<string, string>)
            typeof(AutoLocalizeUI).GetField("keys",
                    BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(localizer);

        MethodInfo setupSize = typeof(AutoLocalizeUI).GetMethod(
            "SetupTextSize", BindingFlags.Instance | BindingFlags.NonPublic);

        StringTableCollection collection =
            LocalizationEditorSettings.GetStringTableCollection("UI_Texts");
        StringTable table = collection.GetTable(
            new LocaleIdentifier(language)) as StringTable;

        foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(
                     FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string key;
            if (!keys.TryGetValue(text.text.Trim().ToUpperInvariant(), out key))
                continue;

            setupSize.Invoke(localizer, new object[] { text });

            StringTableEntry entry = table != null ? table.GetEntry(key) : null;
            if (entry != null && !string.IsNullOrEmpty(entry.Value))
                text.text = entry.Value.ToUpperInvariant();
        }
    }
}
