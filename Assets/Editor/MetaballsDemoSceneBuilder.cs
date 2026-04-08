using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MetaballsDemoSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/MetaballsDemo.unity";

    [MenuItem("Tools/Metaballs/Create Demo Scene")]
    public static void CreateDemoScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.22f, 0.24f, 0.3f);

        Camera camera = CreateCamera();
        CreateDirectionalLight();
        CreateFloor();
        CreateOccluders();
        CreateMetaballRig();

        Selection.activeGameObject = camera.gameObject;
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.Refresh();
    }

    private static Camera CreateCamera()
    {
        GameObject cameraObject = new("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.backgroundColor = new Color(0.06f, 0.08f, 0.11f);
        camera.fieldOfView = 60f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 200f;
        camera.transform.position = new Vector3(0f, 2.6f, -8.5f);
        camera.transform.rotation = Quaternion.Euler(10f, 0f, 0f);

        PostProcessMetaballsEffect effect = cameraObject.AddComponent<PostProcessMetaballsEffect>();
        Undo.RegisterCreatedObjectUndo(cameraObject, "Create Metaballs Camera");
        return camera;
    }

    private static void CreateDirectionalLight()
    {
        GameObject lightObject = new("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.956f, 0.84f);
        light.intensity = 1.2f;
        light.shadows = LightShadows.Soft;
        lightObject.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
        Undo.RegisterCreatedObjectUndo(lightObject, "Create Directional Light");
    }

    private static void CreateFloor()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(3f, 1f, 3f);

        Renderer renderer = floor.GetComponent<Renderer>();
        renderer.sharedMaterial = CreateMaterial(
            "MetaballsDemoFloor",
            new Color(0.16f, 0.17f, 0.2f),
            0f,
            0.15f);

        Undo.RegisterCreatedObjectUndo(floor, "Create Floor");
    }

    private static void CreateOccluders()
    {
        CreateOccluder("Occluder Left", new Vector3(-1.75f, 0.8f, 1.8f), new Vector3(1.1f, 1.6f, 1.1f), new Color(0.52f, 0.4f, 0.26f));
        CreateOccluder("Occluder Right", new Vector3(1.95f, 1.1f, 2.4f), new Vector3(1.3f, 2.2f, 1.3f), new Color(0.3f, 0.38f, 0.48f));
        CreateOccluder("Center Pillar", new Vector3(0f, 1.35f, 4.2f), new Vector3(1f, 2.7f, 1f), new Color(0.35f, 0.33f, 0.34f));
    }

    private static void CreateOccluder(string objectName, Vector3 position, Vector3 scale, Color color)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = objectName;
        cube.transform.position = position;
        cube.transform.localScale = scale;

        Renderer renderer = cube.GetComponent<Renderer>();
        renderer.sharedMaterial = CreateMaterial($"Mat_{objectName.Replace(" ", string.Empty)}", color, 0.05f, 0.25f);

        Undo.RegisterCreatedObjectUndo(cube, $"Create {objectName}");
    }

    private static void CreateMetaballRig()
    {
        GameObject root = new("Metaball Sources");
        Undo.RegisterCreatedObjectUndo(root, "Create Metaball Sources");

        CreateMetaball(root.transform, "Metaball A", 0.9f, 1.1f, 28f, 0f);
        CreateMetaball(root.transform, "Metaball B", 0.95f, 0.95f, -37f, 110f);
        CreateMetaball(root.transform, "Metaball C", 0.82f, 1.2f, 22f, 220f);
        CreateMetaball(root.transform, "Metaball D", 0.78f, 0.85f, -55f, 300f);
    }

    private static void CreateMetaball(Transform parent, string objectName, float radius, float orbitRadius, float angularSpeed, float phaseOffset)
    {
        GameObject sourceObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sourceObject.name = objectName;
        sourceObject.transform.SetParent(parent);
        sourceObject.transform.localScale = Vector3.one * radius * 2f;

        PostProcessMetaballSource source = sourceObject.AddComponent<PostProcessMetaballSource>();
        source.radius = radius;

        MetaballOrbiter orbiter = sourceObject.AddComponent<MetaballOrbiter>();
        orbiter.center = new Vector3(0f, 1.4f, 3.1f);
        orbiter.axis = Vector3.up;
        orbiter.orbitRadius = orbitRadius;
        orbiter.angularSpeed = angularSpeed;
        orbiter.heightAmplitude = 0.45f;
        orbiter.heightFrequency = 1.4f;
        orbiter.phaseOffset = phaseOffset;

        Renderer renderer = sourceObject.GetComponent<Renderer>();
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.enabled = false;

        Undo.RegisterCreatedObjectUndo(sourceObject, $"Create {objectName}");
    }

    private static Material CreateMaterial(string materialName, Color color, float metallic, float smoothness)
    {
        Material material = new(Shader.Find("Standard"))
        {
            name = materialName,
            color = color
        };

        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Glossiness", smoothness);
        return material;
    }
}
