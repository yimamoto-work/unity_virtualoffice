using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Visual-only, editor-time v0.3-2 extension. Never changes the v0.3-1 source scene,
/// player prefab, authentication components, NetworkManager or Unity Cloud settings.
/// The generated decoration root can be rebuilt; keep personal props OUTSIDE that root.
/// </summary>
public static class OfficeV032StyleInstaller
{
    private const string Base = "Assets/VirtualOffice";
    private const string OnlineScene = Base + "/Scenes/Archive/OfficeOnline.unity";
    private const string StyledScene = Base + "/Scenes/Archive/OfficeOnlineStyled.unity";
    private const string StyledRoot = Base + "/Styled";
    private const string Generated = StyledRoot + "/Generated";
    private const string MaterialFolder = Generated + "/Materials";
    private const string PrefabFolder = Generated + "/Prefabs";
    private const string SettingsPath = Generated + "/OfficeV032StyleSettings.asset";
    private const string DecorRootName = "06 - Styled Decor v0.3-2 [GENERATED]";

    private sealed class Palette
    {
        public Material Accent, Navy, Wood, Wall, Leaf, Glass, Light, White, Pot, Metal;
    }

    [MenuItem("Tools/Virtual Office/v0.3-2/1 - Create styled COPY (safe)")]
    public static void CreateStyledCopy()
    {
        if (!CheckReady()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(OnlineScene) == null)
        {
            EditorUtility.DisplayDialog("Source scene missing", "OfficeOnline.unity must exist. Do not rebuild the original online scene.", "OK");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(StyledScene) != null)
        {
            EditorUtility.DisplayDialog("Styled copy already exists", "OfficeOnlineStyled.unity already exists. Open it and use '2 - Rebuild styled decor' instead. No files were overwritten.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!EditorUtility.DisplayDialog("Create a safe styled copy?",
            "This copies OfficeOnline.unity to OfficeOnlineStyled.unity, then adds decorative objects. The original scene is unchanged.",
            "Create copy", "Cancel")) return;

        EnsureAssetFolders();
        if (!AssetDatabase.CopyAsset(OnlineScene, StyledScene))
        {
            Debug.LogError("Could not copy OfficeOnline.unity. Nothing was changed in the original.");
            return;
        }
        AssetDatabase.Refresh();
        Scene scene = EditorSceneManager.OpenScene(StyledScene, OpenSceneMode.Single);
        BuildDecoration(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Styled office prepared",
            "Created OfficeOnlineStyled.unity. Open this scene in Play mode. The old OfficeOnline.unity remains unchanged. To distribute Windows builds, update Build Profiles > Scene List deliberately.", "OK");
    }

    [MenuItem("Tools/Virtual Office/v0.3-2/2 - Rebuild styled decor ONLY")]
    public static void RebuildStyledDecoration()
    {
        if (!CheckReady()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(StyledScene) == null)
        {
            EditorUtility.DisplayDialog("Styled scene missing", "Run '1 - Create styled COPY (safe)' first.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!EditorUtility.DisplayDialog("Rebuild generated decorations?",
            "ONLY objects below '" + DecorRootName + "' will be replaced. Do not store manual edits there. Other scene objects, including UI/NetworkManager, will remain.",
            "Rebuild generated decor", "Cancel")) return;
        EnsureAssetFolders();
        Scene scene = EditorSceneManager.OpenScene(StyledScene, OpenSceneMode.Single);
        BuildDecoration(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("v0.3-2 styled decor rebuilt. Original OfficeOnline.unity remains untouched.");
    }

    [MenuItem("Tools/Virtual Office/v0.3-2/3 - Open original online scene")]
    public static void OpenOriginal()
    {
        if (!CheckReady()) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(OnlineScene) != null)
            EditorSceneManager.OpenScene(OnlineScene, OpenSceneMode.Single);
    }

    private static bool CheckReady()
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode) return true;
        Debug.LogWarning("Stop Play mode before running a v0.3-2 editor command.");
        return false;
    }

    private static void EnsureAssetFolders()
    {
        EnsureFolder(Base, "Styled");
        EnsureFolder(StyledRoot, "Generated");
        EnsureFolder(Generated, "Materials");
        EnsureFolder(Generated, "Prefabs");
    }

    private static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }

    private static OfficeV032StyleSettings LoadSettings()
    {
        var settings = AssetDatabase.LoadAssetAtPath<OfficeV032StyleSettings>(SettingsPath);
        if (settings != null) return settings;
        settings = ScriptableObject.CreateInstance<OfficeV032StyleSettings>();
        AssetDatabase.CreateAsset(settings, SettingsPath);
        return settings;
    }

    private static Material Mat(string name, Color color, float smoothness = 0.30f)
    {
        string path = MaterialFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader == null) throw new InvalidOperationException("URP/Lit or Standard shader not available.");
            material = new Material(shader) { name = name, enableInstancing = true };
            AssetDatabase.CreateAsset(material, path);
        }
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Palette MakePalette(OfficeV032StyleSettings settings)
    {
        return new Palette
        {
            Accent = Mat("S_Accent", settings.accent, 0.44f),
            Navy = Mat("S_Navy", settings.navy, 0.26f),
            Wood = Mat("S_Wood", settings.warmWood, 0.32f),
            Wall = Mat("S_Wall", settings.wallDetail, 0.38f),
            Leaf = Mat("S_Leaf", settings.plantLeaf, 0.25f),
            Glass = Mat("S_FauxGlass", new Color(.41f, .69f, .79f), 0.75f),
            Light = Mat("S_Light", new Color(1f, .89f, .67f), 0.45f),
            White = Mat("S_White", new Color(.96f, .97f, .96f), 0.38f),
            Pot = Mat("S_Pot", new Color(.41f, .45f, .47f), 0.22f),
            Metal = Mat("S_Metal", new Color(.24f, .32f, .38f), 0.54f)
        };
    }

    private static void BuildDecoration(Scene scene)
    {
        if (!scene.IsValid() || scene.path != StyledScene)
            throw new InvalidOperationException("Refusing to edit a scene other than " + StyledScene);

        OfficeV032StyleSettings settings = LoadSettings();
        Palette palette = MakePalette(settings);
        CreatePrefabsIfNeeded(palette);

        foreach (GameObject go in scene.GetRootGameObjects())
        {
            if (go.name == DecorRootName) { UnityEngine.Object.DestroyImmediate(go); break; }
        }
        GameObject generated = new GameObject(DecorRootName);
        var root = generated.transform;
        root.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

        if (settings.showFloorAccents) AddFloorDetails(root, palette);
        if (settings.showWindowPanels) AddFauxWindows(root, palette);
        if (settings.showReception) AddReception(root, palette);
        if (settings.showPlants) AddPlants(root);
        if (settings.showWallSigns) AddSignage(root, palette);
        if (settings.showCeilingLights) AddLighting(root, palette, settings);

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = generated;
        EditorGUIUtility.PingObject(generated);
    }

    private static void AddFloorDetails(Transform root, Palette p)
    {
        Transform group = Group(root, "01 - Floor accents (no collision)");
        // Deliberately thin, no collision, and below walking height.
        for (int i = -3; i <= 3; i++)
        {
            Block("Floor seam X " + i, group, new Vector3(i * 2.4f, 0.004f, 0),
                new Vector3(.018f, .008f, 13.45f), p.Wall, false);
        }
        for (int i = -2; i <= 2; i++)
        {
            Block("Floor seam Z " + i, group, new Vector3(0, .004f, i * 2.5f),
                new Vector3(17.45f, .008f, .018f), p.Wall, false);
        }
        Block("Reception runner", group, new Vector3(3.7f, .013f, -4.65f),
            new Vector3(4.0f, .017f, 1.4f), p.Navy, false);
        Block("Runner stripe", group, new Vector3(3.7f, .025f, -4.65f),
            new Vector3(3.7f, .01f, .045f), p.Accent, false);
    }

    private static void AddFauxWindows(Transform root, Palette p)
    {
        Transform group = Group(root, "02 - Wall panels and faux windows");
        // Wall inner faces are at z=+/-6.9. All panels live inside the room.
        for (int i = 0; i < 3; i++)
        {
            float x = -6.0f + i * 2.7f;
            Block("Rear frame " + i, group, new Vector3(x, 1.88f, 6.79f), new Vector3(2.25f, 1.28f, .11f), p.Metal, false);
            Block("Rear blue window " + i, group, new Vector3(x, 1.88f, 6.71f), new Vector3(2.10f, 1.11f, .028f), p.Glass, false);
            Block("Rear mullion " + i, group, new Vector3(x, 1.88f, 6.67f), new Vector3(.045f, 1.15f, .03f), p.White, false);
        }
        for (int i = 0; i < 2; i++)
        {
            float x = 3f + 2.9f * i;
            Block("Front frame " + i, group, new Vector3(x, 1.85f, -6.78f), new Vector3(2.25f, 1.28f, .11f), p.Metal, false);
            Block("Front blue window " + i, group, new Vector3(x, 1.85f, -6.69f), new Vector3(2.10f, 1.11f, .028f), p.Glass, false);
        }
        Block("Accent stripe back", group, new Vector3(-4f, .33f, 6.71f), new Vector3(7.0f, .16f, .07f), p.Accent, false);
        // 'Faux' windows are deliberately opaque and do not change external lighting.
    }

    private static void AddReception(Transform root, Palette p)
    {
        Transform group = Group(root, "03 - Reception and storage");
        PutPrefab("ReceptionDesk", group, new Vector3(5.3f, 0f, -4.2f), Quaternion.identity);
        PutPrefab("Sideboard", group, new Vector3(8.2f, 0f, -1.5f), Quaternion.Euler(0, 90f, 0));
        Block("Reception backdrop", group, new Vector3(5.3f, 1.75f, -6.68f), new Vector3(3.2f, 1.3f, .08f), p.Wall, false);
        Block("Reception header", group, new Vector3(5.3f, 2.35f, -6.58f), new Vector3(3.0f, .16f, .09f), p.Accent, false);
    }

    private static void AddPlants(Transform root)
    {
        Transform group = Group(root, "04 - Plants");
        PutPrefab("Planter", group, new Vector3(-8.0f, 0f, .10f), Quaternion.identity);
        PutPrefab("Planter", group, new Vector3(8.0f, 0f, 3.45f), Quaternion.identity);
        PutPrefab("Planter", group, new Vector3(.95f, 0f, 5.65f), Quaternion.identity);
    }

    private static void AddSignage(Transform root, Palette p)
    {
        Transform group = Group(root, "05 - Signage");
        Block("Wayfinding sign left", group, new Vector3(-5.5f, 2.72f, -6.68f), new Vector3(4.3f, .29f, .08f), p.Navy, false);
        Block("Wayfinding sign right", group, new Vector3(4.2f, 2.72f, 6.65f), new Vector3(3.2f, .28f, .08f), p.Navy, false);
        // TextMesh is optional decoration: the app remains usable if fonts differ.
        AddText(group, "WORKSTATIONS", new Vector3(-5.5f, 2.68f, -6.57f), Quaternion.identity);
        AddText(group, "MEETING", new Vector3(4.2f, 2.68f, 6.56f), Quaternion.Euler(0f, 180f, 0f));
    }

    private static void AddLighting(Transform root, Palette p, OfficeV032StyleSettings s)
    {
        Transform group = Group(root, "06 - Lighting (low cost)");
        Vector3[] positions = { new Vector3(-5f, 2.77f, -2f), new Vector3(-5f, 2.77f, 3f),
                                new Vector3(4.4f, 2.77f, -3.5f), new Vector3(4.4f, 2.77f, 2.5f) };
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject fixture = PutPrefab("CeilingLight", group, positions[i], Quaternion.identity);
            var lightObject = new GameObject("Soft warm point light");
            lightObject.transform.SetParent(fixture.transform, false);
            lightObject.transform.localPosition = new Vector3(0f, -.19f, 0f);
            Light point = lightObject.AddComponent<Light>();
            point.type = LightType.Point;
            point.color = new Color(1f, .92f, .80f);
            point.range = 6.0f;
            point.intensity = 1.35f;
            point.shadows = s.decorativePointLightShadows ? LightShadows.Soft : LightShadows.None;
        }
    }

    private static Transform Group(Transform root, string name)
    {
        var node = new GameObject(name).transform;
        node.SetParent(root, false);
        return node;
    }

    private static GameObject PutPrefab(string name, Transform parent, Vector3 pos, Quaternion rotation)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/" + name + ".prefab");
        if (prefab == null) throw new InvalidOperationException("Missing generated prefab: " + name);
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = pos;
        instance.transform.localRotation = rotation;
        return instance;
    }

    private static GameObject Block(string name, Transform parent, Vector3 localPos, Vector3 size,
                                    Material material, bool collision)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = obj.GetComponent<Collider>();
        if (!collision && collider != null) UnityEngine.Object.DestroyImmediate(collider);
        return obj;
    }

    private static void AddText(Transform parent, string value, Vector3 pos, Quaternion rotation)
    {
        GameObject go = new GameObject("Label - " + value);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = rotation;
        var label = go.AddComponent<TextMesh>();
        label.text = value;
        label.fontSize = 45;
        label.characterSize = .021f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = Color.white;
    }

    private static void CreatePrefabsIfNeeded(Palette p)
    {
        MakePrefab("ReceptionDesk", t =>
        {
            Block("Counter", t, new Vector3(0, .65f, 0), new Vector3(2.8f, 1.3f, .72f), p.Navy, true);
            Block("Counter top", t, new Vector3(0, 1.33f, 0), new Vector3(2.98f, .10f, .84f), p.Wood, true);
            Block("Front accent", t, new Vector3(0, .72f, -.41f), new Vector3(2.45f, .16f, .045f), p.Accent, false);
            Block("Monitor", t, new Vector3(-.6f, 1.55f, .10f), new Vector3(.58f, .37f, .055f), p.Metal, false);
        });
        MakePrefab("Sideboard", t =>
        {
            Block("Cabinet", t, new Vector3(0, .58f, 0), new Vector3(1.8f, 1.16f, .42f), p.Wood, true);
            Block("Top", t, new Vector3(0, 1.20f, 0), new Vector3(1.94f, .08f, .49f), p.Metal, false);
            Block("Door accent", t, new Vector3(0, .62f, -.22f), new Vector3(.035f, .86f, .023f), p.White, false);
        });
        MakePrefab("Planter", t =>
        {
            Primitive("Pot", t, PrimitiveType.Cylinder, new Vector3(0, .32f, 0), new Vector3(.38f, .32f, .38f), p.Pot, true);
            Block("Stem", t, new Vector3(0, .95f, 0), new Vector3(.09f, .85f, .09f), p.Wood, false);
            Primitive("Foliage lower", t, PrimitiveType.Sphere, new Vector3(0, 1.48f, 0), new Vector3(.86f, .75f, .78f), p.Leaf, false);
            Primitive("Foliage upper", t, PrimitiveType.Sphere, new Vector3(.15f, 1.87f, 0), new Vector3(.60f, .68f, .61f), p.Leaf, false);
        });
        MakePrefab("CeilingLight", t =>
        {
            Block("Fixture housing", t, new Vector3(0, 0, 0), new Vector3(1.5f, .13f, .52f), p.Metal, false);
            Block("Diffuser", t, new Vector3(0, -.08f, 0), new Vector3(1.34f, .045f, .42f), p.Light, false);
        });
    }

    private static GameObject Primitive(string name, Transform parent, PrimitiveType primitive,
                                       Vector3 localPos, Vector3 size, Material material, bool collision)
    {
        GameObject go = GameObject.CreatePrimitive(primitive);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = size;
        var renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        var collider = go.GetComponent<Collider>();
        if (!collision && collider != null) UnityEngine.Object.DestroyImmediate(collider);
        return go;
    }

    private static void MakePrefab(string name, Action<Transform> build)
    {
        string path = PrefabFolder + "/" + name + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return; // preserve edits to existing prefabs
        var temp = new GameObject(name);
        try
        {
            build(temp.transform);
            bool ok;
            PrefabUtility.SaveAsPrefabAsset(temp, path, out ok);
            if (!ok) throw new InvalidOperationException("Could not generate prefab: " + path);
        }
        finally { UnityEngine.Object.DestroyImmediate(temp); }
    }
}
