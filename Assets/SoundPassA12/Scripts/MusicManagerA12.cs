using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MusicManagerA12 : MonoBehaviour
{
    public static MusicManagerA12 Instance;

    public AudioClip menuMusic;
    public AudioClip levelMusic;
    public AudioMixerGroup musicDuckGroup;

    [Header("Exact menu scene names from Build Settings")]
    public string[] menuSceneNames = { "MainMenu", "LevelSelectMenu" };

    public float fadeSeconds = 1.2f;

    private AudioSource first;
    private AudioSource second;
    private AudioSource current;
    private Coroutine fadeRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        first = CreateMusicSource();
        second = CreateMusicSource();
        SceneManager.sceneLoaded += SceneLoaded;
    }

    void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    AudioSource CreateMusicSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = 0f;
        source.outputAudioMixerGroup = musicDuckGroup;
        return source;
    }

    void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    void PlayMusicForScene(string sceneName)
    {
        bool isMenu = false;
        foreach (string name in menuSceneNames)
        {
            if (name == sceneName) isMenu = true;
        }

        if (isMenu) PlayMenuMusic();
        else PlayLevelMusic();
    }

    public void PlayMenuMusic()  { SwitchTo(menuMusic); }
    public void PlayLevelMusic() { SwitchTo(levelMusic); }

    void SwitchTo(AudioClip clip)
    {
        if (clip == null) return;
        if (current != null && current.clip == clip && current.isPlaying) return;

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(Crossfade(clip));
    }

    IEnumerator Crossfade(AudioClip clip)
    {
        AudioSource oldSource = current;
        AudioSource newSource = oldSource == first ? second : first;
        newSource.Stop();
        newSource.clip = clip;
        newSource.volume = 0f;
        newSource.Play();

        float startingVolume = oldSource != null ? oldSource.volume : 0f;
        float seconds = Mathf.Max(0.05f, fadeSeconds);
        float elapsed = 0f;

        while (elapsed < seconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / seconds);
            newSource.volume = progress;
            if (oldSource != null) oldSource.volume = startingVolume * (1f - progress);
            yield return null;
        }

        newSource.volume = 1f;
        if (oldSource != null) oldSource.Stop();
        current = newSource;
        fadeRoutine = null;
    }

    void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= SceneLoaded;
    }
}
