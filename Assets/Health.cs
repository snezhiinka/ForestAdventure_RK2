
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

// Player health: 3 hearts on every level (RK2).
// One script = one health system. Enemies, bullets, hazards and
// falling all call TakeDamage(). Rewarded Ad calls Revive().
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

    // RK2: invincibility after a hit and after a revive
    public float hitInvincibleTime = 2f;
    public float reviveInvincibleTime = 3f;

    private AudioSource audioSource;
    private SpriteRenderer sr;
    private bool invincible = false;
    private Coroutine invincibleRoutine;

    public bool IsDead
    {
        get { return hp <= 0; }
    }

    public int MaxHP
    {
        get { return stats != null ? Mathf.Clamp(stats.maxHP, 1, 3) : 3; }
    }

    void Start()
    {
        hp = MaxHP;

        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        // RK2: find missing references so every level works the same
        if (gameManager == null)
        {
            Player2D player = GetComponent<Player2D>();

            if (player != null && player.gameManager != null)
                gameManager = player.gameManager;
            else
                gameManager = FindFirstObjectByType<GameManager2D>();
        }

        if (hitFlash == null)
            hitFlash = GetComponent<HitFlashA13>();

        if (cameraShake == null)
            cameraShake = FindFirstObjectByType<CameraFollowA10>();

        if (hitStop == null)
            hitStop = FindFirstObjectByType<HitStopA13>();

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
            Die();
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

        MakeInvincible(hitInvincibleTime);
    }

    void Die()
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
    }

    // RK2: called after a confirmed Rewarded Ad
    public void Revive(int amount)
    {
        hp = Mathf.Clamp(amount, 1, MaxHP);
        UpdateHearts();

        MakeInvincible(reviveInvincibleTime);

        if (audioSource != null && healClip != null)
            audioSource.PlayOneShot(healClip);
    }

    public void MakeInvincible(float seconds)
    {
        if (invincibleRoutine != null)
            StopCoroutine(invincibleRoutine);

        invincibleRoutine = StartCoroutine(Invincibility(seconds));
    }

    IEnumerator Invincibility(float seconds)
    {
        invincible = true;

        // RK2: the player blinks while invincible
        float timer = 0f;

        while (timer < seconds)
        {
            if (sr != null)
                sr.enabled = Mathf.FloorToInt(timer * 10f) % 2 == 0;

            timer += Time.deltaTime;
            yield return null;
        }

        if (sr != null)
            sr.enabled = true;

        invincible = false;
        invincibleRoutine = null;
    }

    public void Heal(int amount)
    {
        if (hp <= 0) return;

        hp = Mathf.Min(hp + amount, MaxHP);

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
