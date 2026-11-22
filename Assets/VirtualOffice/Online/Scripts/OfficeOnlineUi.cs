using UnityEngine;
using UnityEngine.UIElements;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// UI Toolkit presentation only. No auth secrets or multiplayer networking here.
/// The existing OfficeOnlineApp remains the application controller.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public sealed class OfficeOnlineUi : MonoBehaviour
{
    public OfficeOnlineApp app;
    public StyleSheet styleSheet;

    public static OfficeOnlineUi Active { get; private set; }
    public static bool HasActiveUI => Active != null && Active.ready;

    private UIDocument document;
    private VisualElement loginScreen, lobbyScreen, officeScreen, officeTop, officeBottom;
    private TextField loginName, loginPassword, inviteInput;
    private Label loginStatus, lobbyStatus, officeStatus, displayName, officeName, inviteCode, playerCount;
    private Button signInButton, registerButton, createButton, joinButton, signOutButton, leaveButton, leaveSignOutButton;
    private bool ready;
    private int lastScreen = -1;

    private void OnEnable()
    {
        document = GetComponent<UIDocument>();
        if (app == null) app = FindFirstObjectByType<OfficeOnlineApp>();
        VisualElement root = document.rootVisualElement;
        if (root == null || app == null) return;
        if (styleSheet != null && !root.styleSheets.Contains(styleSheet)) root.styleSheets.Add(styleSheet);

        loginScreen = root.Q<VisualElement>("vo-login-screen");
        lobbyScreen = root.Q<VisualElement>("vo-lobby-screen");
        officeScreen = root.Q<VisualElement>("vo-office-screen");
        officeTop = root.Q<VisualElement>("vo-office-top");
        officeBottom = root.Q<VisualElement>("vo-office-bottom");
        loginName = root.Q<TextField>("vo-login-name");
        loginPassword = root.Q<TextField>("vo-login-password");
        inviteInput = root.Q<TextField>("vo-invite-input");
        loginStatus = root.Q<Label>("vo-login-status");
        lobbyStatus = root.Q<Label>("vo-lobby-status");
        officeStatus = root.Q<Label>("vo-office-status");
        displayName = root.Q<Label>("vo-display-name");
        officeName = root.Q<Label>("vo-office-name");
        inviteCode = root.Q<Label>("vo-invite-code");
        playerCount = root.Q<Label>("vo-player-count");
        signInButton = root.Q<Button>("vo-sign-in");
        registerButton = root.Q<Button>("vo-register");
        createButton = root.Q<Button>("vo-create");
        joinButton = root.Q<Button>("vo-join");
        signOutButton = root.Q<Button>("vo-sign-out");
        leaveButton = root.Q<Button>("vo-leave");
        leaveSignOutButton = root.Q<Button>("vo-leave-signout");

        if (loginScreen == null || lobbyScreen == null || officeScreen == null ||
            loginName == null || loginPassword == null || inviteInput == null ||
            loginStatus == null || lobbyStatus == null || officeStatus == null ||
            displayName == null || officeName == null || inviteCode == null || playerCount == null ||
            signInButton == null || registerButton == null || createButton == null ||
            joinButton == null || signOutButton == null || leaveButton == null || leaveSignOutButton == null)
        {
            Debug.LogError("Virtual Office UI: required UXML names are missing. Legacy IMGUI will be used if this component is disabled.");
            enabled = false;
            return;
        }

        loginPassword.isPasswordField = true;
        loginPassword.maxLength = 30;
        loginName.maxLength = 20;
        inviteInput.maxLength = 32;
        signInButton.clicked += SignIn;
        registerButton.clicked += Register;
        createButton.clicked += Create;
        joinButton.clicked += Join;
        signOutButton.clicked += SignOut;
        leaveButton.clicked += Leave;
        leaveSignOutButton.clicked += SignOut;
        ready = true;
        Active = this;
        Render();
    }

    private void Update()
    {
        if (ready) Render();
    }

    private void Render()
    {
        // One root is drawn, with only one logical screen visible at a time.
        int screen = !app.IsAuthenticated ? 0 : (!app.IsInsideOffice ? 1 : 2);
        if (screen != lastScreen)
        {
            loginScreen.style.display = screen == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            lobbyScreen.style.display = screen == 1 ? DisplayStyle.Flex : DisplayStyle.None;
            officeScreen.style.display = screen == 2 ? DisplayStyle.Flex : DisplayStyle.None;
            if (screen != 0) loginPassword.value = string.Empty;
            lastScreen = screen;
        }

        bool usable = app.IsReady && !app.IsWorking;
        signInButton.SetEnabled(usable);
        registerButton.SetEnabled(usable);
        createButton.SetEnabled(usable);
        joinButton.SetEnabled(usable);
        signOutButton.SetEnabled(usable);
        leaveButton.SetEnabled(usable);
        leaveSignOutButton.SetEnabled(usable);

        string state = app.CurrentStatus ?? string.Empty;
        SetText(loginStatus, state);
        SetText(lobbyStatus, state);
        SetText(officeStatus, state);
        SetText(displayName, app.LocalDisplayName);
        SetText(officeName, "Virtual Office · " + app.LocalDisplayName);
        SetText(inviteCode, app.CurrentInviteCode);
        SetText(playerCount, app.IsInsideOffice ? app.CurrentPlayerCount + " / " + app.CurrentMaxPlayers + " 人" : "—");
    }

    private static void SetText(Label target, string value)
    {
        if (target.text != value) target.text = value;
    }

    private void SignIn() => Authenticate(false);
    private void Register() => Authenticate(true);
    private void Authenticate(bool create)
    {
        // Copy the user input to the already implemented authentication controller.
        string name = loginName.value ?? string.Empty;
        string password = loginPassword.value ?? string.Empty;
        loginPassword.value = string.Empty;
        app.RequestAuthentication(name, password, create);
    }
    private void Create() => app.RequestCreateOffice();
    private void Join() => app.RequestJoinOffice(inviteInput.value);
    private void SignOut() => app.RequestSignOut();
    private void Leave() => app.RequestLeaveOffice();

    /// <summary>
    /// Prevent world look from taking focus when a player clicks the HUD.
    /// Screen input is bottom-left; UI Toolkit panel positions start top-left.
    /// </summary>
    public static bool IsPointerOverInterface()
    {
        if (!HasActiveUI) return false; // Legacy v0.2 fallback takes over.
        if (!Active.app.IsInsideOffice) return true;
        if (UnityEngine.Cursor.lockState == CursorLockMode.Locked) return false;
        IPanel panel = Active.document.rootVisualElement.panel;
        if (panel == null) return false;
        Vector2 pos = GetPointerPosition();
        Vector2 uiPoint = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(pos.x, Screen.height - pos.y));
        return Active.officeTop != null && Active.officeTop.worldBound.Contains(uiPoint) ||
               Active.officeBottom != null && Active.officeBottom.worldBound.Contains(uiPoint);
    }

    private static Vector2 GetPointerPosition()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null) return Mouse.current.position.ReadValue();
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.mousePosition;
#endif
        return Vector2.zero;
    }

    private void OnDisable()
    {
        ready = false;
        if (Active == this) Active = null;
        if (signInButton != null) signInButton.clicked -= SignIn;
        if (registerButton != null) registerButton.clicked -= Register;
        if (createButton != null) createButton.clicked -= Create;
        if (joinButton != null) joinButton.clicked -= Join;
        if (signOutButton != null) signOutButton.clicked -= SignOut;
        if (leaveButton != null) leaveButton.clicked -= Leave;
        if (leaveSignOutButton != null) leaveSignOutButton.clicked -= SignOut;
    }
}
