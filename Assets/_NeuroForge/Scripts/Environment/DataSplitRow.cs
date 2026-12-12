using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;

namespace NeuroForge.Laboratory
{
    [RequireComponent(typeof(Rigidbody),typeof(XRGrabInteractable))]
    public sealed class DataSplitRow : MonoBehaviour,IXRSelectFilter
    {
        public DataSplitExperience experience;
        public CleanedStudentRow record;
        public Transform trayHome,home;
        public CleaningRowCarry rowCarry;
        public float dockScale=1;
        public bool Held=>Grab.interactorsSelecting.Any(i=>!(i is XRSocketInteractor));
        public bool Consumed=>experience && experience.Completed;
        public bool canProcess=>isActiveAndEnabled;
        public XRGrabInteractable Grab=>GetComponent<XRGrabInteractable>();
        public bool Process(IXRSelectInteractor interactor,IXRSelectInteractable target)
        {
            if(!experience || !experience.Ready || Consumed || (rowCarry && rowCarry.IsReturning))return false;
            if(Held)return true;
            var safety=experience.safety;
            return safety && !safety.HeadBlocked && safety.ClearPath(experience.head.position,transform.position) && safety.ClearPath(experience.head.position,interactor.transform.position);
        }
        void OnEnable(){Grab.selectFilters.Add(this);}
        void OnDisable(){if(Grab)Grab.selectFilters.Remove(this);}
        public bool TryAssignOnRelease()=>experience && experience.TryDrop(this);
        public void Recover(){if(!Held && home)Dock(home,dockScale);}
        public void Dock(Transform anchor,float scale)
        {
            if(Held)return;home=anchor;dockScale=scale;
            transform.SetPositionAndRotation(anchor.position,anchor.rotation);transform.localScale=Vector3.one*scale;
            var body=GetComponent<Rigidbody>();body.isKinematic=true;body.useGravity=false;body.constraints=RigidbodyConstraints.FreezeAll;body.position=transform.position;body.rotation=transform.rotation;
        }
        void LateUpdate()
        {
            if(!experience || Held || (rowCarry && rowCarry.ManagingPose))return;
            Recover();
        }
    }
}
