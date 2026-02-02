using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Obstacle : MonoBehaviour
{
    [Header("Size Settings")]
    public float minSize = 0.5f;
    public float maxSize = 2.5f;

    [Header("Movement Settings")]
    public float minSpeed = 3f;
    public float maxSpeed = 7f;

    [Range(0, 45)]
    public float maxBounceDeviation = 25f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.gravityScale = 0f;
        rb.linearDamping = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        float randomScale = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomScale, randomScale, 1f);

        bool startFlipped = Random.value > 0.5f;
        spriteRenderer.flipX = startFlipped;

        Vector2 dir = startFlipped ? Vector2.right : Vector2.left;
        dir.y = Random.Range(-0.8f, 0.8f);
        ApplyRandomPhysics(dir.normalized);
    }

    void Update()
    {
        HandleBirdOrientation();
    }

    void FixedUpdate()
    {
        if (rb.linearVelocity.magnitude < minSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * minSpeed;
        }
        if (rb.linearVelocity == Vector2.zero)
        {
            rb.linearVelocity = Random.insideUnitCircle.normalized * minSpeed;
        }
    }

    void HandleBirdOrientation()
    {
        if (rb.linearVelocity.magnitude > 0.1f)
        {
            spriteRenderer.flipX = rb.linearVelocity.x > 0;
            float angle = Mathf.Atan2(rb.linearVelocity.y, Mathf.Abs(rb.linearVelocity.x)) * Mathf.Rad2Deg;
            float finalAngle = spriteRenderer.flipX ? angle : -angle;
            transform.rotation = Quaternion.Euler(0, 0, finalAngle);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) return;

        Vector2 normal = collision.contacts[0].normal;
        Vector2 reflectDir = Vector2.Reflect(rb.linearVelocity.normalized, normal);

        float randomRotation = Random.Range(-maxBounceDeviation, maxBounceDeviation);
        Vector2 chaoticDir = RotateVector(reflectDir, randomRotation);

        ApplyRandomPhysics(chaoticDir);
    }

    void ApplyRandomPhysics(Vector2 direction)
    {
        float newSpeed = Random.Range(minSpeed, maxSpeed);
        rb.linearVelocity = direction * newSpeed;
    }

    Vector2 RotateVector(Vector2 v, float degrees)
    {
        float sin = Mathf.Sin(degrees * Mathf.Deg2Rad);
        float cos = Mathf.Cos(degrees * Mathf.Deg2Rad);
        return new Vector2((cos * v.x) - (sin * v.y), (sin * v.x) + (cos * v.y));
    }
}