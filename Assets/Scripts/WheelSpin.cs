using UnityEngine;

public class WheelSpin : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 360f;

    void Update()
    {
        // Rotate around the wheel's own X axis (the axle), in local space.
        transform.Rotate(degreesPerSecond * Time.deltaTime, 0f, 0f, Space.Self);
    }
}