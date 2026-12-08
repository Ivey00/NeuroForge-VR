#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.XR.Interaction.Toolkit;
using Unity.XR.CoreUtils;
using NeuroForge.XR;

public class Phase01PlayValidation : MonoBehaviour
{
    [InitializeOnLoadMethod] static void Register() { EditorApplication.playModeStateChanged += OnState; }
    static void OnState(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("NF.Validate",false))
        { SessionState.SetBool("NF.Validate",false); new GameObject("Temporary Phase01 validation").AddComponent<Phase01PlayValidation>(); }
    }
    public static void Begin()
    {
        if(EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first");
        SessionState.SetBool("NF.Validate",true); EditorApplication.isPlaying=true;
    }
    [Serializable] public class Result {public string check;public bool passed;public string evidence;}
    [Serializable] public class Report {public string mode;public List<Result> results=new List<Result>();}
    Report report=new Report {mode="Automated Play Mode: synthetic keyboard, XRI provider and programmatic interaction checks; not physical controller validation"};
    Keyboard keyboard;
    readonly List<InputDevice> suspended=new List<InputDevice>();
    void Record(string name,bool pass,string evidence) {report.results.Add(new Result{check=name,passed=pass,evidence=evidence});}
    void Keys(params Key[] keys) { InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys)); }
    IEnumerator Start()
    {
        Application.runInBackground=true;
        keyboard=InputSystem.AddDevice<Keyboard>("Phase01ValidationKeyboard");
        var focusPolicy=InputSystem.settings.editorInputBehaviorInPlayMode;
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        foreach(var device in InputSystem.devices.ToArray())
            if(device.enabled && device!=keyboard && (device is Keyboard || device is Pointer)) {suspended.Add(device);InputSystem.DisableDevice(device);}
        var test=Checks();
        while(true)
        {
            bool more; object value=null;
            try { more=test.MoveNext(); if(more)value=test.Current; }
            catch(Exception e) {Record("Test execution exception",false,e.ToString()); break;}
            if(!more)break; yield return value;
        }
        Keys(); InputSystem.RemoveDevice(keyboard);
        foreach(var device in suspended)if(device.added)InputSystem.EnableDevice(device);
        InputSystem.settings.editorInputBehaviorInPlayMode=focusPolicy;
        File.WriteAllText("Documentation/Phase01/Automated-PlayMode.json",JsonUtility.ToJson(report,true));
        EditorApplication.isPlaying=false;
    }
    IEnumerator Checks()
    {
        yield return new WaitForSeconds(1);
        var p=FindObjectOfType<PlayerSafety>(); var origin=p.GetComponent<XROrigin>(); var cc=p.GetComponent<CharacterController>();
        var move=p.GetComponentInChildren<ContinuousMoveProviderBase>(); var turn=p.GetComponentInChildren<ActionBasedSnapTurnProvider>();
        Record("Initial head height",origin.CameraInOriginSpaceHeight>.9f && origin.CameraInOriginSpaceHeight<2.3f,"height="+origin.CameraInOriginSpaceHeight);
        Vector3 initial=p.transform.position;
        Keys(Key.W);yield return new WaitForSeconds(.5f);Keys();yield return null;
        Record("WASD forward moves capsule",Vector3.Distance(initial,p.transform.position)>.1f,"delta="+(p.transform.position-initial));
        var last=p.transform.position;Keys(Key.S);yield return new WaitForSeconds(.4f);Keys();yield return null;
        Record("WASD backward moves capsule",Vector3.Distance(last,p.transform.position)>.1f,"delta="+(p.transform.position-last));
        last=p.transform.position;Keys(Key.A);yield return new WaitForSeconds(.4f);Keys();yield return null;
        Record("WASD left moves capsule",Vector3.Distance(last,p.transform.position)>.1f,"delta="+(p.transform.position-last));
        last=p.transform.position;Keys(Key.D);yield return new WaitForSeconds(.4f);Keys();yield return null;
        Record("WASD right moves capsule",Vector3.Distance(last,p.transform.position)>.1f,"delta="+(p.transform.position-last));
        float yaw=p.transform.eulerAngles.y; Keys(Key.E);yield return new WaitForSeconds(.12f);Keys();yield return null;
        Record("Desktop snap turn",Mathf.Abs(Mathf.DeltaAngle(yaw,p.transform.eulerAngles.y)-30)<1,"yaw delta="+Mathf.DeltaAngle(yaw,p.transform.eulerAngles.y));
        // Feed the existing standard providers through temporary keyboard actions, restoring references afterward.
        var originalMove=((ActionBasedContinuousMoveProvider)move).leftHandMoveAction;
        var testMove=new InputAction("Provider test",InputActionType.Value);testMove.AddCompositeBinding("2DVector").With("Up","<Keyboard>/upArrow");testMove.Enable();
        ((ActionBasedContinuousMoveProvider)move).leftHandMoveAction=new InputActionProperty(testMove);
        last=p.transform.position;Keys(Key.UpArrow);yield return new WaitForSeconds(.4f);Keys();yield return null;
        Record("Standard continuous provider moves capsule",Vector3.Distance(last,p.transform.position)>.1f,"delta="+(p.transform.position-last));
        ((ActionBasedContinuousMoveProvider)move).leftHandMoveAction=originalMove;testMove.Dispose();
        var originalTurn=turn.rightHandSnapTurnAction;var testTurn=new InputAction("Turn test",InputActionType.Value);testTurn.AddCompositeBinding("2DVector").With("Right","<Keyboard>/rightArrow");testTurn.Enable();turn.rightHandSnapTurnAction=new InputActionProperty(testTurn);
        yaw=p.transform.eulerAngles.y;Keys(Key.RightArrow);yield return new WaitForSeconds(.12f);Keys();yield return null;
        Record("Standard snap provider",Mathf.Abs(Mathf.Abs(Mathf.DeltaAngle(yaw,p.transform.eulerAngles.y))-30)<1,"yaw delta="+Mathf.DeltaAngle(yaw,p.transform.eulerAngles.y));
        turn.rightHandSnapTurnAction=originalTurn;testTurn.Dispose();
        Keys(Key.T);yield return null;yield return null;
        Record("Teleport aim pauses movement",p.TeleportAiming && !move.enabled,"aim="+p.TeleportAiming+" move="+move.enabled);Keys();yield return null;yield return null;
        Record("Continuous movement resumes",move.enabled,"move enabled="+move.enabled);
        last=p.transform.position;Keys(Key.LeftShift);yield return null;Keys(Key.LeftShift,Key.UpArrow);yield return new WaitForSeconds(.4f);
        string inputEvidence=" from="+last+" to="+p.transform.position+" enabled="+((ActionBasedContinuousMoveProvider)move).leftHandMoveAction.action.enabled+" value="+((ActionBasedContinuousMoveProvider)move).leftHandMoveAction.action.ReadValue<Vector2>()+" blocked="+p.HeadBlocked+" providerEnabled="+move.enabled+" busy="+move.system.busy+" aim="+p.TeleportAiming+" phase="+move.locomotionPhase;
        Keys(Key.LeftShift);yield return null;yield return null;Keys();yield return null;
        Record("Simulated left stick moves player",Vector3.Distance(last,p.transform.position)>.1f,"delta="+(p.transform.position-last)+inputEvidence);
        yaw=p.transform.eulerAngles.y;Keys(Key.Space);yield return null;Keys(Key.Space,Key.RightArrow);yield return new WaitForSeconds(.12f);Keys(Key.Space);yield return null;yield return null;Keys();yield return null;
        Record("Simulated right stick snap turn",Mathf.Abs(Mathf.Abs(Mathf.DeltaAngle(yaw,p.transform.eulerAngles.y))-30)<1,"yaw delta="+Mathf.DeltaAngle(yaw,p.transform.eulerAngles.y));
        // Controller tracking is suspended only inside this temporary test to position interactors precisely.
        var simulator=FindObjectOfType<UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator>();
        origin.Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().enabled=false;
        simulator.enabled=false;
        foreach(var c in p.GetComponentsInChildren<ActionBasedController>(true))c.enableInputTracking=false;
        var manager=FindObjectOfType<XRInteractionManager>();var grab=FindObjectsOfType<XRGrabInteractable>()[0];
        foreach(var direct in p.GetComponentsInChildren<XRDirectInteractor>(true))
        {
            direct.transform.position=grab.transform.position;Physics.SyncTransforms();yield return new WaitForFixedUpdate();
            var filter=grab.GetComponent<ObstructionFilter>();bool allowed=filter.Process(direct,grab);
            if(allowed) manager.SelectEnter((IXRSelectInteractor)direct,grab);
            Record("Programmatic direct select "+direct.transform.parent.name,allowed && grab.isSelected,"selected="+grab.isSelected);
            if(grab.isSelected)manager.SelectExit((IXRSelectInteractor)direct,grab);
            Record("Programmatic release "+direct.transform.parent.name,!grab.isSelected,"selected="+grab.isSelected);
        }
        var ray=p.GetComponentsInChildren<XRRayInteractor>(true).First(x=>x.gameObject.name=="Ray Interactor");
        ray.transform.position=origin.Camera.transform.position;Physics.SyncTransforms();
        bool rayAllowed=grab.GetComponent<ObstructionFilter>().Process(ray,grab);if(rayAllowed)manager.SelectEnter((IXRSelectInteractor)ray,grab);
        Record("Programmatic ray select",rayAllowed && grab.isSelected,"selected="+grab.isSelected);if(grab.isSelected)manager.SelectExit((IXRSelectInteractor)ray,grab);
        var socket=FindObjectOfType<XRSocketInteractor>();grab.transform.position=socket.transform.position;grab.GetComponent<Rigidbody>().velocity=Vector3.zero;Physics.SyncTransforms();yield return new WaitForSeconds(.5f);
        Record("Automatic socket insertion",socket.hasSelection,"hasSelection="+socket.hasSelection);
        var extractionHand=p.GetComponentsInChildren<XRDirectInteractor>(true).First();
        extractionHand.transform.position=grab.transform.position;Physics.SyncTransforms();
        extractionHand.StartManualInteraction((IXRSelectInteractable)grab);
        extractionHand.transform.position+=Vector3.back*.7f;yield return new WaitForSeconds(.4f);
        Record("Socket removal by hand interactor",!socket.IsSelecting(grab) && extractionHand.IsSelecting(grab),"socket selects target="+socket.IsSelecting(grab)+" hand selects target="+extractionHand.IsSelecting(grab));
        extractionHand.EndManualInteraction();yield return null;
        grab.transform.position=new Vector3(0,1.4f,4);extractionHand.transform.position=grab.transform.position;Physics.SyncTransforms();
        Record("Grab filter rejects selection through locked door",!grab.GetComponent<ObstructionFilter>().Process(extractionHand,grab),"Head-to-target obstruction filter");
        ray.transform.position=new Vector3(0,1.4f,4);yield return null;yield return null;
        Record("Ray UI blocked for controller beyond door",!ray.enabled,"ray enabled="+ray.enabled);
        var door=FindObjectOfType<TestDoor>();var button=door.GetComponentInChildren<UnityEngine.UI.Button>();button.onClick.Invoke();
        Record("UI event opens door and updates label",!door.door.activeSelf && door.status.text.Contains("OPEN"),door.status.text);button.onClick.Invoke();
        Record("UI event locks door",door.door.activeSelf,door.status.text);
        var anchors=FindObjectsOfType<SafeTeleportAnchor>();var far=anchors.OrderByDescending(x=>x.transform.position.z).First();
        Record("Teleport through locked doorway rejected",!far.CanReach(),"CanReach="+far.CanReach());
        var near=anchors.OrderBy(x=>x.transform.position.z).First();var destination=near.teleportAnchorTransform.position;
        bool reachable=near.CanReach();near.RequestTeleport();yield return new WaitForSeconds(.5f);
        Record("Visible anchor teleports player",reachable && Vector3.Distance(new Vector3(origin.Camera.transform.position.x,0,origin.Camera.transform.position.z),new Vector3(destination.x,0,destination.z))<.2f,"body="+p.transform.position+" reachable="+reachable+" blocked="+p.HeadBlocked);
        var obstacle=GameObject.CreatePrimitive(PrimitiveType.Cube);obstacle.layer=10;obstacle.transform.position=destination+Vector3.up;obstacle.transform.localScale=new Vector3(.8f,2,.8f);Physics.SyncTransforms();
        Record("Occupied landing capsule rejected",!p.DestinationClear(destination),"DestinationClear="+p.DestinationClear(destination));Destroy(obstacle);yield return null;
        // Simulate a tracked-head penetration without changing production tracking behavior.
        origin.Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().enabled=false;
        var safePosition=origin.Camera.transform.position;origin.Camera.transform.position=new Vector3(6,1.6f,-3);yield return new WaitForSeconds(.3f);
        Record("Head clipping fades and blocks locomotion",p.HeadBlocked && p.FadeAlpha>.9f && !move.enabled,"blocked="+p.HeadBlocked+" fade="+p.FadeAlpha+" head="+origin.Camera.transform.position);
        origin.Camera.transform.position=new Vector3(6.6f,1.6f,-3);yield return new WaitForSeconds(.15f);
        Record("Head fully beyond wall remains blocked",p.HeadBlocked,"blocked="+p.HeadBlocked);
        origin.Camera.transform.position=safePosition;yield return new WaitForSeconds(.3f);
        Record("Head retreat clears fade",!p.HeadBlocked && p.FadeAlpha<.1f,"blocked="+p.HeadBlocked+" fade="+p.FadeAlpha);
        door.Toggle();
        var oldBody=p.transform.position;
        cc.enabled=false;p.transform.position=new Vector3(3,0,2);origin.Camera.transform.position=new Vector3(0,1.6f,2);cc.enabled=true;p.ResetSafeHead();yield return null;yield return null;
        button.onClick.Invoke();
        Record("Door cannot close on room-scale offset capsule",!door.door.activeSelf,"door active="+door.door.activeSelf+" capsule="+cc.bounds.center);
    }
}
#endif
