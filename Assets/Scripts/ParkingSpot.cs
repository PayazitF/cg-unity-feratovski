using UnityEngine;
using UnityEngine.InputSystem;

public class ParkingSpot : MonoBehaviour
{
    [SerializeField] private float maxDistance = 1.5f;   // metres from the centre that give a distance score of 0
    [SerializeField] private float maxAngle = 30f;       // degrees of misalignment that give an angle score of 0
    [SerializeField] private float maxStopSpeed = 0.5f;  // car must be nearly stopped to park
    [SerializeField] private float collisionPenalty = 5f;

    private Rigidbody carBody;
    private CollisionCounter carCollisions;

    void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb != null && rb.GetComponent<CarController>() != null)
        {
            carBody = rb;
            carCollisions = rb.GetComponent<CollisionCounter>();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.attachedRigidbody == carBody)
        {
            carBody = null;
            carCollisions = null;
        }
    }

    void Update()
    {
        if (carBody == null) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        Keyboard kb = Keyboard.current;
        if (kb == null) return;
        if (!(kb.spaceKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame)) return;

        if (carBody.linearVelocity.magnitude > maxStopSpeed)
        {
            Debug.Log("Stop the car first!");
            return;
        }
        Evaluate();
    }

    void Evaluate()
    {
        // Distance between car centre and spot centre on the ground plane.
        Vector3 offset = carBody.transform.position - transform.position;
        offset.y = 0f;
        float distance = offset.magnitude;

        // Angle between the car's and the spot's forward axes.
        // Parking facing either way is fine, so fold angles above 90 back.
        float angle = Vector3.Angle(carBody.transform.forward, transform.forward);
        if (angle > 90f) angle = 180f - angle;

        float distanceScore = 1f - Mathf.Clamp01(distance / maxDistance);
        float angleScore = 1f - Mathf.Clamp01(angle / maxAngle);
        int collisions = carCollisions != null ? carCollisions.Count : 0;

        float score = 100f * (0.5f * distanceScore + 0.5f * angleScore) - collisions * collisionPenalty;
        score = Mathf.Clamp(Mathf.Round(score), 0f, 100f);

        int stars = score >= 85f ? 3 : (score >= 60f ? 2 : 1);
        // Every crash costs one star, but a successful park keeps at least one.
        stars = Mathf.Max(1, stars - collisions);

        Debug.Log($"Score: {score} | Stars: {stars} | Distance: {distance:F2} m | Angle: {angle:F1} deg | Hits: {collisions}");
        if (GameManager.Instance != null)
            GameManager.Instance.ShowResult((int)score, stars, "Parked!");
    }
}