using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

namespace NeuroForge.Laboratory
{
    [Serializable] public class CleaningRowSettings
    {
        [Range(.20f,.85f)] public float controllerDistance=.45f;
        [Range(.20f,.85f)] public float heldScale=.40f;
        [Range(.08f,.60f)] public float approachDuration=.22f;
        [Range(.08f,.60f)] public float returnDuration=.25f;
        [Range(.03f,.25f)] public float releaseGrace=.10f;
        [Range(.2f,1.2f)] public float recycleDuration=.65f;
    }
    // Row-only XRI transformer: distant selection and comfortable holding distance
    // are independent. No ray/controller settings or dataset values are changed.
    public sealed class CleaningRowCarry : XRBaseGrabTransformer
    {
        protected override RegistrationMode registrationMode=>RegistrationMode.None;
        CleaningPiece piece;DataSplitRow splitRow;Rigidbody body;Transform controller;
        Vector3 originalScale,originalWorldScale,startPosition,startScale;Transform originalParent;Quaternion startRotation,handRotation;
        float selectedAt,releasedAt;bool carrying,waiting,returning,initialized,originalGravity;
        readonly Dictionary<Collider,bool> triggers=new Dictionary<Collider,bool>();
        readonly Dictionary<CleaningPiece,Transform> parents=new Dictionary<CleaningPiece,Transform>();
        public bool ManagingPose=>carrying || waiting || returning;
        public bool IsReturning=>returning;
        public bool WaitingForRelease=>waiting;
        public Vector3 OriginalScale=>originalScale;
        CleaningRowSettings Settings=>piece?piece.experience.rowInteraction:splitRow.experience.rowInteraction;
        bool Consumed=>piece?piece.Consumed:splitRow && splitRow.Consumed;
        bool Held=>piece?piece.Held:splitRow && splitRow.Held;
        Transform Home=>piece?piece.home:splitRow.home;
        void Initialize()
        {
            if(initialized)return;piece=GetComponent<CleaningPiece>();splitRow=GetComponent<DataSplitRow>();body=GetComponent<Rigidbody>();originalParent=transform.parent;originalScale=transform.localScale;originalWorldScale=transform.lossyScale;originalGravity=body.useGravity;initialized=true;
        }
        public void Configure(){Initialize();}
        void OnEnable(){GetComponent<XRGrabInteractable>().selectExited.AddListener(Released);}
        void OnDisable()
        {
            var grab=GetComponent<XRGrabInteractable>();if(grab)grab.selectExited.RemoveListener(Released);
            if(initialized && !Consumed)RestoreFamily();
        }
        public override void OnGrab(XRGrabInteractable grab)
        {
            Initialize();if(grab.interactorsSelecting.Count==0 || grab.interactorsSelecting[0] is XRSocketInteractor)return;
            StopAllCoroutines();returning=waiting=false;carrying=true;
            var interactor=grab.interactorsSelecting[0];controller=interactor is XRRayInteractor ray?(ray.rayOriginTransform?ray.rayOriginTransform:ray.transform):interactor.GetAttachTransform(grab);
            selectedAt=Time.unscaledTime;startPosition=transform.position;startRotation=transform.rotation;startScale=transform.localScale;handRotation=Quaternion.Inverse(controller.rotation)*transform.rotation;
            foreach(var cell in piece?piece.experience.Pieces.Where(p=>p.recordId==piece.recordId && p.column>=0):Enumerable.Empty<CleaningPiece>())
            {
                if(!parents.ContainsKey(cell))parents.Add(cell,cell.transform.parent);
                cell.transform.SetParent(transform,true);SetTriggers(cell.GetComponent<Collider>());
            }
            SetTriggers(GetComponent<Collider>());body.useGravity=false;body.isKinematic=true;body.constraints=RigidbodyConstraints.None;
            if(splitRow)foreach(var collider in GetComponentsInChildren<Collider>())SetTriggers(collider);
        }
        void SetTriggers(Collider collider)
        {if(!collider)return;if(!triggers.ContainsKey(collider))triggers.Add(collider,collider.isTrigger);collider.isTrigger=true;}
        public override void Process(XRGrabInteractable grab,XRInteractionUpdateOrder.UpdatePhase phase,ref Pose pose,ref Vector3 scale)
        {
            if(!carrying || !controller || !Held)return;
            float t=Mathf.SmoothStep(0,1,Mathf.Clamp01((Time.unscaledTime-selectedAt)/Settings.approachDuration));
            bool ray=grab.interactorsSelecting[0] is XRRayInteractor;
            var target=controller.position+(ray?controller.forward*Settings.controllerDistance:Vector3.zero);
            pose.position=Vector3.Lerp(startPosition,target,t);pose.rotation=Quaternion.Slerp(startRotation,controller.rotation*handRotation,t);
            var fullScale=transform.parent==originalParent?originalScale:originalWorldScale;
            // Rows retrieved from a small Train/Test stack must shrink as well,
            // rather than growing back toward the original full-size tray.
            float dock=splitRow?Mathf.Min(1,splitRow.dockScale):1;
            scale=Vector3.Lerp(startScale,fullScale*(Settings.heldScale*dock),t);body.isKinematic=true;body.useGravity=false;
        }
        void Released(SelectExitEventArgs args)
        {
            if(args.interactorObject is XRSocketInteractor || !carrying)return;
            carrying=false;waiting=true;releasedAt=Time.unscaledTime;
        }
        void LateUpdate()
        {
            if(!initialized || Consumed)return;
            if(waiting)
            {
                body.isKinematic=true;body.useGravity=false;
                if(Held){waiting=false;return;}
                if(Time.unscaledTime-releasedAt<Settings.releaseGrace)return;
                waiting=false;if(!(piece?piece.experience.TryRecycleReleasedRow(piece):splitRow.TryAssignOnRelease()))
                {
                    if(piece)FeedbackPanel.Notify(piece.experience.progress,"Try again! Release the correct row over the glowing recycler.",FeedbackTone.Error);
                    StartCoroutine(ReturnHome());
                }
            }
        }
        IEnumerator ReturnHome()
        {
            returning=true;body.isKinematic=true;body.useGravity=false;body.constraints=RigidbodyConstraints.FreezeAll;
            var from=transform.position;var rotation=transform.rotation;var scale=transform.localScale;
            for(float t=0;t<Settings.returnDuration;t+=Time.unscaledDeltaTime)
            {
                float f=Mathf.SmoothStep(0,1,t/Settings.returnDuration);transform.SetPositionAndRotation(Vector3.Lerp(from,Home.position,f),Quaternion.Slerp(rotation,Home.rotation,f));transform.localScale=Vector3.Lerp(scale,originalScale*(splitRow?splitRow.dockScale:1),f);body.position=transform.position;body.rotation=transform.rotation;yield return null;
            }
            transform.SetPositionAndRotation(Home.position,Home.rotation);transform.localScale=originalScale*(splitRow?splitRow.dockScale:1);
            RestoreFamily();returning=false;body.useGravity=originalGravity;if(piece)piece.Recover();else splitRow.Recover();
        }
        void RestoreFamily()
        {
            foreach(var entry in parents)if(entry.Key){entry.Key.transform.SetParent(entry.Value,true);entry.Key.Snap(entry.Key.home,true);}
            parents.Clear();foreach(var entry in triggers)if(entry.Key)entry.Key.isTrigger=entry.Value;triggers.Clear();
        }
        public void BeginConsume(){carrying=waiting=returning=false;StopAllCoroutines();}
        public void FinishDocking(){carrying=waiting=returning=false;StopAllCoroutines();RestoreFamily();}
    }
}
