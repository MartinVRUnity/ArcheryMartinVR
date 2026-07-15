using UnityEngine;
using UnityEngine.SceneManagement; // Required to restart the scene

public class GameRestarter : MonoBehaviour
{
    // Call this function when the VR UI button is pressed
    public void RestartGame()
    {
        // Gets the currently active scene and reloads it
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}