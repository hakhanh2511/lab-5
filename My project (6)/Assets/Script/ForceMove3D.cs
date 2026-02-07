using UnityEngine;

public class ForceMove3D : MonoBehaviour
{
    public float force = 10f;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            rb.AddForce(Vector3.forward * force, ForceMode.Impulse);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            rb.AddForce(Vector3.left * force, ForceMode.Impulse);
        }
    }
}
