using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MovingEnemy : MonoBehaviour
{
    [Header("Move Settings")]
    public float amplitude = 1.2f;
    public float speed = 1.5f;
    public float minX = -2.7f;
    public float maxX = 2.7f;

    private Rigidbody2D enemyRigidbody;
    private Vector2 basePosition;
    private float randomTimeOffset;

    void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();

        if (enemyRigidbody == null)
        {
            enemyRigidbody = gameObject.AddComponent<Rigidbody2D>();
        }

        enemyRigidbody.bodyType = RigidbodyType2D.Kinematic;
        enemyRigidbody.gravityScale = 0f;
        enemyRigidbody.freezeRotation = true;

        randomTimeOffset = Random.Range(0f, 100f);
    }

    void Start()
    {
        basePosition = enemyRigidbody.position;
    }

    void FixedUpdate()
    {
        float nextX = basePosition.x + Mathf.Sin((Time.time + randomTimeOffset) * speed) * amplitude;
        nextX = Mathf.Clamp(nextX, minX, maxX);

        Vector2 nextPosition = new Vector2(nextX, enemyRigidbody.position.y);
        enemyRigidbody.MovePosition(nextPosition);
    }
}