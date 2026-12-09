using UnityEngine;

public class EnemyBulletA10 : MonoBehaviour
{
    public float speed = 7f;
    public int damage = 1;

    public Sprite[] frames;
    public float frameTime = 0.1f;

    Rigidbody2D rb;
    SpriteRenderer sr;

    float timer;
    int frameIndex = 0;
    float lifeTimer;

    private BulletPool pool;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (frames.Length > 0)
            sr.sprite = frames[0];
    }

    void OnEnable()
    {
        timer = 0f;
        frameIndex = 0;
        lifeTimer = 3f;

        if (frames.Length > 0)
            sr.sprite = frames[0];
    }

    public void SetPool(BulletPool bulletPool)
    {
        pool = bulletPool;
    }

    void Update()
    {
        lifeTimer -= Time.deltaTime;

        if (lifeTimer <= 0f)
        {
            ReturnToPool();
            return;
        }

        if (frames.Length == 0) return;

        timer += Time.deltaTime;

        if (timer >= frameTime)
        {
            timer = 0f;

            frameIndex =
                (frameIndex + 1) % frames.Length;

            sr.sprite = frames[frameIndex];
        }
    }

    public void Launch(Vector2 direction)
    {
        rb.linearVelocity =
            direction.normalized * speed;

        float angle = Mathf.Atan2(
            direction.y, direction.x) * Mathf.Rad2Deg;

        rb.rotation = angle;

        lifeTimer = 3f;
    }

    void ReturnToPool()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        if (pool != null)
            pool.ReturnBullet(gameObject);
        else
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf)
            return;

        Health playerHealth =
            other.GetComponent<Health>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            ReturnToPool();
        }
        else if (!other.isTrigger &&
                 !other.CompareTag("Enemy"))
        {
            ReturnToPool();
        }
    }
}