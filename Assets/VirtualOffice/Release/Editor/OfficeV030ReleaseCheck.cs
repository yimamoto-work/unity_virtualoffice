using System;
using System.Collections.Generic;
using System.Text;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

/// <summary>
/// Virtual Office Lite v0.3.0: read-only structural QA for the FINAL candidate.
/// Does not open, save, modify or rebuild scenes, prefabs, assets or Unity Cloud configuration.
/// </summary>
public static class OfficeV030ReleaseCheck
{
    private const string Base = "Assets/VirtualOffice/";
    private const string FinalScene = Base + "Scenes/OfficeOnlineFinalCandidate.unity";
    private const string RollbackScene = Base + "Scenes/Archive/OfficeOnlineRefined.unity";
    private const string PlayerPrefab = Base + "Prefabs/OnlinePlayer.prefab";
    private const string RoomShellRoot = "Room shell - 床・壁・基本形状";
    private const string OfficeLayoutRoot = "Office layout - 家具・各エリア";
    private const string InteriorLightingRoot = "Interior & lighting - 内装・天井・照明";
    private const string WayfindingRoot = "Signs & wayfinding - 案内サイン・ロゴ";
    private const string NetworkRoot = "Online - NetworkManager (Unity Services)";
    private const string AppRoot = "Online - Login & Session UI";
    private const string UIRoot = "Online - UI Toolkit v0.3";

    private sealed class Report
    {
        public readonly List<string> Lines = new List<string>();
        public int Errors;
        public int Warnings;
        public void Ok(string s) { Lines.Add("- [OK] " + s); }
        public void Error(string s) { Errors++; Lines.Add("- [ERROR] " + s); }
        public void Warning(string s) { Warnings++; Lines.Add("- [WARN] " + s); }
        public void Info(string s) { Lines.Add("- [INFO] " + s); }
    }

    [MenuItem("Tools/Virtual Office/Release v0.3/Validate ACTIVE final scene (READ ONLY)")]
    public static void Validate()
    {
        Report result = Check();
        Debug.Log(Format(result));
        EditorUtility.DisplayDialog("Virtual Office v0.3.0 structural QA",
            "Errors: " + result.Errors + " / Warnings: " + result.Warnings +
            "\n詳しい結果はConsoleを確認してください。\n実機の認証・通信・外観・Windows Buildは別テストです。", "OK");
    }

    [MenuItem("Tools/Virtual Office/Release v0.3/Copy ACTIVE final QA report (READ ONLY)")]
    public static void CopyReport()
    {
        EditorGUIUtility.systemCopyBuffer = Format(Check());
        EditorUtility.DisplayDialog("Virtual Office v0.3.0", "QAレポートをコピーしました。", "OK");
    }

    private static Report Check()
    {
        var r = new Report();
        r.Info("Read-only. Only the ACTIVE Scene is inspected; no other Scene is opened.");
        CheckAsset<SceneAsset>(r, FinalScene, "Final candidate Scene");
        CheckAsset<SceneAsset>(r, RollbackScene, "Rollback Scene");
        CheckAsset<VisualTreeAsset>(r, Base + "Online/UI/OfficeOnline.uxml", "UXML");
        CheckAsset<StyleSheet>(r, Base + "Online/UI/OfficeOnline.uss", "USS");
        CheckAsset<PanelSettings>(r, Base + "Online/UI/OfficeOnlinePanelSettings.asset", "UI PanelSettings");
        CheckAsset<StyleSheet>(r, Base + "Final/UI/OfficeV037HudReadable.uss", "HUD style override");
        CheckAsset<ScriptableObject>(r, Base + "Polished/Generated/OfficeV034VisualSettings.asset", "Visual settings");
        CheckAsset<Texture2D>(r, Base + "Polished/Generated/Textures/OakGrain.png", "Oak texture");
        CheckAsset<Texture2D>(r, Base + "Polished/Generated/Textures/CarpetFiber.png", "Carpet texture");
        CheckAsset<Material>(r, Base + "Polished/Generated/Materials/P_FloorOak.mat", "Floor material");
        CheckAsset<Material>(r, Base + "Polished/Generated/Materials/P_Glass.mat", "Glass material");

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefab);
        if (prefab == null) r.Error("OnlinePlayer.prefab missing");
        else
        {
            r.Ok("OnlinePlayer.prefab present");
            if (prefab.GetComponent<NetworkObject>() == null) r.Error("Player NetworkObject missing");
            else r.Ok("Player NetworkObject present");
            if (prefab.GetComponent<OfficeOnlinePlayer>() == null) r.Error("OfficeOnlinePlayer component missing");
            else r.Ok("OfficeOnlinePlayer component present");
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != FinalScene)
        {
            r.Error("Open OfficeOnlineFinalCandidate.unity first. Active: " +
                (scene.IsValid() ? scene.path : "(invalid)"));
            return r;
        }
        r.Ok("Active Scene: OfficeOnlineFinalCandidate.unity");

        CheckRoot(r, scene, RoomShellRoot, "Room structure");
        CheckRoot(r, scene, InteriorLightingRoot, "Interior and lighting");
        CheckRoot(r, scene, WayfindingRoot, "Signs and wayfinding");
        GameObject layout = CheckRoot(r, scene, OfficeLayoutRoot, "Office layout");
        if (layout != null)
        {
            CheckGroup(r, layout.transform, "02 - Workstations");
            CheckGroup(r, layout.transform, "03 - Glass meeting suite");
            CheckGroup(r, layout.transform, "04 - Lounge");
            CheckGroup(r, layout.transform, "05 - Reception");
        }

        GameObject network = FindRoot(scene, NetworkRoot);
        if (network == null) r.Error("NetworkManager root missing");
        else
        {
            NetworkManager manager = network.GetComponent<NetworkManager>();
            if (manager == null) r.Error("NetworkManager component missing");
            else if (manager.NetworkConfig == null || manager.NetworkConfig.PlayerPrefab == null)
                r.Error("NetworkManager PlayerPrefab reference missing");
            else r.Ok("NetworkManager PlayerPrefab reference present");
        }
        GameObject app = FindRoot(scene, AppRoot);
        if (app == null || app.GetComponent<OfficeOnlineApp>() == null)
            r.Error("OfficeOnlineApp missing");
        else r.Ok("OfficeOnlineApp present");

        GameObject ui = FindRoot(scene, UIRoot);
        if (ui == null) r.Error("UI Toolkit root missing");
        else
        {
            if (!ui.activeInHierarchy) r.Error("UI Toolkit root is inactive");
            else r.Ok("UI Toolkit root active");
            UIDocument document = ui.GetComponent<UIDocument>();
            OfficeOnlineUi view = ui.GetComponent<OfficeOnlineUi>();
            if (document == null || document.visualTreeAsset == null || document.panelSettings == null)
                r.Error("UIDocument/UXML/PanelSettings reference missing");
            else r.Ok("UIDocument and assets linked");
            if (view == null || !view.enabled) r.Error("OfficeOnlineUi component missing or disabled");
            else r.Ok("OfficeOnlineUi active");
            if (ui.GetComponent<OfficeV037HudReadability>() == null)
                r.Warning("Optional HUD readability component not found; check actual HUD appearance");
            else r.Ok("HUD readability component present");
        }

        bool enabledInGlobal = false;
        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
            if (s.path == FinalScene && s.enabled) { enabledInGlobal = true; break; }
        r.Info(enabledInGlobal
            ? "Final Scene is enabled in Global Scene List; verify active Windows Build Profile override."
            : "Final Scene is not enabled in Global Scene List; verify active Windows Build Profile Scene List (may override). ");
        r.Info("NOT tested: Windows build, Authentication, Sessions, Relay, 2-client sync, disconnect, FPS, visuals, clean clone, licensing.");
        return r;
    }

    private static void CheckAsset<T>(Report r, string path, string label) where T : UnityEngine.Object
    {
        if (AssetDatabase.LoadAssetAtPath<T>(path) == null) r.Error(label + " missing: " + path);
        else r.Ok(label + " present");
    }

    private static GameObject FindRoot(Scene scene, string name)
    {
        foreach (GameObject obj in scene.GetRootGameObjects())
            if (obj.name == name) return obj;
        return null;
    }

    private static GameObject CheckRoot(Report r, Scene scene, string name, string label)
    {
        GameObject root = FindRoot(scene, name);
        if (root == null) r.Error(label + " root missing: " + name);
        else r.Ok(label + " root present");
        return root;
    }

    private static void CheckGroup(Report r, Transform parent, string name)
    {
        Transform target = parent.Find(name);
        if (target == null || !target.gameObject.activeInHierarchy) r.Error("Zone missing/inactive: " + name);
        else r.Ok("Zone present: " + name);
    }

    private static string Format(Report r)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Virtual Office Lite v0.3.0 — FINAL structural QA");
        sb.AppendLine("Unity Editor: " + Application.unityVersion);
        sb.AppendLine("Checked: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        sb.AppendLine("Errors: " + r.Errors + " / Warnings: " + r.Warnings);
        sb.AppendLine();
        foreach (string line in r.Lines) sb.AppendLine(line);
        sb.AppendLine();
        sb.AppendLine("This is a STRUCTURAL-only check; runtime, network, build, and licensing are not covered.");
        return sb.ToString();
    }
}
