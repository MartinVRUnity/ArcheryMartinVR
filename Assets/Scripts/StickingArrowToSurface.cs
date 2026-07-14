using Unity.VisualScripting;
using UnityEngine;

public class StickingArrowToSurface : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rigidBody;

    [SerializeField]
    private SphereCollider myCollider;

    [SerializeField]
    private GameObject stickingArrow;

    private void OnCollisionEnter(Collision collision)
    {
        // Stops the arrow's movement INSTANTLY so it doesn't slide into the target
        rigidBody.linearVelocity = Vector3.zero;
        rigidBody.isKinematic = true;
        myCollider.isTrigger = true;

        // Spawns the static arrow facing the exact same direction
        GameObject arrow = Instantiate(stickingArrow);
        arrow.transform.position = transform.position;
        arrow.transform.forward = transform.forward;

        // Parents the arrow to moving targets
        if (collision.collider.attachedRigidbody != null)
        {
            arrow.transform.parent = collision.collider.attachedRigidbody.transform;
        }

        // Detects if we hit one of your TargetRing circles
        IHittable hittable = collision.collider.GetComponent<IHittable>();
        if (hittable != null)
        {
            hittable.GetHit();
        }

        // Cleans up the flying physics arrow
        Destroy(gameObject);
    }
}