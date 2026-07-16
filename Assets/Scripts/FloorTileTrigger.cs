using UnityEngine;

public class FloorTileTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Strictly look for the main Player object (e.g., your XR Origin/Player Capsule)
        if (other.CompareTag("Player") || other.GetComponentInParent<CharacterController>() != null)
        {
            // Only trigger if we are entering with the main body, ignoring held items
            if (other.isTrigger) return; // Ignores secondary hand triggers

            Debug.Log("Player stepped ON the tile! Starting game...");
            GameManager.Instance.StartGameSequence();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.GetComponentInParent<CharacterController>() != null)
        {
            if (other.isTrigger) return; // Ignores secondary hand triggers

            Debug.Log("Player stepped OFF the tile! Resetting game...");
            GameManager.Instance.StopAndResetGame();
        }
    }
}