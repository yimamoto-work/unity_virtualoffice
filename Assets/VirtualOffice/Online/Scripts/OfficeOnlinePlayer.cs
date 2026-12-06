using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// A networked capsule. Owner controls movement, all clients render the avatar.
/// NetworkTransform handles position replication. No identity/permission claims are trusted.
/// </summary>
[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(OfficeOwnerNetworkTransform))]
public sealed class OfficeOnlinePlayer : NetworkBehaviour
{
    private const int SpawnSlotCount = 10;

    [Header("Player camera (child of avatar)")]
    public Camera ownerCamera;
    [Header("Name label (3D TextMesh)")]
    public TextMesh nameLabel;
    [Min(0.1f)] public float moveSpeed = 3.5f;
    [Min(0.1f)] public float sprintMultiplier = 1.7f;
    [Min(0.01f)] public float mouseSensitivity = 0.12f;
    [Min(0.1f)] public float jumpSpeed = 7f;
    [Min(0.1f)] public float gravity = 20f;

    private readonly NetworkVariable<FixedString64Bytes> displayName =
        new NetworkVariable<FixedString64Bytes>(new FixedString64Bytes("Visitor"),
            NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    private readonly NetworkVariable<int> spawnSlot =
        new NetworkVariable<int>(-1, NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);

    private CharacterController controller;
    private float pitch;
    private float verticalVelocity;
    private bool locked;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        SetCamera(false);
        controller.enabled = false;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        displayName.OnValueChanged += NameChanged;
        RenderName(displayName.Value.ToString());
        if (IsServer) spawnSlot.Value = FindAvailableSpawnSlot();
        if (IsOwner)
        {
            controller.enabled = true;
            SetCamera(true);
            if (spawnSlot.Value >= 0)
                transform.position = GetSpawnPosition(spawnSlot.Value);
            else if (!IsServer)
                Debug.LogError("Virtual Office: no free player spawn slot is available.");
            string name = OfficeOnlineApp.Instance != null ? OfficeOnlineApp.Instance.LocalDisplayName : "Visitor";
            displayName.Value = new FixedString64Bytes(TrimName(name));
        }
    }

    private int FindAvailableSpawnSlot()
    {
        for (int slot = 0; slot < SpawnSlotCount; slot++)
        {
            bool occupied = false;
            foreach (NetworkObject networkObject in NetworkManager.Singleton.SpawnManager.SpawnedObjectsList)
            {
                if (networkObject == NetworkObject) continue;
                OfficeOnlinePlayer player = networkObject.GetComponent<OfficeOnlinePlayer>();
                if (player != null && player.spawnSlot.Value == slot)
                {
                    occupied = true;
                    break;
                }
            }
            if (!occupied) return slot;
        }

        Debug.LogError("Virtual Office: all player spawn slots are occupied.");
        return -1;
    }

    private static Vector3 GetSpawnPosition(int slot)
    {
        int column = slot % 5;
        int row = slot / 5;
        return new Vector3((column - 2) * 0.75f, 0.95f, -4.6f + row * 0.75f);
    }

    private void NameChanged(FixedString64Bytes oldName, FixedString64Bytes newName)
        => RenderName(newName.ToString());

    private static string TrimName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "Visitor";
        return name.Length > 24 ? name.Substring(0, 24) : name;
    }

    private void RenderName(string name)
    {
        if (nameLabel != null) nameLabel.text = name;
    }

    private void Update()
    {
        if (!IsSpawned || !IsOwner || !controller.enabled) return;
        if (EscapePressed()) LockCursor(false);
        if (OfficeOnlineUi.IsMenuOpen)
        {
            if (locked) LockCursor(false);
            Move(Vector3.zero, false);
            return;
        }
        if (!locked && ClickPressed() && !PointerOverMenu()) LockCursor(true);
        // Prevent movement while a text field or HUD has keyboard/pointer focus.
        if (!locked) { Move(Vector3.zero, false); return; }
        if (locked && ownerCamera != null)
        {
            Vector2 delta = MouseDelta();
            transform.Rotate(Vector3.up, delta.x * mouseSensitivity);
            pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, -80f, 80f);
            ownerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
        Vector2 input = Movement();
        Vector3 direction = (transform.right * input.x + transform.forward * input.y).normalized;
        float speed = moveSpeed * (SprintPressed() ? sprintMultiplier : 1f);
        Move(direction * speed, true);
    }

    private void Move(Vector3 horizontalVelocity, bool allowJump)
    {
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (allowJump && controller.isGrounded && JumpPressed())
            verticalVelocity = jumpSpeed;

        verticalVelocity -= gravity * Time.deltaTime;
        controller.Move((horizontalVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);
    }

    // Keeps v0.2 IMGUI operable when UI Toolkit is temporarily disabled.
    private static bool PointerOverMenu()
    {
        if (OfficeOnlineUi.HasActiveUI) return OfficeOnlineUi.IsPointerOverInterface();
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return false;
        Vector2 pos = Mouse.current.position.ReadValue();
        return pos.x < 440f && pos.y > Screen.height - 455f;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.mousePosition.x < 440f && Input.mousePosition.y > Screen.height - 455f;
#else
        return false;
#endif
    }

    private void LateUpdate()
    {
        if (nameLabel == null) return;
        var camera = Camera.main;
        if (camera != null) nameLabel.transform.rotation = Quaternion.LookRotation(
            nameLabel.transform.position - camera.transform.position);
    }

    public override void OnNetworkDespawn()
    {
        displayName.OnValueChanged -= NameChanged;
        if (IsOwner) LockCursor(false);
        base.OnNetworkDespawn();
    }

    private void OnDisable()
    {
        if (IsOwner) LockCursor(false);
    }

    private void SetCamera(bool enabled)
    {
        if (ownerCamera == null) return;
        ownerCamera.enabled = enabled;
        var audio = ownerCamera.GetComponent<AudioListener>();
        if (audio != null) audio.enabled = enabled;
    }

    private void LockCursor(bool value)
    {
        locked = value;
        Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !value;
    }

    private static Vector2 Movement()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        if (k == null) return Vector2.zero;
        return new Vector2((k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) -
                           (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0),
                           (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) -
                           (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0));
#elif ENABLE_LEGACY_INPUT_MANAGER
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#else
        return Vector2.zero;
#endif
    }
    private static Vector2 MouseDelta()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return new Vector2(Input.GetAxis("Mouse X") * 15f, Input.GetAxis("Mouse Y") * 15f);
#else
        return Vector2.zero;
#endif
    }
    private static bool SprintPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKey(KeyCode.LeftShift);
#else
        return false;
#endif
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
    private static bool ClickPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetMouseButtonDown(0);
#else
        return false;
#endif
    }

    private static bool JumpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.Space);
#else
        return false;
#endif
    }
}
