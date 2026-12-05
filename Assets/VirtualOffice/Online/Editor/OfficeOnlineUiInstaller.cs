using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

/// <summary>
/// Non-destructive v0.3 upgrade for an EXISTING, tested OfficeOnline.unity.
/// Does not invoke OfficeOnlineSceneBuilder or replace Netcode prefab/Cloud config.
/// </summary>
public static class OfficeOnlineUiInstaller
{
    private const string Base = "Assets/VirtualOffice/Online/UI/";
    private const string ScenePath = "Assets/VirtualOffice/Scenes/Archive/OfficeOnline.unity";
    private const string PanelPath = Base + "OfficeOnlinePanelSettings.asset";
    private const string UiObjectName = "Online - UI Toolkit v0.3";

    [MenuItem("Tools/Virtual Office/Upgrade ONLINE UI to v0.3-1")]
    public static void Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("Stop Play mode before upgrading the UI."); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
        {
            EditorUtility.DisplayDialog("OfficeOnline missing", "Verify v0.2 OfficeOnline.unity exists before upgrading.", "OK");
            return;
        }
        VisualTreeAsset tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Base + "OfficeOnline.uxml");
        StyleSheet css = AssetDatabase.LoadAssetAtPath<StyleSheet>(Base + "OfficeOnline.uss");
        ThemeStyleSheet theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Base + "OfficeRuntimeTheme.tss");
        if (tree == null || css == null || theme == null)
        {
            EditorUtility.DisplayDialog("UI files missing", "Copy OfficeOnline.uxml, OfficeOnline.uss and OfficeRuntimeTheme.tss before upgrading.", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog("Upgrade UI?", "This updates OfficeOnline.unity only. Make sure your v0.2 scene is committed. The original OfficeStarter is untouched.", "Continue", "Cancel")) return;

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        OfficeOnlineApp app = Object.FindFirstObjectByType<OfficeOnlineApp>();
        if (app == null)
        {
            EditorUtility.DisplayDialog("OfficeOnlineApp missing", "Current online scene has no OfficeOnlineApp component.", "OK");
            return;
        }
        PanelSettings settings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelPath);
        if (settings == null)
        {
            settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.name = "OfficeOnlinePanelSettings";
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1366, 768);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            AssetDatabase.CreateAsset(settings, PanelPath);
        }
        settings.themeStyleSheet = theme;
        EditorUtility.SetDirty(settings);

        GameObject ui = FindUiObject(scene);
        if (ui == null) ui = new GameObject(UiObjectName);
        ui.SetActive(true);
        var document = ui.GetComponent<UIDocument>();
        if (document == null) document = ui.AddComponent<UIDocument>();
        document.panelSettings = settings;
        document.visualTreeAsset = tree;
        var controller = ui.GetComponent<OfficeOnlineUi>();
        if (controller == null) controller = ui.AddComponent<OfficeOnlineUi>();
        controller.app = app;
        controller.styleSheet = css;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = ui;
        EditorUtility.DisplayDialog("UI upgrade ready", "OfficeOnline.unity now uses UI Toolkit. Enter Play mode and verify Login > Lobby > Office. The old IMGUI remains available if the UI object is disabled.", "OK");
    }

    private static GameObject FindUiObject(Scene scene)
    {
        if (!scene.IsValid()) return null;
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == UiObjectName) return root;
        return null;
    }

    [MenuItem("Tools/Virtual Office/Restore v0.2 IMGUI (disable UI Toolkit)")]
    public static void Disable()
    {
        var ui = FindUiObject(SceneManager.GetActiveScene());
        if (ui == null)
        {
            EditorUtility.DisplayDialog("UI not found", "Open OfficeOnline.unity first.", "OK");
            return;
        }
        ui.SetActive(false);
        EditorSceneManager.MarkSceneDirty(ui.scene);
        EditorSceneManager.SaveScene(ui.scene);
        EditorUtility.DisplayDialog("Legacy UI enabled", "UI Toolkit is inactive. The original OnGUI form will be shown on Play.", "OK");
    }
}
