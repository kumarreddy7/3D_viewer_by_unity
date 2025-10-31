using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AngleVisualizer : MonoBehaviour
{

    [Header("Vertex Points")]
    public List<Transform> vertexPoints = new List<Transform>();

    [Header("Prefabs & Materials")]
    public LineRenderer linePrefab;
    public Material arcMaterial;
    public TextMeshPro angleTextPrefab;
    public Material defaultPointMaterial;
    public Material highlightPointMaterial;

    [Header("UI Buttons")]
    public Button selectButton;
    public TextMeshProUGUI selectLabel;
    public Button resetButton;
    public TextMeshProUGUI resetLabel;
    public Button clearAnglesButton;
    public Button resetSceneButton;


    [Header("Button Colors")]
    public Color selectColor = new Color(0.6f, 1f, 0.6f);
    public Color resetColor = new Color(1f, 0.8f, 0.8f);

    [Header("Arc Settings")]
    public float arcRadius = 0.35f;
    public int arcSegments = 40;
    public float bounceScale = 1.08f;
    public float bounceSpeed = 6f;

    [Header("Angle Label Settings")]
    public float angleTextDistanceFactor = 0.8f;
    public float angleTextOffsetHeight = 0.2f;
    public float angleTextScale = 1f;

    [Header("Model Reference")]
    public Transform modelRoot;

    private Transform _vertexPoint, _point1, _point2;
    private Vector3 startModelPos;
    private Quaternion startModelRot;

    private LineRenderer lineA, lineB;
    private GameObject arcGO;
    private TextMeshPro angleText;

    private bool selectingVertex, selectingP1, selectingP2;
    private Coroutine bounceRoutine;

    // Public read-only accessors
    public Transform vertexPoint => _vertexPoint;
    public Transform point1 => _point1;
    public Transform point2 => _point2;

    void Start()
    {
        if (modelRoot)
        {
            startModelPos = modelRoot.position;
            startModelRot = modelRoot.rotation;
        }

        selectButton.onClick.AddListener(OnSelectButton);
        resetButton.onClick.AddListener(OnResetButton);
        clearAnglesButton.onClick.AddListener(ClearAllAngles);
        //resetSceneButton.onClick.AddListener(ResetScene);


        SetupInitialUI();
        StartSelectMode(ref selectingVertex, "Select Vertex Point");
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (!vertexPoints.Contains(hit.transform))
                    return;

                if (selectingVertex) SetVertexPoint(hit.transform);
                else if (selectingP1) SetPoint1(hit.transform);
                else if (selectingP2) SetPoint2(hit.transform);
            }
        }

        if (_vertexPoint && _point1 && _point2)
            UpdateVisualization();
    }

    void OnSelectButton()
    {
        if (selectLabel.text.Contains("Vertex"))
            StartSelectMode(ref selectingVertex, "Select Vertex");
        else if (selectLabel.text.Contains("Point 1"))
            StartSelectMode(ref selectingP1, "Select Point 1");
        else if (selectLabel.text.Contains("Point 2"))
            StartSelectMode(ref selectingP2, "Select Point 2");
    }

    void OnResetButton()
    {
        if (resetLabel.text.Contains("Vertex"))
            ResetVertexAll();
        else if (resetLabel.text.Contains("Point 1"))
            ResetPoint1();
        else if (resetLabel.text.Contains("Point 2"))
            ResetPoint2();
    }

    void StartSelectMode(ref bool flag, string labelText)
    {
        ResetAllSelectFlags();
        flag = true;
        selectLabel.text = labelText;
        UpdateButtonVisual(selectButton, true);
        StartBounce(selectButton.transform);
    }

    void ResetAllSelectFlags()
    {
        selectingVertex = selectingP1 = selectingP2 = false;
        StopBounce();
    }

    void SetVertexPoint(Transform t)
    {
        if (t == _point1 || t == _point2) return;
        _vertexPoint = t;
        HighlightPoint(t);

        selectingVertex = false;
        StopBounce();

        UpdateButtonVisual(selectButton, true, "Select Point 1");
        UpdateButtonVisual(resetButton, false, "Reset Vertex Point");
        selectingP1 = true;
        StartBounce(selectButton.transform);
    }

    void SetPoint1(Transform t)
    {
        if (t == _vertexPoint || t == _point2) return;
        _point1 = t;
        HighlightPoint(t);

        selectingP1 = false;
        StopBounce();

        UpdateButtonVisual(selectButton, true, "Select Point 2");
        UpdateButtonVisual(resetButton, false, "Reset Point 1");
        selectingP2 = true;
        StartBounce(selectButton.transform);
    }

    void SetPoint2(Transform t)
    {
        if (t == _vertexPoint || t == _point1) return;
        _point2 = t;
        HighlightPoint(t);

        selectingP2 = false;
        StopBounce();

        selectButton.gameObject.SetActive(false);
        UpdateButtonVisual(resetButton, false, "Reset Point 2");
        BuildVisualization();
    }

    void ResetVertexAll()
    {
        RestoreAllMaterials();
        _vertexPoint = _point1 = _point2 = null;
        DestroyVisuals();

        if (modelRoot)
        {
            modelRoot.position = startModelPos;
            modelRoot.rotation = startModelRot;
        }

        SetupInitialUI();
        StartSelectMode(ref selectingVertex, "Select Vertex Point");
    }

    void ResetPoint1()
    {
        if (_point1) RestoreMaterial(_point1);
        _point1 = null;
        if (lineA) Destroy(lineA.gameObject);

        UpdateButtonVisual(selectButton, true, "Select Point 1");
        UpdateButtonVisual(resetButton, false, "Reset Vertex Point");
        selectingP1 = true;
        StartBounce(selectButton.transform);
    }

    void ResetPoint2()
    {
        if (_point2) RestoreMaterial(_point2);
        _point2 = null;
        if (lineB) Destroy(lineB.gameObject);
        if (arcGO) Destroy(arcGO);
        if (angleText) Destroy(angleText.gameObject);

        UpdateButtonVisual(selectButton, true, "Select Point 2");
        UpdateButtonVisual(resetButton, false, "Reset Point 1");
        selectingP2 = true;
        StartBounce(selectButton.transform);
    }

    public void ClearAllAngles()
    {
        // Clear only visual angles — keep model position and rotation
        RestoreAllMaterials();
        _vertexPoint = _point1 = _point2 = null;
        DestroyVisuals();

        RestartAngleFlow();
    }

    //public void ResetScene()
    //{
    //    // Full reset: visuals + model pivot & rotation
    //    RestoreAllMaterials();
    //    _vertexPoint = _point1 = _point2 = null;
    //    DestroyVisuals();

    //    if (modelRoot)
    //    {
    //        modelRoot.position = startModelPos;
    //        modelRoot.rotation = startModelRot;
    //    }

    //    RestartAngleFlow();
    //}



    void SetupInitialUI()
    {
        selectButton.gameObject.SetActive(true);
        resetButton.gameObject.SetActive(false);
        clearAnglesButton.gameObject.SetActive(true);
        UpdateButtonVisual(selectButton, true, "Select Vertex Point");
    }

    void UpdateButtonVisual(Button button, bool isSelectMode, string customText = "")
    {
        var label = button.GetComponentInChildren<TextMeshProUGUI>();
        var colors = button.colors;
        colors.normalColor = isSelectMode ? selectColor : resetColor;
        button.colors = colors;

        if (!string.IsNullOrEmpty(customText))
            label.text = customText;
    }

    void HighlightPoint(Transform t)
    {
        var r = t.GetComponent<Renderer>();
        if (r && highlightPointMaterial)
            r.material = highlightPointMaterial;
    }

    void RestoreMaterial(Transform t)
    {
        var r = t.GetComponent<Renderer>();
        if (r && defaultPointMaterial)
            r.material = defaultPointMaterial;
    }

    void RestoreAllMaterials()
    {
        foreach (var p in vertexPoints)
            RestoreMaterial(p);
    }

    void RestartAngleFlow()
    {
        // Hide reset button, show select and clear buttons
        resetButton.gameObject.SetActive(false);
        selectButton.gameObject.SetActive(true);
        clearAnglesButton.gameObject.SetActive(true);
        if (resetSceneButton) resetSceneButton.gameObject.SetActive(true);

        // Update visuals
        UpdateButtonVisual(selectButton, true, "Select Vertex Point");
        selectLabel.text = "Select Vertex Point";
        resetLabel.text = string.Empty;

        // Clear states
        StopBounce();
        ResetAllSelectFlags();

        // Restart bounce for vertex selection
        StartSelectMode(ref selectingVertex, "Select Vertex Point");
    }


    void BuildVisualization()
    {
        DestroyVisuals();

        lineA = Instantiate(linePrefab, transform);
        lineB = Instantiate(linePrefab, transform);
        arcGO = new GameObject("Arc");
        var mf = arcGO.AddComponent<MeshFilter>();
        var mr = arcGO.AddComponent<MeshRenderer>();
        mr.sharedMaterial = arcMaterial;
        angleText = Instantiate(angleTextPrefab, transform);
        angleText.fontSize *= angleTextScale;
    }

    void DestroyVisuals()
    {
        if (lineA) Destroy(lineA.gameObject);
        if (lineB) Destroy(lineB.gameObject);
        if (arcGO) Destroy(arcGO);
        if (angleText) Destroy(angleText.gameObject);
    }

    void UpdateVisualization()
    {
        Vector3 a = _point1.position;
        Vector3 b = _vertexPoint.position;
        Vector3 c = _point2.position;

        lineA.positionCount = 2;
        lineA.SetPosition(0, b);
        lineA.SetPosition(1, a);

        lineB.positionCount = 2;
        lineB.SetPosition(0, b);
        lineB.SetPosition(1, c);

        float angle = Vector3.Angle((a - b).normalized, (c - b).normalized);
        Mesh mesh = BuildArcMesh(b, (a - b).normalized, (c - b).normalized, arcRadius, arcSegments);
        arcGO.GetComponent<MeshFilter>().mesh = mesh;

        Vector3 midDir = ((a - b).normalized + (c - b).normalized).normalized;
        if (midDir.sqrMagnitude < 0.001f)
            midDir = Vector3.Cross((a - b).normalized, Vector3.up);

        Vector3 labelPos = b - midDir * (arcRadius * angleTextDistanceFactor) + Vector3.up * angleTextOffsetHeight;
        angleText.transform.position = labelPos;
        angleText.transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward);
        angleText.text = $"{angle:F1}°";
    }

    Mesh BuildArcMesh(Vector3 origin, Vector3 dirA, Vector3 dirC, float radius, int seg)
    {
        Mesh m = new Mesh();
        List<Vector3> v = new List<Vector3>();
        List<int> t = new List<int>();

        v.Add(origin);
        Vector3 axis = Vector3.Cross(dirA, dirC);
        if (axis.sqrMagnitude < 1e-6f) axis = Vector3.up;
        float total = Vector3.Angle(dirA, dirC);

        for (int i = 0; i <= seg; i++)
        {
            float f = i / (float)seg;
            Quaternion q = Quaternion.AngleAxis(f * total, axis);
            v.Add(origin + (q * dirA) * radius);
        }

        for (int i = 1; i < v.Count - 1; i++)
        {
            t.Add(0); t.Add(i); t.Add(i + 1);
        }

        m.SetVertices(v);
        m.SetTriangles(t, 0);
        m.RecalculateNormals();
        return m;
    }

    void StartBounce(Transform t)
    {
        StopBounce();
        bounceRoutine = StartCoroutine(Bounce(t));
    }

    void StopBounce()
    {
        if (bounceRoutine != null)
            StopCoroutine(bounceRoutine);
        selectButton.transform.localScale = Vector3.one;
    }

    IEnumerator Bounce(Transform t)
    {
        Vector3 baseScale = Vector3.one;
        Vector3 target = Vector3.one * bounceScale;
        while (selectingVertex || selectingP1 || selectingP2)
        {
            float p = (Mathf.Sin(Time.time * bounceSpeed) * 0.5f) + 0.5f;
            t.localScale = Vector3.Lerp(baseScale, target, p);
            yield return null;
        }
        t.localScale = baseScale;
    }
}