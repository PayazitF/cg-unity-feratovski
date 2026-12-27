using UnityEngine;

// Pulses the scale of an object every frame using Time.deltaTime.
public class ScalePulse : MonoBehaviour
{
    public float amount = 0.03f;
    public float speed = 2f;

    Vector3 baseScale;
    float t;

    void Start()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        t += Time.deltaTime * speed;
        float k = 1f + Mathf.Sin(t) * amount;
        transform.localScale = baseScale * k;
    }
}