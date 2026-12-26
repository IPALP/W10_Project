using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoatController : MonoBehaviour
{
    [SerializeField] private float acceleration = 8f;
    [SerializeField] private float turnStrength = 2f;
    [SerializeField] private float sidewaysGrip = 2f;

    private Rigidbody rb;
    private float throttle;
    private float steer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        throttle = Input.GetAxis("Vertical");
        steer = Input.GetAxis("Horizontal");
    }
    private void FixedUpdate()
    {
        rb.AddForce(transform.forward * throttle * acceleration, ForceMode.Acceleration);
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        float turnFactor = Mathf.Clamp(forwardSpeed / 4f, -1f, 1f);
        rb.AddTorque(Vector3.up * steer * turnStrength * turnFactor, ForceMode.Acceleration);
        float sidewaysSpeed = Vector3.Dot(rb.linearVelocity, transform.right);
        rb.AddForce(-transform.right * sidewaysSpeed * sidewaysGrip, ForceMode.Acceleration);
    }
}