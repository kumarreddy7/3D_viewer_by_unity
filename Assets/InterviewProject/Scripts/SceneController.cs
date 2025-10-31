using UnityEngine;

public class SceneController : MonoBehaviour
{
    [Header("References")]
    public AngleVisualizer angleVisualizer;
    public PivotRotator pivotRotator;
    public Transform modelRoot;

    private Quaternion initialRotation;
    private Vector3 initialPosition;

    void Start()
    {
        if (modelRoot != null)
        {
            initialRotation = modelRoot.rotation;
            initialPosition = modelRoot.position;
        }
    }

    public void ResetScene()
    {
        // Reset angles & UI
        if (angleVisualizer != null)
            angleVisualizer.ClearAllAngles();

        // Reset pivot & rotation
        if (pivotRotator != null)
            pivotRotator.ResetPivot();

        // Reset model transform
        if (modelRoot != null)
        {
            modelRoot.rotation = initialRotation;
            modelRoot.position = initialPosition;
        }

        FindFirstObjectByType<CameraOrbitController>()?.ResetCamera();



    }

    public void Exit()
    {
        Application.Quit();
    }
}