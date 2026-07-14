using UnityEngine;

public class FloorTileTrigger : MonoBehaviour
{
    [Tooltip("Type the exact name of your Player Layer here.")]
    [SerializeField] private string playerLayerName = "Player";

    private void OnTriggerEnter(Collider other)
    {
        // 1. Print to console so we can see exactly what is touching the tile
        Debug.Log($"Tile touched by: {other.name} (Layer: {LayerMask.LayerToName(other.gameObject.layer)})");

        // 2. Check if the object itself OR its parent is on the Player layer
        if (other.gameObject.layer == LayerMask.NameToLayer(playerLayerName) ||
            (other.transform.parent != null && other.transform.parent.gameObject.layer == LayerMask.NameToLayer(playerLayerName)) ||
            other.GetComponentInParent<CharacterController>() != null)
        {
            Debug.Log("Player detected! Starting game...");
            GameManager.Instance.StartGameSequence();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer(playerLayerName) ||
            (other.transform.parent != null && other.transform.parent.gameObject.layer == LayerMask.NameToLayer(playerLayerName)) ||
            other.GetComponentInParent<CharacterController>() != null)
        {
            Debug.Log("Player left the tile! Resetting game...");
            GameManager.Instance.StopAndResetGame();
        }
    }
}