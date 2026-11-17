using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds a small virtual office from Unity primitives and reusable Materials.
/// Workshop entrypoint: Tools > Virtual Office > Build Starter Office.
/// IMPORTANT: Re-running replaces the current starter scene on disk.
/// </summary>
public static class OfficeSceneBuilder
{
    private const string Folder = "Assets/VirtualOffice";
    private const string ScenePath = Folder + "/Scenes/OfficeStarter.unity";

    private static Material wall;
    private static Material floor;
    private static Material wood;
    private static Material dark;
    private static Material blue;
    private static Material green;
    private static Material white;
    private static Material carpet;

    [MenuItem("Tools/Virtual Office/Build Starter Office")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
        {
            bool overwrite = EditorUtility.DisplayDialog(
                "Starter scene already exists",
                "Building again will OVERWRITE OfficeStarter.unity. " +
                "Save your custom scene under another name first.",
                "Overwrite Starter", "Cancel");
            if (!overwrite) return;
        }

        EnsureFolder(Folder, "Materials");
        EnsureFolder(Folder, "Scenes");

        wall = GetMaterial("M_Wall", new Color(0.84f, 0.88f, 0.91f));
        floor = GetMaterial("M_Floor", new Color(0.51f, 0.56f, 0.60f));
        wood = GetMaterial("M_Wood", new Color(0.67f, 0.45f, 0.27f));
        dark = GetMaterial("M_Dark", new Color(0.12f, 0.16f, 0.20f));
        blue = GetMaterial("M_Blue", new Color(0.20f, 0.53f, 0.78f));
        green = GetMaterial("M_Green", new Color(0.17f, 0.56f, 0.31f));
        white = GetMaterial("M_White", new Color(0.93f, 0.93f, 0.88f));
        carpet = GetMaterial("M_Carpet", new Color(0.26f, 0.37f, 0.47f));

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Virtual Office - edit objects here").transform;

        // Room is 18m x 14m. The top of the floor is at Y=0.
        Cube("Floor", root, new Vector3(0, -0.1f, 0), new Vector3(18, 0.2f, 14), floor);
        Cube("Back Wall", root, new Vector3(0, 1.5f, 7), new Vector3(18, 3, 0.2f), wall);
        Cube("Front Wall", root, new Vector3(0, 1.5f, -7), new Vector3(18, 3, 0.2f), wall);
        Cube("Left Wall", root, new Vector3(-9, 1.5f, 0), new Vector3(0.2f, 3, 14), wall);
        Cube("Right Wall", root, new Vector3(9, 1.5f, 0), new Vector3(0.2f, 3, 14), wall);

        var deskArea = new GameObject("01 - Work Desks").transform;
        deskArea.SetParent(root);
        Desk(deskArea, "Desk A", -6f, -2f);
        Desk(deskArea, "Desk B", -2.5f, -2f);
        Desk(deskArea, "Desk C", -6f, 2f);
        Desk(deskArea, "Desk D", -2.5f, 2f);
        Desk(deskArea, "Desk E", -6f, -4.3f);
        Desk(deskArea, "Desk F", -2.5f, -4.3f);

        var meetingArea = new GameObject("02 - Meeting Area").transform;
        meetingArea.SetParent(root);
        Cube("Meeting rug", meetingArea, new Vector3(4.3f, 0.01f, 1f), new Vector3(7f, 0.02f, 6f), carpet);
        Cube("Meeting table top", meetingArea, new Vector3(4.3f, 0.75f, 1f), new Vector3(3.6f, 0.15f, 1.6f), wood);
        for (int x = 0; x < 2; x++)
        {
            float legX = x == 0 ? 2.8f : 5.8f;
            for (int z = 0; z < 2; z++)
                Cube("Table leg", meetingArea, new Vector3(legX, 0.35f, z == 0 ? 0.4f : 1.6f),
                    new Vector3(0.12f, 0.7f, 0.12f), dark);
        }
        Chair(meetingArea, "Meeting chair 1", 2.6f, -0.5f, true);
        Chair(meetingArea, "Meeting chair 2", 4.3f, -0.5f, true);
        Chair(meetingArea, "Meeting chair 3", 6f, -0.5f, true);
        Chair(meetingArea, "Meeting chair 4", 3.5f, 2.6f, false);
        Chair(meetingArea, "Meeting chair 5", 5.2f, 2.6f, false);
        Cube("Whiteboard", meetingArea, new Vector3(4.3f, 1.8f, 6.84f), new Vector3(3.0f, 1.4f, 0.08f), white);

        var lounge = new GameObject("03 - Lounge and Plants").transform;
        lounge.SetParent(root);
        Cube("Lounge rug", lounge, new Vector3(-5.7f, 0.012f, 5.2f), new Vector3(4.8f, 0.025f, 2.6f), blue);
        Cube("Sofa seat", lounge, new Vector3(-5.7f, 0.4f, 5.5f), new Vector3(2.9f, 0.55f, 0.9f), dark);
        Cube("Sofa back", lounge, new Vector3(-5.7f, 0.8f, 6.0f), new Vector3(2.9f, 0.95f, 0.22f), dark);
        Cube("Coffee table", lounge, new Vector3(-5.7f, 0.35f, 4.2f), new Vector3(1.5f, 0.15f, 0.8f), wood);
        Plant(lounge, "Plant A", -8f, -5.4f);
        Plant(lounge, "Plant B", 8f, -5.4f);
        Plant(lounge, "Plant C", 7.8f, 5.4f);

        var lighting = new GameObject("04 - Lighting").transform;
        lighting.SetParent(root);
        var sunGo = new GameObject("Directional Light");
        sunGo.transform.SetParent(lighting);
        sunGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        var sun = sunGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.4f;

        var player = new GameObject("05 - Player (WASD + mouse)");
        player.transform.SetParent(root);
        player.transform.position = new Vector3(0f, 0.9f, -5.4f);
        var character = player.AddComponent<CharacterController>();
        character.height = 1.8f;
        character.radius = 0.3f;
        character.center = Vector3.zero;

        var cameraGo = new GameObject("Player Camera");
        cameraGo.transform.SetParent(player.transform, false);
        cameraGo.transform.localPosition = new Vector3(0f, 0.55f, 0f);
        cameraGo.tag = "MainCamera";
        var camera = cameraGo.AddComponent<Camera>();
        camera.fieldOfView = 74f;
        cameraGo.AddComponent<AudioListener>();
        var movement = player.AddComponent<OfficePlayerController>();
        movement.cameraPivot = cameraGo.transform;

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
        {
            Debug.LogError("Failed to save starter office scene: " + ScenePath);
            return;
        }
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = player;
        EditorGUIUtility.PingObject(player);
        Debug.Log("Office created. Press Play to walk around. Move: WASD; Look: Mouse; Esc: Release cursor.");
        EditorUtility.DisplayDialog("Virtual Office ready!",
            "Starter scene saved to:\n" + ScenePath +
            "\n\nPress Play, then use WASD and mouse.\n" +
            "To customize, first save the scene under a NEW name.", "OK");
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, child);
    }

    private static Material GetMaterial(string name, Color color)
    {
        string path = Folder + "/Materials/" + name + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Unlit/Color");
        if (shader == null) throw new System.InvalidOperationException("Cannot find a supported shader.");
        var material = new Material(shader) { name = name };
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        return go;
    }

    private static void Desk(Transform parent, string name, float x, float z)
    {
        var desk = new GameObject(name).transform;
        desk.SetParent(parent);
        Cube("Top", desk, new Vector3(x, 0.77f, z), new Vector3(2.25f, 0.12f, 1.15f), wood);
        foreach (float dx in new[] { -0.94f, 0.94f })
            foreach (float dz in new[] { -0.45f, 0.45f })
                Cube("Leg", desk, new Vector3(x + dx, 0.36f, z + dz), new Vector3(0.1f, 0.7f, 0.1f), dark);
        Cube("Monitor", desk, new Vector3(x, 1.18f, z + 0.28f), new Vector3(0.72f, 0.52f, 0.07f), dark);
        Cube("Monitor stand", desk, new Vector3(x, 0.92f, z + 0.27f), new Vector3(0.08f, 0.2f, 0.09f), dark);
        Cube("Keyboard", desk, new Vector3(x, 0.86f, z - 0.26f), new Vector3(0.66f, 0.035f, 0.18f), white);
        Chair(desk, "Office chair", x, z - 1.15f, true);
    }

    private static void Chair(Transform parent, string name, float x, float z, bool facesPositiveZ)
    {
        var chair = new GameObject(name).transform;
        chair.SetParent(parent);
        Cube("Seat", chair, new Vector3(x, 0.43f, z), new Vector3(0.72f, 0.18f, 0.68f), blue);
        Cube("Backrest", chair, new Vector3(x, 0.86f, z + (facesPositiveZ ? -0.3f : 0.3f)),
            new Vector3(0.72f, 0.83f, 0.14f), blue);
        Cube("Stand", chair, new Vector3(x, 0.2f, z), new Vector3(0.12f, 0.4f, 0.12f), dark);
        Cube("Base", chair, new Vector3(x, 0.05f, z), new Vector3(0.62f, 0.1f, 0.62f), dark);
    }

    private static void Plant(Transform parent, string name, float x, float z)
    {
        var plant = new GameObject(name).transform;
        plant.SetParent(parent);
        var pot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pot.name = "Pot";
        pot.transform.SetParent(plant, false);
        pot.transform.localPosition = new Vector3(x, 0.25f, z);
        pot.transform.localScale = new Vector3(0.37f, 0.25f, 0.37f);
        pot.GetComponent<Renderer>().sharedMaterial = wood;
        var leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leaves.name = "Leaves";
        leaves.transform.SetParent(plant, false);
        leaves.transform.localPosition = new Vector3(x, 1.05f, z);
        leaves.transform.localScale = new Vector3(0.8f, 1.15f, 0.8f);
        leaves.GetComponent<Renderer>().sharedMaterial = green;
    }
}
