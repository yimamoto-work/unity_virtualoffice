using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Adds a non-destructive USS override to the existing UIDocument at runtime.
/// The original OfficeOnline.uxml and OfficeOnline.uss remain unchanged.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public sealed class OfficeV037HudReadability : MonoBehaviour
{
    [SerializeField] private StyleSheet hudStyleSheet;
    private UIDocument document;
    private VisualElement attachedRoot;

    private void Awake() => document = GetComponent<UIDocument>();

    private void Start() => Apply();

    private void OnEnable()
    {
        if (document == null) document = GetComponent<UIDocument>();
        Apply();
    }

    private void OnDisable()
    {
        if (attachedRoot != null && hudStyleSheet != null)
            attachedRoot.styleSheets.Remove(hudStyleSheet);
        attachedRoot = null;
    }

    private void Apply()
    {
        if (document == null || hudStyleSheet == null) return;
        VisualElement root = document.rootVisualElement;
        if (root == null) return;
        if (attachedRoot != null && attachedRoot != root)
            attachedRoot.styleSheets.Remove(hudStyleSheet);
        attachedRoot = root;
        if (!root.styleSheets.Contains(hudStyleSheet))
            root.styleSheets.Add(hudStyleSheet);
    }
}
