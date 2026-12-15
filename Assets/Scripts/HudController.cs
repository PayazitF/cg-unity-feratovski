using UnityEngine;
using TMPro;

public class HudController : MonoBehaviour
{
    [SerializeField] private Rigidbody car;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text gearText;
    [SerializeField] private TMP_Text timeText;

    void Update()
    {
        if (car == null) return;

        // Speed in km/h (Unity units are metres, velocity is metres per second).
        float speedKmh = car.linearVelocity.magnitude * 3.6f;
        speedText.text = $"{speedKmh:F0} km/h";

        // Gear is derived from the velocity along the car's forward axis.
        float forwardSpeed = car.transform.InverseTransformDirection(car.linearVelocity).z;
        gearText.text = forwardSpeed > 0.2f ? "D" : (forwardSpeed < -0.2f ? "R" : "N");

        if (GameManager.Instance != null)
        {
            float t = GameManager.Instance.ElapsedTime;
            if (GameManager.Instance.TimeLimit > 0f)
                t = Mathf.Max(0f, GameManager.Instance.TimeLimit - t); // show remaining time
            timeText.text = $"{t:F1} s";
        }
    }
}