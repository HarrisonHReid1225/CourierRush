using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Gameplay Loop Settings")]
    public float timeRemaining = 60f;
    public int score = 0;
    private bool hasPackage = false;
    private bool isGameOver = false;

    [Header("UI Text Mesh Pro References")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI objectiveText; 
    public GameObject gameOverPanel;

    [Header("Audio Components")]
    private AudioSource audioSource;
    public AudioClip pickupSFX;
    public AudioClip deliverySFX;

    [Header("Target Visual Feedback")]
    public SpriteRenderer targetSpriteRenderer;
    public Sprite packageSprite;
    public Sprite deliveryZoneSprite;
    public Color packageColor = Color.cyan;
    public Color deliveryColor = Color.gold;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        UpdateUI();
        UpdateTargetVisuals();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (isGameOver) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateUI();
        }
        else
        {
            TriggerGameOver();
        }
    }

    public bool HasPackage() => hasPackage;

    public void OnTargetReached()
    {
        if (isGameOver) return;

        if (!hasPackage)
        {
            // State: Picked up package, now head to drop-off location
            hasPackage = true;
            if (audioSource && pickupSFX) audioSource.PlayOneShot(pickupSFX);
            timeRemaining += 5f; // Small buffer reward
        }
        else
        {
            // State: Complete delivery drop-off, look for a new package
            hasPackage = false;
            score++;
            if (audioSource && deliverySFX) audioSource.PlayOneShot(deliverySFX);
            timeRemaining += 15f; // Major time bonus to expand loop
        }

        UpdateTargetVisuals();
        UpdateUI();
    }

    void UpdateTargetVisuals()
    {
        if (targetSpriteRenderer == null) return;

        if (!hasPackage)
        {
            if (packageSprite != null) targetSpriteRenderer.sprite = packageSprite;
            else targetSpriteRenderer.color = packageColor;
        }
        else
        {
            if (deliveryZoneSprite != null) targetSpriteRenderer.sprite = deliveryZoneSprite;
            else targetSpriteRenderer.color = deliveryColor;
        }
    }

    void UpdateUI()
    {
        if (timerText != null)
            timerText.text = $"TIME: {Mathf.CeilToInt(timeRemaining)}s";
        
        if (scoreText != null)
            scoreText.text = $"DELIVERIES: {score}";

        if (objectiveText != null)
            objectiveText.text = hasPackage ? "GOAL: Drive to Drop-Off!" : "GOAL: Collect Package!";
    }

    void TriggerGameOver()
    {
        isGameOver = true;
        timeRemaining = 0;
        UpdateUI();
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}