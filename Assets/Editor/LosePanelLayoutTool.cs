using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools > Forest UI > Style Lose Panel
// Переставляет кнопки панели проигрыша во всех уровнях:
// персонаж со слаймом остаётся слева, кнопки — аккуратной колонкой справа под заголовком.
public static class LosePanelLayoutTool
{
    static readonly string[] Scenes =
    {
        "Assets/Scenes/Forest_Data_A11.unity",
        "Assets/Scenes/Forest_Level1_A11.unity",
        "Assets/Scenes/Forest_Level2_A11.unity",
    };

    // Канвас 800 x 600, Match Width -> по ширине 800 единиц, по высоте ~370 на iPhone в ландшафте.
    const float ColumnX = 120f;

    [MenuItem("Tools/Forest UI/Style Lose Panel (all levels)")]
    static void StyleAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        string current = EditorSceneManager.GetActiveScene().path;
        int done = 0;
        foreach (var path in Scenes)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) continue;
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            if (StyleInScene())
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                done++;
            }
        }
        if (!string.IsNullOrEmpty(current))
            EditorSceneManager.OpenScene(current, OpenSceneMode.Single);

        Debug.Log($"[LosePanel] Кнопки переставлены в {done} сценах.");
    }

    [MenuItem("Tools/Forest UI/Style Lose Panel (current scene)")]
    static void StyleCurrent()
    {
        if (StyleInScene())
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    static bool StyleInScene()
    {
        RectTransform panel = null;
        foreach (var rt in Resources.FindObjectsOfTypeAll<RectTransform>())
        {
            if (rt.name == "LosePanel" && rt.gameObject.scene.IsValid()) { panel = rt; break; }
        }
        if (panel == null) { Debug.LogWarning("[LosePanel] LosePanel не найден в сцене."); return false; }

        var revive = panel.Find("Btn_ReviveAd") as RectTransform;
        var again  = panel.Find("PlayAgainButton") as RectTransform;
        var menu   = panel.Find("MainMenuButton") as RectTransform;

        Undo.RecordObjects(new Object[] { revive, again, menu }, "Style Lose Panel");

        // Главная кнопка — крупнее, сразу под заголовком.
        Place(revive, new Vector2(ColumnX, -2f),   new Vector2(300f, 66f));
        // Второстепенные — чуть меньше, одинаковой ширины, ровная колонка.
        Place(again,  new Vector2(ColumnX, -72f),  new Vector2(250f, 54f));
        Place(menu,   new Vector2(ColumnX, -132f), new Vector2(250f, 54f));

        var fx = panel.GetComponent<LosePanelButtonsFX>();
        if (fx == null) fx = Undo.AddComponent<LosePanelButtonsFX>(panel.gameObject);
        Undo.RecordObject(fx, "Style Lose Panel FX");
        fx.buttons = new[] { revive, again, menu };
        fx.pulseButton = revive;
        EditorUtility.SetDirty(fx);
        return true;
    }

    static void Place(RectTransform rt, Vector2 pos, Vector2 size)
    {
        if (rt == null) return;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        rt.localScale = Vector3.one;
        EditorUtility.SetDirty(rt);
    }
}
