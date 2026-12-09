using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

/// <summary>
/// v0.3-7 finishing tools. Never overwrites the v0.3-6 source scene or prefab assets.
/// 0: create copy, 1: workstation tuning, 2: reception planter, 3: HUD USS overlay, 4: QA.
/// </summary>
public static class OfficeV037Finalizer
{
    private const string Base = "Assets/VirtualOffice";
    private const string SourceScene = Base + "/Scenes/Archive/OfficeOnlineRefined.unity";
    private const string TargetScene = Base + "/Scenes/OfficeOnlineFinalCandidate.unity";
    private const string RoomShellRoot = "Room shell - 床・壁・基本形状";
    private const string OfficeLayoutRoot = "Office layout - 家具・各エリア";
    private const string InteriorLightingRoot = "Interior & lighting - 内装・天井・照明";
    private const string WayfindingRoot = "Signs & wayfinding - 案内サイン・ロゴ";
    private const string SourceRoomShellRoot = "Virtual Office - edit objects here";
    private const string SourceOfficeLayoutRoot = "07 - Polished Office v0.3-4 [GENERATED]";
    private const string SourceInteriorLightingRoot = "08 - Interior v0.3-5 [GENERATED]";
    private const string SourceWayfindingRoot = "09 - Refined Office v0.3-6 [GENERATED]";
    private const string SettingsDirectory = Base + "/Final/Generated";
    private const string SettingsPath = SettingsDirectory + "/OfficeV037FinalSettings.asset";
    private const string HudStylePath = Base + "/Final/UI/OfficeV037HudReadable.uss";

    [MenuItem("Tools/Virtual Office/v0.3-7/0 - Create FINAL candidate copy (safe)")]
    public static void CreateCopy()
    {
        if (!CanEdit() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScene) == null)
        {
            EditorUtility.DisplayDialog("Source missing", "OfficeOnlineRefined.unity がありません。v0.3-6を確認してください。", "OK");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene) != null)
        {
            EditorUtility.DisplayDialog("Already exists", "最終候補Sceneは存在します。上書きせずメニュー1〜3を使用してください。", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog("Create FINAL candidate?",
                "v0.3-6のSceneをコピーします。元のScene、Prefab、認証・通信コードは変更しません。",
                "Create", "Cancel")) return;
        try
        {
            EnsureSettingsDirectory();
            if (!AssetDatabase.CopyAsset(SourceScene, TargetScene))
                throw new IOException("CopyAsset failed: " + TargetScene);
            Scene scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
            RenameRoot(scene, SourceRoomShellRoot, RoomShellRoot);
            RenameRoot(scene, SourceOfficeLayoutRoot, OfficeLayoutRoot);
            RenameRoot(scene, SourceInteriorLightingRoot, InteriorLightingRoot);
            RenameRoot(scene, SourceWayfindingRoot, WayfindingRoot);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Failed to save candidate scene");
            AssetDatabase.SaveAssets();
            Debug.Log("[v0.3-7] FINAL candidate created. Execute menus 1 → 2 → 3.");
        }
        catch (Exception ex) { Report("copy", ex); }
    }

    [MenuItem("Tools/Virtual Office/v0.3-7/1 - Align workstations and meeting chairs")]
    public static void TuneWorkstations()
    {
        ChangeScene("workstations", (scene, config) =>
        {
            Transform work = FindGroup(scene, OfficeLayoutRoot, "02 - Workstations");
            Transform meeting = FindGroup(scene, OfficeLayoutRoot, "03 - Glass meeting suite");
            if (work == null || meeting == null)
                throw new InvalidOperationException("v0.3-4 workstation/meeting groups missing");

            List<Transform> desks = ChildrenNamed(work, "WorkDesk");
            List<Transform> chairs = ChildrenNamed(work, "OfficeChair");
            List<Transform> meetingChairs = ChildrenNamed(meeting, "GuestChair");
            List<Transform> meetingTables = ChildrenNamed(meeting, "MeetingTable");
            // Fail before modifying any object if the expected starter layout was changed.
            if (desks.Count != 4 || chairs.Count != 4 || meetingChairs.Count != 6 || meetingTables.Count != 1)
                throw new InvalidOperationException("Unexpected furniture counts: desks=" + desks.Count +
                    " workchairs=" + chairs.Count + " meetingchairs=" + meetingChairs.Count +
                    " meetingtables=" + meetingTables.Count + ". Do not rearrange automatically.");

            Transform divider = work.Find("Acoustic divider");
            if (config.hideOversizedAcousticDivider && divider != null)
                divider.gameObject.SetActive(false);

            if (config.alignWorkChairsToDesks)
            {
                // One-to-one nearest pairing based on the chair's current position.
                // Keep all existing desk positions; do not touch shared prefab assets.
                var available = new List<Transform>(chairs);
                foreach (Transform desk in desks)
                {
                    Transform nearest = null;
                    float best = float.PositiveInfinity;
                    foreach (Transform chair in available)
                    {
                        float distance = (chair.position - desk.position).sqrMagnitude;
                        if (distance < best) { best = distance; nearest = chair; }
                    }
                    if (nearest == null) throw new InvalidOperationException("A matching work chair was not found");
                    available.Remove(nearest);
                    Vector3 position = desk.TransformPoint(new Vector3(0f, 0f, -config.workChairDistance));
                    // Chair's backrest is prefab-local +Z. The seated person faces local -Z.
                    nearest.SetPositionAndRotation(position, desk.rotation * Quaternion.Euler(0f, 180f, 0f));
                }
            }
            if (config.faceMeetingChairsToTable)
            {
                Vector3 center = meetingTables[0].position;
                foreach (Transform chair in meetingChairs)
                {
                    Vector3 toward = center - chair.position;
                    toward.y = 0;
                    if (toward.sqrMagnitude > 0.0001f)
                        chair.rotation = Quaternion.LookRotation(-toward.normalized, Vector3.up);
                }
            }
            Debug.Log("[v0.3-7] Workstations aligned; oversized divider hidden=" +
                (config.hideOversizedAcousticDivider && divider != null) + ".");
        });
    }

    [MenuItem("Tools/Virtual Office/v0.3-7/2 - Clear reception sign sightline")]
    public static void ClearReception()
    {
        ChangeScene("reception", (scene, config) =>
        {
            if (!config.moveReceptionPlanter)
            {
                Debug.Log("[v0.3-7] Planter adjustment disabled by settings.");
                return;
            }
            Transform greenery = FindGroup(scene, OfficeLayoutRoot, "06 - Greenery");
            if (greenery == null) throw new InvalidOperationException("Greenery group missing");
            List<Transform> plants = ChildrenNamed(greenery, "TallPlanter");
            Transform selected = null;
            float smallest = float.PositiveInfinity;
            foreach (Transform plant in plants)
            {
                float distance = Vector3.Distance(plant.localPosition, config.receptionPlanterOriginalPosition);
                if (distance < smallest) { smallest = distance; selected = plant; }
            }
            // Do not pull a manually moved plant back into the original location.
            if (selected == null || smallest > config.planterSourceTolerance)
            {
                // Idempotent: if target already exists, report success without movement.
                bool foundAtDestination = false;
                foreach (Transform plant in plants)
                    if (Vector3.Distance(plant.localPosition, config.receptionPlanterDestination) < 0.05f)
                        foundAtDestination = true;
                if (foundAtDestination)
                {
                    Debug.Log("[v0.3-7] Reception planter already at destination.");
                    return;
                }
                Debug.LogWarning("[v0.3-7] Reception planter was changed manually; skipped to preserve layout.");
                return;
            }
            selected.localPosition = config.receptionPlanterDestination;
            Debug.Log("[v0.3-7] Reception planter moved close to the right wall.");
        });
    }

    [MenuItem("Tools/Virtual Office/v0.3-7/3 - Install HUD readability override")]
    public static void InstallHud()
    {
        ChangeScene("HUD", (scene, config) =>
        {
            UIDocument document = FindUiDocument(scene);
            if (document == null) throw new InvalidOperationException("UIDocument not found");
            OfficeV037HudReadability existing = document.GetComponent<OfficeV037HudReadability>();
            if (!config.installHudReadabilityOverride)
            {
                if (existing != null) UnityEngine.Object.DestroyImmediate(existing);
                Debug.Log("[v0.3-7] HUD override disabled in this scene.");
                return;
            }
            StyleSheet stylesheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(HudStylePath);
            if (stylesheet == null) throw new IOException("Missing stylesheet: " + HudStylePath);
            OfficeV037HudReadability component = existing != null
                ? existing : document.gameObject.AddComponent<OfficeV037HudReadability>();
            SerializedObject serialized = new SerializedObject(component);
            SerializedProperty property = serialized.FindProperty("hudStyleSheet");
            if (property == null) throw new InvalidOperationException("HUD style field missing");
            property.objectReferenceValue = stylesheet;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("[v0.3-7] HUD style override attached to existing UIDocument.");
        });
    }

    [MenuItem("Tools/Virtual Office/v0.3-7/4 - Validate active FINAL candidate (READ ONLY)")]
    public static void Validate()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != TargetScene)
        {
            Debug.LogWarning("[v0.3-7 QA] Open OfficeOnlineFinalCandidate.unity first.");
            return;
        }
        Transform work = FindGroup(scene, OfficeLayoutRoot, "02 - Workstations");
        Transform meeting = FindGroup(scene, OfficeLayoutRoot, "03 - Glass meeting suite");
        Transform greenery = FindGroup(scene, OfficeLayoutRoot, "06 - Greenery");
        Transform divider = work == null ? null : work.Find("Acoustic divider");
        List<Transform> desks = ChildrenNamed(work, "WorkDesk");
        List<Transform> workChairs = ChildrenNamed(work, "OfficeChair");
        List<Transform> guestChairs = ChildrenNamed(meeting, "GuestChair");
        List<Transform> tables = ChildrenNamed(meeting, "MeetingTable");
        int aligned = 0;
        foreach (Transform chair in workChairs)
        {
            Transform desk = ClosestByDistance(desks, chair.position);
            if (desk == null) continue;
            Vector3 toDesk = desk.position - chair.position;
            toDesk.y = 0;
            if (toDesk.sqrMagnitude > 0.0001f && Vector3.Dot(-chair.forward, toDesk.normalized) > 0.90f)
                aligned++;
        }
        int guestAligned = 0;
        if (tables.Count == 1)
            foreach (Transform chair in guestChairs)
            {
                Vector3 toTable = tables[0].position - chair.position;
                toTable.y = 0;
                if (toTable.sqrMagnitude > 0.0001f && Vector3.Dot(-chair.forward, toTable.normalized) > 0.90f)
                    guestAligned++;
            }
        UIDocument ui = FindUiDocument(scene);
        bool hudPresent = ui != null && ui.GetComponent<OfficeV037HudReadability>() != null;
        bool rootsPresent = work != null && meeting != null && greenery != null &&
                            FindRoot(scene, "Online - NetworkManager (Unity Services)") != null &&
                            FindRoot(scene, "Online - Login & Session UI") != null;
        OfficeV037FinalSettings config = AssetDatabase.LoadAssetAtPath<OfficeV037FinalSettings>(SettingsPath);
        bool dividerOK = !((config == null || config.hideOversizedAcousticDivider) &&
                           divider != null && divider.gameObject.activeSelf);
        bool hudOK = config == null ? hudPresent : (config.installHudReadabilityOverride == hudPresent);
        bool plantOK = true;
        if (config != null && config.moveReceptionPlanter)
        {
            plantOK = false;
            foreach (Transform plant in ChildrenNamed(greenery, "TallPlanter"))
                if (Vector3.Distance(plant.localPosition, config.receptionPlanterDestination) < 0.08f)
                    plantOK = true;
        }
        bool basicFurniture = desks.Count == 4 && workChairs.Count == 4 && guestChairs.Count == 6;
        bool success = rootsPresent && basicFurniture && aligned == 4 && guestAligned == 6 &&
                       dividerOK && hudOK && plantOK;
        Debug.Log("[v0.3-7 QA] " + (success ? "PASS" : "CHECK") +
            " | workchairs=" + aligned + "/4, guestchairs=" + guestAligned + "/6" +
            ", oversizedDividerOK=" + dividerOK + ", planterOK=" + plantOK +
            ", hudOverlayOK=" + hudOK + ", roots=" + rootsPresent +
            ". Visual QA / player collision / 2-client sync / FPS / Windows build NOT checked.");
    }

    [MenuItem("Tools/Virtual Office/v0.3-7/5 - Open original v0.3-6 REFINED scene")]
    public static void OpenSource()
    {
        if (!CanEdit() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScene) != null)
            EditorSceneManager.OpenScene(SourceScene, OpenSceneMode.Single);
    }

    private static void ChangeScene(string phase, Action<Scene, OfficeV037FinalSettings> apply)
    {
        if (!CanEdit() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene) == null)
        {
            EditorUtility.DisplayDialog("Target missing", "First create OfficeOnlineFinalCandidate.unity with menu 0.", "OK");
            return;
        }
        try
        {
            Scene scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
            if (FindGroup(scene, OfficeLayoutRoot, "02 - Workstations") == null)
                throw new InvalidOperationException("Expected v0.3-4 structure not found");
            EnsureSettingsDirectory();
            OfficeV037FinalSettings config = LoadSettings();
            apply(scene, config);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Failed to save scene");
            AssetDatabase.SaveAssets();
            Debug.Log("[v0.3-7] Completed " + phase + " in final candidate scene only.");
        }
        catch (Exception ex) { Report(phase, ex); }
    }

    private static OfficeV037FinalSettings LoadSettings()
    {
        OfficeV037FinalSettings value = AssetDatabase.LoadAssetAtPath<OfficeV037FinalSettings>(SettingsPath);
        if (value != null) return value;
        value = ScriptableObject.CreateInstance<OfficeV037FinalSettings>();
        AssetDatabase.CreateAsset(value, SettingsPath);
        return value;
    }

    private static void EnsureSettingsDirectory()
    {
        string root = Base + "/Final";
        if (!AssetDatabase.IsValidFolder(root)) AssetDatabase.CreateFolder(Base, "Final");
        if (!AssetDatabase.IsValidFolder(SettingsDirectory)) AssetDatabase.CreateFolder(root, "Generated");
    }

    private static bool CanEdit()
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode) return true;
        Debug.LogWarning("[v0.3-7] Stop Play mode before using Editor tools.");
        return false;
    }

    private static Transform FindRoot(Scene scene, string name)
    {
        if (!scene.IsValid()) return null;
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == name) return root.transform;
        return null;
    }

    private static void RenameRoot(Scene scene, string sourceName, string targetName)
    {
        Transform root = FindRoot(scene, sourceName);
        if (root == null) throw new InvalidOperationException("Expected root not found: " + sourceName);
        root.name = targetName;
    }

    private static Transform FindGroup(Scene scene, string rootName, string childName)
    {
        Transform root = FindRoot(scene, rootName);
        return root == null ? null : root.Find(childName);
    }

    private static bool Named(Transform transform, string name)
    {
        return transform != null && (transform.name == name || transform.name == name + "(Clone)");
    }

    private static List<Transform> ChildrenNamed(Transform parent, string name)
    {
        var result = new List<Transform>();
        if (parent == null) return result;
        foreach (Transform child in parent)
            if (Named(child, name)) result.Add(child);
        return result;
    }

    private static Transform ClosestByDistance(List<Transform> candidates, Vector3 position)
    {
        Transform nearest = null;
        float best = float.PositiveInfinity;
        foreach (Transform candidate in candidates)
        {
            float distance = (candidate.position - position).sqrMagnitude;
            if (distance < best) { best = distance; nearest = candidate; }
        }
        return nearest;
    }

    private static UIDocument FindUiDocument(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            UIDocument[] documents = root.GetComponentsInChildren<UIDocument>(true);
            if (documents.Length > 0) return documents[0];
        }
        return null;
    }

    private static void Report(string step, Exception exception)
    {
        Debug.LogError("[v0.3-7] " + step + " failed: " + exception);
        EditorUtility.DisplayDialog("v0.3-7 error", step + " failed: " + exception.Message +
            "\nOriginal OfficeOnlineRefined.unity remains unchanged.", "OK");
    }
}
