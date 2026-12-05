using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// v0.3-4: リッチなオフィス造形をエディター時に生成するツール。
/// 既存のOfficeOnlineStyled.unity、オンライン処理、Prefab、Cloud設定は変更しません。
/// 新しいOfficeOnlinePolished.unity内でのみ、元の家具を非表示にして置き換えます。
/// </summary>
public static class OfficeV034PolishInstaller
{
    private const string Base = "Assets/VirtualOffice";
    private const string SourceScene = Base + "/Scenes/Archive/OfficeOnlineStyled.unity";
    private const string TargetScene = Base + "/Scenes/Archive/OfficeOnlinePolished.unity";
    private const string RootFolder = Base + "/Polished";
    private const string GeneratedFolder = RootFolder + "/Generated";
    private const string MaterialFolder = GeneratedFolder + "/Materials";
    private const string TextureFolder = GeneratedFolder + "/Textures";
    private const string PrefabFolder = GeneratedFolder + "/Prefabs";
    private const string SettingsPath = GeneratedFolder + "/OfficeV034VisualSettings.asset";
    private const string GeneratedRoot = "07 - Polished Office v0.3-4 [GENERATED]";
    private const string StarterRoot = "Virtual Office - edit objects here";
    private const string OldStyleRoot = "06 - Styled Decor v0.3-2 [GENERATED]";

    private sealed class Palette
    {
        public Material Wall, Oak, Floor, Graphite, Teal, Upholstery, Carpet, Leaf;
        public Material White, Glass, Chrome, WarmLight, Screen, Ceramic, PaleOak, AccentLight;
    }

    [MenuItem("Tools/Virtual Office/v0.3-4/1 - Create POLISHED copy (safe)")]
    public static void CreateCopy()
    {
        if (!Ready()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScene) == null)
        {
            EditorUtility.DisplayDialog("v0.3-2 scene missing", "OfficeOnlineStyled.unity が見つかりません。v0.3-2 を先に作成してください。", "OK");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene) != null)
        {
            EditorUtility.DisplayDialog("Already exists", "OfficeOnlinePolished.unity は既に存在します。再生成はメニュー2を使用してください。", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!EditorUtility.DisplayDialog("Create polished COPY?",
            "OfficeOnlineStyled.unityを新しいOfficeOnlinePolished.unityにコピーします。元Sceneは一切書き換えません。", "Create", "Cancel")) return;

        EnsureFolders();
        if (!AssetDatabase.CopyAsset(SourceScene, TargetScene))
        {
            Debug.LogError("v0.3-4: シーンのコピーに失敗しました。");
            return;
        }
        AssetDatabase.Refresh();
        BuildTargetScene();
    }

    [MenuItem("Tools/Virtual Office/v0.3-4/2 - Rebuild POLISHED decor ONLY")]
    public static void Rebuild()
    {
        if (!Ready()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene) == null)
        {
            EditorUtility.DisplayDialog("Polished scene missing", "先にメニュー1でOfficeOnlinePolished.unityを作成してください。", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!EditorUtility.DisplayDialog("Rebuild generated scene content?",
            "OfficeOnlinePolished.unity の「" + GeneratedRoot + "」以下だけを再生成します。\n" +
            "その階層に手動で追加したものは削除されます。ログインUIとNetworkManagerは変更しません。", "Rebuild", "Cancel")) return;
        EnsureFolders();
        BuildTargetScene();
    }

    [MenuItem("Tools/Virtual Office/v0.3-4/3 - Open verified v0.3-2 scene")]
    public static void OpenPrevious()
    {
        if (!Ready() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScene) != null)
            EditorSceneManager.OpenScene(SourceScene, OpenSceneMode.Single);
    }

    private static bool Ready()
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode) return true;
        Debug.LogWarning("v0.3-4: Playを停止してから実行してください。");
        return false;
    }

    private static void BuildTargetScene()
    {
        try
        {
            Scene scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
            if (!scene.IsValid() || scene.path != TargetScene)
                throw new InvalidOperationException("Safety guard: unexpected target scene.");

            var legacy = FindTopRoot(scene, StarterRoot);
            if (legacy == null)
                throw new InvalidOperationException("Starter office root not found; original online scene layout differs from the starter kit.");

            var settings = LoadSettings();
            var p = MakePalette(settings);
            EnsurePrefabs(p, settings);

            // Only changes the COPIED scene. Never edits source scenes or source material assets.
            DisableOriginalFurniture(legacy.transform);
            var priorOverlay = FindTopRoot(scene, OldStyleRoot);
            if (priorOverlay != null) priorOverlay.SetActive(false);
            RestyleBuilding(legacy.transform, p);
            TuneLighting(legacy.transform);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.76f, 0.79f, 0.80f, 1f);

            var existing = FindTopRoot(scene, GeneratedRoot);
            if (existing != null) UnityEngine.Object.DestroyImmediate(existing);
            var generated = new GameObject(GeneratedRoot);
            BuildOffice(generated.transform, p, settings);

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new IOException("Could not save: " + TargetScene);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = generated;
            EditorGUIUtility.PingObject(generated);
            Debug.Log("v0.3-4: OfficeOnlinePolished.unity を更新しました。Sourceシーンは変更していません。");
        }
        catch (Exception ex)
        {
            Debug.LogError("v0.3-4 setup failed: " + ex);
            EditorUtility.DisplayDialog("Polish generation failed", ex.Message + "\nConsoleを確認してください。元Sceneは保持されています。", "OK");
        }
    }

    private static GameObject FindTopRoot(Scene scene, string name)
    {
        foreach (var go in scene.GetRootGameObjects()) if (go.name == name) return go;
        return null;
    }

    private static void DisableOriginalFurniture(Transform parent)
    {
        // In the new scene ONLY: old basic cuboid furnishings and their colliders are disabled.
        string[] names = { "01 - Work Desks", "02 - Meeting Area", "03 - Lounge and Plants" };
        foreach (var name in names)
        {
            var group = parent.Find(name);
            if (group != null) group.gameObject.SetActive(false);
            else Debug.LogWarning("v0.3-4: Expected furnishing group not found: " + name);
        }
    }

    private static void RestyleBuilding(Transform parent, Palette p)
    {
        SetOriginalMaterial(parent, "Floor", p.Floor);
        SetOriginalMaterial(parent, "Back Wall", p.Wall);
        SetOriginalMaterial(parent, "Front Wall", p.Wall);
        SetOriginalMaterial(parent, "Left Wall", p.Wall);
        SetOriginalMaterial(parent, "Right Wall", p.Wall);
    }

    private static void SetOriginalMaterial(Transform parent, string name, Material material)
    {
        var child = parent.Find(name);
        if (child == null) { Debug.LogWarning("v0.3-4: missing surface " + name); return; }
        var renderer = child.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        // The source wall/floor colliders are intentionally preserved.
    }

    private static void TuneLighting(Transform parent)
    {
        var group = parent.Find("04 - Lighting");
        if (group == null) return;
        var sun = group.GetComponentInChildren<Light>(true);
        if (sun == null) return;
        sun.color = new Color(1f, 0.96f, 0.89f);
        sun.intensity = 0.95f;
        sun.shadows = LightShadows.Soft;
    }

    private static void EnsureFolders()
    {
        EnsureFolder(Base, "Polished");
        EnsureFolder(RootFolder, "Generated");
        EnsureFolder(GeneratedFolder, "Materials");
        EnsureFolder(GeneratedFolder, "Textures");
        EnsureFolder(GeneratedFolder, "Prefabs");
    }

    private static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
            AssetDatabase.CreateFolder(parent, child);
    }

    private static OfficeV034VisualSettings LoadSettings()
    {
        var settings = AssetDatabase.LoadAssetAtPath<OfficeV034VisualSettings>(SettingsPath);
        if (settings != null) return settings;
        settings = ScriptableObject.CreateInstance<OfficeV034VisualSettings>();
        AssetDatabase.CreateAsset(settings, SettingsPath);
        return settings;
    }

    private static Palette MakePalette(OfficeV034VisualSettings s)
    {
        Texture2D wood = GetProceduralTexture("OakGrain", true);
        Texture2D carpet = GetProceduralTexture("CarpetFiber", false);
        return new Palette
        {
            Floor = GetMaterial("P_FloorOak", s.oak, 0.32f, wood, new Vector2(7, 5)),
            Oak = GetMaterial("P_OakFurniture", s.oak, 0.38f, wood, new Vector2(1.5f, 1.5f)),
            PaleOak = GetMaterial("P_PaleOak", Color.Lerp(s.oak, Color.white, 0.27f), 0.28f, wood),
            Wall = GetMaterial("P_WarmWhite", s.warmWhite, 0.21f),
            White = GetMaterial("P_CeramicWhite", new Color(.97f, .975f, .96f), 0.52f),
            Graphite = GetMaterial("P_Graphite", s.graphite, 0.48f),
            Teal = GetMaterial("P_Teal", s.accentTeal, 0.47f),
            Upholstery = GetMaterial("P_Upholstery", s.upholstery, 0.17f),
            Carpet = GetMaterial("P_Carpet", new Color(.75f, .79f, .77f), 0.10f, carpet, new Vector2(2f, 2f)),
            Leaf = GetMaterial("P_Leaves", s.foliage, 0.19f),
            Glass = GetMaterial("P_Glass", new Color(.57f, .80f, .83f, .26f), 0.84f, null, Vector2.one, true),
            Chrome = GetMaterial("P_Chrome", new Color(.54f, .60f, .63f), 0.77f),
            Ceramic = GetMaterial("P_Ceramic", new Color(.84f, .88f, .86f), 0.27f),
            Screen = GetMaterial("P_Screen", new Color(.10f, .19f, .23f), 0.35f),
            WarmLight = GetMaterial("P_WarmLight", new Color(1.0f, .88f, .69f), 0.3f),
            AccentLight = GetMaterial("P_AccentGlow", new Color(.28f, .77f, .75f), 0.33f)
        };
    }

    private static Material GetMaterial(string name, Color color, float smoothness, Texture texture = null,
                                         Vector2 tiling = default(Vector2), bool transparent = false)
    {
        string path = MaterialFolder + "/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader == null) throw new InvalidOperationException("URP Lit or Standard shader is required.");
            m = new Material(shader) { name = name, enableInstancing = true };
            AssetDatabase.CreateAsset(m, path);
        }
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
        if (texture != null)
        {
            if (m.HasProperty("_BaseMap"))
            {
                m.SetTexture("_BaseMap", texture);
                m.SetTextureScale("_BaseMap", tiling == Vector2.zero ? Vector2.one : tiling);
            }
            if (m.HasProperty("_MainTex"))
            {
                m.SetTexture("_MainTex", texture);
                m.SetTextureScale("_MainTex", tiling == Vector2.zero ? Vector2.one : tiling);
            }
        }
        if ((name == "P_WarmLight" || name == "P_AccentGlow") && m.HasProperty("_EmissionColor"))
        {
            m.SetColor("_EmissionColor", name == "P_WarmLight" ? new Color(.31f, .23f, .13f) : new Color(.06f, .22f, .19f));
            m.EnableKeyword("_EMISSION");
        }
        if (transparent && m.shader.name.StartsWith("Universal Render Pipeline/", StringComparison.Ordinal))
        {
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    private static Texture2D GetProceduralTexture(string name, bool wood)
    {
        string assetPath = TextureFolder + "/" + name + ".png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        if (existing != null) return existing;
        const int N = 256;
        var tex = new Texture2D(N, N, TextureFormat.RGBA32, false);
        var pixels = new Color[N * N];
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
        {
            float grain = Mathf.PerlinNoise(x * 0.012f + 2.7f, y * 0.11f + 17.1f);
            float fine = Mathf.PerlinNoise(x * 0.14f + 38.9f, y * 0.28f + 5.2f);
            float value;
            if (wood)
            {
                // Procedural wood grain + staggered plank seams; no external images.
                float seam = (y % 64 < 2) ? 0.70f : 1f;
                float ring = Mathf.Sin(y * 0.23f + grain * 12f) * 0.035f;
                value = (0.91f + (grain - 0.5f) * 0.14f + ring + (fine - .5f) * .025f) * seam;
            }
            else
            {
                value = 0.88f + (grain - .5f) * .12f + (fine - .5f) * .16f;
            }
            pixels[y * N + x] = new Color(value, value, value, 1f);
        }
        tex.SetPixels(pixels);
        tex.Apply();
        string abs = Path.Combine(Application.dataPath, "VirtualOffice/Polished/Generated/Textures/" + name + ".png");
        Directory.CreateDirectory(Path.GetDirectoryName(abs));
        File.WriteAllBytes(abs, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Trilinear;
            importer.mipmapEnabled = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        var loaded = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        if (loaded == null) throw new IOException("Could not import generated texture: " + assetPath);
        return loaded;
    }

    private static Transform Group(Transform parent, string name)
    {
        Transform t = new GameObject(name).transform;
        t.SetParent(parent, false);
        return t;
    }

    private static GameObject Shape(string name, Transform parent, PrimitiveType type, Vector3 p, Vector3 scale,
                                     Material material, bool collide = false, Vector3? rotation = null)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = p;
        go.transform.localScale = scale;
        if (rotation.HasValue) go.transform.localEulerAngles = rotation.Value;
        var r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = material;
        if (!collide)
        {
            var col = go.GetComponent<Collider>();
            if (col != null) UnityEngine.Object.DestroyImmediate(col);
        }
        return go;
    }

    private static GameObject Box(string n, Transform t, Vector3 p, Vector3 s, Material m, bool collider = false)
        => Shape(n, t, PrimitiveType.Cube, p, s, m, collider);

    private static GameObject Cyl(string n, Transform t, Vector3 p, Vector3 s, Material m, bool collider = false)
        => Shape(n, t, PrimitiveType.Cylinder, p, s, m, collider);

    private static GameObject Sphere(string n, Transform t, Vector3 p, Vector3 s, Material m)
        => Shape(n, t, PrimitiveType.Sphere, p, s, m);

    private static void Label(Transform parent, string text, Vector3 pos, Vector3 rot, float size, Color color)
    {
        var go = new GameObject("Text - " + text);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localEulerAngles = rot;
        var mesh = go.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.fontSize = 64;
        mesh.characterSize = size;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;
    }

    private static void EnsurePrefabs(Palette p, OfficeV034VisualSettings s)
    {
        Prefab("WorkDesk", t => MakeWorkDesk(t, p));
        Prefab("OfficeChair", t => MakeOfficeChair(t, p));
        Prefab("MeetingTable", t => MakeMeetingTable(t, p));
        Prefab("GuestChair", t => MakeGuestChair(t, p));
        Prefab("LoungeSofa", t => MakeLoungeSofa(t, p));
        Prefab("CoffeeTable", t => MakeCoffeeTable(t, p));
        Prefab("ReceptionCounter", t => MakeReceptionCounter(t, p));
        Prefab("TallPlanter", t => MakePlanter(t, p));
    }

    private static void Prefab(string name, Action<Transform> build)
    {
        string path = PrefabFolder + "/" + name + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return; // preserve attendee edits
        GameObject temp = new GameObject(name);
        try
        {
            build(temp.transform);
            bool success;
            PrefabUtility.SaveAsPrefabAsset(temp, path, out success);
            if (!success) throw new IOException("Failed to save prefab: " + path);
        }
        finally { UnityEngine.Object.DestroyImmediate(temp); }
    }

    private static GameObject Instance(string name, Transform root, Vector3 pos, float angle = 0f)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/" + name + ".prefab");
        if (prefab == null) throw new IOException("Missing generated prefab " + name);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.SetParent(root, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
        return go;
    }

    private static void MakeWorkDesk(Transform t, Palette p)
    {
        Box("Oak desktop", t, new Vector3(0, .75f, 0), new Vector3(2.15f, .09f, 1.05f), p.Oak, true);
        Box("Thin desktop under-trim", t, new Vector3(0, .686f, 0), new Vector3(2.06f, .035f, 1.0f), p.Graphite);
        foreach (float x in new[] { -.93f, .93f })
        foreach (float z in new[] { -.43f, .43f })
            Box("Slim steel leg", t, new Vector3(x, .345f, z), new Vector3(.08f, .69f, .08f), p.Chrome, true);
        Box("Cable tray", t, new Vector3(0f, .61f, .31f), new Vector3(1.36f, .10f, .18f), p.Graphite);
        Box("Screen bezel", t, new Vector3(0, 1.12f, .26f), new Vector3(.79f, .48f, .07f), p.Graphite);
        Box("Screen display", t, new Vector3(0, 1.12f, .214f), new Vector3(.72f, .40f, .01f), p.Screen);
        Box("Screen stand", t, new Vector3(0, .86f, .30f), new Vector3(.08f, .18f, .08f), p.Chrome);
        Box("Keyboard", t, new Vector3(-.18f, .815f, -.25f), new Vector3(.66f, .025f, .20f), p.White);
        Sphere("Mouse", t, new Vector3(.36f, .805f, -.24f), new Vector3(.11f, .04f, .15f), p.Graphite);
        Box("Notebook", t, new Vector3(-.77f, .805f, -.24f), new Vector3(.26f, .018f, .32f), p.Teal);
        Cyl("Coffee cup", t, new Vector3(.77f, .84f, -.27f), new Vector3(.10f, .07f, .10f), p.White);
    }

    private static void MakeOfficeChair(Transform t, Palette p)
    {
        Box("Soft seat", t, new Vector3(0, .45f, 0), new Vector3(.68f, .16f, .61f), p.Upholstery, true);
        Box("Curved back silhouette", t, new Vector3(0, .86f, .27f), new Vector3(.70f, .72f, .13f), p.Upholstery, true);
        Box("Back face accent", t, new Vector3(0, .84f, .345f), new Vector3(.59f, .56f, .025f), p.Graphite);
        Box("Pedestal", t, new Vector3(0, .22f, 0), new Vector3(.10f, .39f, .10f), p.Chrome);
        foreach (float deg in new[] { 0f, 72f, 144f, 216f, 288f })
        {
            float rad = deg * Mathf.Deg2Rad;
            Box("Wheel spoke", t, new Vector3(Mathf.Cos(rad) * .22f, .085f, Mathf.Sin(rad) * .22f),
                new Vector3(.36f, .045f, .07f), p.Graphite).transform.localEulerAngles = new Vector3(0, -deg, 0);
        }
    }

    private static void MakeMeetingTable(Transform t, Palette p)
    {
        Box("Meeting tabletop", t, new Vector3(0, .78f, 0), new Vector3(3.45f, .13f, 1.42f), p.PaleOak, true);
        Box("Graphite apron", t, new Vector3(0, .69f, 0), new Vector3(3.22f, .045f, 1.22f), p.Graphite);
        foreach (float x in new[] { -1.18f, 1.18f })
        {
            Box("Pedestal", t, new Vector3(x, .38f, 0), new Vector3(.19f, .73f, .55f), p.Chrome, true);
            Box("Pedestal foot", t, new Vector3(x, .07f, 0), new Vector3(.88f, .10f, .65f), p.Graphite);
        }
        Box("Cable grommet", t, new Vector3(0, .852f, 0), new Vector3(.38f, .012f, .12f), p.Graphite);
    }

    private static void MakeGuestChair(Transform t, Palette p)
    {
        Box("Seat", t, new Vector3(0, .43f, 0), new Vector3(.60f, .14f, .57f), p.Upholstery, true);
        Box("Back", t, new Vector3(0, .83f, .25f), new Vector3(.60f, .70f, .11f), p.Upholstery, true);
        foreach (float x in new[] { -.24f, .24f })
        foreach (float z in new[] { -.19f, .19f })
            Box("Sled leg", t, new Vector3(x, .21f, z), new Vector3(.05f, .42f, .05f), p.Graphite);
    }

    private static void MakeLoungeSofa(Transform t, Palette p)
    {
        Box("Low sofa base", t, new Vector3(0, .32f, 0), new Vector3(2.90f, .45f, .92f), p.Graphite, true);
        foreach (float x in new[] { -.92f, 0f, .92f })
            Box("Upholstered cushion", t, new Vector3(x, .59f, -.07f), new Vector3(.87f, .20f, .78f), p.Upholstery, true);
        Box("Sofa back", t, new Vector3(0, .90f, .41f), new Vector3(2.85f, .85f, .16f), p.Upholstery, true);
        foreach (float x in new[] { -1.36f, 1.36f })
            Box("Side arm", t, new Vector3(x, .64f, 0), new Vector3(.16f, .57f, .99f), p.Graphite, true);
        foreach (float x in new[] { -1.10f, 1.10f })
            Box("Metal foot", t, new Vector3(x, .08f, 0f), new Vector3(.10f, .16f, .09f), p.Chrome);
    }

    private static void MakeCoffeeTable(Transform t, Palette p)
    {
        Cyl("Round top", t, new Vector3(0, .42f, 0), new Vector3(.86f, .055f, .86f), p.Oak, true);
        Cyl("Center column", t, new Vector3(0, .23f, 0), new Vector3(.11f, .19f, .11f), p.Chrome);
        Cyl("Base", t, new Vector3(0, .045f, 0), new Vector3(.40f, .045f, .40f), p.Graphite);
    }

    private static void MakeReceptionCounter(Transform t, Palette p)
    {
        Box("Counter main body", t, new Vector3(0, .62f, 0), new Vector3(2.8f, 1.24f, .72f), p.Graphite, true);
        Box("Counter wood top", t, new Vector3(0, 1.27f, 0), new Vector3(3.0f, .10f, .86f), p.PaleOak, true);
        for (int i = -5; i <= 5; i++)
            Box("Vertical timber slat", t, new Vector3(i * .23f, .58f, -.38f), new Vector3(.11f, .9f, .045f), p.Oak);
        Box("Brand line", t, new Vector3(0, .24f, -.412f), new Vector3(2.63f, .055f, .025f), p.Teal);
        Box("Reception tablet", t, new Vector3(-.5f, 1.47f, .17f), new Vector3(.43f, .34f, .04f), p.Screen);
    }

    private static void MakePlanter(Transform t, Palette p)
    {
        Cyl("Matte pot", t, new Vector3(0, .36f, 0), new Vector3(.39f, .36f, .39f), p.Ceramic, true);
        Cyl("Dark topsoil", t, new Vector3(0, .735f, 0), new Vector3(.34f, .012f, .34f), p.Graphite);
        Cyl("Trunk", t, new Vector3(0, 1.09f, 0), new Vector3(.055f, .34f, .055f), p.Oak);
        Sphere("Leaf group A", t, new Vector3(-.20f, 1.62f, -.07f), new Vector3(.59f, .69f, .51f), p.Leaf);
        Sphere("Leaf group B", t, new Vector3(.23f, 1.77f, .08f), new Vector3(.60f, .64f, .59f), p.Leaf);
        Sphere("Leaf group C", t, new Vector3(.03f, 1.99f, -.11f), new Vector3(.48f, .54f, .48f), p.Leaf);
    }

    private static void BuildOffice(Transform root, Palette p, OfficeV034VisualSettings s)
    {
        BuildArchitecture(Group(root, "01 - Architecture & zoning"), p, s);
        BuildWorkstations(Group(root, "02 - Workstations"), p, s);
        BuildMeeting(Group(root, "03 - Glass meeting suite"), p, s);
        BuildLounge(Group(root, "04 - Lounge"), p);
        BuildReception(Group(root, "05 - Reception"), p);
        if (s.showPlants) BuildPlants(Group(root, "06 - Greenery"));
        if (s.showFeatureWalls || s.showWayfinding)
            BuildSigns(Group(root, "07 - Branding & wayfinding"), p, s);
        if (s.showCeilingFixtures) BuildCeiling(Group(root, "08 - Lighting fixtures"), p, s);
    }

    private static void BuildArchitecture(Transform t, Palette p, OfficeV034VisualSettings s)
    {
        // Slight height offset prevents Z-fighting with the original 0m floor; all rugs are non-colliding.
        Box("Central corridor inlay", t, new Vector3(.02f, .006f, 0), new Vector3(1.72f, .012f, 12.2f), p.PaleOak);
        Box("Workstation zone border", t, new Vector3(-4.4f, .008f, .20f), new Vector3(7.65f, .012f, 8.3f), p.Floor);
        Box("Meeting carpet", t, new Vector3(4.30f, .016f, 2.0f), new Vector3(7.25f, .020f, 5.85f), p.Carpet);
        Box("Lounge rug", t, new Vector3(-5.55f, .023f, 4.92f), new Vector3(5.3f, .025f, 3.2f), p.Carpet);
        Box("Reception inlay", t, new Vector3(5.4f, .021f, -4.45f), new Vector3(5.8f, .028f, 3.15f), p.PaleOak);
        // Wall baseboards and dark vertical rhythm; never modify original collision wall geometry.
        foreach (float z in new[] { -6.85f, 6.85f })
            Box("Wall skirting", t, new Vector3(0, .12f, z), new Vector3(17.4f, .19f, .045f), p.Graphite);
        foreach (float x in new[] { -8.85f, 8.85f })
            Box("Side wall skirting", t, new Vector3(x, .12f, 0), new Vector3(.045f, .19f, 13.2f), p.Graphite);
        if (s.showFeatureWalls)
        {
            // Faux windows = styled blue panels, NOT holes in the building envelope.
            for (int i = 0; i < 3; i++)
            {
                float x = -6.25f + i * 2.30f;
                Box("Rear window surround", t, new Vector3(x, 1.77f, 6.80f), new Vector3(2.06f, 1.64f, .10f), p.Graphite);
                Box("Rear blue panel", t, new Vector3(x, 1.77f, 6.71f), new Vector3(1.90f, 1.47f, .027f), p.Glass);
                Box("Window vertical mullion", t, new Vector3(x, 1.77f, 6.64f), new Vector3(.035f, 1.47f, .02f), p.White);
            }
            for (int i = 0; i < 2; i++)
            {
                float z = -1.6f + i * 3.3f;
                Box("Left wall canvas frame", t, new Vector3(-8.78f, 1.72f, z), new Vector3(.06f, 1.65f, 2.35f), p.Graphite);
                Box("Left abstract painting", t, new Vector3(-8.70f, 1.72f, z), new Vector3(.025f, 1.43f, 2.11f), i == 0 ? p.Teal : p.PaleOak);
            }
        }
    }

    private static void BuildWorkstations(Transform t, Palette p, OfficeV034VisualSettings s)
    {
        Vector3[] desks =
        {
            new Vector3(-6.1f, 0, -2.0f), new Vector3(-2.75f, 0, -2.0f),
            new Vector3(-6.1f, 0, 2.0f), new Vector3(-2.75f, 0, 2.0f)
        };
        foreach (var pos in desks)
        {
            var desk = Instance("WorkDesk", t, pos);
            if (!s.showDeskAccessories)
            {
                foreach (var accessory in new[] { "Mouse", "Notebook", "Coffee cup" })
                {
                    var child = desk.transform.Find(accessory);
                    if (child != null) child.gameObject.SetActive(false);
                }
            }
            Instance("OfficeChair", t, pos + new Vector3(0, 0, -1.12f));
        }
        Box("Acoustic divider", t, new Vector3(-4.44f, 1.10f, 0), new Vector3(6.9f, .34f, .07f), p.Upholstery);
        Box("Printer cabinet", t, new Vector3(-7.96f, .52f, -4.47f), new Vector3(.72f, 1.04f, 1.32f), p.PaleOak, true);
        Box("Printer", t, new Vector3(-7.96f, 1.12f, -4.47f), new Vector3(.54f, .21f, .68f), p.Graphite);
    }

    private static void BuildMeeting(Transform t, Palette p, OfficeV034VisualSettings s)
    {
        Instance("MeetingTable", t, new Vector3(4.50f, 0, 2.03f));
        foreach (float x in new[] { 3.05f, 4.50f, 5.95f })
        {
            Instance("GuestChair", t, new Vector3(x, 0, .61f), 0f);
            Instance("GuestChair", t, new Vector3(x, 0, 3.46f), 180f);
        }
        Box("Presentation display", t, new Vector3(4.5f, 1.65f, 6.78f), new Vector3(2.62f, 1.36f, .07f), p.Graphite);
        Box("Presentation content", t, new Vector3(4.5f, 1.65f, 6.70f), new Vector3(2.44f, 1.18f, .024f), p.Screen);
        Box("Presentation accent", t, new Vector3(4.5f, 1.28f, 6.665f), new Vector3(1.70f, .085f, .017f), p.Teal);
        if (s.showGlassMeetingPartitions)
        {
            // Glass panels block walking except at the intentional doorway (z below ~0.85).
            foreach (float z in new[] { 1.90f, 4.65f })
            {
                Box("Glass left mullion", t, new Vector3(1.22f, 1.43f, z - 1.0f), new Vector3(.10f, 2.84f, .065f), p.Graphite);
                Box("Glass right mullion", t, new Vector3(1.22f, 1.43f, z + 1.0f), new Vector3(.10f, 2.84f, .065f), p.Graphite);
                Box("Glass lower rail", t, new Vector3(1.22f, .055f, z), new Vector3(.10f, .09f, 2.10f), p.Graphite);
                Box("Glass inlay", t, new Vector3(1.20f, 1.45f, z), new Vector3(.055f, 2.58f, 1.91f), p.Glass, true);
            }
            Box("Glass lintel", t, new Vector3(1.22f, 2.83f, 3.24f), new Vector3(.13f, .10f, 4.92f), p.Graphite);
            // Deliberate entrance at z < 0.85; no physical blocker there.
        }
    }

    private static void BuildLounge(Transform t, Palette p)
    {
        Instance("LoungeSofa", t, new Vector3(-5.66f, 0, 5.64f));
        Instance("CoffeeTable", t, new Vector3(-5.66f, 0, 4.15f));
        Cyl("Lounge side lamp post", t, new Vector3(-7.43f, .75f, 5.94f), new Vector3(.045f, .75f, .045f), p.Graphite);
        Cyl("Lounge lamp shade", t, new Vector3(-7.43f, 1.56f, 5.94f), new Vector3(.32f, .20f, .32f), p.WarmLight);
        Box("Bookshelf", t, new Vector3(-2.62f, 1.08f, 5.88f), new Vector3(.53f, 2.14f, 1.12f), p.PaleOak, true);
        foreach (float height in new[] { .46f, .93f, 1.40f, 1.87f })
            Box("Shelf level", t, new Vector3(-2.59f, height, 5.88f), new Vector3(.6f, .05f, 1.09f), p.Graphite);
    }

    private static void BuildReception(Transform t, Palette p)
    {
        Instance("ReceptionCounter", t, new Vector3(5.12f, 0, -4.46f));
        Box("Reception branded wall", t, new Vector3(5.12f, 1.70f, -6.79f), new Vector3(4.1f, 1.90f, .09f), p.Graphite);
        Box("Reception brand bar", t, new Vector3(5.12f, 2.37f, -6.72f), new Vector3(3.60f, .12f, .075f), p.Teal);
        Box("Reception edge strip", t, new Vector3(5.12f, .42f, -6.70f), new Vector3(3.6f, .15f, .05f), p.PaleOak);
    }

    private static void BuildPlants(Transform t)
    {
        foreach (var pos in new[]
        {
            new Vector3(-8.13f, 0, -.55f), new Vector3(-8.0f, 0, 5.7f),
            new Vector3(.22f, 0, 5.62f), new Vector3(8.13f, 0, 4.98f),
            new Vector3(8.05f, 0, -1.43f), new Vector3(1.10f, 0, -5.88f)
        }) Instance("TallPlanter", t, pos);
    }

    private static void BuildSigns(Transform t, Palette p, OfficeV034VisualSettings s)
    {
        if (s.showFeatureWalls)
        {
            Box("Lounge feature panel", t, new Vector3(-5.60f, 2.77f, 6.75f), new Vector3(3.7f, .22f, .095f), p.Graphite);
            Box("Feature line", t, new Vector3(-5.60f, 2.64f, 6.68f), new Vector3(3.3f, .025f, .035f), p.Teal);
        }
        if (!s.showWayfinding) return;
        Label(t, "VIRTUAL OFFICE", new Vector3(5.12f, 1.72f, -6.72f), Vector3.zero, .022f, Color.white);
        Label(t, "WORK", new Vector3(-5.65f, 2.70f, -6.74f), Vector3.zero, .017f, p.Graphite.color);
        Label(t, "LOUNGE", new Vector3(-5.65f, 2.75f, 6.64f), new Vector3(0, 180, 0), .014f, Color.white);
        Label(t, "MEETING", new Vector3(4.45f, 2.66f, 6.65f), new Vector3(0, 180, 0), .018f, p.Graphite.color);
    }

    private static void BuildCeiling(Transform t, Palette p, OfficeV034VisualSettings s)
    {
        // NO roof plane: v0.2's preview camera sits above the room.
        Vector3[] lights =
        {
            new Vector3(-6.0f, 2.80f, -2.0f), new Vector3(-3.0f, 2.80f, 2.0f),
            new Vector3(4.45f, 2.80f, 2.05f), new Vector3(5.12f, 2.80f, -4.46f)
        };
        foreach (var pos in lights)
        {
            Box("Pendant housing", t, pos, new Vector3(1.54f, .10f, .40f), p.Graphite);
            Box("Light diffuser", t, pos + Vector3.down * .084f, new Vector3(1.38f, .04f, .30f), p.WarmLight);
            if (!s.enableLocalLights) continue;
            GameObject lightGo = new GameObject("Warm area fill light (non-baked)");
            lightGo.transform.SetParent(t, false);
            lightGo.transform.localPosition = pos + Vector3.down * .20f;
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, .93f, .82f);
            light.intensity = s.localLightIntensity;
            light.range = 5.2f;
            light.shadows = s.localLightShadows ? LightShadows.Soft : LightShadows.None;
        }
    }
}
