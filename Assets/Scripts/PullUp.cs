using UnityEngine;

public class PullUp : MonoBehaviour
{
    // T = mg + ma = m(g + a)
    [SerializeField] private float tension;
    [SerializeField] private float mass;
    [SerializeField] private float acc;

    Rigidbody rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mass = rb.mass;
    }

    void FixedUpdate()
    {
        // T = mg + ma = m(g + a)
        tension = mass * (-Physics.gravity.y + acc);
        rb.AddForce(Vector3.up * tension);
    }
}
