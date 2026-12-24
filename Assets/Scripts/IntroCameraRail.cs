using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class IntroCameraRail : MonoBehaviour
{
    [SerializeField] private BezierPath path;
    [SerializeField] private Transform lookTarget;
    [SerializeField] private CameraFollow followScript;
    [SerializeField] private CarController car;
    [SerializeField] private float duration = 6f;
    [SerializeField] private float rotationSmooth = 4f;

    private float elapsed;

    void Start()
    {
        if (path == null || lookTarget == null)
        {
            Finish();
            return;
        }

        // Hand over control only after the flight: no chase camera and no driving during the intro.
        followScript.enabled = false;
        if (car != null) car.enabled = false;
        transform.position = path.Evaluate(0f);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);

        // SmoothStep gives a slow start and slow end instead of a constant speed.
        float eased = Mathf.SmoothStep(0f, 1f, t);
        transform.position = path.Evaluate(eased);

        Quaternion desired = Quaternion.LookRotation(lookTarget.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desired, rotationSmooth * Time.deltaTime);

        bool skip = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
        if (t >= 1f || skip) Finish();
    }

    void Finish()
    {
        followScript.enabled = true;
        if (car != null) car.enabled = true;
        if (GameManager.Instance != null)
            GameManager.Instance.BeginRun();
        enabled = false;
    }
}