using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
namespace NeuroForge.Laboratory
{
    public class CleaningSocket : XRSocketInteractor
    {
        public CleaningExperience experience;
        public CleaningOperation operation;
        public int recordId=-1,column=-1;
        public Transform snapPoint;
        public bool output;
        public Renderer compatibleGlow;
        public bool Accept(CleaningPiece piece,bool hovering=false)
        {
            if(!piece || !experience.Ready || piece.Consumed || (!hovering && piece.Held) || piece.AtHome || piece.Docked || !experience.Visible(this))return false;
            if(output)return experience.Practice.Stage==1 && experience.Practice.PendingRecord==piece.recordId && experience.Practice.PendingColumn==piece.column;
            if(operation==CleaningOperation.Return)return piece.recordId==recordId && piece.column==column;
            // The broad trigger includes a tray's offset ROW handle; the record itself
            // must still be released near the visible opening.
            if(piece.column<0 && Vector3.Distance(piece.transform.position,snapPoint.position)>.40f)return false;
            return !experience.Busy && experience.Practice.Accepts(operation,piece.recordId,piece.column) && experience.Visible(this);
        }
        public override bool CanHover(IXRHoverInteractable interactable)=>Accept(interactable.transform.GetComponent<CleaningPiece>(),true) && base.CanHover(interactable);
        public override bool CanSelect(IXRSelectInteractable interactable)=>Accept(interactable.transform.GetComponent<CleaningPiece>()) && base.CanSelect(interactable);
        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {base.OnSelectEntered(args);experience.Enqueue(this,args.interactableObject.transform.GetComponent<CleaningPiece>());}
        protected override void OnHoverEntered(HoverEnterEventArgs args){base.OnHoverEntered(args);if(compatibleGlow)compatibleGlow.enabled=true;}
        protected override void OnHoverExited(HoverExitEventArgs args){base.OnHoverExited(args);if(compatibleGlow)compatibleGlow.enabled=false;}
    }
}
