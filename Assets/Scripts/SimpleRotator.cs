using UnityEngine;

public class SimpleRotator : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector3 rotateSpeed = new Vector3(0, 1, 0); // Sky rotation
    public Vector3 moveSpeed = new Vector3(2, 0, 0);   // Cloud drifting speed

    [Header("Looping Boundaries")]
    public bool isCloud = false;                       // Check this box ONLY for clouds!
    public float maxDistance = 50f;                    // How far the cloud can go before resetting
    public float resetPosition = -50f;                 // Where it spawns back on the other side

    void Update()
    {
        // 1. Always rotate the object (Great for the SkyDome)
        transform.Rotate(rotateSpeed * Time.deltaTime);

        // 2. If it's a cloud, move it and keep it within your map bounds
        if (isCloud)
        {
            transform.Translate(moveSpeed * Time.deltaTime, Space.World);

            // If the cloud drifts past our maximum boundary distance on the X axis
            if (transform.position.x > maxDistance)
            {
                // Teleport it back to the starting side
                transform.position = new Vector3(resetPosition, transform.position.y, transform.position.z);
            }
        }
    }
}