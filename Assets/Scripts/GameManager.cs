using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    // public float timeLimit = 30f;
    // public int totalGems = 10;

    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI messageText;
    public Button restartButton;

    [Header("References")]
    public EnemyChase enemy;

    private int gemsCollected = 0;
    private float timeRemaining;
    private bool gameActive = false;
    private bool gameEnded = false;

    private Camera mainCam;
    private Vector3 camOriginalPos;
    private float shakeTimer = 0f;
    private float shakeMagnitude = 0.15f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // timeRemaining = timeLimit;
        gameActive = true;
        mainCam = Camera.main;
        camOriginalPos = mainCam.transform.localPosition;

        messageText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        restartButton.onClick.AddListener(RestartGame);

        UpdateUI();
    }

    void Update()
    {
        if (!gameActive || gameEnded) return;

        // timeRemaining -= Time.deltaTime;
        // if (timeRemaining <= 0f)
        // {
        //     timeRemaining = 0f;
        //     TriggerLose("Time's up!");
        // }

        if (shakeTimer > 0)
        {
            mainCam.transform.localPosition = camOriginalPos + Random.insideUnitSphere * shakeMagnitude;
            shakeTimer -= Time.deltaTime;
            if (shakeTimer <= 0)
                mainCam.transform.localPosition = camOriginalPos;
        }

        if (enemy != null)
        {
            float urgency = Mathf.Clamp01(gemsCollected / 20f);
            float newSpeed = 4f + urgency * 6f;

            enemy.SetSpeed(newSpeed);
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = $"Gems: {gemsCollected}";
        timerText.text = $"Survival Mode";
        // timerText.color = timeRemaining < 10f ? Color.red : Color.white;
    }

    public void CollectGem()
    {
        gemsCollected++;
        TriggerScreenShake(0.15f, 0.1f);

        // if (gemsCollected >= totalGems)
        //     TriggerWin();
    }

    // public void TriggerWin()
    // {
    //     gameActive = false;
    //     gameEnded = true;
    //     messageText.gameObject.SetActive(true);
    //     messageText.text = "YOU WIN!\nAll gems collected!";
    //     messageText.color = Color.green;
    //     restartButton.gameObject.SetActive(true);
    // }

    public void TriggerLose(string reason)
    {
        if (gameEnded) return;
        gameActive = false;
        gameEnded = true;
        TriggerScreenShake(0.4f, 0.5f);
        messageText.gameObject.SetActive(true);
        messageText.text = $"GAME OVER\n{reason}";
        messageText.color = Color.red;
        restartButton.gameObject.SetActive(true);
    }

    public bool IsGameActive() => gameActive && !gameEnded;

    public void TriggerScreenShake(float magnitude, float duration)
    {
        shakeMagnitude = magnitude;
        shakeTimer = duration;
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}