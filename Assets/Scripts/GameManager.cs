using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Interactables; // Required for grab checks!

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

        // 🧹 1. Clean up old projectiles safely right as you step ON the tile!
        ClearAllProjectiles();

        // 🪓 2. Spawn/Reset a fresh axe on the table for this new round!
        if (AxeSpawner.Instance != null)
        {
            AxeSpawner.Instance.ResetSpawner();
        }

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

        resultText.gameObject.SetActive(false);

        timerText.gameObject.SetActive(true);
        scoreText.gameObject.SetActive(true);
        scoreText.text = "Score: 0";

        timerText.text = "GET READY!";
        yield return new WaitForSeconds(1.5f);

        for (int i = 3; i > 0; i--)
        {
            timerText.text = i.ToString();
            yield return new WaitForSeconds(1f);
        }

        timerText.text = "GO!";
        yield return new WaitForSeconds(0.5f);

        isCountingDown = false;
        isGameActive = true;
        timeRemaining = gameDuration;

        while (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            timerText.text = $"Time: {Mathf.Max(0, timeRemaining):F1}s";
            yield return null;
        }

        isGameActive = false;
        timerText.text = "TIME'S UP!";
        yield return new WaitForSeconds(1f);

        timerText.gameObject.SetActive(false);
        scoreText.gameObject.SetActive(false);

        resultText.gameObject.SetActive(true);
        resultText.text = $"You scored:\n{currentScore} points!";
    }

    public void AddPoints(int points)
    {
        if (!isGameActive) return;

        currentScore += points;
        scoreText.text = $"Score: {currentScore}";
    }

    private void ClearAllProjectiles()
    {
        // 1. Find and destroy arrows (with safety filters)
        GameObject[] allObjects = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject obj in allObjects)
        {
            if (obj != null && (obj.name.Contains("StickingArrow") || obj.name.Contains("Arrow")))
            {
                // SAFETY CHECK A: Is the player actively grabbing this arrow?
                var grab = obj.GetComponent<XRGrabInteractable>();
                if (grab != null && grab.isSelected)
                {
                    continue; // Skip destroying!
                }

                // SAFETY CHECK B: Is the arrow notched on the bow or held in a hand?
                if (IsAttachedToPlayer(obj.transform))
                {
                    continue; // Skip destroying!
                }

                Destroy(obj);
            }
        }

        // 2. Find and destroy all axes tagged as "ThrownAxe"
        GameObject[] thrownAxes = GameObject.FindGameObjectsWithTag("ThrownAxe");
        foreach (GameObject axe in thrownAxes)
        {
            if (axe != null)
            {
                // SAFETY CHECK C: Is the player holding this axe in their hand?
                var grab = axe.GetComponent<XRGrabInteractable>();
                if (grab != null && grab.isSelected)
                {
                    continue; // Skip destroying! Keep it in the player's hand!
                }

                Destroy(axe);
            }
        }

        Debug.Log("Cleaned up old arrows and axes safely!");
    }

    // Helper method to check if an object is parented to the player, hands, or bow
    private bool IsAttachedToPlayer(Transform t)
    {
        Transform current = t.parent;
        while (current != null)
        {
            string parentName = current.name.ToLower();
            if (parentName.Contains("bow") ||
                parentName.Contains("hand") ||
                parentName.Contains("controller") ||
                parentName.Contains("string") ||
                parentName.Contains("rig"))
            {
                return true; // It's attached to the player's equipment!
            }
            current = current.parent;
        }
        return false;
    }

    private void ResetGameUI()
    {
        isGameActive = false;
        isCountingDown = false;
        currentScore = 0;

        // NOTE: We no longer trigger AxeSpawner.ResetSpawner() here.
        // This keeps the table quiet when stepping off, so you can walk up and look at targets.

        timerText.gameObject.SetActive(true);
        timerText.text = "Step on the Tile to Start!";

        scoreText.gameObject.SetActive(false);
        resultText.gameObject.SetActive(false);
    }
}