using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
namespace NeuroForge.Laboratory
{
    public class DatasetImportSocket : XRSocketInteractor
    {
        public DataImportExperience experience;
        [Tooltip("Opening dimensions in the socket's local space; follow the machine scale.")]
        public Vector2 openingSize=new Vector2(.35f,.10f);
        public Pose ReleasePose {get;private set;}
        public Vector3 ReleaseScale {get;private set;}
        public float OpeningWidth => transform.TransformVector(Vector3.right*openingSize.x).magnitude;
        public void PrepareForSheet()
        {
            var paper=experience.sheet;var shape=GetComponent<SphereCollider>();
            float scale=Mathf.Max(transform.lossyScale.x,transform.lossyScale.y,transform.lossyScale.z);
            if(shape)shape.radius=Mathf.Clamp(paper.WorldSize.y*.65f,.22f,.65f)/scale;
            if(attachTransform!=transform)
            {
                attachTransform.rotation=transform.rotation;
                attachTransform.position=transform.position+transform.up*(paper.WorldSize.y*.5f+.015f)
                    -transform.rotation*Vector3.Scale(paper.PaperCollider.center,paper.transform.lossyScale);
            }
        }
        protected override void OnSelectEntering(SelectEnterEventArgs args)
        {
            ReleasePose=new Pose(args.interactableObject.transform.position,args.interactableObject.transform.rotation);
            ReleaseScale=args.interactableObject.transform.lossyScale;base.OnSelectEntering(args);
        }
        public override bool CanHover(IXRHoverInteractable interactable)
        {return Correct(interactable.transform.GetComponent<DatasetSheet>()) && base.CanHover(interactable);}
        public override bool CanSelect(IXRSelectInteractable interactable)
        {
            var sheet=interactable.transform.GetComponent<DatasetSheet>();
            if(!Correct(sheet) || sheet.HeldByHand)return false;
            // Accept a released edge/surface near the opening, not a hardcoded root pivot.
            var delta=sheet.PaperCollider.ClosestPoint(transform.position)-transform.position;
            return Mathf.Abs(Vector3.Dot(delta,transform.right))<OpeningWidth*.5f+.08f
                && Mathf.Abs(Vector3.Dot(delta,transform.forward))<.16f
                && Mathf.Abs(Vector3.Dot(delta,transform.up))<.20f
                && Vector3.Dot(sheet.GeometryCenter-transform.position,transform.up)>-.10f
                && base.CanSelect(interactable);
        }
        bool Correct(DatasetSheet sheet)
        {return experience && experience.CanImport && sheet && sheet==experience.sheet && sheet.dataset==experience.dataset && !sheet.Consumed && experience.SlotVisible();}
    }
}
