using UnityEngine;

/// <summary>
/// v0.3-4 の見た目だけを制御します。認証・通信・権限には使用しません。
/// Generated/OfficeV034VisualSettings.asset の値を変更し、Editorメニューから再生成してください。
/// </summary>
[CreateAssetMenu(fileName = "OfficeV034VisualSettings", menuName = "Virtual Office/v0.3-4 Visual Settings")]
public sealed class OfficeV034VisualSettings : ScriptableObject
{
    [Header("Design palette")]
    public Color warmWhite = new Color(0.91f, 0.93f, 0.92f, 1f);
    public Color graphite = new Color(0.13f, 0.20f, 0.25f, 1f);
    public Color accentTeal = new Color(0.10f, 0.55f, 0.56f, 1f);
    public Color oak = new Color(0.73f, 0.55f, 0.37f, 1f);
    public Color upholstery = new Color(0.30f, 0.44f, 0.47f, 1f);
    public Color foliage = new Color(0.23f, 0.44f, 0.32f, 1f);

    [Header("Optional details")]
    public bool showGlassMeetingPartitions = true;
    public bool showFeatureWalls = true;
    public bool showPlants = true;
    public bool showWayfinding = true;
    public bool showCeilingFixtures = true;
    public bool showDeskAccessories = true;

    [Header("Performance-friendly lighting")]
    public bool enableLocalLights = true;
    [Range(0.3f, 1.8f)] public float localLightIntensity = 0.9f;
    [Tooltip("OFFを推奨：Point Lightのリアルタイム影は負荷が高くなります")]
    public bool localLightShadows = false;
}
