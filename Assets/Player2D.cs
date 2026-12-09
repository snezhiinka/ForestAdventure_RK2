using UnityEngine;
using UnityEngine.InputSystem;

public class Player2D : MonoBehaviour
{
    public PlayerStats stats;
    public float jumpForce = 12f;
    public float speed = 7f;
    public float fallLimit = -6f;

    public GameManager2D gameManager;
    // A13: Particle effects
    public GameObject coinVFX;
    public GameObject landingVFX;
    private bool wasOnGround = true;


    public bool canJump = true;
    public bool useThreeLives = false;

    private bool onGround;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;

    private int coins;
    private int coinsTotal;
    private Health health;
    private Vector3 startPosition;

    // RK2: last place where the player stood on the ground
    private Vector3 safePosition;
    private float safeTimer;

    public bool HasAllCoins()
    {
        return coins >= coinsTotal;
    }

    public int GetCoinCount()
    {
        return coins;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();

        playerInput = GetComponent<PlayerInput>();

        if (playerInput != null)
        {
            moveAction = playerInput.actions.FindAction("Move");
            jumpAction = playerInput.actions.FindAction("Jump");
        }
    }

    void Start()
    {
        if (stats != null)
        {
            speed = stats.speed;
            jumpForce = stats.jumpForce;
        }

        // Count all coins in the scene
        coinsTotal = GameObject.FindGameObjectsWithTag("Coin").Length;
        health = GetComponent<Health>();
        startPosition = transform.position;
        safePosition = startPosition;
    }

    bool IsDead()
    {
        return health != null && health.IsDead;
    }

    bool UseHearts()
    {
        return useThreeLives && health != null;
    }

    // RK2: used by falling and by the Rewarded Ad revive
    public void MoveToSafePosition()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = safePosition;
    }

    void FixedUpdate()
    {
        float x = 0f;

        // RK2: no control while the Game Over screen is open
        if (IsDead())
        {
            animator.SetFloat("Speed", 0f);
            return;
        }

        if (moveAction != null)
        {
            x = moveAction.ReadValue<Vector2>().x;
        }

        animator.SetFloat("Speed", Mathf.Abs(x));

        if (x != 0)
        {
            spriteRenderer.flipX = x < 0;
        }

        rb.linearVelocity = new Vector2(
            x * speed,
            rb.linearVelocity.y
        );
    }

    void Update()
    {
        Bounds bounds = playerCollider.bounds;
        onGround = false;

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            new Vector2(bounds.center.x, bounds.min.y - 0.05f),
            new Vector2(bounds.size.x * 0.7f, 0.1f),
            0f
        );

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Ground"))
            {
                onGround = true;
                break;
            }
        }

        animator.SetBool("Grounded", onGround);
        // A13: Landing particles
if (onGround && !wasOnGround)
{
    if (landingVFX != null)
    {
        Vector3 feetPosition = new Vector3(
            bounds.center.x,
            bounds.min.y + 0.12f,
            transform.position.z
        );

        Instantiate(landingVFX, feetPosition,
            Quaternion.identity);
    }
}

wasOnGround = onGround;

        // RK2: remember a safe point every 0.25 s while standing
        if (onGround)
        {
            safeTimer -= Time.deltaTime;

            if (safeTimer <= 0f)
            {
                safeTimer = 0.25f;
                safePosition = transform.position;
            }
        }

        if (IsDead())
            return;

        if (canJump && jumpAction != null &&
            jumpAction.WasPressedThisFrame() && onGround)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            // A12: Play the new jump sound
            if (SoundManagerA12.Instance != null)
            {
                SoundManagerA12.Instance.PlayJump();
            }
        }

        if (transform.position.y < fallLimit)
        {
            if (UseHearts())
            {
                // RK2: falling costs one heart, the player
                // returns to the last safe platform
                MoveToSafePosition();
                health.TakeDamage(1);
            }
            else
            {
                gameManager.LoseGame();
            }
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            if (UseHearts())
            {
                // RK2: one heart per touch. Health gives 2 s of
                // invincibility, so one collision = one heart.
                health.TakeDamage(1);
            }
            else
            {
                Debug.Log("Game over");
                gameManager.LoseGame();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
{
    // A13: Coin pickup particles
    if (coinVFX != null)
    {
        Instantiate(coinVFX, other.transform.position,
            Quaternion.identity);
    }

    // RK2: small "+1" popup above the coin
    CoinPopText.Spawn(other.transform.position);

    Destroy(other.gameObject);
    coins++;

            // A12: Use the new coin sound instead of the old AudioSource
            if (SoundManagerA12.Instance != null)
            {
                SoundManagerA12.Instance.PlayCoin();
            }

            Debug.Log("Coins: " + coins + " / " + coinsTotal);
        }

        if (other.CompareTag("Exit"))
        {
            if (coins >= coinsTotal)
            {
                Debug.Log("You win!");
                gameManager.WinGame();
            }
            else
            {
                Debug.Log(
                    "Collect all coins first! " +
                    coins + " / " + coinsTotal
                );
            }
        }
    }
}
