using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
namespace NeuroForge.Laboratory
{
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(Rigidbody),typeof(XRGrabInteractable))]
    public class DatasetSheet : MonoBehaviour
    {
        public StudentDataset dataset;
        public Transform home,room;
        public RectTransform graphic;
        public Collider[] holderColliders=new Collider[0];
        public bool Consumed {get;set;}
        public int RecoveryCount {get;private set;}
        Rigidbody body;XRGrabInteractable grab;float misplaced;bool dockedAtHome=true;
        Vector3 restScale;
        public BoxCollider PaperCollider => GetComponent<BoxCollider>();
        public Vector3 WorldSize => Vector3.Scale(PaperCollider.size,Abs(transform.lossyScale));
        public Vector3 GeometryCenter => transform.TransformPoint(PaperCollider.center);
        public bool HeldByHand
        {
            get{foreach(var interactor in GetComponent<XRGrabInteractable>().interactorsSelecting)if(!(interactor is XRSocketInteractor))return true;return false;}
        }
        static Vector3 Abs(Vector3 v){return new Vector3(Mathf.Abs(v.x),Mathf.Abs(v.y),Mathf.Abs(v.z));}
        static Vector3 Divide(Vector3 a,Vector3 b){return new Vector3(a.x/b.x,a.y/b.y,a.z/b.z);}
        public void SetWorldScale(Vector3 scale){transform.localScale=transform.parent?Divide(scale,transform.parent.lossyScale):scale;}
        public void RefreshGeometry()
        {
            if(!graphic){var image=GetComponentInChildren<UnityEngine.UI.RawImage>(true);if(image)graphic=image.rectTransform;}
            if(!graphic)return;
            var corners=new Vector3[4];graphic.GetWorldCorners(corners);var bounds=new Bounds(transform.InverseTransformPoint(corners[0]),Vector3.zero);
            foreach(var corner in corners)bounds.Encapsulate(transform.InverseTransformPoint(corner));
            PaperCollider.center=bounds.center;PaperCollider.size=new Vector3(bounds.size.x,bounds.size.y,.012f);
            var backing=transform.Find("Thin paper backing");if(backing){backing.localPosition=bounds.center+Vector3.forward*.006f;backing.localScale=new Vector3(bounds.size.x,bounds.size.y,.009f);}
        }
        void Awake()
        {
            body=GetComponent<Rigidbody>();grab=GetComponent<XRGrabInteractable>();RefreshGeometry();
            foreach(var collider in holderColliders)if(collider)Physics.IgnoreCollision(PaperCollider,collider,true);
            // The authored paper pose/size is authoritative, including later layout edits.
            home.SetPositionAndRotation(transform.position,transform.rotation);restScale=Divide(transform.lossyScale,home.lossyScale);
            body.isKinematic=true;body.constraints=RigidbodyConstraints.FreezeAll;
        }
        void OnEnable(){GetComponent<XRGrabInteractable>().selectEntered.AddListener(PickedUp);}
        void OnDisable(){GetComponent<XRGrabInteractable>().selectEntered.RemoveListener(PickedUp);}
        void PickedUp(SelectEnterEventArgs args){dockedAtHome=false;body.constraints=RigidbodyConstraints.None;if(!(args.interactorObject is XRSocketInteractor))body.isKinematic=false;misplaced=0;}
        void Update()
        {
            if(Consumed || grab.isSelected){misplaced=0;return;}
            if(dockedAtHome){ApplyHome();return;}
            if(!dockedAtHome && body.isKinematic)body.isKinematic=false;
            var local=room.InverseTransformPoint(transform.position);
            bool lost=local.y<-.2f || Mathf.Abs(local.x)>3.0f || Mathf.Abs(local.z)>3.0f;
            bool restingAway=Vector3.Distance(transform.position,home.position)>.45f && body.velocity.sqrMagnitude<.02f;
            misplaced=(lost || restingAway)?misplaced+Time.unscaledDeltaTime:0;
            if(misplaced>(lost?.6f:3))Recover();
        }
        public void Recover()
        {
            if(Consumed || grab.isSelected)return;
            if(!body.isKinematic){body.velocity=Vector3.zero;body.angularVelocity=Vector3.zero;}
            body.isKinematic=true;body.constraints=RigidbodyConstraints.FreezeAll;dockedAtHome=true;
            ApplyHome();misplaced=0;RecoveryCount++;Physics.SyncTransforms();
        }
        void ApplyHome(){SetWorldScale(Vector3.Scale(home.lossyScale,restScale));transform.SetPositionAndRotation(home.position,home.rotation);body.position=home.position;body.rotation=home.rotation;}
    }
}
