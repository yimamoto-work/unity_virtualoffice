using UnityEngine;

/// <summary>
/// v0.3-5 新Scene内の建築・照明・サインだけの表示設定。
/// Authentication / Sessions / Netcode には影響しない。
/// </summary>
[CreateAssetMenu(fileName = "OfficeV035InteriorSettings", menuName = "Virtual Office/v0.3-5 Interior Settings")]
public sealed class OfficeV035InteriorSettings : ScriptableObject
{
    [Header("Interior palette")]
    public Color ceilingColor = new Color(0.92f, 0.94f, 0.93f, 1f);
    public Color trimColor = new Color(0.16f, 0.25f, 0.29f, 1f);
    public Color warmLightColor = new Color(1f, 0.93f, 0.82f, 1f);
    public Color accentColor = new Color(0.10f, 0.55f, 0.56f, 1f);

    [Header("Architecture")]
    public bool showCeiling = true;
    public bool showCeilingBeams = true;
    public bool showWallFrames = true;
    public bool movePreviewCameraInside = true;

    [Header("Lighting (keep lightweight)")]
    public bool showCeilingLightFixtures = true;
    public bool enableFillLights = true;
    [Range(0.35f, 1.60f)] public float fillLightIntensity = 0.9f;

    [Header("Wayfinding")]
    public bool replaceSmallOrMirroredSigns = true;
}
