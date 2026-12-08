using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
namespace NeuroForge.XR
{
    public class ObstructionFilter : MonoBehaviour, IXRSelectFilter
    {
        public PlayerSafety safety;
        public bool canProcess => isActiveAndEnabled;
        void OnEnable() { GetComponent<XRBaseInteractable>().selectFilters.Add(this); }
        void OnDisable() { GetComponent<XRBaseInteractable>().selectFilters.Remove(this); }
        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable)
        {
            if (interactor is XRSocketInteractor) return true;
            if (safety == null || safety.HeadBlocked) return false;
            var head = safety.GetComponent<Unity.XR.CoreUtils.XROrigin>().Camera.transform.position;
            var hand = interactor.transform.position;
            return safety.ClearPath(head, hand) && safety.ClearPath(head, transform.position) && safety.ClearPath(hand, transform.position);
        }
    }
}
