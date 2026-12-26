using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PedestrianWalker : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private Transform car;
    [SerializeField] private float walkSpeed = 1.5f;
    [SerializeField] private float runSpeed = 4f;
    [SerializeField] private float fleeDistance = 6f;  // runs when the car is closer than this
    [SerializeField] private float waitTime = 2f;      // seconds of idle at each end point
    [SerializeField] private float turnSpeed = 6f;

    private Animator animator;
    private Transform target;
    private float waitTimer;
    private float currentSpeed;

    void Awake()
    {
        animator = GetComponent<Animator>();
        target = pointB;
    }

    void Update()
    {
        // Run when the car comes close, otherwise walk.
        bool carClose = car != null && Vector3.Distance(transform.position, car.position) < fleeDistance;
        float wantedSpeed = carClose ? runSpeed : walkSpeed;

        // Stand still (idle animation) while waiting at an end point.
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            wantedSpeed = 0f;
        }

        // Direction to the target on the ground plane.
        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        if (wantedSpeed > 0f)
        {
            if (toTarget.magnitude < 0.2f)
            {
                // Arrived: turn around, wait a moment, then walk back.
                target = target == pointA ? pointB : pointA;
                waitTimer = waitTime;
                wantedSpeed = 0f;
            }
            else
            {
                Quaternion wantedRotation = Quaternion.LookRotation(toTarget);
                transform.rotation = Quaternion.Slerp(transform.rotation, wantedRotation, turnSpeed * Time.deltaTime);
                transform.position += transform.forward * wantedSpeed * Time.deltaTime;
            }
        }

        // The blend tree reads this value: 0 = idle, walkSpeed = walk, runSpeed = run.
        currentSpeed = Mathf.MoveTowards(currentSpeed, wantedSpeed, 8f * Time.deltaTime);
        animator.SetFloat("Speed", currentSpeed);
    }
}