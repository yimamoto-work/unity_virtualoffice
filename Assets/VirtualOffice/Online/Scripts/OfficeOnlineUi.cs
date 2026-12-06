using UnityEngine;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;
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
    private VisualElement loginScreen, lobbyScreen, officeScreen, officeTop, officeBottom, menuOverlay, busyBanner;
    private TextField loginName, loginPassword, inviteInput;
    private DropdownField avatarColor;
    private Label loginStatus, lobbyStatus, officeStatus, displayName, officeName, inviteCode, playerCount, busyLabel;
    private Button signInButton, registerButton, createButton, joinButton, signOutButton, leaveButton, leaveSignOutButton;
    private Button menuResumeButton, menuLeaveButton, menuSignOutButton;
    private bool menuOpen;
    public static bool IsMenuOpen => HasActiveUI && Active.menuOpen;
    private bool ready;
    private int lastScreen = -1;

    private void OnEnable()
    {
        document = GetComponent<UIDocument>();
        if (app == null) app = FindAnyObjectByType<OfficeOnlineApp>();
        VisualElement root = document.rootVisualElement;
        if (root == null || app == null) return;
        if (styleSheet != null && !root.styleSheets.Contains(styleSheet)) root.styleSheets.Add(styleSheet);

        loginScreen = root.Q<VisualElement>("vo-login-screen");
        lobbyScreen = root.Q<VisualElement>("vo-lobby-screen");
        officeScreen = root.Q<VisualElement>("vo-office-screen");
        officeTop = root.Q<VisualElement>("vo-office-top");
        officeBottom = root.Q<VisualElement>("vo-office-bottom");
        menuOverlay = root.Q<VisualElement>("vo-menu-overlay");
        busyBanner = root.Q<VisualElement>("vo-busy-banner");
        busyLabel = root.Q<Label>("vo-busy-label");
        loginName = root.Q<TextField>("vo-login-name");
        loginPassword = root.Q<TextField>("vo-login-password");
        avatarColor = root.Q<DropdownField>("vo-avatar-color");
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
        menuResumeButton = root.Q<Button>("vo-menu-resume");
        menuLeaveButton = root.Q<Button>("vo-menu-leave");
        menuSignOutButton = root.Q<Button>("vo-menu-signout");

        if (loginScreen == null || lobbyScreen == null || officeScreen == null ||
            loginName == null || loginPassword == null || avatarColor == null || inviteInput == null ||
            loginStatus == null || lobbyStatus == null || officeStatus == null ||
            displayName == null || officeName == null || inviteCode == null || playerCount == null ||
            signInButton == null || registerButton == null || createButton == null ||
            joinButton == null || signOutButton == null || leaveButton == null || leaveSignOutButton == null ||
            menuOverlay == null || menuResumeButton == null || menuLeaveButton == null || menuSignOutButton == null ||
            busyBanner == null || busyLabel == null)
        {
            Debug.LogError("Virtual Office UI: required UXML names are missing. Legacy IMGUI will be used if this component is disabled.");
            enabled = false;
            return;
        }

        loginPassword.isPasswordField = true;
        loginPassword.maxLength = 30;
        loginName.maxLength = 20;
        inviteInput.maxLength = 32;
        avatarColor.choices = new System.Collections.Generic.List<string>
        {
            "青", "赤", "緑", "オレンジ", "紫",
            "水色", "ピンク", "黄緑", "サーモン", "インディゴ"
        };
        avatarColor.index = app.PreferredAvatarColorId;
        avatarColor.RegisterValueChangedCallback(eventData =>
            app.SetPreferredAvatarColor(avatarColor.index));
        signInButton.clicked += SignIn;
        registerButton.clicked += Register;
        createButton.clicked += Create;
        joinButton.clicked += Join;
        signOutButton.clicked += SignOut;
        leaveButton.clicked += Leave;
        leaveSignOutButton.clicked += SignOut;
        menuResumeButton.clicked += Resume;
        menuLeaveButton.clicked += Leave;
        menuSignOutButton.clicked += SignOut;
        ready = true;
        Active = this;
        Render();
    }

    private void Update()
    {
        if (!ready) return;
        if (app.IsInsideOffice && !app.IsWorking && EscapePressed())
            SetMenuOpen(!menuOpen);
        if ((!app.IsInsideOffice || app.IsWorking) && menuOpen)
            SetMenuOpen(false);
        Render();
    }

    private static bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.Escape);
#else
        return false;
#endif
    }

    private void SetMenuOpen(bool value)
    {
        menuOpen = value;
        if (menuOverlay != null)
            menuOverlay.style.display = menuOpen ? DisplayStyle.Flex : DisplayStyle.None;
        // Do not pause Time.timeScale: the network session must keep ticking.
        if (menuOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void Resume() => SetMenuOpen(false);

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
            SetMenuOpen(false);
            lastScreen = screen;
        }

        bool usable = app.IsReady && !app.IsWorking;
        signInButton.SetEnabled(usable);
        registerButton.SetEnabled(usable);
        createButton.SetEnabled(usable && !app.RequiresRestart);
        joinButton.SetEnabled(usable && !app.RequiresRestart);
        signOutButton.SetEnabled(usable);
        leaveButton.SetEnabled(usable);
        leaveSignOutButton.SetEnabled(usable);
        menuResumeButton.SetEnabled(usable);
        menuLeaveButton.SetEnabled(usable);
        menuSignOutButton.SetEnabled(usable);
        busyBanner.style.display = app.IsWorking ? DisplayStyle.Flex : DisplayStyle.None;
        SetText(busyLabel, app.CurrentStatus);
        if (app.HasConnectionIssue) lobbyStatus.AddToClassList("vo-status-warning");
        else lobbyStatus.RemoveFromClassList("vo-status-warning");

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
    private void SignOut() { SetMenuOpen(false); app.RequestSignOut(); }
    private void Leave() { SetMenuOpen(false); app.RequestLeaveOffice(); }

    /// <summary>
    /// Prevent world look from taking focus when a player clicks the HUD.
    /// Screen input is bottom-left; UI Toolkit panel positions start top-left.
    /// </summary>
    public static bool IsPointerOverInterface()
    {
        if (!HasActiveUI) return false; // Legacy v0.2 fallback takes over.
        if (!Active.app.IsInsideOffice || Active.menuOpen) return true;
        if (Cursor.lockState == CursorLockMode.Locked) return false;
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
        menuOpen = false;
        if (Active == this) Active = null;
        if (signInButton != null) signInButton.clicked -= SignIn;
        if (registerButton != null) registerButton.clicked -= Register;
        if (createButton != null) createButton.clicked -= Create;
        if (joinButton != null) joinButton.clicked -= Join;
        if (signOutButton != null) signOutButton.clicked -= SignOut;
        if (leaveButton != null) leaveButton.clicked -= Leave;
        if (leaveSignOutButton != null) leaveSignOutButton.clicked -= SignOut;
        if (menuResumeButton != null) menuResumeButton.clicked -= Resume;
        if (menuLeaveButton != null) menuLeaveButton.clicked -= Leave;
        if (menuSignOutButton != null) menuSignOutButton.clicked -= SignOut;
    }
}
