using UnityEngine;

public class WheelSpin : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 360f;
    // Local axis of the wheel axle. Change this in the Inspector if the wheel spins the wrong way.
    [SerializeField] private Vector3 axle = Vector3.right;

    void Update()
    {
        // Rotate around the wheel's own axle, in local space.
        transform.Rotate(axle * degreesPerSecond * Time.deltaTime, Space.Self);
    }
}