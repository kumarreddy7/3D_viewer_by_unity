using UnityEngine;
using System;

public class DragMarker : MonoBehaviour
{
    Action<Vector3> onMoved;
    Camera cam;
    bool dragging;

    public void Setup(Action<Vector3> movedCallback)
    {
        onMoved = movedCallback;
        cam = Camera.main;
    }

    void OnMouseDown()
    {
        dragging = true;
    }

    void OnMouseUp()
    {
        dragging = false;
    }

    void Update()
    {
        if (!dragging) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            transform.position = hit.point;
            onMoved?.Invoke(hit.point);
        }
    }
}