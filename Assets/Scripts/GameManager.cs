using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // UI references
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text lostText;
    [SerializeField] private TMP_Text winText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button nextLevelButton;

    // Gameplay references
    [SerializeField] private CubeSpawner cubeSpawner;
    [SerializeField] private PlayerMovement playerMovement;

    [SerializeField] private int level = 1;
    [SerializeField] private int score = 0;
    [SerializeField] private int maxScore = 5;

    [SerializeField] private bool isFinished = false;

    // Timer values
    [SerializeField] private float timeRemaining = 60f;
    private bool timerIsRunning = true;

    public bool IsFinished
    {
        get { return isFinished; }
        set { isFinished = value; }
    }

    public int Score
    {
        get { return score; }
        set
        {
            score = value;
            UpdateScoreText();
        }
    }

    // Singleton setup and initial UI state
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        winText.gameObject.SetActive(false);
        lostText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        nextLevelButton.gameObject.SetActive(false);
    }

    // Initialize UI values
    void Start()
    {
        UpdateTimerText();
        UpdateScoreText();
    }

    // Handle win/lose conditions and timer
    void Update()
    {
        if (!timerIsRunning && score < maxScore)
        {
            isFinished = true;
            lostText.gameObject.SetActive(true);
            restartButton.gameObject.SetActive(true);
        }

        if (score >= maxScore)
        {
            isFinished = true;
            timerIsRunning = false;
            winText.gameObject.SetActive(true);
            nextLevelButton.gameObject.SetActive(true);
        }

        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerText();
            }
            else
            {
                timeRemaining = 0;
                timerIsRunning = false;
                UpdateTimerText();
            }
        }
    }

    // Restart the game or move to the next level
    public void RestartGame(bool nextLevel)
    {
        isFinished = false;

        playerMovement.Teleport();

        if (nextLevel)
        {
            level++;
            maxScore++;
            levelText.text = "Level " + level;
        }

        // Remove all existing cubes
        var allCubes = FindObjectsByType<StickyCube>(FindObjectsSortMode.None);
        foreach (var cube in allCubes)
            Destroy(cube.gameObject);

        if (cubeSpawner != null)
            cubeSpawner.StartSpawning();

        // Reset game values
        score = 0;
        timeRemaining = 60f;
        timerIsRunning = true;

        // Reset UI
        winText.gameObject.SetActive(false);
        lostText.gameObject.SetActive(false);

        UpdateTimerText();
        UpdateScoreText();

        restartButton.gameObject.SetActive(false);
        nextLevelButton.gameObject.SetActive(false);
    }

    // Update the timer UI text
    void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    // Update the score UI text
    void UpdateScoreText()
    {
        scoreText.text = score + " / " + maxScore;
    }


}
