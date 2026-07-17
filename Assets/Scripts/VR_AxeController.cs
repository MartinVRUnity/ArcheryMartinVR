using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(AudioSource))] // This automatically adds an AudioSource component if missing
public class VR_AxeController : MonoBehaviour
{
    [Header("Hand Attach Points")]
    public Transform leftHandAttach;
    public Transform rightHandAttach;

    [Header("Throw Settings")]
    public float minimumStickSpeed = 1.0f;
    [Tooltip("How fast the axe spins end-over-end (car wheel style) when thrown.")]
    public float wheelSpinSpeed = 12f;

    [Header("Collision Filter")]
    [Tooltip("Drag the Collider from your child 'stickingpart' object here.")]
    public Collider bladeCollider;

    [Header("Stick Filter")]
    [Tooltip("The tag required on an object for the axe to stick to it.")]
    public string stickableTag = "StickyTarget";

    [Header("Visual Effects")]
    [Tooltip("Drag your child 'AxeTrail' GameObject or TrailRenderer here.")]
    public TrailRenderer axeTrail;

    [Header("Audio Effects")]
    [Tooltip("Assign your 'axe hitting wood' audio clip here.")]
    public AudioClip woodHitSound;
    [Range(0f, 1f)] public float hitVolume = 1f;

    private Rigidbody rb;
    private XRGrabInteractable grabInteractable;
    private Collider[] axeColliders;
    private Vector3 originalScale;
    private AudioSource audioSource;
    private bool isStuck = false;
    private bool isFlying = false;
    private bool hasScored = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();
        audioSource = GetComponent<AudioSource>();
        axeColliders = GetComponentsInChildren<Collider>();
        originalScale = transform.localScale;

        // Configure AudioSource for beautiful VR 3D spatial sound
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1.0f; // 1.0 = Fully 3D sound!
            audioSource.loop = false;
        }

        // Ensure the trail starts completely off and cleared
        SetTrailActive(false);

        grabInteractable.hoverEntered.AddListener(OnAxeHovered);
        grabInteractable.selectExited.AddListener(OnAxeReleased);
        grabInteractable.selectEntered.AddListener(OnAxeGrabbed);
    }

    private void OnAxeHovered(HoverEnterEventArgs args)
    {
        UpdateAttachTransform(args.interactorObject.transform.name);
    }

    private void OnAxeGrabbed(SelectEnterEventArgs args)
    {
        isFlying = false;
        isStuck = false;
        hasScored = false;
        rb.isKinematic = false;
        rb.useGravity = true;

        // Turn off and completely delete the trail when grabbed
        SetTrailActive(false);

        // Restore normal physics colliders
        SetCollidersTrigger(false);

        // Fully unlock rotation constraints while holding
        rb.constraints = RigidbodyConstraints.None;

        transform.SetParent(null);
        transform.localScale = originalScale;

        UpdateAttachTransform(args.interactorObject.transform.name);
    }

    private void UpdateAttachTransform(string handName)
    {
        string interactorName = handName.ToLower();

        if (interactorName.Contains("left") && leftHandAttach != null)
        {
            grabInteractable.attachTransform = leftHandAttach;
        }
        else if (interactorName.Contains("right") && rightHandAttach != null)
        {
            grabInteractable.attachTransform = rightHandAttach;
        }
    }

    private void OnAxeReleased(SelectExitEventArgs args)
    {
        isFlying = true;
        isStuck = false;
        hasScored = false;

        gameObject.tag = "ThrownAxe";

        // --- 🛞 PERFECT CAR-WHEEL ROTATION (X-AXIS) ---
        rb.constraints = RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;

        // Apply clean forward spin on the X-axis
        rb.angularVelocity = new Vector3(wheelSpinSpeed, 0f, 0f);

        // Activate the trail when thrown!
        SetTrailActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Safety: If we hit an invisible Blocade wall trigger, never register a score
        if (other.gameObject.layer == LayerMask.NameToLayer("Blocade")) return;

        if (isFlying && other.gameObject.CompareTag(stickableTag))
        {
            TryScore(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isFlying || isStuck) return;
        if (collision.gameObject.CompareTag("Player")) return;

        // --- 🛡️ BLOCADE WALL LAYER CHECK ---
        if (collision.gameObject.layer == LayerMask.NameToLayer("Blocade"))
        {
            Debug.Log("Hit a Blocade wall. Bouncing off and falling naturally...");
            SetTrailActive(false);
            return;
        }

        // --- 🎯 TAG FILTER: ONLY STICK TO TARGETS ---
        if (!collision.gameObject.CompareTag(stickableTag))
        {
            SetTrailActive(false);
            return;
        }

        Vector3 contactPoint = transform.position; // Default fallback

        // --- 🪵 HANDLE BOUNCE FILTER ---
        if (bladeCollider != null && collision.contactCount > 0)
        {
            ContactPoint contact = collision.GetContact(0);
            Collider localColliderThatHit = contact.thisCollider;

            // If the collider that hit is NOT the child 'stickingpart' collider, bounce off!
            if (localColliderThatHit != bladeCollider)
            {
                Debug.Log("Axe handle hit the target! Bouncing off...");
                SetTrailActive(false);
                return;
            }

            contactPoint = contact.point;
        }

        TryScore(collision.gameObject);

        if (collision.relativeVelocity.magnitude >= minimumStickSpeed)
        {
            StickToSurface(contactPoint);
        }
        else
        {
            SetTrailActive(false);
        }
    }

    private void TryScore(GameObject target)
    {
        if (hasScored) return;

        IHittable hittable = target.GetComponent<IHittable>();
        if (hittable == null)
        {
            hittable = target.GetComponentInParent<IHittable>();
        }

        if (hittable != null)
        {
            hittable.GetHit();
            hasScored = true;
            Debug.Log("Blade hit registered on: " + target.name);
        }
    }

    private void StickToSurface(Vector3 contactPoint)
    {
        isFlying = false;
        isStuck = true;

        // 1. Instantly freeze physics
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        // Turn off and instantly delete the trail when the axe sticks to prevent visual glitches!
        SetTrailActive(false);

        // 2. Play the impact sound spatialized in 3D space
        PlayImpactSound();

        // 3. Snap the axe position back so the blade rests perfectly on the surface
        if (bladeCollider != null)
        {
            Vector3 bladeToPivotOffset = transform.position - bladeCollider.bounds.center;
            transform.position = contactPoint + bladeToPivotOffset;
        }

        SetCollidersTrigger(true);
        transform.localScale = originalScale;
    }

    private void PlayImpactSound()
    {
        if (audioSource != null && woodHitSound != null)
        {
            // PlayOneShot prevents the clip from cutting off if another event triggers
            audioSource.PlayOneShot(woodHitSound, hitVolume);
        }
    }

    private void SetCollidersTrigger(bool isTrigger)
    {
        axeColliders = GetComponentsInChildren<Collider>();

        foreach (Collider col in axeColliders)
        {
            if (col != null)
            {
                col.isTrigger = isTrigger;
            }
        }
    }

    private void SetTrailActive(bool active)
    {
        if (axeTrail != null)
        {
            axeTrail.emitting = active;

            // Clear safety check! Instant vaporization.
            if (!active)
            {
                axeTrail.Clear();
            }
        }
    }

    void LateUpdate()
    {
        if (transform.localScale != originalScale)
        {
            transform.localScale = originalScale;
        }
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.hoverEntered.RemoveListener(OnAxeHovered);
            grabInteractable.selectExited.RemoveListener(OnAxeReleased);
            grabInteractable.selectEntered.RemoveListener(OnAxeGrabbed);
        }
    }
}