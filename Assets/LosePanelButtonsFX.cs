using System.Collections;
using UnityEngine;

// Анимация кнопок на панели проигрыша:
// кнопки по очереди "выпрыгивают", главная кнопка (реклама +1 жизнь) мягко пульсирует.
// Работает на unscaled time, поэтому анимация идёт и при Time.timeScale = 0.
public class LosePanelButtonsFX : MonoBehaviour
{
    public RectTransform[] buttons;      // порядок появления
    public RectTransform pulseButton;    // кнопка, которая пульсирует
    public float delayBetween = 0.12f;
    public float popDuration = 0.35f;
    public float pulseAmount = 0.05f;
    public float pulseSpeed = 2.2f;

    bool popFinished;

    void OnEnable()
    {
        popFinished = false;
        foreach (var b in buttons)
            if (b != null) b.localScale = Vector3.zero;
        StartCoroutine(PopIn());
    }

    IEnumerator PopIn()
    {
        yield return new WaitForSecondsRealtime(0.25f);
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null) StartCoroutine(Pop(buttons[i]));
            yield return new WaitForSecondsRealtime(delayBetween);
        }
        yield return new WaitForSecondsRealtime(popDuration);
        popFinished = true;
    }

    IEnumerator Pop(RectTransform t)
    {
        float time = 0f;
        while (time < popDuration)
        {
            time += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(time / popDuration);
            t.localScale = Vector3.one * EaseOutBack(k);
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    void Update()
    {
        if (!popFinished || pulseButton == null) return;
        float s = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed * Mathf.PI) * pulseAmount;
        pulseButton.localScale = new Vector3(s, s, 1f);
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }
}
