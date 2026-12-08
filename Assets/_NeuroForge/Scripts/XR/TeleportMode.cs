using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
namespace NeuroForge.XR
{
    [DefaultExecutionOrder(-220)]
    public class TeleportMode : MonoBehaviour
    {
        public GameObject normalRay, teleportRay;
        public PlayerSafety safety;
        public ContinuousMoveProviderBase move;
        public SnapTurnProviderBase turn;
        InputAction mode;
        TeleportationProvider provider;
        void Start()
        {
            provider = GetComponentInChildren<TeleportationProvider>(true);
            if (provider != null) provider.endLocomotion += TeleportFinished;
        }
        void OnDestroy() { if (provider != null) provider.endLocomotion -= TeleportFinished; }
        void TeleportFinished(LocomotionSystem system) { safety.ResetSafeHead(); }
        void OnEnable() { mode = new InputAction("Teleport aim", InputActionType.Button, "<XRController>{RightHand}/secondaryButton"); mode.AddBinding("<Keyboard>/t"); mode.Enable(); }
        void OnDisable() { mode?.Dispose(); }
        void Update()
        {
            bool aiming = mode.IsPressed() && !safety.HeadBlocked;
            safety.TeleportAiming = aiming;
            normalRay.SetActive(!aiming);
            teleportRay.SetActive(aiming);
            move.enabled = !aiming && !safety.HeadBlocked;
            turn.enabled = !aiming && !safety.HeadBlocked;
        }
    }
}
