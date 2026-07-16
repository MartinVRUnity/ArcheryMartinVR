using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class AxeSpawner : MonoBehaviour
{
    public static AxeSpawner Instance { get; private set; }

    [Header("Spawner Settings")]
    [SerializeField] private GameObject axePrefab; // Drop your Axe Prefab here
    [SerializeField] private Transform spawnPoint; // An empty GameObject on the table

    private GameObject currentAxeOnTable;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        SpawnNewAxeOnTable();
    }

    // Spawns a fresh axe on the table if there isn't one already
    public void SpawnNewAxeOnTable()
    {
        // If there's already an axe sitting on the table untagged, don't double spawn
        if (currentAxeOnTable != null) return;

        currentAxeOnTable = Instantiate(axePrefab, spawnPoint.position, spawnPoint.rotation);

        // Listen to when the player grabs this specific axe
        var grabInteractable = currentAxeOnTable.GetComponent<XRGrabInteractable>();
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnAxeGrabbed);
        }
    }

    private void OnAxeGrabbed(SelectEnterEventArgs args)
    {
        // Unsubscribe so swapping hands or dropping/re-grabbing doesn't trigger this again!
        var grabInteractable = currentAxeOnTable.GetComponent<XRGrabInteractable>();
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnAxeGrabbed);
        }

        // The axe is no longer "on the table"
        currentAxeOnTable = null;

        // Spawn a fresh replacement on the table for the next throw!
        SpawnNewAxeOnTable();
    }

    // Cleans up any leftover un-thrown axe on the table and spawns a fresh, perfectly placed one
    public void ResetSpawner()
    {
        if (currentAxeOnTable != null)
        {
            Destroy(currentAxeOnTable);
            currentAxeOnTable = null;
        }
        SpawnNewAxeOnTable();
    }
}