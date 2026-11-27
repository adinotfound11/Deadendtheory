using UnityEngine;

// For objects the player can carry
// Needs a Rigidbody
public class Carryable : MonoBehaviour
{
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Stops it falling while held
    public void PickUp(Transform holder)
    {
        rb.isKinematic = true;
        transform.SetParent(holder);
    }

    // Physics back on so it falls
    public void Drop()
    {
        transform.SetParent(null);
        rb.isKinematic = false;
    }
}
