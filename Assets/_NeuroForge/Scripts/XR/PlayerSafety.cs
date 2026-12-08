using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;

namespace NeuroForge.XR
{
    [DefaultExecutionOrder(-230)]
    [RequireComponent(typeof(CharacterController), typeof(XROrigin))]
    public class PlayerSafety : MonoBehaviour
    {
        public LayerMask solidMask = 1 << 8;
        public float desktopSpeed = 1.5f;
        public CanvasGroup fade;
        public bool HeadBlocked { get; private set; }
        public bool TeleportAiming { get; set; }
        public float FadeAlpha => fade == null ? 0 : fade.alpha;
        XROrigin origin;
        CharacterController body;
        Vector3 safeHead;
        bool initialized;
        float nextTurn;
        XRRayInteractor[] rays;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        float nextDiagnosticTime;
        void TraceQuestLocomotion()
        {
            if (Application.isEditor || Time.unscaledTime < nextDiagnosticTime) return;
            nextDiagnosticTime = Time.unscaledTime + 2;
            var move = GetComponentInChildren<ActionBasedContinuousMoveProvider>(true);
            var action = move == null ? null : move.leftHandMoveAction.action;
            var device = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.LeftHand);
            device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out var rawStick);
            Debug.Log("[NeuroForge locomotion] rawLeft=" + rawStick + " deviceValid=" + device.isValid
                + " action=" + (action == null ? "NULL" : action.name)
                + " actionEnabled=" + (action != null && action.enabled)
                + " controls=" + (action == null ? -1 : action.controls.Count)
                + " actionValue=" + (action == null ? Vector2.zero : action.ReadValue<Vector2>())
                + " providerEnabled=" + (move != null && move.enabled)
                + " busy=" + (move != null && move.system != null && move.system.busy)
                + " blocked=" + HeadBlocked + " aiming=" + TeleportAiming
                + " capsuleEnabled=" + body.enabled + " position=" + transform.position);
        }
#endif
        public void ResetSafeHead() { initialized = false; }
        void Awake()
        {
            origin = GetComponent<XROrigin>(); body = GetComponent<CharacterController>();
            rays = GetComponentsInChildren<XRRayInteractor>(true);
#if UNITY_EDITOR
            Application.runInBackground = true;
#endif
        }
        void LateUpdate()
        {
            // A physically extended controller must not start a UI ray beyond a wall.
            foreach (var ray in rays)
                ray.enabled = !HeadBlocked && ClearPath(origin.Camera.transform.position, ray.transform.position)
                    && !Physics.CheckSphere(ray.transform.position, .03f, solidMask, QueryTriggerInteraction.Ignore);
        }
        public bool ClearPath(Vector3 a, Vector3 b) => !Physics.Linecast(a, b, solidMask, QueryTriggerInteraction.Ignore);
        public bool DestinationClear(Vector3 feet)
        {
            var capsule = body != null ? body : GetComponent<CharacterController>();
            // Anchors must remain supported by environment geometry and clear of movable props too.
            return Physics.Raycast(feet + Vector3.up * .1f, Vector3.down, .3f, solidMask, QueryTriggerInteraction.Ignore)
                && !Physics.CheckCapsule(feet + Vector3.up * .35f,
                    feet + Vector3.up * Mathf.Max(.35f, capsule.height - .3f), .28f,
                    solidMask | (1 << 10), QueryTriggerInteraction.Ignore);
        }
        void Update()
        {
            var head = origin.Camera.transform.position;
            if (!initialized) { safeHead = head; initialized = true; }
            HeadBlocked = Physics.CheckSphere(head, .12f, solidMask, QueryTriggerInteraction.Ignore) || !ClearPath(safeHead, head);
            if (!HeadBlocked) safeHead = head;
            if (fade != null) fade.alpha = Mathf.MoveTowards(fade.alpha, HeadBlocked ? 1 : 0, Time.unscaledDeltaTime * 8);
            // Tracking stays untouched. The collision capsule follows the physical head horizontally.
            if (!HeadBlocked)
            {
                var local = origin.CameraInOriginSpacePos;
                body.height = Mathf.Clamp(local.y, .9f, 2.2f);
                body.center = new Vector3(local.x, body.height * .5f + body.skinWidth, local.z);
            }
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            TraceQuestLocomotion();
#endif
#if UNITY_EDITOR || UNITY_STANDALONE
            var k = Keyboard.current;
            if (k == null || HeadBlocked || TeleportAiming || k.tKey.isPressed) return;
            var direction = new Vector2((k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0), (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0));
            var forward = Vector3.ProjectOnPlane(origin.Camera.transform.forward, Vector3.up).normalized;
            body.Move((forward * direction.y + Vector3.Cross(Vector3.up, forward) * direction.x).normalized * desktopSpeed * Time.deltaTime);
            if (Time.unscaledTime >= nextTurn && (k.qKey.isPressed || k.eKey.isPressed))
            { origin.RotateAroundCameraUsingOriginUp(k.qKey.isPressed ? -30 : 30); nextTurn = Time.unscaledTime + .3f; }
#endif
        }
    }
}
