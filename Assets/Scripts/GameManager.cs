using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI resultText;

    [Header("Game Settings")]
    [SerializeField] private float gameDuration = 10f;

    private int currentScore = 0;
    private float timeRemaining;
    private bool isGameActive = false;
    private bool isCountingDown = false;
    private Coroutine gameCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        ResetGameUI();
    }

    public void StartGameSequence()
    {
        if (isGameActive || isCountingDown) return;
        gameCoroutine = StartCoroutine(PlayGameFlow());
    }

    public void StopAndResetGame()
    {
        if (gameCoroutine != null)
        {
            StopCoroutine(gameCoroutine);
        }
        ResetGameUI();
    }

    private IEnumerator PlayGameFlow()
    {
        isCountingDown = true;
        currentScore = 0;

        // Hide final results when starting fresh
        resultText.gameObject.SetActive(false);

        // Show the countdown/timer and score UI
        timerText.gameObject.SetActive(true);
        scoreText.gameObject.SetActive(true);
        scoreText.text = "Score: 0";

        // Countdown sequence
        timerText.text = "GET READY!";
        yield return new WaitForSeconds(1.5f);

        for (int i = 3; i > 0; i--)
        {
            timerText.text = i.ToString();
            yield return new WaitForSeconds(1f);
        }

        timerText.text = "GO!";
        yield return new WaitForSeconds(0.5f);

        // Start the main game
        isCountingDown = false;
        isGameActive = true;
        timeRemaining = gameDuration;

        while (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            timerText.text = $"Time: {Mathf.Max(0, timeRemaining):F1}s";
            yield return null;
        }

        // Game Over sequence
        isGameActive = false;
        timerText.text = "TIME'S UP!";
        yield return new WaitForSeconds(1f);

        // Hide timer and ongoing score, show the final score big and clear!
        timerText.gameObject.SetActive(false);
        scoreText.gameObject.SetActive(false); // <-- Hidden so it doesn't overlap!

        resultText.gameObject.SetActive(true);
        resultText.text = $"You scored:\n{currentScore} points!";
    }

    public void AddPoints(int points)
    {
        if (!isGameActive) return;

        currentScore += points;
        scoreText.text = $"Score: {currentScore}";
    }

    private void ResetGameUI()
    {
        isGameActive = false;
        isCountingDown = false;
        currentScore = 0;

        // 1. FIND AND DESTROY ALL PHYSICAL ARROWS STILL IN THE SCENE
        GameObject[] allObjects = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject obj in allObjects)
        {
            // This grabs any active clones of StickingArrow or flying Arrow
            if (obj.name.Contains("StickingArrow") || obj.name.Contains("Arrow"))
            {
                Destroy(obj);
            }
        }

        // 2. Reset the scoreboard UI elements
        timerText.gameObject.SetActive(true);
        timerText.text = "Step on the Tile to Start!";

        scoreText.gameObject.SetActive(false);
        resultText.gameObject.SetActive(false);
    }
}