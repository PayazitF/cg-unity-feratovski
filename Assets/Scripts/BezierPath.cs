using UnityEngine;

public class BezierPath : MonoBehaviour
{
    [SerializeField] private Transform[] controlPoints;

    // De Casteljau: repeatedly interpolate between neighbouring points until one point is left.
    public Vector3 Evaluate(float t)
    {
        int n = controlPoints.Length;
        Vector3[] points = new Vector3[n];
        for (int i = 0; i < n; i++)
            points[i] = controlPoints[i].position;

        for (int level = n - 1; level > 0; level--)
            for (int i = 0; i < level; i++)
                points[i] = Vector3.Lerp(points[i], points[i + 1], t);

        return points[0];
    }

    // Draws the curve in the Scene view so it can be edited by moving the control points.
    void OnDrawGizmos()
    {
        if (controlPoints == null || controlPoints.Length < 2) return;
        foreach (Transform p in controlPoints)
            if (p == null) return;

        Gizmos.color = Color.yellow;
        Vector3 previous = Evaluate(0f);
        for (int i = 1; i <= 40; i++)
        {
            Vector3 current = Evaluate(i / 40f);
            Gizmos.DrawLine(previous, current);
            previous = current;
        }

        Gizmos.color = Color.cyan;
        foreach (Transform p in controlPoints)
            Gizmos.DrawSphere(p.position, 0.6f);
    }
}