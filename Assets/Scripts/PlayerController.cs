using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    public CharacterVisual characterVisual;

    [Header("Fall Settings")]
    public float gravityScale = 0.35f;
    public float maxFallSpeed = 3.8f;
    public float maxHorizontalSpeed = 5.5f;

    [Header("Collision Size")]
    public float colliderRadius = 0.4f;

    [Header("Visual Size")]
    public float playerWorldSize = 0.8f;

    private Rigidbody2D playerRigidbody;
    private CircleCollider2D circleCollider;
    private Vector3 startPosition;

    void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        circleCollider = GetComponent<CircleCollider2D>();

        if (characterVisual == null)
        {
            characterVisual = GetComponentInChildren<CharacterVisual>(true);
        }

        startPosition = transform.position;
    }

    void Start()
    {
        SetupCollider();
        ApplyCustomPlayerImage();
        ResetPlayer();
    }

    void FixedUpdate()
    {
        LimitVelocity();
    }

    void SetupCollider()
    {
        if (circleCollider == null)
        {
            circleCollider = gameObject.AddComponent<CircleCollider2D>();
        }

        circleCollider.radius = colliderRadius;
        circleCollider.offset = Vector2.zero;
    }

    void LimitVelocity()
    {
        if (playerRigidbody == null)
        {
            return;
        }

        Vector2 velocity = playerRigidbody.velocity;

        if (velocity.y < -maxFallSpeed)
        {
            velocity.y = -maxFallSpeed;
        }

        velocity.x = Mathf.Clamp(velocity.x, -maxHorizontalSpeed, maxHorizontalSpeed);

        playerRigidbody.velocity = velocity;
    }

    public void ResetPlayer()
    {
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        if (playerRigidbody != null)
        {
            playerRigidbody.velocity = Vector2.zero;
            playerRigidbody.angularVelocity = 0f;
            playerRigidbody.gravityScale = gravityScale;
        }

        SetupCollider();
    }

    public void ApplyCustomPlayerImage()
    {
        if (characterVisual == null)
        {
            return;
        }

        characterVisual.worldSize = playerWorldSize;

        Sprite customSprite = CustomImageStore.LoadPlayerSprite();

        if (customSprite != null)
        {
            characterVisual.ApplySprite(customSprite);
        }
        else
        {
            characterVisual.FitToWorldSize();
        }
    }

    public void SetPlayerVisualVisible(bool isVisible)
    {
        if (characterVisual == null)
        {
            return;
        }

        characterVisual.gameObject.SetActive(isVisible);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (gameManager != null)
            {
                gameManager.GameOver();
            }
        }
    }
}