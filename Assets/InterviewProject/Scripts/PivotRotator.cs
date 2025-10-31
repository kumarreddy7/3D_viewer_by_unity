using UnityEngine;

public class PivotRotator : MonoBehaviour
{
    public Transform modelRoot;
    public Transform modelMesh;
    public GameObject pivotMarkerPrefab;

    private Vector3 pivotWorldPos;
    private GameObject pivotMarker;
    private bool dragging;
    private Vector3 lastMousePos;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                // Ignore clicks on vertex point spheres
                if (hit.collider.CompareTag("VertexPoints"))
                    return;

                SetPivot(hit.point);
            }
        }

        if (Input.GetMouseButton(1) && pivotMarker != null)
        {
            if (!dragging)
            {
                dragging = true;
                lastMousePos = Input.mousePosition;
            }
            else
            {
                Vector3 delta = Input.mousePosition - lastMousePos;
                float rotationSpeed = 0.35f;

                modelRoot.RotateAround(pivotWorldPos, Vector3.up, delta.x * rotationSpeed);
                modelRoot.RotateAround(pivotWorldPos, Camera.main.transform.right, -delta.y * rotationSpeed);
                lastMousePos = Input.mousePosition;
            }
        }
        else
        {
            dragging = false;
        }
    }

    void SetPivot(Vector3 worldPos)
    {
        pivotWorldPos = worldPos;
        if (pivotMarker) Destroy(pivotMarker);
        if (pivotMarkerPrefab)
            pivotMarker = Instantiate(pivotMarkerPrefab, pivotWorldPos, Quaternion.identity);
    }

    public void ResetPivot()
    {
        // Remove the pivot marker if exists
        if (pivotMarker != null)
        {
            Destroy(pivotMarker);
            pivotMarker = null;
        }

        // Reset pivot data
        pivotWorldPos = Vector3.zero;

        // Reset model position & rotation
        if (modelRoot != null)
        {
            modelRoot.localPosition = Vector3.zero;
            modelRoot.localRotation = Quaternion.identity;
        }

        if (modelMesh != null)
        {
            modelMesh.localPosition = Vector3.zero;
            modelMesh.localRotation = Quaternion.identity;
        }

        // Reset dragging state
        dragging = false;
    }


}