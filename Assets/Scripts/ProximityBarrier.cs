using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ProximityBarrier : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string stateName = "BarrierLift";
    [SerializeField] private float openDuration = 1.2f; // seconds the barrier needs to open fully

    private float progress; // 0 = closed, 1 = fully open
    private bool carNear;

    void Start()
    {
        // The animation is not played normally: this script moves it to the wanted time by hand.
        animator.speed = 0f;
        Apply();
    }

    void Update()
    {
        // Move the progress towards 1 while the car is close, towards 0 when it has left.
        float target = carNear ? 1f : 0f;
        progress = Mathf.MoveTowards(progress, target, Time.deltaTime / openDuration);
        Apply();
    }

    void Apply()
    {
        // Show the pose of the keyframe animation at the position "progress" (0..1).
        animator.Play(stateName, 0, progress);
        animator.Update(0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (IsCar(other)) carNear = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (IsCar(other)) carNear = false;
    }

    bool IsCar(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        return body != null && body.GetComponent<CarController>() != null;
    }
}