using System.Linq;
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
        [Tooltip("Forgiving drop half-extents in world metres, aligned with this bin.")]
        public Vector3 rowDropHalfExtents=new Vector3(.45f,.35f,.40f);
        [Tooltip("Extra world metres left/right, above, and front/back. Does not enlarge solid colliders.")]
        public Vector3 rowDropPadding=new Vector3(.25f,.40f,.25f);
        public bool Accept(CleaningPiece piece,bool hovering=false)
        {
            if(!piece || !experience.Ready || piece.Consumed || (piece.rowCarry && piece.rowCarry.IsReturning) || (!hovering && piece.Held) || piece.AtHome || piece.Docked || !experience.Visible(this))return false;
            if(output)return experience.Practice.Stage==1 && experience.Practice.PendingRecord==piece.recordId && experience.Practice.PendingColumn==piece.column;
            if(operation==CleaningOperation.Return)return piece.recordId==recordId && piece.column==column;
            if((piece.column<0)!=(name=="RowInsertionZone"))return false;
            // The broad trigger includes a tray's offset ROW handle; the record itself
            // must still be released near the visible opening.
            if(piece.column<0)
            {
                if(!RowDropVolume.Contains(transform,snapPoint.position,rowDropHalfExtents,rowDropPadding,piece.transform.position))return false;
            }
            return !experience.Busy && experience.Practice.Accepts(operation,piece.recordId,piece.column) && experience.Visible(this);
        }
        public override bool CanHover(IXRHoverInteractable interactable)=>Accept(interactable.transform.GetComponent<CleaningPiece>(),true) && base.CanHover(interactable);
        public override bool CanSelect(IXRSelectInteractable interactable)=>Accept(interactable.transform.GetComponent<CleaningPiece>()) && base.CanSelect(interactable);
        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {base.OnSelectEntered(args);experience.Enqueue(this,args.interactableObject.transform.GetComponent<CleaningPiece>());}
        protected override void OnHoverEntered(HoverEnterEventArgs args){base.OnHoverEntered(args);if(compatibleGlow)compatibleGlow.enabled=true;}
        protected override void OnHoverExited(HoverExitEventArgs args){base.OnHoverExited(args);if(compatibleGlow)compatibleGlow.enabled=false;}
        void LateUpdate()
        {
            if(name!="RowInsertionZone" || !compatibleGlow || !experience)return;
            compatibleGlow.enabled=experience.Pieces.Any(p=>p.column<0 && p.Held && Accept(p,true));
        }
    }
}
