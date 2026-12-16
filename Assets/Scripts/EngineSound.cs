using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EngineSound : MonoBehaviour
{
    [SerializeField] private Rigidbody car;
    [SerializeField] private float minPitch = 0.8f;
    [SerializeField] private float maxPitch = 2f;
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float minVolume = 0.2f;
    [SerializeField] private float maxVolume = 0.8f;

    private AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Normalised speed in the range 0..1.
        float t = Mathf.Clamp01(car.linearVelocity.magnitude / maxSpeed);

        // Higher speed gives a higher pitch and a louder engine.
        source.pitch = Mathf.Lerp(minPitch, maxPitch, t);
        source.volume = Mathf.Lerp(minVolume, maxVolume, t);
    }
}