using UnityEngine;

/// <summary>Simulates a custom gravity scale on a 3D Rigidbody.</summary>
[RequireComponent(typeof(Rigidbody))]
public class FruitGravity : MonoBehaviour
{
    public float gravityScale = 0.4f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        rb.useGravity = false;
    }

    private void FixedUpdate()
    {
        rb.AddForce(Physics.gravity * gravityScale, ForceMode.Acceleration);
    }
}
