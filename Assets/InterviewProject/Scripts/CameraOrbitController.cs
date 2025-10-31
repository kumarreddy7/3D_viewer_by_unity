using UnityEngine;

[DisallowMultipleComponent]
public class CameraOrbitController : MonoBehaviour
{
    [Header("References")]
    public Camera mainCamera;
    public Transform target;
    public RectTransform miniMapRect;

    [Header("Zoom Settings")]
    public float zoomSpeed = 5f;
    public float zoomSmooth = 10f;
    public float minDistance = 2f;
    public float maxDistance = 20f;

    [Header("Orbit Settings")]
    public float rotationSpeed = 100f;
    public float panSpeed = 0.5f;
    public float pivotLerpSpeed = 10f;

    private float targetDistance;
    private float currentDistance;
    private Vector3 targetOffset = Vector3.zero;
    private Vector3 orbitPivot;
    private Vector3 initialCameraPos;
    private Quaternion initialCameraRot;

    private float yaw;
    private float pitch;
    private bool hasPivot = false; // Tracks if a pivot set

    void Start()
    {
        if (!mainCamera) mainCamera = Camera.main;
        if (!mainCamera || !target)
        {
            Debug.LogWarning("CameraOrbitController: Missing camera or target!");
            enabled = false;
            return;
        }

        initialCameraPos = mainCamera.transform.position;
        initialCameraRot = mainCamera.transform.rotation;

        targetDistance = Vector3.Distance(mainCamera.transform.position, target.position);
        currentDistance = targetDistance;
        orbitPivot = target.position;
        hasPivot = false;

        Vector3 angles = mainCamera.transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    void Update()
    {
        if (!Application.isFocused) return;
        if (IsPointerOverMinimap()) return;

        HandleZoom();
        HandleOrbit();
        HandlePan();

        currentDistance = Mathf.Lerp(currentDistance, targetDistance, Time.deltaTime * zoomSmooth);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 direction = rotation * Vector3.forward;
        Vector3 desiredPosition = orbitPivot - direction * currentDistance + targetOffset;

        mainCamera.transform.rotation = rotation;
        mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, desiredPosition, Time.deltaTime * zoomSmooth);
    }

    void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            targetDistance -= scroll * zoomSpeed * Time.deltaTime * 10f;
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }
    }

    // Controll rotation (only if pivot set)
    void HandleOrbit()
    {
        // Right click set pivot
        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform.IsChildOf(target))
                {
                    orbitPivot = hit.point;
                    hasPivot = true; // pivot locked
                }
                else
                {
                    orbitPivot = target.position;
                    hasPivot = true;
                }
            }
            else
            {
                orbitPivot = target.position;
                hasPivot = true;
            }
        }

        // Only rotate if pivot exists
        if (hasPivot && Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            pitch -= Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, -80f, 80f);
        }

        // Only blend toward model center when pivot not set
        if (!hasPivot)
            orbitPivot = Vector3.Lerp(orbitPivot, target.position, Time.deltaTime * pivotLerpSpeed);
    }

    void HandlePan()
    {
        if (Input.GetMouseButton(2))
        {
            Vector3 right = mainCamera.transform.right;
            Vector3 up = mainCamera.transform.up;

            float moveX = -Input.GetAxis("Mouse X") * panSpeed;
            float moveY = -Input.GetAxis("Mouse Y") * panSpeed;

            Vector3 move = (right * moveX) + (up * moveY);
            targetOffset += move;
        }
    }

    bool IsPointerOverMinimap()
    {
        if (!miniMapRect) return false;
        return RectTransformUtility.RectangleContainsScreenPoint(miniMapRect, Input.mousePosition);
    }

    // Sync after minimap or external movement
    public void SyncFromCamera()
    {
        Vector3 angles = mainCamera.transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        Vector3 camToTarget = mainCamera.transform.position - target.position;
        targetDistance = camToTarget.magnitude;
        currentDistance = targetDistance;

        orbitPivot = target.position;
        targetOffset = Vector3.zero;
        hasPivot = true; // rotation is stable after minimap focus
    }

    public void ResetCamera()
    {
        mainCamera.transform.position = initialCameraPos;
        mainCamera.transform.rotation = initialCameraRot;

        targetOffset = Vector3.zero;
        orbitPivot = target.position;
        hasPivot = false; // disable pivot again

        targetDistance = Vector3.Distance(initialCameraPos, target.position);
        currentDistance = targetDistance;

        Vector3 angles = mainCamera.transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }
}
