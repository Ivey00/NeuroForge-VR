using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
namespace NeuroForge.Laboratory
{
    [RequireComponent(typeof(Rigidbody),typeof(XRGrabInteractable))]
    public class DatasetSheet : MonoBehaviour
    {
        public StudentDataset dataset;
        public Transform home,room;
        public bool Consumed {get;set;}
        public int RecoveryCount {get;private set;}
        Rigidbody body;XRGrabInteractable grab;float misplaced;bool dockedAtHome=true;
        void Awake(){body=GetComponent<Rigidbody>();grab=GetComponent<XRGrabInteractable>();body.isKinematic=true;body.constraints=RigidbodyConstraints.FreezeAll;}
        void OnEnable(){GetComponent<XRGrabInteractable>().selectEntered.AddListener(PickedUp);}
        void OnDisable(){GetComponent<XRGrabInteractable>().selectEntered.RemoveListener(PickedUp);}
        void PickedUp(SelectEnterEventArgs args){dockedAtHome=false;body.constraints=RigidbodyConstraints.None;if(!(args.interactorObject is XRSocketInteractor))body.isKinematic=false;misplaced=0;}
        void Update()
        {
            if(Consumed || grab.isSelected){misplaced=0;return;}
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
            transform.SetPositionAndRotation(home.position,home.rotation);body.position=home.position;body.rotation=home.rotation;misplaced=0;RecoveryCount++;Physics.SyncTransforms();
        }
    }
}
