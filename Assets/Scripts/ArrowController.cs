using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowController : MonoBehaviour
{
    [SerializeField]
    private GameObject midPointVisual, arrowPrefab, arrowSpawnPoint;

    [SerializeField]
    private float arrowMaxSpeed = 10;

    [SerializeField]
    private AudioSource bowReleaseAudioSource;

    public void PrepareArrow()
    {
        midPointVisual.SetActive(true);
    }

    public void ReleaseArrow(float strength)
    {
        bowReleaseAudioSource.Play();
        midPointVisual.SetActive(false);

        GameObject arrow = Instantiate(arrowPrefab);
        arrow.transform.position = arrowSpawnPoint.transform.position;

        // FIX: Spawns the arrow facing directly forward with the bow string,
        // so it doesn't do that ugly instant 180-degree flip anymore!
        arrow.transform.rotation = Quaternion.LookRotation(midPointVisual.transform.forward);

        Rigidbody rb = arrow.GetComponent<Rigidbody>();

        // Keeps pushing the arrow straight forward out of the bow
        // (Note: Unity 6 automatically routes AddForce to linearVelocity internally)
        rb.AddForce(-midPointVisual.transform.forward * strength * arrowMaxSpeed, ForceMode.Impulse);
    }
}