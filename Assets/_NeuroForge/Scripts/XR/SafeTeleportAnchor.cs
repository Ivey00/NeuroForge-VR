using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
namespace NeuroForge.XR
{
    public class SafeTeleportAnchor : TeleportationAnchor
    {
        public PlayerSafety safety;
        public bool CanReach()
        {
            if (safety == null || safety.HeadBlocked || teleportAnchorTransform == null) return false;
            var head = safety.GetComponent<Unity.XR.CoreUtils.XROrigin>().Camera.transform.position;
            var feet = teleportAnchorTransform.position;
            return safety.ClearPath(head, feet + Vector3.up * 1.2f) && safety.DestinationClear(feet);
        }
        protected override bool GenerateTeleportRequest(IXRInteractor interactor, RaycastHit hit, ref TeleportRequest request)
        {
            if (!CanReach()) return false;
            return base.GenerateTeleportRequest(interactor, hit, ref request);
        }
    }
}
