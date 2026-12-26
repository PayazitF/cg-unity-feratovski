using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class CheckerboardTexture : MonoBehaviour
{
    [SerializeField] private int textureSize = 256;
    [SerializeField] private int cells = 2;
    [SerializeField] private Color colorA = Color.white;
    [SerializeField] private Color colorB = new Color(0.8f, 0.1f, 0.1f);
    [SerializeField] private Vector2 tiling = new Vector2(8f, 1f);

    void Awake()
    {
        Texture2D texture = new Texture2D(textureSize, textureSize);
        texture.filterMode = FilterMode.Point;      // hard edges between the squares
        texture.wrapMode = TextureWrapMode.Repeat;

        int cellSize = textureSize / cells;
        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                // Even sum of the cell indices gives one colour, odd sum the other.
                bool even = ((x / cellSize) + (y / cellSize)) % 2 == 0;
                texture.SetPixel(x, y, even ? colorA : colorB);
            }
        }
        texture.Apply();

        Material material = GetComponent<Renderer>().material;
        material.SetTexture("_BaseMap", texture);
        material.SetTextureScale("_BaseMap", tiling);
    }
}