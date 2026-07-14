using UnityEngine;

public class TargetRing : MonoBehaviour, IHittable
{
    [Header("Scoring Setup")]
    [Tooltip("How many points this specific circle ring awards the player.")]
    public int pointValue = 10;

    public void GetHit()
    {
        Debug.Log($"Target Hit! You scored {pointValue} points on ring: {gameObject.name}!");

        // This sends the points directly to our new GameManager!
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddPoints(pointValue);
        }
    }
}