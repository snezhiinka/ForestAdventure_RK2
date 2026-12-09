using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

// RK2: smooth fade to dark and back between scenes.
// It creates itself when the game starts, so no scene setup is needed.
// Use SceneFader.LoadScene("SceneName") instead of SceneManager.LoadScene.
public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance;

    public float fadeTime = 0.35f;

    // soft dark-violet colour that fits the Magic Forest palette
    private Color fadeColor = new Color(0.16f, 0.07f, 0.15f, 1f);

    private Image fadeImage;
    private bool isLoading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CreateFader()
    {
        if (Instance != null) return;

        GameObject faderObject = new GameObject("SceneFader_RK2");
        faderObject.AddComponent<SceneFader>();
    }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Canvas above every other UI
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        GameObject imageObject = new GameObject("Fade");
        imageObject.transform.SetParent(transform, false);

        fadeImage = imageObject.AddComponent<Image>();
        fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);
        fadeImage.raycastTarget = false;

        RectTransform rect = fadeImage.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public static void LoadScene(string sceneName)
    {
        if (Instance == null)
        {
            SceneManager.LoadScene(sceneName);
            return;
        }

        Instance.StartLoad(sceneName);
    }

    void StartLoad(string sceneName)
    {
        if (isLoading) return;

        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    IEnumerator FadeOutAndLoad(string sceneName)
    {
        isLoading = true;

        // block clicks during the transition
        fadeImage.raycastTarget = true;

        yield return Fade(0f, 1f);

        SceneManager.LoadScene(sceneName);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopAllCoroutines();
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        isLoading = false;
        fadeImage.raycastTarget = true;

        SetAlpha(1f);

        // one frame so the new scene can draw first
        yield return null;
        yield return Fade(1f, 0f);

        fadeImage.raycastTarget = false;
    }

    IEnumerator Fade(float from, float to)
    {
        float timer = 0f;

        // unscaled time: works even when Time.timeScale = 0
        while (timer < fadeTime)
        {
            timer += Time.unscaledDeltaTime;
            SetAlpha(Mathf.Lerp(from, to, timer / fadeTime));
            yield return null;
        }

        SetAlpha(to);
    }

    void SetAlpha(float alpha)
    {
        Color c = fadeColor;
        c.a = alpha;
        fadeImage.color = c;
    }

    void OnDestroy()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }
}
