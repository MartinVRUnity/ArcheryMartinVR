using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class VR_AxeController : MonoBehaviour
{
    [Header("Hand Attach Points")]
    public Transform leftHandAttach;
    public Transform rightHandAttach;

    [Header("Throw Settings")]
    public float minimumStickSpeed = 2.0f;

    private Rigidbody rb;
    private XRGrabInteractable grabInteractable;
    private bool isFlying = false;
    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();
        originalScale = transform.localScale;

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
        rb.isKinematic = false;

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

        // Tag this axe so our cleanup script can destroy it when resetting/re-entering
        gameObject.tag = "ThrownAxe";
    }

    private void OnTriggerEnter(Collider other)
    {
        // TARGET POINT SCORING SYSTEM
        if (isFlying)
        {
            // Detect your TargetRing script using its interface
            IHittable hittable = other.GetComponent<IHittable>();
            if (hittable != null)
            {
                hittable.GetHit();
            }
        }

        // Stick logic
        if (isFlying && !other.isTrigger && !other.CompareTag("Player"))
        {
            if (rb.linearVelocity.magnitude >= minimumStickSpeed)
            {
                StickToSurface(other);
            }
        }
    }

    private void StickToSurface(Collider targetCollider)
    {
        isFlying = false;
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.localScale = originalScale;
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