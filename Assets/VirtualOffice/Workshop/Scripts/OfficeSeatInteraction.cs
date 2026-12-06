using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public sealed class OfficeSeatInteraction : MonoBehaviour
{
    [SerializeField] private Transform seatMarker;
    [SerializeField] private Transform standMarker;
    [SerializeField] private float interactionDistance = 1.2f;

    private static OfficeSeatInteraction activeSeat;
    private CharacterController seatedController;

    private void Update()
    {
        if (activeSeat != null && activeSeat != this)
            return;

        if (!InteractPressed())
            return;

        if (activeSeat == this)
        {
            StandUp();
            return;
        }

        SitDown();
    }

    private void SitDown()
    {
        if (activeSeat != null || seatMarker == null)
            return;

        foreach (OfficeOnlinePlayer player in FindObjectsByType<OfficeOnlinePlayer>(FindObjectsSortMode.None))
        {
            if (!player.IsOwner)
                continue;

            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller == null || !controller.enabled)
                continue;

            float distance = Vector3.Distance(
                player.transform.position,
                seatMarker.position);
            if (distance > interactionDistance)
                continue;

            seatedController = controller;
            player.transform.SetPositionAndRotation(
                seatMarker.position,
                seatMarker.rotation);
            controller.enabled = false;
            activeSeat = this;
            return;
        }
    }

    private void StandUp()
    {
        Transform exitMarker = standMarker != null ? standMarker : seatMarker;
        if (seatedController == null || exitMarker == null)
        {
            Debug.LogError("Virtual Office: the active seat is missing its player or exit marker.");
            return;
        }

        seatedController.enabled = true;
        seatedController.transform.SetPositionAndRotation(
            exitMarker.position,
            exitMarker.rotation);
        seatedController = null;
        activeSeat = null;
    }

    private void OnDisable()
    {
        if (activeSeat != this)
            return;

        Transform exitMarker = standMarker != null ? standMarker : seatMarker;
        if (seatedController != null)
        {
            seatedController.enabled = true;
            if (exitMarker != null)
            {
                seatedController.transform.SetPositionAndRotation(
                    exitMarker.position,
                    exitMarker.rotation);
            }
        }

        seatedController = null;
        activeSeat = null;
    }

    private static bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.E);
#else
        return false;
#endif
    }

    private void OnDrawGizmosSelected()
    {
        if (seatMarker != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(seatMarker.position, interactionDistance);
            Gizmos.DrawWireCube(seatMarker.position, new Vector3(0.35f, 0.8f, 0.35f));
        }

        if (standMarker != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(standMarker.position, new Vector3(0.35f, 0.8f, 0.35f));
        }
    }
}
