// VertexPointsGenerator.cs (Editor script)
// Put in Assets/Editor/ folder.

using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class VertexPointsGenerator : EditorWindow
{
    private Transform modelRoot;
    private MeshFilter targetMeshFilter;
    private int sampleStep = 10; // sample every Nth vertex to avoid too many points
    private string pointTag = "VertexPoint";
    private float sphereScale = 0.06f;
    private Material sphereMaterial;

    [MenuItem("Tools/Vertex Points/Create Points From Mesh")]
    public static void ShowWindow()
    {
        GetWindow<VertexPointsGenerator>("Vertex Points Generator");
    }

    void OnGUI()
    {
        GUILayout.Label("Create vertex point spheres (editor-only setup)", EditorStyles.boldLabel);
        modelRoot = EditorGUILayout.ObjectField("Model Root", modelRoot, typeof(Transform), true) as Transform;
        sampleStep = EditorGUILayout.IntField("Sample Step (N)", sampleStep);
        sphereScale = EditorGUILayout.FloatField("Sphere Scale", sphereScale);
        pointTag = EditorGUILayout.TextField("Point Tag", pointTag);

        sphereMaterial = EditorGUILayout.ObjectField("Sphere Material (optional)", sphereMaterial, typeof(Material), false) as Material;

        if (GUILayout.Button("Generate VertexPoints"))
        {
            if (modelRoot == null)
            {
                EditorUtility.DisplayDialog("Error", "Assign a Model Root transform (the object that contains the MeshFilter).", "OK");
                return;
            }
            CreatePointsFromMesh();
        }

        if (GUILayout.Button("Clear VertexPoints"))
        {
            ClearVertexPoints();
        }
    }

    void CreatePointsFromMesh()
    {
        // find MeshFilter in the model root (or child)
        targetMeshFilter = modelRoot.GetComponentInChildren<MeshFilter>();
        if (targetMeshFilter == null)
        {
            EditorUtility.DisplayDialog("Error", "No MeshFilter found under model root.", "OK");
            return;
        }

        Mesh mesh = targetMeshFilter.sharedMesh;
        if (mesh == null)
        {
            EditorUtility.DisplayDialog("Error", "MeshFilter has no mesh assigned.", "OK");
            return;
        }

        // Ensure VertexPoints container exists
        Transform container = modelRoot.Find("VertexPoints");
        if (container == null)
        {
            GameObject go = new GameObject("VertexPoints");
            go.transform.parent = modelRoot;
            container = go.transform;
        }
        // Clear existing points
        ClearVertexPoints();

        Vector3[] verts = mesh.vertices;
        // sample every Nth vertex
        for (int i = 0; i < verts.Length; i += Mathf.Max(1, sampleStep))
        {
            Vector3 localPos = verts[i];
            Vector3 worldPos = targetMeshFilter.transform.TransformPoint(localPos);
            GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            s.name = $"VP_{i}";
            s.transform.position = worldPos;
            s.transform.localScale = Vector3.one * sphereScale;
            s.transform.parent = container;
            s.tag = pointTag;

            if (sphereMaterial != null)
            {
                var rend = s.GetComponent<Renderer>();
                rend.sharedMaterial = sphereMaterial;
            }
            // keep collider so runtime selection via Physics.Raycast works
            // Prevent accidental modification: set hideFlags? We keep visible but not editable in runtime.
            // Optionally set static to true
            s.isStatic = true;
        }

        EditorUtility.DisplayDialog("Done", $"Created vertex point spheres (sample step {sampleStep}). Total: {container.childCount}", "OK");
    }

    void ClearVertexPoints()
    {
        Transform container = modelRoot != null ? modelRoot.Find("VertexPoints") : null;
        if (container != null)
        {
            List<GameObject> toDestroy = new List<GameObject>();
            foreach (Transform t in container) toDestroy.Add(t.gameObject);
            foreach (var g in toDestroy) DestroyImmediate(g);
        }
    }
}