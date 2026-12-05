using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// v0.3-5 建築・照明・サインの段階的導入。v0.3-4 Scene・認証・通信・Prefabは変更しない。
/// CreateCopyだけがAssetDatabase.CopyAssetを行う。各段階は新Scene内の該当生成ルートのみ再生成。
/// </summary>
public static class OfficeV035InteriorInstaller
{
    private const string BasePath = "Assets/VirtualOffice";
    private const string SourceScene = BasePath + "/Scenes/Archive/OfficeOnlinePolished.unity";
    private const string TargetScene = BasePath + "/Scenes/Archive/OfficeOnlineInterior.unity";
    private const string GeneratedDir = BasePath + "/Interior/Generated";
    private const string MaterialDir = GeneratedDir + "/Materials";
    private const string SettingsAssetPath = GeneratedDir + "/OfficeV035InteriorSettings.asset";
    private const string GeneratedRoot = "08 - Interior v0.3-5 [GENERATED]";
    private const string V034Root = "07 - Polished Office v0.3-4 [GENERATED]";
    private const string OriginalRoot = "Virtual Office - edit objects here";

    private const string ArchitectureGroup = "01 - Enclosed architecture";
    private const string LightingGroup = "02 - Ceiling lighting";
    private const string SignGroup = "03 - Wayfinding";

    private sealed class Materials
    {
        public Material ceiling, trim, accent, light, white;
    }

    [MenuItem("Tools/Virtual Office/v0.3-5/0 - Create INTERIOR copy (safe)")]
    public static void CreateCopy()
    {
        if (!AllowEdit() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScene) == null)
        {
            EditorUtility.DisplayDialog("Source scene missing", "OfficeOnlinePolished.unity が必要です。v0.3-4を確認してください。", "OK");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene) != null)
        {
            EditorUtility.DisplayDialog("Already created", "OfficeOnlineInterior.unity は存在します。上書きせず、段階メニュー1～3を利用してください。", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog("Create a new Interior scene?",
                "OfficeOnlinePolished.unityをコピーします。元Sceneや既存プレイヤーPrefab、認証/通信コードは変更しません。", "Create", "Cancel")) return;

        try
        {
            EnsureFolders();
            if (!AssetDatabase.CopyAsset(SourceScene, TargetScene))
                throw new IOException("Scene copy failed: " + TargetScene);
            EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
            Debug.Log("[v0.3-5] コピー完了。次にメニュー1→2→3を順に実行してください: " + TargetScene);
        }
        catch (Exception ex) { ReportFailure("Copy", ex); }
    }

    [MenuItem("Tools/Virtual Office/v0.3-5/1 - Build ceiling & architecture")]
    public static void BuildArchitecture()
    {
        ApplyStage(ArchitectureGroup, (parent, config, p, scene) =>
        {
            if (config.showCeiling)
            {
                // 既存壁の上端はY=3.00m。天井の下面をY=2.99mにし、壁上端と約1cm重ねる。
                Box("Solid ceiling (Scene view: use eye icon to hide)", parent,
                    new Vector3(0, 3.10f, 0), new Vector3(17.72f, .22f, 13.72f), p.ceiling);
                // 天井面のパネル継ぎ目を控えめに表現 (下から見える細いライン)。
                foreach (float x in new[] { -4.5f, 0f, 4.5f })
                    Box("Ceiling seam X", parent, new Vector3(x, 2.985f, 0),
                        new Vector3(.018f, .012f, 12.7f), p.trim);
                foreach (float z in new[] { -3.55f, 0f, 3.55f })
                    Box("Ceiling seam Z", parent, new Vector3(0, 2.985f, z),
                        new Vector3(16.8f, .012f, .018f), p.trim);
            }
            if (config.showCeilingBeams)
            {
                foreach (float x in new[] { -8.40f, 8.40f })
                    Box("Perimeter soffit X", parent, new Vector3(x, 2.87f, 0),
                        new Vector3(.22f, .18f, 13.4f), p.white);
                foreach (float z in new[] { -6.36f, 6.36f })
                    Box("Perimeter soffit Z", parent, new Vector3(0, 2.87f, z),
                        new Vector3(16.85f, .18f, .24f), p.white);
                // 会議室入口・ラウンジの境界を示す細い建築トリム。通路は塞がない。
                Box("Meeting doorway header", parent, new Vector3(1.22f, 2.84f, .27f),
                    new Vector3(.12f, .14f, 1.40f), p.trim);
            }
            if (config.showWallFrames)
            {
                // 室内側に配置する薄い壁面パネル。壁/床のColliderには触らない。
                foreach (float x in new[] { -7.5f, -5.0f, -2.5f })
                    Box("Work wall vertical accent", parent, new Vector3(x, 1.44f, -6.80f),
                        new Vector3(.032f, 2.18f, .035f), p.trim);
                Box("Reception brand horizontal trim", parent, new Vector3(5.12f, 2.63f, -6.66f),
                    new Vector3(3.55f, .035f, .035f), p.accent);
                Box("Lounge wall picture ledge", parent, new Vector3(-5.7f, 1.15f, 6.63f),
                    new Vector3(3.5f, .065f, .18f), p.white);
            }
            if (config.movePreviewCameraInside)
            {
                // 元CameraはY=9で屋根を上から見る位置。コピー内だけ室内へ変更。
                GameObject preview = FindTopRoot(scene, "Office Preview Camera");
                if (preview != null)
                {
                    preview.transform.position = new Vector3(-.02f, 1.86f, -5.65f);
                    preview.transform.rotation = Quaternion.Euler(6f, 0f, 0f);
                    Camera c = preview.GetComponent<Camera>();
                    if (c != null) c.fieldOfView = 70f;
                }
                else Debug.LogWarning("[v0.3-5] Office Preview Cameraが見つかりません。ロビー背景の表示を確認してください。");
            }
        });
    }

    [MenuItem("Tools/Virtual Office/v0.3-5/2 - Build lighting (no texture imports)")]
    public static void BuildLighting()
    {
        ApplyStage(LightingGroup, (parent, config, p, scene) =>
        {
            // v0.3-4の浮いたペンダントを新Sceneで無効化。新しい照明へ置き換える。
            GameObject polished = FindTopRoot(scene, V034Root);
            Transform oldLights = polished != null ? polished.transform.Find("08 - Lighting fixtures") : null;
            if (oldLights != null) oldLights.gameObject.SetActive(false);

            // 旧太陽光は天井に遮られるため、室内向けの柔らかい環境光へ変更。
            GameObject starter = FindTopRoot(scene, OriginalRoot);
            Transform sourceLightGroup = starter != null ? starter.transform.Find("04 - Lighting") : null;
            if (sourceLightGroup != null)
            {
                foreach (Light l in sourceLightGroup.GetComponentsInChildren<Light>(true))
                {
                    if (l.type != LightType.Directional) continue;
                    l.intensity = 0.35f;
                    l.shadows = LightShadows.None;
                }
            }
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.85f, .86f, .86f, 1f);

            // 通路、作業机、会議室、受付、ラウンジを間接光で照らす。
            Vector3[] locations =
            {
                new Vector3(-5.9f, 2.93f, -1.95f),
                new Vector3(-5.8f, 2.93f, 2.35f),
                new Vector3(4.55f, 2.93f, 1.98f),
                new Vector3(5.12f, 2.93f, -4.35f),
                new Vector3(-5.7f, 2.93f, 5.1f)
            };
            for (int i = 0; i < locations.Length; i++)
            {
                Vector3 pos = locations[i];
                if (config.showCeilingLightFixtures)
                {
                    // 天井下面2.99m。器具上面2.97m付近なので、宙に浮かない。
                    Box("Recessed frame " + (i + 1), parent,
                        pos, new Vector3(1.62f, .075f, .48f), p.trim);
                    Box("Warm diffuser " + (i + 1), parent,
                        pos + Vector3.down * .047f, new Vector3(1.46f, .025f, .34f), p.light);
                }
                if (!config.enableFillLights) continue;
                var lightObject = new GameObject("Fill light " + (i + 1));
                lightObject.transform.SetParent(parent, false);
                lightObject.transform.localPosition = pos + Vector3.down * .24f;
                Light light = lightObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 5.6f;
                light.intensity = config.fillLightIntensity;
                light.color = config.warmLightColor;
                light.shadows = LightShadows.None;
            }
        });
    }

    [MenuItem("Tools/Virtual Office/v0.3-5/3 - Fix signage & wayfinding")]
    public static void BuildSigns()
    {
        ApplyStage(SignGroup, (parent, config, p, scene) =>
        {
            // 旧の小さな文字は新Scene内だけで切り替える。設定OFFなら元の文字を復帰。
            GameObject polished = FindTopRoot(scene, V034Root);
            Transform oldSignGroup = polished != null ? polished.transform.Find("07 - Branding & wayfinding") : null;
            if (oldSignGroup != null)
            {
                foreach (TextMesh t in oldSignGroup.GetComponentsInChildren<TextMesh>(true))
                    t.gameObject.SetActive(!config.replaceSmallOrMirroredSigns);
            }
            if (!config.replaceSmallOrMirroredSigns) return;
            // 元Sceneの壁前後の方向に合わせて回転を修正。
            // Unity標準TextMeshの正面が+Zから見て反転する場合、前壁はY=180°。
            Sign(parent, "VIRTUAL OFFICE", new Vector3(5.12f, 1.78f, -6.61f), 180f,
                .047f, Color.white, p, 3.55f);
            Sign(parent, "WORKSPACE", new Vector3(-5.50f, 2.56f, -6.67f), 180f,
                .028f, p.trim.color, p, 2.85f, false);
            Sign(parent, "MEETING", new Vector3(4.48f, 2.53f, 6.61f), 0f,
                .028f, p.trim.color, p, 2.75f, false);
            Sign(parent, "LOUNGE", new Vector3(-5.58f, 2.54f, 6.61f), 0f,
                .028f, p.trim.color, p, 2.75f, false);
        });
    }

    [MenuItem("Tools/Virtual Office/v0.3-5/4 - Validate active INTERIOR scene (read only)")]
    public static void Validate()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != TargetScene)
        {
            Debug.LogWarning("[v0.3-5 QA] OfficeOnlineInterior.unity をアクティブにしてください。");
            return;
        }
        GameObject root = FindTopRoot(scene, GeneratedRoot);
        string[] groups = { ArchitectureGroup, LightingGroup, SignGroup };
        int missing = 0;
        foreach (string group in groups)
        {
            bool exists = root != null && root.transform.Find(group) != null;
            Debug.Log("[v0.3-5 QA] " + (exists ? "OK" : "MISSING") + " / " + group);
            if (!exists) missing++;
        }
        GameObject preview = FindTopRoot(scene, "Office Preview Camera");
        bool previewInside = preview != null && preview.transform.position.y < 3f;
        Debug.Log("[v0.3-5 QA] " + (previewInside ? "OK" : "CHECK") + " / Preview Camera inside room");
        if (!previewInside) missing++;
        GameObject net = FindTopRoot(scene, "Online - NetworkManager (Unity Services)");
        GameObject app = FindTopRoot(scene, "Online - Login & Session UI");
        if (net == null || app == null) missing++;
        Debug.Log("[v0.3-5 QA] " + (net != null && app != null ? "OK" : "MISSING") + " / Online roots");
        Debug.Log("[v0.3-5 QA] Finished: " + missing + " issue(s). Login/Relay/build/FPS are NOT tested.");
    }

    [MenuItem("Tools/Virtual Office/v0.3-5/5 - Open previous POLISHED scene")]
    public static void OpenPrevious()
    {
        if (!AllowEdit() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScene) != null)
            EditorSceneManager.OpenScene(SourceScene, OpenSceneMode.Single);
    }

    private static void ApplyStage(string groupName, Action<Transform, OfficeV035InteriorSettings, Materials, Scene> build)
    {
        if (!AllowEdit() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene) == null)
        {
            EditorUtility.DisplayDialog("Missing new scene", "先にメニュー0でOfficeOnlineInterior.unityを作成してください。", "OK");
            return;
        }
        try
        {
            EnsureFolders();
            Scene scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
            if (!scene.IsValid() || scene.path != TargetScene)
                throw new InvalidOperationException("Safety guard: wrong scene opened.");
            var config = LoadSettings();
            var p = CreateMaterials(config);
            GameObject root = FindTopRoot(scene, GeneratedRoot);
            if (root == null) root = new GameObject(GeneratedRoot);
            Transform oldStage = root.transform.Find(groupName);
            if (oldStage != null) UnityEngine.Object.DestroyImmediate(oldStage.gameObject);
            Transform t = new GameObject(groupName).transform;
            t.SetParent(root.transform, false);
            build(t, config, p, scene);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Scene save failed.");
            AssetDatabase.SaveAssets();
            Debug.Log("[v0.3-5] 完了: " + groupName + " / " + TargetScene);
        }
        catch (Exception e) { ReportFailure(groupName, e); }
    }

    private static bool AllowEdit()
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode) return true;
        Debug.LogWarning("[v0.3-5] Playを停止してから実行してください。");
        return false;
    }

    private static GameObject FindTopRoot(Scene scene, string name)
    {
        foreach (GameObject go in scene.GetRootGameObjects()) if (go.name == name) return go;
        return null;
    }

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder(GeneratedDir))
            AssetDatabase.CreateFolder(BasePath + "/Interior", "Generated");
        if (!AssetDatabase.IsValidFolder(MaterialDir))
            AssetDatabase.CreateFolder(GeneratedDir, "Materials");
    }

    private static OfficeV035InteriorSettings LoadSettings()
    {
        OfficeV035InteriorSettings config = AssetDatabase.LoadAssetAtPath<OfficeV035InteriorSettings>(SettingsAssetPath);
        if (config != null) return config;
        config = ScriptableObject.CreateInstance<OfficeV035InteriorSettings>();
        AssetDatabase.CreateAsset(config, SettingsAssetPath);
        return config;
    }

    private static Materials CreateMaterials(OfficeV035InteriorSettings config)
    {
        var p = new Materials();
        p.ceiling = CreateMaterial("V035_CeilingWhite", config.ceilingColor, .21f);
        p.trim = CreateMaterial("V035_DarkTrim", config.trimColor, .44f);
        p.accent = CreateMaterial("V035_TealAccent", config.accentColor, .4f);
        p.white = CreateMaterial("V035_SoftWhite", Color.Lerp(config.ceilingColor, Color.white, .25f), .24f);
        p.light = CreateMaterial("V035_WarmDiffuser", config.warmLightColor, .26f, true);
        return p;
    }

    private static Material CreateMaterial(string name, Color color, float smooth, bool emission = false)
    {
        string path = MaterialDir + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader == null) throw new InvalidOperationException("URP Lit / Standard shader missing");
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smooth);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smooth);
        if (emission && material.HasProperty("_EmissionColor"))
        {
            material.SetColor("_EmissionColor", color * .28f);
            material.EnableKeyword("_EMISSION");
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    private static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = size;
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = material;
        // 天井・装飾のColliderは不要。既存の壁Colliderは変更しない。
        Collider collider = go.GetComponent<Collider>();
        if (collider != null) UnityEngine.Object.DestroyImmediate(collider);
        return go;
    }

    private static void Sign(Transform parent, string label, Vector3 pos, float yRotation,
        float size, Color textColor, Materials p, float plateWidth, bool darkPlate = true)
    {
        Transform sign = new GameObject("Sign - " + label).transform;
        sign.SetParent(parent, false);
        // Backing plates stay on the original wall plane. Text is just in front (towards room).
        Vector3 platePos = pos + new Vector3(0, 0, pos.z < 0 ? -.02f : .02f);
        Box("Sign backplate", sign, platePos, new Vector3(plateWidth, .43f, .035f),
            darkPlate ? p.trim : p.white);
        var textObj = new GameObject("Text");
        textObj.transform.SetParent(sign, false);
        textObj.transform.localPosition = pos + new Vector3(0, 0, pos.z < 0 ? .025f : -.025f);
        textObj.transform.localRotation = Quaternion.Euler(0, yRotation, 0);
        TextMesh mesh = textObj.AddComponent<TextMesh>();
        mesh.text = label;
        mesh.fontSize = 80;
        mesh.characterSize = size;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = textColor;
    }

    private static void ReportFailure(string phase, Exception error)
    {
        Debug.LogError("[v0.3-5] " + phase + " failed: " + error);
        EditorUtility.DisplayDialog("Interior setup failed", phase + "\n" + error.Message +
            "\nOfficeOnlinePolished.unity は変更していません。Consoleも確認してください。", "OK");
    }
}
