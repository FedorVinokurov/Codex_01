using UnityEditor;
using UnityEngine;

public class CubeDrawerWindow : EditorWindow
{
    private Vector3 cubePosition = Vector3.zero;
    private Vector3 cubeScale = Vector3.one;
    private string cubeName = "Cube";

    [MenuItem("Tools/Cube Drawer")]
    private static void OpenWindow()
    {
        GetWindow<CubeDrawerWindow>("Cube Drawer");
    }

    [MenuItem("GameObject/3D Object/Custom Cube", false, 10)]
    private static void CreateCubeFromMenu()
    {
        CreateCube("Cube", Vector3.zero, Vector3.one);
    }

    private void OnGUI()
    {
        GUILayout.Label("Create Cube", EditorStyles.boldLabel);

        cubeName = EditorGUILayout.TextField("Name", cubeName);
        cubePosition = EditorGUILayout.Vector3Field("Position", cubePosition);
        cubeScale = EditorGUILayout.Vector3Field("Scale", cubeScale);

        GUILayout.Space(12);

        if (GUILayout.Button("Draw Cube", GUILayout.Height(32)))
        {
            CreateCube(cubeName, cubePosition, cubeScale);
        }
    }

    private static void CreateCube(string objectName, Vector3 position, Vector3 scale)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.AddComponent<CubeArrowMover>();
        cube.name = string.IsNullOrWhiteSpace(objectName) ? "Cube" : objectName;
        cube.transform.position = position;
        cube.transform.localScale = new Vector3(
            Mathf.Max(0.01f, scale.x),
            Mathf.Max(0.01f, scale.y),
            Mathf.Max(0.01f, scale.z));

        Undo.RegisterCreatedObjectUndo(cube, "Create Cube");
        Selection.activeGameObject = cube;

        if (SceneView.lastActiveSceneView != null)
        {
            SceneView.lastActiveSceneView.FrameSelected();
        }
    }
}
