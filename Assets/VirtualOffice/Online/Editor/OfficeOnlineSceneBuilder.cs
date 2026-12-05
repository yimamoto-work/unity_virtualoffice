using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

/// <summary>
/// Generates a SEPARATE online scene, never overwrites OfficeStarter.unity.
/// Requires the Authentication, Multiplayer Services and NGO packages to be installed FIRST.
/// </summary>
public static class OfficeOnlineSceneBuilder
{
    private const string Root = "Assets/VirtualOffice";
    private const string Starter = Root + "/Scenes/OfficeStarter.unity";
    private const string Online = Root + "/Scenes/Archive/OfficeOnline.unity";
    private const string Prefabs = Root + "/Prefabs";
    private const string PlayerPrefab = Prefabs + "/OnlinePlayer.prefab";

    [MenuItem("Tools/Virtual Office/Build ONLINE Office Lite")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Starter) == null)
        {
            EditorUtility.DisplayDialog("Missing Starter", "Build Starter Office first, then retry.", "OK");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Online) != null &&
            !EditorUtility.DisplayDialog("Replace ONLINE scene?",
                "OfficeOnline.unity will be overwritten. Original OfficeStarter.unity is NOT modified.",
                "Overwrite Online", "Cancel")) return;

        EnsureFolder(Root, "Prefabs");
        GameObject prefab = CreatePlayerPrefab();
        // Open the offline scene, adapt its contents, save to a NEW location.
        Scene scene = EditorSceneManager.OpenScene(Starter, OpenSceneMode.Single);
        GameObject localPlayer = GameObject.Find("05 - Player (WASD + mouse)");
        if (localPlayer != null) UnityEngine.Object.DestroyImmediate(localPlayer);
        // Static office and lighting are inherited from the verified offline scene.
        GameObject networking = new GameObject("Online - NetworkManager (Unity Services)");
        var transport = networking.AddComponent<UnityTransport>();
        var network = networking.AddComponent<NetworkManager>();
        network.NetworkConfig.NetworkTransport = transport;
        network.NetworkConfig.PlayerPrefab = prefab;
        network.NetworkConfig.EnableSceneManagement = false; // one-scene workshop, no scene transitions

        GameObject bootstrap = new GameObject("Online - Login & Session UI");
        var app = bootstrap.AddComponent<OfficeOnlineApp>();
        var preview = new GameObject("Office Preview Camera");
        preview.transform.position = new Vector3(0f, 9f, -13f);
        preview.transform.rotation = Quaternion.Euler(30f, 0f, 0f);
        preview.tag = "MainCamera";
        app.previewCamera = preview.AddComponent<Camera>();
        preview.AddComponent<AudioListener>();

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, Online))
        {
            Debug.LogError("Failed to save online scene: " + Online);
            return;
        }
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = bootstrap;
        EditorGUIUtility.PingObject(bootstrap);
        EditorUtility.DisplayDialog("Online scene created",
            "Saved " + Online + " and " + PlayerPrefab +
            "\n\nLink project to Unity Services and enable Username/Password, then press Play.\n" +
            "Add OfficeOnline.unity to Build Profiles > Scene List for Windows build.", "OK");
    }

    private static GameObject CreatePlayerPrefab()
    {
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefab);
        if (existing != null) return existing;

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        try
        {
            player.name = "OnlinePlayer";
            player.transform.position = new Vector3(0f, 0.95f, -4.6f);
            var capsule = player.GetComponent<CapsuleCollider>();
            if (capsule != null) UnityEngine.Object.DestroyImmediate(capsule);
            var renderer = player.GetComponent<Renderer>();
            Material material = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Materials/M_Blue.mat");
            if (renderer != null && material != null) renderer.sharedMaterial = material;

            var character = player.AddComponent<CharacterController>();
            character.height = 1.8f;
            character.radius = 0.3f;
            character.center = Vector3.zero;

            player.AddComponent<NetworkObject>();
            player.AddComponent<OfficeOwnerNetworkTransform>();
            var behavior = player.AddComponent<OfficeOnlinePlayer>();

            var cameraObject = new GameObject("Owner Camera");
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 74f;
            cameraObject.AddComponent<AudioListener>();
            behavior.ownerCamera = camera;

            var nameObject = new GameObject("Name (local label; unverified)");
            nameObject.transform.SetParent(player.transform, false);
            nameObject.transform.localPosition = new Vector3(0f, 1.30f, 0f);
            var label = nameObject.AddComponent<TextMesh>();
            label.text = "Visitor";
            label.fontSize = 48;
            label.characterSize = 0.028f;
            label.anchor = TextAnchor.MiddleCenter;
            label.color = Color.white;
            behavior.nameLabel = label;

            return PrefabUtility.SaveAsPrefabAsset(player, PlayerPrefab);
        }
        finally { UnityEngine.Object.DestroyImmediate(player); }
    }

    private static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
            AssetDatabase.CreateFolder(parent, child);
    }
}
