using UnityEngine;

public class CollisionCounter : MonoBehaviour
{
    public int Count { get; private set; }

    void OnCollisionEnter(Collision collision)
    {
        // Ignore the ground: its contact normal points straight up.
        if (collision.GetContact(0).normal.y > 0.7f) return;
        Count++;
    }
}