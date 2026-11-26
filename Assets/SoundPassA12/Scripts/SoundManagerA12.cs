using UnityEngine;
using UnityEngine.Audio;

public class SoundManagerA12 : MonoBehaviour
{
    public static SoundManagerA12 Instance;

    [Header("Set the SFX group from AudioMixer")]
    public AudioMixerGroup sfxGroup;

    [Header("Drag audio clips here")]
    public AudioClip jump;
    public AudioClip hit;
    public AudioClip coin;
    public AudioClip enemyWarning;
    public AudioClip playerDeath;
    public AudioClip uiClick;
    public AudioClip victory;
    public AudioClip defeat;
    public AudioClip enemyShoot;
    public AudioClip enemyCharge;

    private AudioSource[] sources = new AudioSource[4];
    private int nextSource = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < sources.Length; i++)
        {
            sources[i] = gameObject.AddComponent<AudioSource>();
            sources[i].playOnAwake = false;
            sources[i].spatialBlend = 0f;
            sources[i].outputAudioMixerGroup = sfxGroup;
        }
    }

    void PlaySound(AudioClip clip, bool varyPitch = false)
    {
        if (clip == null) return;

        AudioSource source = sources[nextSource];
        nextSource = (nextSource + 1) % sources.Length;

        source.Stop();
        source.pitch = varyPitch ? Random.Range(0.92f, 1.08f) : 1f;
        source.clip = clip;
        source.Play();
    }

    public void PlayJump()         { PlaySound(jump, true); }
    public void PlayHit()          { PlaySound(hit, true); }
    public void PlayCoin()         { PlaySound(coin, true); }
    public void PlayEnemyWarning() { PlaySound(enemyWarning); }
    public void PlayPlayerDeath()  { PlaySound(playerDeath); }
    public void PlayUIClick()      { PlaySound(uiClick, true); }
    public void PlayVictory()      { PlaySound(victory); }
    public void PlayDefeat()       { PlaySound(defeat); }
    public void PlayEnemyShoot()   { PlaySound(enemyShoot, true); }
    public void PlayEnemyCharge()  { PlaySound(enemyCharge); }
}
