using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Online Office Lite demo UI. Intended for controlled workshops, NOT corporate authentication.
/// Unity Authentication handles credentials; this script never stores raw passwords on disk.
/// UI Toolkit v0.3 binds to this controller. Legacy IMGUI remains a fallback.
/// </summary>
public sealed class OfficeOnlineApp : MonoBehaviour
{
    public static OfficeOnlineApp Instance { get; private set; }
    public string LocalDisplayName { get; private set; } = "Guest";

    [Header("Preview camera, active before entering session")]
    public Camera previewCamera;
    public int maxPlayers = 5;

    private ISession session;
    private bool initialized;
    private bool busy;
    private bool signingOut;
    private string userName = "";
    private string password = "";
    private string joinCode = "";
    private string status = "Initializing Unity Services...";
    private Vector2 scroll;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private async void Start()
    {
        try
        {
            await UnityServices.InitializeAsync();
            initialized = true;
            // Never sign in anonymously. We want explicit username/password in this demo.
            // A cached session token alone does not silently enter the office.
            if (AuthenticationService.Instance.IsSignedIn)
                AuthenticationService.Instance.SignOut(true);
            else if (AuthenticationService.Instance.SessionTokenExists)
                AuthenticationService.Instance.ClearSessionToken();
            status = "Ready. Register a test account or sign in.";
        }
        catch (Exception ex)
        {
            status = "Services initialization failed: " + SafeError(ex);
            Debug.LogException(ex);
        }
    }

    private bool SignedIn => initialized && AuthenticationService.Instance.IsSignedIn;
    private bool InSession => session != null;

    // Read-only UI state. Authentication/session logic stays unchanged in v0.3-1.
    public bool IsReady => initialized;
    public bool IsWorking => busy || signingOut;
    public bool IsAuthenticated => SignedIn;
    public bool IsInsideOffice => InSession;
    public string CurrentStatus => status;
    public string CurrentInviteCode => InSession ? session.Code : string.Empty;
    public int CurrentPlayerCount => InSession ? session.PlayerCount : 0;
    public int CurrentMaxPlayers => InSession ? session.MaxPlayers : 0;

    public void RequestAuthentication(string name, string pass, bool createTestAccount)
    {
        userName = name ?? string.Empty;
        password = pass ?? string.Empty;
        _ = SignInAsync(createTestAccount);
    }
    public void RequestCreateOffice() => _ = CreateSessionAsync();
    public void RequestJoinOffice(string code)
    {
        joinCode = code ?? string.Empty;
        _ = JoinSessionAsync();
    }
    public void RequestLeaveOffice() => _ = LeaveSessionAsync();
    public void RequestSignOut() => _ = SignOutAsync();

    private void OnGUI()
    {
        // Safety fallback: the old screen remains available if the UI Document is missing.
        if (OfficeOnlineUi.HasActiveUI) return;
        float width = Mathf.Min(410f, Screen.width - 20f);
        var panel = new Rect(10f, 10f, width, Mathf.Min(Screen.height - 20f, 440f));
        GUILayout.BeginArea(panel, GUI.skin.box);
        scroll = GUILayout.BeginScrollView(scroll);
        GUILayout.Label("Virtual Office Lite | Online Demo");
        GUILayout.Label(status);
        GUI.enabled = initialized && !busy;

        if (!SignedIn)
        {
            GUILayout.Label("Username (3–20 letters, digits, . - @ _)");
            userName = GUILayout.TextField(userName, 20);
            GUILayout.Label("Password (8–30, uppercase/lowercase/number/symbol)");
            password = GUILayout.PasswordField(password, '*', 30);
            if (GUILayout.Button("Sign in")) _ = SignInAsync(false);
            if (GUILayout.Button("Create TEST account (demo only)")) _ = SignInAsync(true);
            GUILayout.Label("Do NOT use company IDs/passwords or personal accounts.");
        }
        else if (!InSession)
        {
            GUILayout.Label("Signed in as: " + LocalDisplayName);
            if (GUILayout.Button("Create private office")) _ = CreateSessionAsync();
            GUILayout.Label("Session join code");
            joinCode = GUILayout.TextField(joinCode, 32);
            if (GUILayout.Button("Join office by code")) _ = JoinSessionAsync();
            if (GUILayout.Button("Sign out")) _ = SignOutAsync();
        }
        else
        {
            GUILayout.Label("Signed in as: " + LocalDisplayName);
            GUILayout.Label("Invite code: " + session.Code);
            GUILayout.Label("Players: " + session.PlayerCount + " / " + session.MaxPlayers);
            GUILayout.Label("WASD to move. Mouse to look. Esc releases the mouse.");
            if (GUILayout.Button("Leave office")) _ = LeaveSessionAsync();
            if (GUILayout.Button("Leave and sign out")) _ = SignOutAsync();
        }
        GUI.enabled = true;
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    private async Task SignInAsync(bool create)
    {
        if (busy || !initialized || SignedIn) return;
        string name = userName.Trim();
        string pass = password;
        if (name.Length < 3 || pass.Length < 8)
        {
            status = "Check username/password length and format.";
            return;
        }
        busy = true;
        try
        {
            status = create ? "Creating TEST account..." : "Signing in...";
            if (create)
                await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(name, pass);
            else
                await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(name, pass);
            if (!AuthenticationService.Instance.IsSignedIn)
                throw new InvalidOperationException("Authentication succeeded but no active session was returned.");
            LocalDisplayName = name; // Display only; never use as an authorization claim.
            password = "";
            status = "Signed in. Create an office or enter a join code.";
        }
        catch (Exception ex)
        {
            status = "Authentication failed: " + SafeError(ex);
            Debug.LogException(ex);
        }
        finally
        {
            password = ""; // Don't keep the entered password in the UI state after a request.
            busy = false;
        }
    }

    private async Task CreateSessionAsync()
    {
        if (busy || !SignedIn || InSession) return;
        busy = true;
        try
        {
            status = "Creating office and starting Relay...";
            var options = new SessionOptions
            {
                MaxPlayers = Mathf.Clamp(maxPlayers, 2, 8),
                IsPrivate = true
            }.WithRelayNetwork();
            session = await MultiplayerService.Instance.CreateSessionAsync(options);
            status = "Office created. Share invite code with test participants.";
            SetPreview(false);
        }
        catch (Exception ex)
        {
            status = "Create failed: " + SafeError(ex);
            Debug.LogException(ex);
            SetPreview(true);
        }
        finally { busy = false; }
    }

    private async Task JoinSessionAsync()
    {
        if (busy || !SignedIn || InSession) return;
        string code = joinCode.Trim();
        if (code.Length == 0) { status = "Enter a join code."; return; }
        busy = true;
        try
        {
            status = "Joining office...";
            session = await MultiplayerService.Instance.JoinSessionByCodeAsync(code);
            status = "Joined office.";
            SetPreview(false);
        }
        catch (Exception ex)
        {
            status = "Join failed: " + SafeError(ex);
            Debug.LogException(ex);
            SetPreview(true);
        }
        finally { busy = false; }
    }

    private async Task LeaveSessionAsync()
    {
        if (busy || !InSession) return;
        busy = true;
        bool leftSuccessfully = false;
        try
        {
            status = "Leaving office...";
            var leaving = session;
            await leaving.LeaveAsync(); // Session SDK shuts down its associated network.
            leftSuccessfully = true;
            status = "Left office. You are still signed in.";
        }
        catch (Exception ex)
        {
            status = "Leave returned an error: " + SafeError(ex);
            Debug.LogException(ex);
        }
        finally
        {
            if (leftSuccessfully)
            {
                session = null;
                SetPreview(true);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            busy = false;
        }
    }

    private async Task SignOutAsync()
    {
        if (busy || signingOut || !SignedIn) return;
        signingOut = true;
        if (InSession)
        {
            await LeaveSessionAsync();
            if (InSession)
            {
                status = "Cannot sign out until the session is left. Retry leave or stop Play.";
                signingOut = false;
                return;
            }
        }
        try
        {
            // Clear token so another workshop user can use the same PC.
            AuthenticationService.Instance.SignOut(true);
            LocalDisplayName = "Guest";
            password = "";
            status = "Signed out.";
        }
        catch (Exception ex)
        {
            status = "Sign-out failed: " + SafeError(ex);
            Debug.LogException(ex);
        }
        finally { signingOut = false; SetPreview(true); }
    }

    private void SetPreview(bool enabled)
    {
        if (previewCamera != null) previewCamera.enabled = enabled;
        var listener = previewCamera != null ? previewCamera.GetComponent<AudioListener>() : null;
        if (listener != null) listener.enabled = enabled;
    }

    private static string SafeError(Exception ex)
    {
        // SDK exception messages may contain internal details: only show type to users.
        return ex.GetType().Name + " (see Unity Console)";
    }
}
