using UnityEngine;

public class AxeCleanupZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // When the player steps back into this throw station trigger
        if (other.CompareTag("Player"))
        {
            // Find all thrown axes in the level
            GameObject[] thrownAxes = GameObject.FindGameObjectsWithTag("ThrownAxe");

            foreach (GameObject axe in thrownAxes)
            {
                Destroy(axe); // Delete them so the targets are completely clean!
            }

            Debug.Log("Cleaned up old axes for the new round!");
        }
    }
}