using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class OfficeSeatSceneSetup
{
    private const string TargetScenePath =
        "Assets/VirtualOffice/Scenes/OfficeOnlineFinalCandidate.unity";
    private const float SeatMarkerHeight = 0.8f;
    private const float StandMarkerHeight = 0.95f;
    private const float MarkerForwardOffset = -0.6f;

    [MenuItem("Tools/Virtual Office/Configure Local Seating On All Chairs")]
    private static void ConfigureAllChairs()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != TargetScenePath)
        {
            Debug.LogError("Virtual Office: open the approved office scene before configuring chairs.");
            return;
        }

        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("Virtual Office: stop Play mode before configuring chairs.");
            return;
        }

        Transform[] chairs = scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .Where(item => item.name == "OfficeChair" || item.name == "GuestChair")
            .ToArray();

        if (chairs.Length == 0)
        {
            Debug.LogError("Virtual Office: no OfficeChair or GuestChair objects were found.");
            return;
        }

        if (!EditorUtility.DisplayDialog(
                "Configure Local Seating",
                "Add local seating markers and interaction components to " +
                chairs.Length + " chairs in the currently open office scene?",
                "Configure",
                "Cancel"))
            return;

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Configure local seating on all chairs");
        int undoGroup = Undo.GetCurrentGroup();

        foreach (Transform chair in chairs)
        {
            Transform seatMarker = FindOrCreateMarker(chair, "SeatMarker");
            Transform standMarker = FindOrCreateMarker(chair, "StandMarker");
            Undo.RecordObject(seatMarker, "Position seat marker");
            Undo.RecordObject(standMarker, "Position stand marker");

            if (seatMarker.localPosition == Vector3.zero)
                seatMarker.localPosition = new Vector3(0f, SeatMarkerHeight, 0f);
            if (seatMarker.localRotation == Quaternion.identity)
                seatMarker.localRotation = Quaternion.Euler(0f, 180f, 0f);

            if (standMarker.localPosition == Vector3.zero)
                standMarker.localPosition = new Vector3(0f, StandMarkerHeight, MarkerForwardOffset);
            else
                standMarker.localPosition = new Vector3(
                    standMarker.localPosition.x,
                    StandMarkerHeight,
                    standMarker.localPosition.z);

            if (standMarker.localRotation == Quaternion.identity)
                standMarker.localRotation = Quaternion.Euler(0f, 180f, 0f);

            OfficeSeatInteraction interaction = chair.GetComponent<OfficeSeatInteraction>();
            if (interaction == null)
                interaction = Undo.AddComponent<OfficeSeatInteraction>(chair.gameObject);

            SerializedObject serializedInteraction = new SerializedObject(interaction);
            serializedInteraction.FindProperty("seatMarker").objectReferenceValue = seatMarker;
            serializedInteraction.FindProperty("standMarker").objectReferenceValue = standMarker;
            serializedInteraction.FindProperty("interactionDistance").floatValue = 1.2f;
            serializedInteraction.ApplyModifiedProperties();

            PrefabUtility.RecordPrefabInstancePropertyModifications(chair);
            PrefabUtility.RecordPrefabInstancePropertyModifications(interaction);
        }

        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            Debug.LogError("Virtual Office: failed to save the configured office scene.");
        else
            Debug.Log("Virtual Office: configured local seating on " + chairs.Length + " chairs.");
    }

    private static Transform FindOrCreateMarker(Transform chair, string markerName)
    {
        for (int i = 0; i < chair.childCount; i++)
        {
            Transform child = chair.GetChild(i);
            if (child.name == markerName)
                return child;
        }

        GameObject markerObject = new GameObject(markerName);
        Undo.RegisterCreatedObjectUndo(markerObject, "Create " + markerName);
        markerObject.transform.SetParent(chair, false);
        return markerObject.transform;
    }
}
