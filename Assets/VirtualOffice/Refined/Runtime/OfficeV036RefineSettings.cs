using UnityEngine;

/// <summary>
/// v0.3-6 の表示専用パラメータ。通信、認証、Prefabアセットは変更しない。
/// Inspectorで変更後、対応するEditorメニューを再実行する。
/// </summary>
[CreateAssetMenu(fileName = "OfficeV036RefineSettings", menuName = "Virtual Office/v0.3-6 Refine Settings")]
public sealed class OfficeV036RefineSettings : ScriptableObject
{
    [Header("Ceiling")]
    [Tooltip("v0.3-5 の面とほぼ重なる天井継ぎ目を非表示にする")]
    public bool hideProblematicCeilingSeams = true;

    [Header("Lighting")]
    [Range(0.0f, 1.5f)] public float fillLightIntensity = 0.46f;
    [Range(1f, 8f)] public float fillLightRange = 4.4f;
    public Color fillLightColor = new Color(1.0f, 0.94f, 0.84f, 1f);
    public bool seatFixturesAgainstCeiling = true;

    [Header("Chairs")]
    [Tooltip("椅子Prefabの前方はローカル-Z方向。着席者が机へ向くようルートのみ回転")]
    public bool faceWorkChairsToDesks = true;
    public bool faceMeetingChairsToTable = true;

    [Header("Signs")]
    public bool rebuildSigns = true;
    [Tooltip("実画面でこの看板のみ左右逆に見える時だけON") ]
    public bool flipVirtualOfficeSign = false;
    public bool flipWorkspaceSign = false;
    public bool flipMeetingSign = false;
    public bool flipLoungeSign = false;
}
