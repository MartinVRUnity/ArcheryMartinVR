using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowRotation : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rb;

    private void FixedUpdate()
    {
        // Only rotate the arrow if it is actually moving fast enough.
        // Updated to use linearVelocity for Unity 6!
        if (rb != null && rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            // By negating the velocity (-rb.linearVelocity.normalized), 
            // the arrow rotates so its physical tip faces forward.
            transform.forward = Vector3.Slerp(transform.forward, -rb.linearVelocity.normalized, Time.fixedDeltaTime * 10f);
        }
    }
}