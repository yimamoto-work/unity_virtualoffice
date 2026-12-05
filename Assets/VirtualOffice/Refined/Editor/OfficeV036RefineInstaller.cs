using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// v0.3-6: Scene-copy-only 修正ツール。元のInteriorシーン、Prefabアセット、
/// Authentication / Netcode / UI実装は変更しない。
/// 0=安全なコピー、1=天井、2=照明、3=椅子、4=サイン、5=構造検査。
/// 1～4は同じ結果になるように設計（冪等）している。
/// </summary>
public static class OfficeV036RefineInstaller
{
    private const string Base = "Assets/VirtualOffice";
    private const string SourceScene = Base + "/Scenes/Archive/OfficeOnlineInterior.unity";
    private const string TargetScene = Base + "/Scenes/Archive/OfficeOnlineRefined.unity";
    private const string InteriorRootName = "08 - Interior v0.3-5 [GENERATED]";
    private const string PolishedRootName = "07 - Polished Office v0.3-4 [GENERATED]";
    private const string RefinedRootName = "09 - Refined Office v0.3-6 [GENERATED]";
    private const string SettingsDir = Base + "/Refined/Generated";
    private const string SettingsPath = SettingsDir + "/OfficeV036RefineSettings.asset";
    private const string V035MaterialsDir = Base + "/Interior/Generated/Materials";
    private const string SignGroupName = "04 - Corrected wayfinding";

    [MenuItem("Tools/Virtual Office/v0.3-6/0 - Create REFINED copy (safe)")]
    public static void CreateCopy()
    {
        if (!Ready() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScene) == null)
        {
            EditorUtility.DisplayDialog("Source missing", "OfficeOnlineInterior.unity がありません。v0.3-5の生成を確認してください。", "OK");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene) != null)
        {
            EditorUtility.DisplayDialog("Already exists", "OfficeOnlineRefined.unity は既にあります。上書きせずメニュー1～4を使ってください。", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog("Create a refined scene?", 
                "OfficeOnlineInterior.unityをコピーし、元シーンと既存のPrefabを保護します。", "Create", "Cancel")) return;
        try
        {
            EnsureSettingsDir();
            if (!AssetDatabase.CopyAsset(SourceScene, TargetScene))
                throw new IOException("CopyAsset failed: " + TargetScene);
            Scene scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
            if (!scene.IsValid()) throw new InvalidOperationException("Failed to open copied scene");
            Debug.Log("[v0.3-6] コピー完了。メニュー1→2→3→4を実行してください: " + TargetScene);
        }
        catch (Exception e) { Failure("copy", e); }
    }

    [MenuItem("Tools/Virtual Office/v0.3-6/1 - Fix ceiling lines")]
    public static void FixCeiling()
    {
        ChangeTarget("ceiling", (scene, config) =>
        {
            Transform arch = FindGroup(scene, InteriorRootName, "01 - Enclosed architecture");
            if (arch == null) throw new InvalidOperationException("v0.3-5 architecture group not found");
            int count = 0;
            foreach (Transform item in arch)
            {
                if (!item.name.StartsWith("Ceiling seam ", StringComparison.Ordinal)) continue;
                item.gameObject.SetActive(!config.hideProblematicCeilingSeams);
                count++;
            }
            // v0.3-5 では黒い細線の上端と天井下面の差が約1mmでZ-fightingの懸念。
            // sourceの天井本体・壁・Colliderは変更しない。
            Debug.Log("[v0.3-6] Ceiling seams inspected: " + count + " / hidden=" + config.hideProblematicCeilingSeams);
        });
    }

    [MenuItem("Tools/Virtual Office/v0.3-6/2 - Normalize ceiling lighting")]
    public static void FixLighting()
    {
        ChangeTarget("lighting", (scene, config) =>
        {
            Transform group = FindGroup(scene, InteriorRootName, "02 - Ceiling lighting");
            if (group == null) throw new InvalidOperationException("v0.3-5 ceiling lighting group not found");
            int changed = 0;
            foreach (Transform item in group)
            {
                if (item.name.StartsWith("Fill light ", StringComparison.Ordinal))
                {
                    Light light = item.GetComponent<Light>();
                    if (light == null) continue;
                    light.intensity = config.fillLightIntensity;
                    light.range = config.fillLightRange;
                    light.color = config.fillLightColor;
                    light.shadows = LightShadows.None;
                    changed++;
                }
                if (!config.seatFixturesAgainstCeiling) continue;
                // 位置を加算せず固定値にすることで何度実行してもずれない。
                if (item.name.StartsWith("Recessed frame ", StringComparison.Ordinal))
                {
                    var p = item.localPosition;
                    item.localPosition = new Vector3(p.x, 2.951f, p.z);
                }
                else if (item.name.StartsWith("Warm diffuser ", StringComparison.Ordinal))
                {
                    var p = item.localPosition;
                    item.localPosition = new Vector3(p.x, 2.904f, p.z);
                }
            }
            // v0.3-4側の旧照明が再度有効になっていないかを確認し、このScene内だけOFF。
            Transform oldLights = FindGroup(scene, PolishedRootName, "08 - Lighting fixtures");
            if (oldLights != null) oldLights.gameObject.SetActive(false);
            Debug.Log("[v0.3-6] Fill lights adjusted: " + changed);
        });
    }

    [MenuItem("Tools/Virtual Office/v0.3-6/3 - Face chairs toward tables")]
    public static void FixChairs()
    {
        ChangeTarget("chairs", (scene, config) =>
        {
            int rotated = 0;
            if (config.faceWorkChairsToDesks)
            {
                Transform work = FindGroup(scene, PolishedRootName, "02 - Workstations");
                if (work == null) throw new InvalidOperationException("v0.3-4 workstations not found");
                foreach (Transform chair in work)
                {
                    if (!IsInstance(chair, "OfficeChair")) continue;
                    Transform desk = Closest(work, "WorkDesk", chair.localPosition);
                    if (desk == null) throw new InvalidOperationException("Desk not found for " + chair.name);
                    FaceChair(chair, desk.localPosition);
                    rotated++;
                }
            }
            if (config.faceMeetingChairsToTable)
            {
                Transform meeting = FindGroup(scene, PolishedRootName, "03 - Glass meeting suite");
                if (meeting == null) throw new InvalidOperationException("v0.3-4 meeting suite not found");
                Transform table = Closest(meeting, "MeetingTable", new Vector3(4.5f, 0f, 2.03f));
                if (table == null) throw new InvalidOperationException("MeetingTable not found");
                foreach (Transform chair in meeting)
                {
                    if (!IsInstance(chair, "GuestChair")) continue;
                    FaceChair(chair, table.localPosition);
                    rotated++;
                }
            }
            // 既存Prefabアセットを変えず、Scene内インスタンスの回転のみ変更。
            Debug.Log("[v0.3-6] Chairs oriented: " + rotated);
        });
    }

    [MenuItem("Tools/Virtual Office/v0.3-6/4 - Rebuild readable signs")]
    public static void FixSigns()
    {
        ChangeTarget("signs", (scene, config) =>
        {
            Transform previous = FindGroup(scene, InteriorRootName, "03 - Wayfinding");
            if (previous == null) throw new InvalidOperationException("v0.3-5 signage group not found");
            // 参照が足りない場合は既存サインを隠す前に失敗させる。
            Material dark = config.rebuildSigns ? MaterialAt("V035_DarkTrim") : null;
            Material light = config.rebuildSigns ? MaterialAt("V035_SoftWhite") : null;
            // 旧表示は削除しない。新Sceneコピー内だけ無効化する。
            previous.gameObject.SetActive(!config.rebuildSigns);
            Transform parent = EnsureRefinedRoot(scene);
            Transform existing = parent.Find(SignGroupName);
            if (existing != null) UnityEngine.Object.DestroyImmediate(existing.gameObject);
            if (!config.rebuildSigns) return;
            Transform group = NewGroup(parent, SignGroupName);
            AddSign(group, "VIRTUAL OFFICE", new Vector3(5.12f, 1.78f, -6.61f), 3.55f, .047f,
                Color.white, dark, config.flipVirtualOfficeSign);
            AddSign(group, "WORKSPACE", new Vector3(-5.50f, 2.56f, -6.67f), 2.85f, .028f,
                dark.color, light, config.flipWorkspaceSign);
            AddSign(group, "MEETING", new Vector3(4.48f, 2.53f, 6.61f), 2.75f, .028f,
                dark.color, light, config.flipMeetingSign);
            AddSign(group, "LOUNGE", new Vector3(-5.58f, 2.54f, 6.61f), 2.75f, .028f,
                dark.color, light, config.flipLoungeSign);
            Debug.Log("[v0.3-6] Signs rebuilt: 4; verify visually from INSIDE. Use a per-sign flip toggle only if the sign still looks mirrored.");
        });
    }

    [MenuItem("Tools/Virtual Office/v0.3-6/5 - Validate active REFINED scene (read only)")]
    public static void Validate()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != TargetScene)
        {
            Debug.LogWarning("[v0.3-6 QA] OfficeOnlineRefined.unity を開いてください。");
            return;
        }
        int errors = 0;
        Transform arch = FindGroup(scene, InteriorRootName, "01 - Enclosed architecture");
        Transform lights = FindGroup(scene, InteriorRootName, "02 - Ceiling lighting");
        Transform work = FindGroup(scene, PolishedRootName, "02 - Workstations");
        Transform meeting = FindGroup(scene, PolishedRootName, "03 - Glass meeting suite");
        Transform signs = FindGroup(scene, RefinedRootName, SignGroupName);
        Transform online = FindRoot(scene, "Online - NetworkManager (Unity Services)");
        Transform ui = FindRoot(scene, "Online - Login & Session UI");
        if (arch == null || lights == null || work == null || meeting == null || signs == null || online == null || ui == null) errors++;
        int activeSeams = 0, pointedChairs = 0, totalChairs = 0, textCount = 0, mirroredSigns = 0;
        if (arch != null)
            foreach (Transform item in arch)
                if (item.name.StartsWith("Ceiling seam ", StringComparison.Ordinal) && item.gameObject.activeSelf) activeSeams++;
        if (work != null)
            foreach (Transform chair in work)
            {
                if (!IsInstance(chair, "OfficeChair")) continue;
                totalChairs++;
                Transform desk = Closest(work, "WorkDesk", chair.localPosition);
                if (desk != null && FacesTarget(chair, desk.localPosition)) pointedChairs++;
            }
        if (meeting != null)
        {
            Transform table = Closest(meeting, "MeetingTable", new Vector3(4.5f, 0f, 2.03f));
            foreach (Transform chair in meeting)
            {
                if (!IsInstance(chair, "GuestChair")) continue;
                totalChairs++;
                if (table != null && FacesTarget(chair, table.localPosition)) pointedChairs++;
            }
        }
        if (signs != null)
            foreach (TextMesh t in signs.GetComponentsInChildren<TextMesh>(true))
            {
                textCount++;
                // サインは前壁(-Z)または後壁(+Z)に平行。正面から見る視線を評価。
                Vector3 viewingDir = t.transform.position.z < 0f ? Vector3.back : Vector3.forward;
                Vector3 screenRight = Vector3.Cross(Vector3.up, viewingDir).normalized;
                if (Vector3.Dot(screenRight, t.transform.right) < .85f) mirroredSigns++;
            }
        if (totalChairs != 10 || pointedChairs != totalChairs || textCount != 4) errors++;
        Debug.Log("[v0.3-6 QA] " + (errors == 0 ? "OK" : "CHECK") + " structure; ceiling seams active=" + activeSeams +
            "; chairs facing tables=" + pointedChairs + "/" + totalChairs + "; signs=" + textCount +
            "; sign direction warnings=" + mirroredSigns);
        Debug.Log("[v0.3-6 QA] Source preserved: " + SourceScene +
            ". Visual readability, login, Relay, 2-client sync, build and FPS require MANUAL tests.");
    }

    [MenuItem("Tools/Virtual Office/v0.3-6/6 - Open previous INTERIOR scene")]
    public static void OpenPrevious()
    {
        if (!Ready() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScene) != null)
            EditorSceneManager.OpenScene(SourceScene, OpenSceneMode.Single);
    }

    private static void ChangeTarget(string phase, Action<Scene, OfficeV036RefineSettings> action)
    {
        if (!Ready() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene) == null)
        {
            EditorUtility.DisplayDialog("Refined scene missing", "メニュー0でOfficeOnlineRefined.unityを作成してください。", "OK");
            return;
        }
        try
        {
            Scene scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
            if (!scene.IsValid() || scene.path != TargetScene) throw new InvalidOperationException("Wrong target scene");
            if (FindRoot(scene, InteriorRootName) == null || FindRoot(scene, PolishedRootName) == null)
                throw new InvalidOperationException("Required v0.3-4/v0.3-5 generated roots not found");
            EnsureSettingsDir();
            OfficeV036RefineSettings config = LoadSettings();
            action(scene, config);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Could not save scene");
            AssetDatabase.SaveAssets();
            Debug.Log("[v0.3-6] Done: " + phase + " / " + TargetScene);
        }
        catch (Exception e) { Failure(phase, e); }
    }

    private static bool Ready()
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode) return true;
        Debug.LogWarning("[v0.3-6] Playを停止してから実行してください。");
        return false;
    }

    private static void EnsureSettingsDir()
    {
        string parent = Base + "/Refined";
        if (!AssetDatabase.IsValidFolder(parent)) AssetDatabase.CreateFolder(Base, "Refined");
        if (!AssetDatabase.IsValidFolder(SettingsDir)) AssetDatabase.CreateFolder(parent, "Generated");
    }

    private static OfficeV036RefineSettings LoadSettings()
    {
        OfficeV036RefineSettings s = AssetDatabase.LoadAssetAtPath<OfficeV036RefineSettings>(SettingsPath);
        if (s != null) return s;
        s = ScriptableObject.CreateInstance<OfficeV036RefineSettings>();
        AssetDatabase.CreateAsset(s, SettingsPath);
        return s;
    }

    private static Transform FindRoot(Scene scene, string name)
    {
        foreach (GameObject go in scene.GetRootGameObjects())
            if (go.name == name) return go.transform;
        return null;
    }

    private static Transform FindGroup(Scene scene, string rootName, string groupName)
    {
        Transform root = FindRoot(scene, rootName);
        return root != null ? root.Find(groupName) : null;
    }

    private static Transform EnsureRefinedRoot(Scene scene)
    {
        Transform root = FindRoot(scene, RefinedRootName);
        return root != null ? root : new GameObject(RefinedRootName).transform;
    }

    private static Transform NewGroup(Transform parent, string name)
    {
        Transform group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }

    private static bool IsInstance(Transform transform, string prefabName)
        => transform != null && (transform.name == prefabName || transform.name == prefabName + "(Clone)");

    private static Transform Closest(Transform parent, string name, Vector3 from)
    {
        Transform best = null;
        float dist = float.PositiveInfinity;
        foreach (Transform t in parent)
        {
            if (!IsInstance(t, name)) continue;
            float d = (t.localPosition - from).sqrMagnitude;
            if (d < dist) { dist = d; best = t; }
        }
        return best;
    }

    private static void FaceChair(Transform chair, Vector3 tablePosition)
    {
        Vector3 toward = tablePosition - chair.localPosition;
        toward.y = 0f;
        if (toward.sqrMagnitude < .0001f) return;
        // OfficeChair / GuestChairの背もたれはPrefabローカル+Z側。
        // したがって座った人の正面はローカル-Z側である点に注意。
        chair.localRotation = Quaternion.LookRotation(-toward.normalized, Vector3.up);
    }

    private static bool FacesTarget(Transform chair, Vector3 target)
    {
        Vector3 dir = target - chair.localPosition;
        dir.y = 0f;
        return dir.sqrMagnitude > .0001f && Vector3.Dot(-chair.forward, dir.normalized) > .95f;
    }

    private static Material MaterialAt(string name)
    {
        string path = V035MaterialsDir + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null) throw new IOException("Required v0.3-5 material missing: " + path);
        return material;
    }

    private static void AddSign(Transform parent, string label, Vector3 position, float width, float characterSize,
        Color color, Material plateMaterial, bool flip)
    {
        Transform sign = NewGroup(parent, "Sign - " + label);
        float interiorSign = position.z < 0 ? 1f : -1f;
        GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plate.name = "Backing plate";
        plate.transform.SetParent(sign, false);
        plate.transform.localPosition = position - Vector3.forward * interiorSign * .022f;
        plate.transform.localScale = new Vector3(width, .43f, .035f);
        Renderer r = plate.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = plateMaterial;
        Collider c = plate.GetComponent<Collider>();
        if (c != null) UnityEngine.Object.DestroyImmediate(c);

        Transform text = NewGroup(sign, "Text");
        text.localPosition = position + Vector3.forward * interiorSign * .048f;
        Vector3 toRoom = new Vector3(0f, 0f, -position.z).normalized;
        // TextMeshの文字列+X軸が、室内から壁を見るカメラの画面右へ向く配置。
        // 既存Prefabの負スケールや親回転には依存しない。
        text.localRotation = Quaternion.LookRotation(-toRoom, Vector3.up) *
                             (flip ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity);
        text.localScale = Vector3.one;
        TextMesh mesh = text.gameObject.AddComponent<TextMesh>();
        mesh.text = label;
        mesh.fontSize = 80;
        mesh.characterSize = characterSize;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;
    }

    private static void Failure(string phase, Exception e)
    {
        Debug.LogError("[v0.3-6] " + phase + " failed: " + e);
        EditorUtility.DisplayDialog("v0.3-6 error", phase + " failed: " + e.Message +
            "\n元のOfficeOnlineInterior.unityは変更していません。", "OK");
    }
}
