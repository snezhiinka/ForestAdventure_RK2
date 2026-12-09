using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

// RK2: makes the text on SIMILAR buttons the same size.
// It sits on a panel (the parent of the buttons). Buttons with the same
// sprite and about the same height are one group. For every group we find
// the biggest size that fits the LONGEST word, and use it for all buttons.
// So "PLAY" and "ПОЛИТИКА" on similar plaques look equal in every language.
public class ButtonTextFitter : MonoBehaviour
{
    static readonly List<ButtonTextFitter> all =
        new List<ButtonTextFitter>();

    // the size from the scene = the biggest allowed size
    readonly Dictionary<TMP_Text, float> baseSizes =
        new Dictionary<TMP_Text, float>();

    public static void RefitAll()
    {
        foreach (ButtonTextFitter fitter in all)
        {
            if (fitter != null && fitter.isActiveAndEnabled)
                fitter.Refit();
        }
    }

    void OnEnable()
    {
        all.Add(this);
        Refit();
    }

    void OnDisable()
    {
        all.Remove(this);
    }

    public void Refit()
    {
        StopAllCoroutines();
        StartCoroutine(FitNextFrame());
    }

    IEnumerator FitNextFrame()
    {
        // wait one frame so the layout and new texts are ready
        yield return null;
        Fit();
    }

    void Fit()
    {
        Dictionary<string, List<TMP_Text>> groups =
            new Dictionary<string, List<TMP_Text>>();

        foreach (Transform child in transform)
        {
            if (!child.gameObject.activeInHierarchy) continue;

            Button button = child.GetComponent<Button>();
            if (button == null) continue;

            TMP_Text text = child.GetComponentInChildren<TMP_Text>();
            if (text == null) continue;

            Image image = child.GetComponent<Image>();
            string spriteName =
                image != null && image.sprite != null
                ? image.sprite.name : "none";

            float height = ((RectTransform)child).rect.height;
            string key = spriteName + "_" +
                Mathf.RoundToInt(height / 15f);

            if (!groups.ContainsKey(key))
                groups.Add(key, new List<TMP_Text>());

            groups[key].Add(text);
        }

        foreach (List<TMP_Text> group in groups.Values)
        {
            float smallest = float.MaxValue;

            // 1. let TMP find the best size for every button
            foreach (TMP_Text text in group)
            {
                if (!baseSizes.ContainsKey(text))
                    baseSizes.Add(text, text.fontSize);

                float maxSize = Mathf.Min(
                    baseSizes[text],
                    text.rectTransform.rect.height * 0.9f);

                text.enableAutoSizing = true;
                text.fontSizeMin = 8f;
                text.fontSizeMax = Mathf.Max(maxSize, 8f);
                text.ForceMeshUpdate();

                smallest = Mathf.Min(smallest, text.fontSize);
            }

            // 2. use the smallest size for the whole group
            foreach (TMP_Text text in group)
            {
                text.enableAutoSizing = false;
                text.fontSize = smallest;
            }
        }
    }
}
