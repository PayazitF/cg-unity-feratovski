using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class ProceduralRamp : MonoBehaviour
{
    [SerializeField] private float width = 3f;
    [SerializeField] private float length = 6f;
    [SerializeField] private float height = 1f;

    private readonly List<Vector3> vertices = new List<Vector3>();
    private readonly List<Vector2> uvs = new List<Vector2>();
    private readonly List<int> triangles = new List<int>();

    void Awake()
    {
        Build();
    }

    void Build()
    {
        vertices.Clear();
        uvs.Clear();
        triangles.Clear();

        // The six corners of the wedge. The ramp rises along the +Z axis.
        Vector3 a = new Vector3(0f, 0f, 0f);
        Vector3 b = new Vector3(width, 0f, 0f);
        Vector3 c = new Vector3(width, 0f, length);
        Vector3 d = new Vector3(0f, 0f, length);
        Vector3 e = new Vector3(0f, height, length);
        Vector3 f = new Vector3(width, height, length);

        // The order of the corners decides which side of the face is visible.
        AddQuad(a, e, f, b);   // sloped top surface
        AddQuad(c, f, e, d);   // vertical back wall
        AddQuad(a, b, c, d);   // bottom
        AddTriangle(a, d, e);  // left side
        AddTriangle(b, f, c);  // right side

        Mesh mesh = new Mesh();
        mesh.name = "ProceduralRamp";
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
        GetComponent<MeshCollider>().sharedMesh = mesh;
    }

    // Each face gets its own vertices, so every face keeps a flat, hard-edged normal.
    void AddQuad(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        int start = vertices.Count;
        vertices.Add(p0);
        vertices.Add(p1);
        vertices.Add(p2);
        vertices.Add(p3);

        uvs.Add(new Vector2(0f, 0f));
        uvs.Add(new Vector2(0f, 1f));
        uvs.Add(new Vector2(1f, 1f));
        uvs.Add(new Vector2(1f, 0f));

        // Two triangles per quad, listed clockwise as seen from the visible side.
        triangles.Add(start);
        triangles.Add(start + 1);
        triangles.Add(start + 2);
        triangles.Add(start);
        triangles.Add(start + 2);
        triangles.Add(start + 3);
    }

    void AddTriangle(Vector3 p0, Vector3 p1, Vector3 p2)
    {
        int start = vertices.Count;
        vertices.Add(p0);
        vertices.Add(p1);
        vertices.Add(p2);

        uvs.Add(new Vector2(0f, 0f));
        uvs.Add(new Vector2(0f, 1f));
        uvs.Add(new Vector2(1f, 0f));

        triangles.Add(start);
        triangles.Add(start + 1);
        triangles.Add(start + 2);
    }

    // Draws the ramp outline in the Scene view so it can be placed before pressing Play.
    void OnDrawGizmosSelected()
    {
        Vector3[] corners =
        {
            new Vector3(0f, 0f, 0f), new Vector3(width, 0f, 0f),
            new Vector3(width, 0f, length), new Vector3(0f, 0f, length),
            new Vector3(0f, height, length), new Vector3(width, height, length)
        };
        int[,] edges = { { 0, 1 }, { 1, 2 }, { 2, 3 }, { 3, 0 }, { 4, 5 }, { 3, 4 }, { 2, 5 }, { 0, 4 }, { 1, 5 } };

        Gizmos.color = Color.cyan;
        for (int i = 0; i < edges.GetLength(0); i++)
            Gizmos.DrawLine(transform.TransformPoint(corners[edges[i, 0]]),
                            transform.TransformPoint(corners[edges[i, 1]]));
    }
}