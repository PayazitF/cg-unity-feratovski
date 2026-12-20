using UnityEngine;

public class CollisionCounter : MonoBehaviour
{
    [SerializeField] private AudioClip hitClip;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 1f;
    [SerializeField] private int maxHits = 2;          // the car may crash this many times; one more means failure
    [SerializeField] private float hitCooldown = 1f;   // seconds before another crash can be counted

    private float lastHitTime = -10f;

    public int Count { get; private set; }

    void OnCollisionEnter(Collision collision)
    {
        // Ignore the ground: its contact normal points straight up.
        if (collision.GetContact(0).normal.y > 0.7f) return;

        // Scraping along a wall must not count as many separate crashes.
        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;

        Count++;

        if (hitClip != null)
        {
            // Play at the camera position so the sound is not weakened by distance.
            Vector3 listenerPosition = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(hitClip, listenerPosition, hitVolume);
        }

        if (Count > maxHits && GameManager.Instance != null)
            GameManager.Instance.Fail("Too many crashes!");
    }
}