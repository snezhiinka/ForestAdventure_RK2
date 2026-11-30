
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public int hp = 3;
    public PlayerStats stats;

    public AudioClip hurtClip;
    public AudioClip healClip;

    public GameManager2D gameManager;

    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;

    // A13: Particle effects
    public GameObject hitVFX;
    public GameObject deathVFX;
    public CameraFollowA10 cameraShake;
    public HitStopA13 hitStop;

    public HitFlashA13 hitFlash;

    private AudioSource audioSource;
    private SpriteRenderer sr;
    private bool invincible = false;

    void Start()
    {
        if (stats != null)
        {
            hp = Mathf.Clamp(stats.maxHP, 1, 3);
        }

        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        UpdateHearts();
    }

    public void TakeDamage(int dmg)
    {
        if (invincible || hp <= 0) return;

        hp -= dmg;
        hp = Mathf.Max(hp, 0);

        UpdateHearts();
        // A13: Shader hit flash
        if (hitFlash != null)
        {
            hitFlash.Flash();
        }

        // A13: Hit particles
        if (hitVFX != null)
        {
            Instantiate(hitVFX, transform.position,
                Quaternion.identity);
        }

        // A12: Hit sound
        if (SoundManagerA12.Instance != null)
        {
            SoundManagerA12.Instance.PlayHit();
        }
        else if (audioSource != null && hurtClip != null)
        {
            audioSource.PlayOneShot(hurtClip);
        }

        Debug.Log("Player HP: " + hp);

        if (hp <= 0)
        {
            // A13: Death particles
            if (deathVFX != null)
            {
                Instantiate(deathVFX, transform.position,
                    Quaternion.identity);
            }

            // A12: Player death sound
            if (SoundManagerA12.Instance != null)
            {
                SoundManagerA12.Instance.PlayPlayerDeath();
            }

            if (gameManager != null)
                gameManager.LoseGame();
            else
                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().name
                );

            return;
        }
        // A13: Screen Shake
        if (cameraShake != null)
        {
            cameraShake.Shake();
        }

        // A13: Hit Stop
        if (hitStop != null)
        {
            hitStop.StopTime();
        }

        StartCoroutine(Invincibility());
    }

    IEnumerator Invincibility()
    {
        invincible = true;

        yield return new WaitForSeconds(2f);

        invincible = false;
    }


    public void Heal(int amount)
    {
        if (hp <= 0) return;

        int maxHP = stats != null
            ? Mathf.Clamp(stats.maxHP, 1, 3)
            : 3;

        hp = Mathf.Min(hp + amount, maxHP);

        UpdateHearts();

        if (audioSource != null && healClip != null)
            audioSource.PlayOneShot(healClip);
    }

    void UpdateHearts()
    {
        if (heart1 != null)
            heart1.SetActive(hp >= 1);

        if (heart2 != null)
            heart2.SetActive(hp >= 2);

        if (heart3 != null)
            heart3.SetActive(hp >= 3);
    }
}
