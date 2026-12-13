using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using TMPro;
namespace NeuroForge.Laboratory
{
    [RequireComponent(typeof(Rigidbody),typeof(XRGrabInteractable))]
    public class CleaningPiece : MonoBehaviour,IXRSelectFilter
    {
        public CleaningExperience experience;
        public int recordId,column=-1;
        public Transform home;
        public TMP_Text label;
        public CleaningPiece row;
        public CleaningRowCarry rowCarry;
        public bool AtHome {get;private set;}=true;
        public bool Docked {get;private set;}
        public bool Consumed {get;set;}
        public int Recoveries {get;private set;}
        public bool canProcess=>isActiveAndEnabled;
        public XRGrabInteractable Grab=>GetComponent<XRGrabInteractable>();
        public bool Held=>Grab.interactorsSelecting.Any(i=>!(i is XRSocketInteractor));
        Transform dock;Vector3 authoredScale;Rigidbody body;float lost;
        void Awake(){body=GetComponent<Rigidbody>();authoredScale=transform.localScale;body.isKinematic=true;body.constraints=RigidbodyConstraints.FreezeAll;}
        void OnEnable(){Grab.selectFilters.Add(this);Grab.selectEntered.AddListener(Picked);}
        void OnDisable(){Grab.selectFilters.Remove(this);Grab.selectEntered.RemoveListener(Picked);}
        public bool Process(IXRSelectInteractor interactor,IXRSelectInteractable interactable)
        {
            if(interactor is XRSocketInteractor)return true;
            if(!experience.Ready || Consumed)return false;
            if(column>=0)return !row || (!row.Held && !(row.rowCarry && row.rowCarry.ManagingPose));
            if(experience.safety.HeadBlocked || (rowCarry && rowCarry.IsReturning))return false;
            // Furniture must not cancel an already-held kinematic row. Initial
            // selection still requires a clear view, and releases validate visibility.
            if(!Held && (!experience.safety.ClearPath(experience.head.position,transform.position) || !experience.safety.ClearPath(experience.head.position,interactor.transform.position)))return false;
            return experience.Pieces.Where(p=>p.recordId==recordId && p.column>=0).All(p=>p.AtHome && !p.Grab.isSelected);
        }
        void Picked(SelectEnterEventArgs args)
        {
            if(args.interactorObject is XRSocketInteractor)return;
            HandLearningDisplay.Interaction(3);
            AtHome=false;Docked=false;dock=null;transform.localScale=authoredScale;body.constraints=RigidbodyConstraints.None;lost=0;experience.Refresh();
        }
        void LateUpdate()
        {
            if(rowCarry && rowCarry.ManagingPose)return;
            if(Consumed || Grab.isSelected)return;
            if(AtHome || Docked){var anchor=AtHome?home:dock;if(anchor){body.isKinematic=true;body.constraints=RigidbodyConstraints.FreezeAll;transform.SetPositionAndRotation(anchor.position,anchor.rotation);body.position=anchor.position;body.rotation=anchor.rotation;}return;}
            if(body.isKinematic)body.isKinematic=false;
            var local=experience.room.InverseTransformPoint(transform.position);
            bool outside=local.y<-.15f || Mathf.Abs(local.x)>3.12f || Mathf.Abs(local.z)>3.12f;
            lost=(outside || body.velocity.sqrMagnitude<.025f)?lost+Time.unscaledDeltaTime:0;
            if(lost>(outside?.7f:5))Recover();
        }
        public void Snap(Transform anchor,bool original,float fit=1)
        {
            if(Held || Consumed)return;AtHome=original;Docked=!original;dock=anchor;lost=0;
            body.isKinematic=true;body.constraints=RigidbodyConstraints.FreezeAll;transform.localScale=authoredScale*fit;transform.SetPositionAndRotation(anchor.position,anchor.rotation);body.position=anchor.position;body.rotation=anchor.rotation;Physics.SyncTransforms();
        }
        public void Recover(){if(Held || Consumed)return;Recoveries++;Snap(home,true);experience.Returned(this);}
    }
}
