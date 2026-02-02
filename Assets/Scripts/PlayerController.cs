using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    private float elapsedTime = 0f;
    private float score = 0f;
    private Label scoreText;
    private Label highScore;
    private Button restartButton;
    private Button homeButton;

    public float scoreMultiplier = 10f;
    public float thrustForce = 10f;
    public float maxSpeed = 5f;
    public UIDocument uiDocument;

    public GameObject explossionEffect;
    public GameObject borderParent;
    public GameObject gridBorder;

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        var root = uiDocument.rootVisualElement;

        scoreText = root.Q<Label>("ScoreLabel");
        highScore = root.Q<Label>("HighScore");
        restartButton = root.Q<Button>("RestartButton");
        homeButton = root.Q<Button>("HomeButton");

        if (highScore != null)
        {
            highScore.style.display = DisplayStyle.None;
        }

        if (restartButton != null)
        {
            restartButton.style.display = DisplayStyle.None;
            restartButton.clicked += ReloadScene;
        }

        if (homeButton != null)
        {
            homeButton.clicked += () => SceneManager.LoadScene("MainScreen");
        }

        rb.gravityScale = 0f;
    }

    void Update()
    {
        MovePlayer();
        UpdateScore();
        HandleVisuals();
    }

    void UpdateScore()
    {
        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        if (scoreText != null) scoreText.text = "SCORE: " + score;
    }

    void UpdateHighScoreDisplay()
    {
        if (highScore != null)
        {
            float currentHigh = PlayerPrefs.GetFloat("HighScore", 0);
            highScore.text = "BEST: " + currentHigh;
            highScore.style.display = DisplayStyle.Flex;
        }
    }

    void MovePlayer()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            Vector2 direction = (mousePos - (Vector3)transform.position).normalized;
            rb.AddForce(direction * thrustForce);

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
    }

    void HandleVisuals()
    {
        if (spriteRenderer != null && rb.linearVelocity.magnitude > 0.1f)
        {
            spriteRenderer.flipX = rb.linearVelocity.x > 0;
            float angle = Mathf.Atan2(rb.linearVelocity.y, Mathf.Abs(rb.linearVelocity.x)) * Mathf.Rad2Deg;
            float finalAngle = spriteRenderer.flipX ? angle : -angle;
            transform.rotation = Quaternion.Euler(0, 0, finalAngle);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.Contains("Obstacle") || other.gameObject.name.Contains("Border"))
        {
            GameOver();
        }
    }

    void GameOver()
    {
        float currentHigh = PlayerPrefs.GetFloat("HighScore", 0);
        if (score > currentHigh)
        {
            PlayerPrefs.SetFloat("HighScore", score);
            PlayerPrefs.Save();
        }

        UpdateHighScoreDisplay();

        if (explossionEffect != null)
            Instantiate(explossionEffect, transform.position, Quaternion.identity);

        if (borderParent != null) borderParent.SetActive(false);
        if (gridBorder != null) gridBorder.SetActive(false);

        if (restartButton != null) restartButton.style.display = DisplayStyle.Flex;

        gameObject.SetActive(false);
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}