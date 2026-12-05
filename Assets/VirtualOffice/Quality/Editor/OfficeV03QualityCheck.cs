using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Unity.Netcode;

/// <summary>
/// v0.3 Release Candidate: read-only, Editor-only structural checks.
/// Never generates/rebuilds a scene, writes assets, or touches Unity Cloud.
/// Runtime connectivity and visual quality still need manual verification.
/// </summary>
public static class OfficeV03QualityCheck
{
    private const string Base = "Assets/VirtualOffice/";
    private const string PolishedScene = Base + "Scenes/Archive/OfficeOnlinePolished.unity";
    private const string PreviousScene = Base + "Scenes/Archive/OfficeOnlineStyled.unity";
    private const string PlayerPrefab = Base + "Prefabs/OnlinePlayer.prefab";
    private const string Generated = Base + "Polished/Generated/";
    private const string UIRootName = "Online - UI Toolkit v0.3";
    private const string PolishedRootName = "07 - Polished Office v0.3-4 [GENERATED]";
    private const string NetworkRootName = "Online - NetworkManager (Unity Services)";
    private const string AppRootName = "Online - Login & Session UI";

    private sealed class Result
    {
        public readonly List<string> Lines = new List<string>();
        public int Errors;
        public int Warnings;

        public void Ok(string message) { Lines.Add("- [OK] " + message); }
        public void Error(string message) { Errors++; Lines.Add("- [ERROR] " + message); }
        public void Warning(string message) { Warnings++; Lines.Add("- [WARN] " + message); }
        public void Note(string message) { Lines.Add("- [INFO] " + message); }
    }

    [MenuItem("Tools/Virtual Office/Quality/1 - Validate v0.3 (READ ONLY)")]
    public static void Validate()
    {
        Result result = RunChecks();
        string report = FormatReport(result);
        Debug.Log(report);
        EditorUtility.DisplayDialog("Virtual Office v0.3 structure check",
            "Errors: " + result.Errors + " / Warnings: " + result.Warnings +
            "\n詳細はConsoleへ出力しました。\nこれは構造点検であり、ログイン・通信・見た目の合格判定ではありません。", "OK");
    }

    [MenuItem("Tools/Virtual Office/Quality/2 - Copy QA report (READ ONLY)")]
    public static void CopyReport()
    {
        Result result = RunChecks();
        EditorGUIUtility.systemCopyBuffer = FormatReport(result);
        EditorUtility.DisplayDialog("Virtual Office v0.3 QA",
            "構造点検結果をクリップボードにコピーしました。\n実機試験結果を追記して保管してください。", "OK");
    }

    private static Result RunChecks()
    {
        var result = new Result();
        result.Note("Read-only; only the ACTIVE Scene is inspected. No scene is opened or rebuilt.");
        CheckAsset<SceneAsset>(result, PreviousScene, "Rollback Scene");
        CheckAsset<SceneAsset>(result, PolishedScene, "Polished Scene");
        CheckAsset<VisualTreeAsset>(result, Base + "Online/UI/OfficeOnline.uxml", "UXML");
        CheckAsset<StyleSheet>(result, Base + "Online/UI/OfficeOnline.uss", "USS");
        CheckAsset<PanelSettings>(result, Base + "Online/UI/OfficeOnlinePanelSettings.asset", "UI PanelSettings");
        CheckAsset<ScriptableObject>(result, Generated + "OfficeV034VisualSettings.asset", "Visual Settings");
        CheckAsset<Texture2D>(result, Generated + "Textures/OakGrain.png", "Oak texture");
        CheckAsset<Texture2D>(result, Generated + "Textures/CarpetFiber.png", "Carpet texture");
        CheckAsset<Material>(result, Generated + "Materials/P_FloorOak.mat", "Floor material");
        CheckAsset<Material>(result, Generated + "Materials/P_Glass.mat", "Glass material");

        GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefab);
        if (playerPrefab == null)
            result.Error("OnlinePlayer.prefab missing: " + PlayerPrefab);
        else
        {
            result.Ok("OnlinePlayer.prefab exists");
            if (playerPrefab.GetComponent<NetworkObject>() == null)
                result.Error("OnlinePlayer.prefab lacks NetworkObject");
            else result.Ok("Player prefab NetworkObject present");
            if (playerPrefab.GetComponent<OfficeOnlinePlayer>() == null)
                result.Error("OnlinePlayer.prefab lacks OfficeOnlinePlayer");
            else result.Ok("Player movement script present");
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != PolishedScene)
        {
            result.Warning("Open OfficeOnlinePolished.unity before inspecting Scene objects. Current: " +
                (scene.IsValid() ? scene.path : "(invalid)"));
            return result;
        }

        result.Ok("Active Scene: OfficeOnlinePolished.unity");
        GameObject generated = FindRoot(scene, PolishedRootName);
        if (generated == null) result.Error("Generated polished root missing");
        else
        {
            result.Ok("Generated polished root found");
            CheckGroup(result, generated.transform, "02 - Workstations");
            CheckGroup(result, generated.transform, "03 - Glass meeting suite");
            CheckGroup(result, generated.transform, "04 - Lounge");
            CheckGroup(result, generated.transform, "05 - Reception");
        }
        GameObject networking = FindRoot(scene, NetworkRootName);
        if (networking == null) result.Error("NetworkManager root missing");
        else
        {
            NetworkManager manager = networking.GetComponent<NetworkManager>();
            if (manager == null) result.Error("NetworkManager component missing");
            else if (manager.NetworkConfig == null || manager.NetworkConfig.PlayerPrefab == null)
                result.Error("NetworkManager PlayerPrefab not assigned");
            else result.Ok("NetworkManager PlayerPrefab assigned");
        }
        GameObject appRoot = FindRoot(scene, AppRootName);
        if (appRoot == null || appRoot.GetComponent<OfficeOnlineApp>() == null)
            result.Error("OfficeOnlineApp missing from expected root");
        else result.Ok("OfficeOnlineApp present");

        GameObject uiRoot = FindRoot(scene, UIRootName);
        if (uiRoot == null) result.Error("UI Toolkit root missing");
        else
        {
            if (!uiRoot.activeSelf) result.Error("UI Toolkit root is inactive (legacy UI may be shown)");
            else result.Ok("UI Toolkit root active");
            UIDocument doc = uiRoot.GetComponent<UIDocument>();
            OfficeOnlineUi view = uiRoot.GetComponent<OfficeOnlineUi>();
            if (doc == null || doc.visualTreeAsset == null || doc.panelSettings == null)
                result.Error("UIDocument, UXML, or PanelSettings missing");
            else result.Ok("UIDocument linked to UXML and PanelSettings");
            if (view == null || !view.enabled) result.Error("OfficeOnlineUi missing or disabled");
            else result.Ok("OfficeOnlineUi component enabled");
        }

        // In Unity 6 a Build Profile may OVERRIDE EditorBuildSettings.scenes.
        // Therefore this is informational only, never a pass/fail condition.
        bool seenInGlobalList = false;
        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
        {
            if (s.path == PolishedScene && s.enabled) { seenInGlobalList = true; break; }
        }
        result.Note(seenInGlobalList
            ? "Polished Scene is enabled in Global Scene List; verify active Build Profile overrides."
            : "Polished Scene not enabled in Global Scene List; verify active Build Profile Scene List (may override global).");
        result.Note("No FPS, auth, Relay, PlayerName sync, Windows build, or network disconnect checks were performed.");
        return result;
    }

    private static GameObject FindRoot(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == name) return root;
        return null;
    }

    private static void CheckGroup(Result result, Transform parent, string name)
    {
        Transform group = parent.Find(name);
        if (group == null || !group.gameObject.activeSelf)
            result.Error("Missing/inactive polished zone: " + name);
        else result.Ok("Polished zone: " + name);
    }

    private static void CheckAsset<T>(Result result, string path, string label) where T : UnityEngine.Object
    {
        if (AssetDatabase.LoadAssetAtPath<T>(path) == null)
            result.Error(label + " missing: " + path);
        else result.Ok(label + " present");
    }

    private static string FormatReport(Result result)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Virtual Office Lite v0.3 — structural QA");
        sb.AppendLine("Unity Editor: " + Application.unityVersion);
        sb.AppendLine("Checked: " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        sb.AppendLine("Errors: " + result.Errors + " / Warnings: " + result.Warnings);
        sb.AppendLine();
        foreach (string line in result.Lines) sb.AppendLine(line);
        sb.AppendLine();
        sb.AppendLine("Manual sign-off required: login, Windows build, 2-client sync, disconnect, performance, visual QA, Git clone, licensing.");
        return sb.ToString();
    }
}
