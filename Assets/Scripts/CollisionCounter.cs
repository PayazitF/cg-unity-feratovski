using UnityEngine;

public class CollisionCounter : MonoBehaviour
{
    [SerializeField] private AudioClip hitClip;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 1f;

    public int Count { get; private set; }

    void OnCollisionEnter(Collision collision)
    {
        // Ignore the ground: its contact normal points straight up.
        if (collision.GetContact(0).normal.y > 0.7f) return;
        Count++;

        if (hitClip != null)
        {
            // Play at the camera position so the sound is not weakened by distance.
            Vector3 listenerPosition = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(hitClip, listenerPosition, hitVolume);
        }
    }
}