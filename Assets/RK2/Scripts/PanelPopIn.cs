using UnityEngine;
using System.Collections;

// RK2: beautiful appearance of a panel (Win, Game Over, Pause, Settings).
// The panel fades in and settles from a bigger size with a small bounce.
// Works with Time.timeScale = 0 because it uses unscaled time.
[RequireComponent(typeof(CanvasGroup))]
public class PanelPopIn : MonoBehaviour
{
    public float duration = 0.45f;
    public float startScale = 1.12f;

    private CanvasGroup group;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        StartCoroutine(Play());
    }

    IEnumerator Play()
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(timer / duration);

            group.alpha = Mathf.Clamp01(t * 2f);

            // "back" easing: goes a little past 1 and returns
            float s = 1.70158f;
            float k = t - 1f;
            float ease = 1f + k * k * ((s + 1f) * k + s);

            SetScale(Mathf.LerpUnclamped(startScale, 1f, ease));
            yield return null;
        }

        group.alpha = 1f;
        SetScale(1f);
    }

    void SetScale(float scale)
    {
        transform.localScale = new Vector3(scale, scale, 1f);
    }

    void OnDisable()
    {
        group.alpha = 1f;
        SetScale(1f);
    }
}
