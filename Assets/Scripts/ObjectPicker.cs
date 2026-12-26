using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectPicker : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float maxDistance = 100f;

    private Renderer selected;
    private Color originalColor;

    void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;

        // Cast a ray from the camera through the mouse position into the scene.
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            Debug.Log($"Picked '{hit.collider.name}' at {hit.distance:F1} m");
            Select(hit.collider.GetComponentInChildren<Renderer>());
        }
    }

    void Select(Renderer target)
    {
        // Restore the previous selection first.
        if (selected != null)
            selected.material.color = originalColor;

        selected = target;
        if (selected == null) return;

        originalColor = selected.material.color;
        selected.material.color = Color.yellow; // highlight the selected object
    }
}
