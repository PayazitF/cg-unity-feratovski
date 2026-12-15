using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4f, -7f);
    [SerializeField] private float positionSmooth = 5f;
    [SerializeField] private float rotationSmooth = 5f;
    [SerializeField] private float topDownHeight = 20f;
    [SerializeField] private float orthoSize = 8f;
    [SerializeField] private float baseFov = 60f;
    [SerializeField] private float fovPerMetrePerSecond = 1.5f;

    private Camera cam;
    private Rigidbody targetBody;
    private bool topDownView;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.fieldOfView = baseFov;
        if (target != null) targetBody = target.GetComponent<Rigidbody>();
    }

    void Update()
    {
        // C toggles between the perspective chase view and the orthographic top-down view.
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            topDownView = !topDownView;
            cam.orthographic = topDownView;
            cam.orthographicSize = orthoSize;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition;
        Quaternion desiredRotation;

        if (topDownView)
        {
            desiredPosition = target.position + Vector3.up * topDownHeight;
            desiredRotation = Quaternion.Euler(90f, target.eulerAngles.y, 0f);
        }
        else
        {
            // The offset is given in the car's local space; TransformPoint converts it to world space.
            desiredPosition = target.TransformPoint(offset);
            Vector3 lookDirection = (target.position + Vector3.up) - desiredPosition;
            desiredRotation = Quaternion.LookRotation(lookDirection);

            // The faster the car goes, the wider the field of view (sense of speed).
            float speed = targetBody != null ? targetBody.linearVelocity.magnitude : 0f;
            float targetFov = baseFov + speed * fovPerMetrePerSecond;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, 3f * Time.deltaTime);
        }

        transform.position = Vector3.Lerp(transform.position, desiredPosition, positionSmooth * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);
    }
}