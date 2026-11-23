using UnityEngine;

/// <summary>
/// Editor-time design options for the v0.3-2 visual-only office overlay.
/// This asset is never used for authentication or network authority.
/// </summary>
[CreateAssetMenu(fileName = "OfficeV032StyleSettings", menuName = "Virtual Office/v0.3-2 Style Settings")]
public sealed class OfficeV032StyleSettings : ScriptableObject
{
    [Header("Color palette (edit, then Rebuild Styled Decor)")]
    public Color accent = new Color(0.11f, 0.68f, 0.71f, 1f);
    public Color navy = new Color(0.10f, 0.18f, 0.29f, 1f);
    public Color warmWood = new Color(0.68f, 0.49f, 0.32f, 1f);
    public Color wallDetail = new Color(0.89f, 0.93f, 0.94f, 1f);
    public Color plantLeaf = new Color(0.22f, 0.56f, 0.37f, 1f);

    [Header("Decorative groups")]
    public bool showReception = true;
    public bool showWindowPanels = true;
    public bool showPlants = true;
    public bool showFloorAccents = true;
    public bool showWallSigns = true;
    public bool showCeilingLights = true;

    [Header("Performance")]
    [Tooltip("Keep false for small Windows/Editor workshops unless lighting is tested.")]
    public bool decorativePointLightShadows = false;
}
