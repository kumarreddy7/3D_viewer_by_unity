using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MiniMapController : MonoBehaviour, IPointerClickHandler
{
    [Header("Cameras")]
    public Camera miniMapCam;
    public Camera mainCam;

    [Header("Model & UI")]
    public Transform modelRoot;
    public RectTransform miniMapOverlay;

    [Header("Movement")]
    [Tooltip("Move the main camera smoothly to clicked location")]
    public float smoothMoveTime = 0.6f;

    [Tooltip("Padding inside model bounds (in world units) so camera focus doesn't reach exact edge")]
    public float boundsPadding = 0.1f;

    private Bounds modelBounds;
    private Coroutine moveCoroutine;

    void Start()
    {
        if (miniMapCam == null) Debug.Log("MiniMapController: miniMapCam not assigned");
        if (mainCam == null) mainCam = Camera.main;
        if (modelRoot == null) Debug.Log("MiniMapController: modelRoot not assigned");
        if (miniMapOverlay == null) Debug.Log("MiniMapController: miniMapOverlay not assigned");

        CalculateModelBounds();
        PositionMiniMapCamera();
    }

    void CalculateModelBounds()
    {
        Renderer[] rends = modelRoot.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0)
        {
            modelBounds = new Bounds(modelRoot.position, Vector3.one);
            return;
        }

        modelBounds = rends[0].bounds;
        for (int i = 1; i < rends.Length; i++)
            modelBounds.Encapsulate(rends[i].bounds);
    }

    void PositionMiniMapCamera()
    {
        Vector3 center = modelBounds.center;
        float halfExtent = Mathf.Max(modelBounds.extents.x, modelBounds.extents.z);

        miniMapCam.orthographic = true;
        miniMapCam.transform.position = new Vector3(center.x, miniMapCam.transform.position.y, center.z);
        miniMapCam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        miniMapCam.orthographicSize = Mathf.Max(halfExtent * 1.2f, 1f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.pointerEnter == null || eventData.pointerEnter.transform == null)
            return;

        if (!eventData.pointerEnter.transform.IsChildOf(miniMapOverlay))
            return;

        Vector2 localUI;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(miniMapOverlay, eventData.position, eventData.pressEventCamera, out localUI))
            return;

        Rect rect = miniMapOverlay.rect;
        if (!rect.Contains(localUI)) return;

        float normX = (localUI.x - rect.xMin) / rect.width;
        float normY = (localUI.y - rect.yMin) / rect.height;

        normY = 1f - normY;

        Vector3 viewport = new Vector3(normX, normY, 0f);

        Ray ray = miniMapCam.ViewportPointToRay(viewport);
        Plane ground = new Plane(Vector3.up, new Vector3(0f, modelBounds.center.y, 0f));
        if (!ground.Raycast(ray, out float enter)) return;

        Vector3 hitWorld = ray.GetPoint(enter);

        float minX = modelBounds.min.x + boundsPadding;
        float maxX = modelBounds.max.x - boundsPadding;
        float minZ = modelBounds.min.z + boundsPadding;
        float maxZ = modelBounds.max.z - boundsPadding;

        float clampedX = Mathf.Clamp(hitWorld.x, minX, maxX);
        float clampedZ = Mathf.Clamp(hitWorld.z, minZ, maxZ);

        float cameraY = mainCam.transform.position.y;
        Vector3 target = new Vector3(clampedX, cameraY, clampedZ);

        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(SmoothMove(mainCam.transform, target, smoothMoveTime));
    }

    IEnumerator SmoothMove(Transform camT, Vector3 target, float duration)
    {
        Vector3 start = camT.position;
        float elapsed = 0f;
        if (duration <= 0f)
        {
            camT.position = target;
            yield break;
        }

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float f = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            camT.position = Vector3.Lerp(start, target, f);
            yield return null;
        }

        camT.position = target;
        FindObjectOfType<CameraOrbitController>()?.SyncFromCamera();
        moveCoroutine = null;
    }
}
