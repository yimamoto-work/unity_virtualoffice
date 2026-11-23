using UnityEngine;

/// <summary>
/// v0.3-7 visual finishing settings. Affects only OfficeOnlineFinalCandidate.unity.
/// Does not modify any shared prefab asset or the previous scene.
/// </summary>
public sealed class OfficeV037FinalSettings : ScriptableObject
{
    [Header("Workstations")]
    public bool hideOversizedAcousticDivider = true;
    public bool alignWorkChairsToDesks = true;
    [Range(0.95f, 1.45f)] public float workChairDistance = 1.16f;
    public bool faceMeetingChairsToTable = true;

    [Header("Reception")]
    public bool moveReceptionPlanter = true;
    public Vector3 receptionPlanterOriginalPosition = new Vector3(8.05f, 0f, -1.43f);
    public Vector3 receptionPlanterDestination = new Vector3(8.05f, 0f, -5.50f);
    [Range(0.25f, 1.5f)] public float planterSourceTolerance = 0.65f;

    [Header("Readability")]
    public bool installHudReadabilityOverride = true;
}
