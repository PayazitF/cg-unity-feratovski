using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [SerializeField] private float acceleration = 15f;
    [SerializeField] private float maxForwardSpeed = 8f;
    [SerializeField] private float maxReverseSpeed = 4f;
    [SerializeField] private float steerDegreesPerSecond = 100f;
    [SerializeField] private float sidewaysGrip = 8f;

    private Rigidbody rb;
    private float throttleInput;
    private float steerInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Read input every frame; apply physics in FixedUpdate.
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        throttleInput = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f)
                      - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
        steerInput = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f)
                   - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
    }

    void FixedUpdate()
    {
        // Velocity in the car's local space: x = sideways, z = forward.
        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);

        // Accelerate along the forward axis until the speed limit is reached.
        bool underLimit = throttleInput > 0f
            ? localVelocity.z < maxForwardSpeed
            : localVelocity.z > -maxReverseSpeed;
        if (underLimit)
            rb.AddForce(transform.forward * throttleInput * acceleration, ForceMode.Acceleration);

        // Steering scales with forward speed, so the car cannot spin on the spot.
        // It flips automatically when reversing.
        float speedFactor = Mathf.Clamp(localVelocity.z / maxForwardSpeed, -1f, 1f);
        float yaw = steerInput * steerDegreesPerSecond * speedFactor * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, yaw, 0f));

        // Remove most sideways sliding so the car behaves as if it had tyres.
        localVelocity.x = Mathf.Lerp(localVelocity.x, 0f, sidewaysGrip * Time.fixedDeltaTime);
        rb.linearVelocity = transform.TransformDirection(localVelocity);
    }
}