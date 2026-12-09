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
    public int PreferredAvatarColorId { get; private set; }

    [Header("Preview camera, active before entering session")]
    public Camera previewCamera;
    public int maxPlayers = 10;

    private ISession session;
    private bool initialized;
    private bool busy;
    private bool signingOut;
    private string userName = "";
    private string password = "";
    private string joinCode = "";
    private static readonly string[] AvatarColorNames =
    {
        "青", "赤", "緑", "オレンジ", "紫",
        "水色", "ピンク", "黄緑", "サーモン", "インディゴ"
    };
    private string status = "Unity Servicesを初期化しています…";
    private Vector2 scroll;

    // v0.3-3: Session SDK lifecycle + Netcode transport monitoring.
    private bool intentionalSessionChange;
    private bool handlingDisconnect;
    private bool networkWasOnline;
    private bool connectionIssue;
    private bool requiresRestart;
    private string pendingDisconnectMessage;
    private NetworkManager observedNetworkManager;

    public bool HasConnectionIssue => connectionIssue;
    public bool RequiresRestart => requiresRestart;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        ObserveNetworkManager();
        if (session != null && !intentionalSessionChange && !handlingDisconnect)
        {
            var nm = NetworkManager.Singleton;
            if (nm != null && nm.IsListening) networkWasOnline = true;
            else if (networkWasOnline) QueueUnexpectedDisconnect("オフィスとの通信が切断されました。");
        }
        if (!string.IsNullOrEmpty(pendingDisconnectMessage) && !intentionalSessionChange && !handlingDisconnect)
        {
            string message = pendingDisconnectMessage;
            pendingDisconnectMessage = null;
            _ = HandleUnexpectedDisconnectAsync(message);
        }
    }

    private void ObserveNetworkManager()
    {
        var manager = NetworkManager.Singleton;
        if (ReferenceEquals(manager, observedNetworkManager)) return;
        if (observedNetworkManager != null)
            observedNetworkManager.OnClientDisconnectCallback -= OnNetworkClientDisconnected;
        observedNetworkManager = manager;
        if (observedNetworkManager != null)
            observedNetworkManager.OnClientDisconnectCallback += OnNetworkClientDisconnected;
    }

    private void OnNetworkClientDisconnected(ulong clientId)
    {
        var manager = observedNetworkManager;
        if (manager == null || session == null || intentionalSessionChange || handlingDisconnect) return;
        // A host may receive callbacks for remote peers: never disconnect everyone for one guest leaving.
        if (clientId != manager.LocalClientId) return;
        QueueUnexpectedDisconnect("ホストとの接続が切断されました。");
    }

    private void OnSessionStateChanged(SessionState state)
    {
        if (session == null || intentionalSessionChange || handlingDisconnect) return;
        if (state == SessionState.Deleted)
            QueueUnexpectedDisconnect("オフィスが終了しました。");
        else if (state == SessionState.Disconnected)
            QueueUnexpectedDisconnect("オフィスから切断されました。");
    }

    private void OnSessionDeleted()
    {
        if (session == null || intentionalSessionChange || handlingDisconnect) return;
        QueueUnexpectedDisconnect("ホストがオフィスを終了しました。");
    }

    private void QueueUnexpectedDisconnect(string reason)
    {
        if (string.IsNullOrEmpty(pendingDisconnectMessage)) pendingDisconnectMessage = reason;
    }

    private void AttachSession(ISession value)
    {
        session = value;
        networkWasOnline = false;
        pendingDisconnectMessage = null;
        connectionIssue = false;
        if (session != null)
        {
            session.StateChanged += OnSessionStateChanged;
            session.Deleted += OnSessionDeleted;
        }
    }

    private ISession DetachSession()
    {
        var old = session;
        if (old != null)
        {
            old.StateChanged -= OnSessionStateChanged;
            old.Deleted -= OnSessionDeleted;
        }
        session = null;
        networkWasOnline = false;
        pendingDisconnectMessage = null;
        return old;
    }

    private async Task HandleUnexpectedDisconnectAsync(string reason)
    {
        if (handlingDisconnect || intentionalSessionChange || session == null) return;
        handlingDisconnect = true;
        busy = true;
        status = "接続を確認しています…";
        var old = DetachSession();
        SetPreview(true);
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        bool timedOut = false;
        try
        {
            // A lost connection may prevent LeaveAsync completing. Do not lock the UI forever.
            Task leaveTask = old.LeaveAsync();
            Task winner = await Task.WhenAny(leaveTask, Task.Delay(8000));
            if (winner == leaveTask) await leaveTask;
            else
            {
                timedOut = true;
                _ = ObserveLateCleanupAsync(leaveTask);
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Virtual Office disconnect cleanup: " + ex.GetType().Name);
        }
        finally
        {
            var nm = NetworkManager.Singleton;
            if (nm != null && nm.IsListening) nm.Shutdown();
            busy = false;
            handlingDisconnect = false;
            connectionIssue = true;
            requiresRestart = timedOut;
            status = timedOut
                ? reason + " 後片付けが完了しませんでした。安全のためアプリを再起動してください。"
                : reason + " ロビーに戻りました。新しいオフィスを作成するか、招待コードで再入室してください。";
        }
    }

    private static async Task ObserveLateCleanupAsync(Task task)
    {
        try { await task; }
        catch (Exception ex)
        {
            Debug.LogWarning("Virtual Office late cleanup: " + ex.GetType().Name);
        }
    }

    private void OnDestroy()
    {
        DetachSession();
        if (observedNetworkManager != null)
            observedNetworkManager.OnClientDisconnectCallback -= OnNetworkClientDisconnected;
        if (Instance == this) Instance = null;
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
            status = "準備完了。検証用アカウントを作成するか、ログインしてください。";
        }
        catch (Exception ex)
        {
            status = "初期化に失敗しました: " + SafeError(ex);
            Debug.LogException(ex);
        }
    }

    private bool SignedIn => initialized && AuthenticationService.Instance.IsSignedIn;
    private bool InSession => session != null;

    // Read-only UI state. Existing UGS credentials/session APIs remain unchanged.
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
    public void SetPreferredAvatarColor(int colorId) =>
        PreferredAvatarColorId = Mathf.Clamp(colorId, 0, 9);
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
            GUILayout.Label("Avatar color");
            int selectedColor = GUILayout.SelectionGrid(
                PreferredAvatarColorId, AvatarColorNames, 5);
            if (selectedColor != PreferredAvatarColorId)
                SetPreferredAvatarColor(selectedColor);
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
            status = "ユーザー名とパスワードの長さ・形式を確認してください。";
            return;
        }
        busy = true;
        try
        {
            status = create ? "検証用アカウントを作成しています…" : "ログインしています…";
            if (create)
                await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(name, pass);
            else
                await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(name, pass);
            if (!AuthenticationService.Instance.IsSignedIn)
                throw new InvalidOperationException("Authentication succeeded but no active session was returned.");
            LocalDisplayName = name; // Display only; never use as an authorization claim.
            password = "";
            status = "ログインしました。オフィスの作成、または招待コードによる参加を選んでください。";
            connectionIssue = false;
        }
        catch (Exception ex)
        {
            status = "ログイン・登録に失敗しました: " + SafeError(ex);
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
        if (busy || !SignedIn || InSession || requiresRestart) return;
        busy = true;
        try
        {
            status = "オフィスを作成・接続しています…";
            connectionIssue = false;
            var options = new SessionOptions
            {
                MaxPlayers = Mathf.Clamp(maxPlayers, 2, 10),
                IsPrivate = true
            }.WithRelayNetwork();
            AttachSession(await MultiplayerService.Instance.CreateSessionAsync(options));
            status = "オフィスを作成しました。招待コードを共有できます。";
            SetPreview(false);
        }
        catch (Exception ex)
        {
            status = "オフィスの作成に失敗しました: " + SafeError(ex);
            connectionIssue = true;
            Debug.LogException(ex);
            SetPreview(true);
        }
        finally { busy = false; }
    }

    private async Task JoinSessionAsync()
    {
        if (busy || !SignedIn || InSession || requiresRestart) return;
        string code = joinCode.Trim();
        if (code.Length == 0) { status = "招待コードを入力してください。"; return; }
        busy = true;
        try
        {
            status = "オフィスに参加しています…";
            connectionIssue = false;
            AttachSession(await MultiplayerService.Instance.JoinSessionByCodeAsync(code));
            status = "オフィスに参加しました。";
            SetPreview(false);
        }
        catch (Exception ex)
        {
            status = "オフィスに参加できませんでした: " + SafeError(ex);
            connectionIssue = true;
            Debug.LogException(ex);
            SetPreview(true);
        }
        finally { busy = false; }
    }

    private async Task LeaveSessionAsync()
    {
        if (busy || !InSession) return;
        busy = true;
        intentionalSessionChange = true;
        bool leftSuccessfully = false;
        try
        {
            status = "退室しています…";
            var leaving = session;
            await leaving.LeaveAsync(); // Session SDK manages its network shutdown.
            leftSuccessfully = true;
            status = "退室しました。ログイン状態は維持されています。";
            connectionIssue = false;
        }
        catch (Exception ex)
        {
            status = "退室に失敗しました: " + SafeError(ex) + " 再度お試しください。";
            connectionIssue = true;
            Debug.LogException(ex);
        }
        finally
        {
            if (leftSuccessfully)
            {
                DetachSession();
                SetPreview(true);
                UnityEngine.Cursor.lockState = CursorLockMode.None;
                UnityEngine.Cursor.visible = true;
            }
            intentionalSessionChange = false;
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
                status = "退室が完了していません。退室を再試行してください。";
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
            status = "ログアウトしました。";
            connectionIssue = false;
        }
        catch (Exception ex)
        {
            status = "ログアウトに失敗しました: " + SafeError(ex);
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
