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
        { SessionState.SetBool("NF.Validate",false); var runner=new GameObject("Temporary Phase01 validation").AddComponent<Phase01PlayValidation>(); runner.desktopOnly=SessionState.GetBool("NF.DesktopOnly",false); SessionState.SetBool("NF.DesktopOnly",false); }
    }
    public static void Begin()
    {
        if(EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first");
        SessionState.SetBool("NF.Validate",true); EditorApplication.isPlaying=true;
    }
    public static void BeginDesktop() { SessionState.SetBool("NF.DesktopOnly",true); Begin(); }
    bool desktopOnly;
    [Serializable] public class Result {public string check;public bool passed;public string evidence;}
    [Serializable] public class Report {public string mode;public List<Result> results=new List<Result>();}
    Report report=new Report {mode="Automated Play Mode: synthetic keyboard, XRI provider and programmatic interaction checks; not physical controller validation"};
    Keyboard keyboard;
    Mouse testMouse;
    readonly List<InputDevice> suspended=new List<InputDevice>();
    InputSettings.EditorInputBehaviorInPlayMode focusPolicy;
    bool ownsInput;
    void OnDisable(){RestoreInput();}
    void RestoreInput()
    {
        if(!ownsInput)return;ownsInput=false;
        if(keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);
        if(testMouse!=null && testMouse.added)InputSystem.RemoveDevice(testMouse);
        foreach(var device in suspended)if(device.added){InputSystem.EnableDevice(device);device.MakeCurrent();}
        suspended.Clear();InputSystem.settings.editorInputBehaviorInPlayMode=focusPolicy;
    }
    void Record(string name,bool pass,string evidence) {report.results.Add(new Result{check=name,passed=pass,evidence=evidence});}
    void Keys(params Key[] keys) { InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys)); }
    IEnumerator Start()
    {
        Application.runInBackground=true;
        focusPolicy=InputSystem.settings.editorInputBehaviorInPlayMode;ownsInput=true;
        keyboard=InputSystem.AddDevice<Keyboard>("Phase01ValidationKeyboard");
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        foreach(var device in InputSystem.devices.ToArray())
            if(device.enabled && device!=keyboard && (device is Keyboard || device is Pointer)) {suspended.Add(device);InputSystem.DisableDevice(device);}
        var test=desktopOnly ? DesktopChecks() : Checks();
        while(true)
        {
            bool more; object value=null;
            try { more=test.MoveNext(); if(more)value=test.Current; }
            catch(Exception e) {Record("Test execution exception",false,e.ToString()); break;}
            if(!more)break; yield return value;
        }
        Keys(); RestoreInput();
        File.WriteAllText(desktopOnly ? "Documentation/Phase01/Automated-DesktopInput.json" : "Documentation/Phase01/Automated-PlayMode.json",JsonUtility.ToJson(report,true));
        EditorApplication.isPlaying=false;
    }
    IEnumerator DesktopChecks()
    {
        report.mode="Desktop simulator: synthetic physical key layouts, mouse, simulated grip/trigger and real XRI pointer paths. Fixture poses aim the hands; selection is driven by input.";
        yield return new WaitForSeconds(1);
        var p=FindObjectOfType<PlayerSafety>(); var origin=p.GetComponent<XROrigin>(); var cc=p.GetComponent<CharacterController>();
        var simulator=FindObjectOfType<UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator>();
        var startingPosition=p.transform.position;
        foreach(var key in new[]{Key.W,Key.S,Key.A,Key.D})
        {
            var before=p.transform.position;var cameraLocal=origin.Camera.transform.localPosition;
            Keys(key);yield return new WaitForSeconds(.25f);Keys();yield return null;
            Record("QWERTY "+key+" moves body",Vector3.Distance(before,p.transform.position)>.1f,"body delta="+(p.transform.position-before));
            Record("QWERTY "+key+" leaves tracked camera local position alone",Vector3.Distance(cameraLocal,origin.Camera.transform.localPosition)<.02f,"local delta="+(origin.Camera.transform.localPosition-cameraLocal));
        }
        InputSystem.RegisterLayout("{\"name\":\"NeuroForgeAzertyTestKeyboard\",\"extend\":\"Keyboard\",\"controls\":[{\"name\":\"w\",\"displayName\":\"Z\"},{\"name\":\"a\",\"displayName\":\"Q\"},{\"name\":\"q\",\"displayName\":\"A\"},{\"name\":\"z\",\"displayName\":\"W\"}]}");
        InputSystem.RemoveDevice(keyboard);keyboard=(Keyboard)InputSystem.AddDevice("NeuroForgeAzertyTestKeyboard");yield return null;
        Record("AZERTY printed Z/Q occupy physical W/A slots",keyboard.wKey.displayName.Equals("Z",StringComparison.OrdinalIgnoreCase) && keyboard.aKey.displayName.Equals("Q",StringComparison.OrdinalIgnoreCase),"forward="+keyboard.wKey.displayName+" left="+keyboard.aKey.displayName);
        foreach(var key in new[]{Key.W,Key.A,Key.S,Key.D})
        {
            var before=p.transform.position;var label=keyboard[key].displayName;
            Keys(key);yield return new WaitForSeconds(.25f);Keys();yield return null;
            Record("AZERTY printed "+label+" moves body",Vector3.Distance(before,p.transform.position)>.1f,"body delta="+(p.transform.position-before));
        }
        float yaw=p.transform.eulerAngles.y;Keys(Key.E);yield return new WaitForSeconds(.12f);Keys();yield return null;
        Record("Desktop snap on E",Mathf.Abs(Mathf.DeltaAngle(yaw,p.transform.eulerAngles.y)-30)<1,"yaw delta="+Mathf.DeltaAngle(yaw,p.transform.eulerAngles.y));
        testMouse=InputSystem.AddDevice<Mouse>("Phase01ValidationMouse");
        simulator.mouseTransformationMode=UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator.TransformationMode.Rotate;
        var rotation=origin.Camera.transform.localRotation;var headPosition=origin.Camera.transform.localPosition;
        InputSystem.QueueStateEvent(testMouse,new MouseState().WithButton(MouseButton.Right));yield return null;
        InputSystem.QueueStateEvent(testMouse,new MouseState{delta=new Vector2(60,15)}.WithButton(MouseButton.Right));yield return null;yield return null;
        InputSystem.QueueStateEvent(testMouse,new MouseState());yield return null;
        Record("Right mouse rotates simulated head",Quaternion.Angle(rotation,origin.Camera.transform.localRotation)>1,"rotation degrees="+Quaternion.Angle(rotation,origin.Camera.transform.localRotation));
        Record("Mouse look does not translate head",Vector3.Distance(headPosition,origin.Camera.transform.localPosition)<.02f,"local delta="+(origin.Camera.transform.localPosition-headPosition));
        // Position fixtures in an open part of room one. The simulator still drives grip/trigger values.
        cc.enabled=false;p.transform.SetPositionAndRotation(new Vector3(0,.03f,-3.5f),Quaternion.identity);cc.enabled=true;p.ResetSafeHead();
        foreach(var controller in p.GetComponentsInChildren<ActionBasedController>(true))controller.enableInputTracking=false;
        var grab=FindObjectsOfType<XRGrabInteractable>()[0];var rb=grab.GetComponent<Rigidbody>();grab.throwOnDetach=false; // Kinematic pose fixtures do not test throwing.
        var directHands=p.GetComponentsInChildren<XRDirectInteractor>(true);
        foreach(var hand in directHands)
        {
            var modifier=hand.transform.parent.name.Contains("Left") ? Key.LeftShift : Key.Space;
            rb.isKinematic=true;grab.transform.position=origin.Camera.transform.position+new Vector3(0,-.2f, .7f);hand.transform.position=grab.transform.position;Physics.SyncTransforms();
            Keys(modifier);yield return new WaitForFixedUpdate();yield return new WaitForSeconds(.1f);
            Keys(modifier,Key.G);yield return new WaitForSeconds(.2f);
            Record("Simulated grip direct grab "+hand.transform.parent.name,hand.IsSelecting(grab),"selected="+hand.IsSelecting(grab));
            Keys(modifier);yield return new WaitForSeconds(.12f);Keys();yield return null;
            Record("Simulated grip direct release "+hand.transform.parent.name,!hand.IsSelecting(grab),"selected="+hand.IsSelecting(grab));
        }
        foreach(var hand in directHands)hand.gameObject.SetActive(false);
        var ray=p.GetComponentsInChildren<XRRayInteractor>(true).First(x=>x.gameObject.name=="Ray Interactor" && x.transform.parent.name.Contains("Right"));
        ray.rayOriginTransform=ray.transform;ray.transform.SetPositionAndRotation(origin.Camera.transform.position,Quaternion.identity);
        rb.isKinematic=true;grab.transform.position=ray.transform.position+Vector3.forward*1.3f;Physics.SyncTransforms();
        Keys(Key.Space);yield return new WaitForSeconds(.15f);Keys(Key.Space,Key.G);yield return new WaitForSeconds(.2f);
        Record("Simulated grip ray grab",ray.IsSelecting(grab),"selected="+ray.IsSelecting(grab));
        Keys(Key.Space);yield return new WaitForSeconds(.1f);Keys();yield return null;
        Record("Simulated grip ray release",!ray.IsSelecting(grab),"selected="+ray.IsSelecting(grab));
        var socket=FindObjectOfType<XRSocketInteractor>();rb.isKinematic=true;grab.transform.position=socket.transform.position;Physics.SyncTransforms();yield return new WaitForSeconds(.35f);
        Record("Socket insertion via overlap",socket.IsSelecting(grab),"selected="+socket.IsSelecting(grab));
        var left=directHands.First(x=>x.transform.parent.name.Contains("Left"));left.gameObject.SetActive(true);left.transform.position=grab.transform.position;Physics.SyncTransforms();
        Keys(Key.LeftShift);yield return new WaitForSeconds(.1f);Keys(Key.LeftShift,Key.G);yield return new WaitForSeconds(.2f);
        left.transform.position+=Vector3.back*.6f;yield return new WaitForSeconds(.2f);
        Record("Simulated grip extracts socket object",left.IsSelecting(grab) && !socket.IsSelecting(grab),"hand="+left.IsSelecting(grab)+" socket="+socket.IsSelecting(grab));
        Keys(Key.LeftShift);yield return new WaitForSeconds(.1f);Keys();left.gameObject.SetActive(false);yield return null;
        cc.enabled=false;p.transform.position=new Vector3(2,.03f,-2);cc.enabled=true;p.ResetSafeHead();yield return null;
        var door=FindObjectOfType<TestDoor>();var button=door.GetComponentInChildren<UnityEngine.UI.Button>();
        ray.transform.position=origin.Camera.transform.position;ray.transform.rotation=Quaternion.LookRotation(button.transform.position-ray.transform.position);Physics.SyncTransforms();
        Keys(Key.Space);yield return new WaitForSeconds(.2f);
        bool uiHit=ray.TryGetCurrentUIRaycastResult(out var uiResult);
        Record("XR ray finds world-space UI",uiHit,"hit="+(uiHit ? uiResult.gameObject.name : "none"));
        InputSystem.QueueStateEvent(testMouse,new MouseState().WithButton(MouseButton.Left));yield return new WaitForSeconds(.12f);
        InputSystem.QueueStateEvent(testMouse,new MouseState());yield return new WaitForSeconds(.15f);Keys();
        Record("Simulated trigger clicks door UI",!door.door.activeSelf,"door active="+door.door.activeSelf);
        var tele=p.GetComponent<TeleportMode>().teleportRay.GetComponent<XRRayInteractor>();var anchor=FindObjectsOfType<SafeTeleportAnchor>().OrderBy(x=>x.transform.position.z).First();
        Keys(Key.T);yield return null;yield return null;
        tele.rayOriginTransform=tele.transform;tele.transform.position=origin.Camera.transform.position;tele.transform.rotation=Quaternion.LookRotation(anchor.transform.position-tele.transform.position);Physics.SyncTransforms();yield return new WaitForSeconds(.2f);
        InputSystem.QueueStateEvent(testMouse,new MouseState().WithButton(MouseButton.Left));yield return new WaitForSeconds(.1f);
        InputSystem.QueueStateEvent(testMouse,new MouseState());yield return new WaitForSeconds(.4f);Keys();yield return null;
        var target=anchor.teleportAnchorTransform.position;
        Record("T and mouse trigger teleport through XR ray",Vector2.Distance(new Vector2(origin.Camera.transform.position.x,origin.Camera.transform.position.z),new Vector2(target.x,target.z))<.2f,"head="+origin.Camera.transform.position+" target="+target);
        origin.Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().enabled=false;simulator.enabled=false;
        Action<Vector3> place=position=>{cc.enabled=false;p.transform.SetPositionAndRotation(position,Quaternion.identity);origin.Camera.transform.localPosition=new Vector3(0,1.6f,0);origin.Camera.transform.localRotation=Quaternion.identity;cc.enabled=true;p.ResetSafeHead();Physics.SyncTransforms();};
        door.door.SetActive(true);place(new Vector3(0,.03f,-2));yield return null;yield return null;
        var beforeDoor=p.transform.position;Keys(Key.W);yield return new WaitForSeconds(3);Keys();yield return null;
        Record("Held forward key stops at locked door",p.transform.position.z>beforeDoor.z+.3f && p.transform.position.z<1.65f,"from="+beforeDoor+" to="+p.transform.position);
        door.Toggle();Keys(Key.W);yield return new WaitForSeconds(.8f);Keys();yield return null;
        Record("Continuous keyboard walking passes open doorway",p.transform.position.z>2.3f,"position="+p.transform.position);
        door.door.SetActive(true);place(new Vector3(4,.03f,-3));yield return null;Keys(Key.D);yield return new WaitForSeconds(2);Keys();yield return null;
        Record("Held strafe key cannot leave outer wall",p.transform.position.x>4.3f && p.transform.position.x<5.65f,"position="+p.transform.position);
        place(new Vector3(-3,.03f,-3));yield return null;Keys(Key.W);yield return new WaitForSeconds(1.5f);Keys();yield return null;
        Record("Keyboard forward stops at solid table",p.transform.position.z> -2.8f && p.transform.position.z< -1.8f,"position="+p.transform.position);
        place(new Vector3(0,.03f,0));yield return new WaitForSeconds(.5f);var lockedPosition=p.transform.position;
        Keys(Key.T);yield return null;yield return null;
        var far=FindObjectsOfType<SafeTeleportAnchor>().OrderByDescending(x=>x.transform.position.z).First();
        tele.transform.position=origin.Camera.transform.position;tele.transform.rotation=Quaternion.LookRotation(far.transform.position-tele.transform.position);Physics.SyncTransforms();yield return new WaitForSeconds(.15f);
        InputSystem.QueueStateEvent(testMouse,new MouseState().WithButton(MouseButton.Left));yield return new WaitForSeconds(.1f);InputSystem.QueueStateEvent(testMouse,new MouseState());yield return new WaitForSeconds(.3f);Keys();yield return null;
        Record("Teleport input cannot cross locked boundary",Vector3.Distance(lockedPosition,p.transform.position)<.1f && !far.CanReach(),"from="+lockedPosition+" to="+p.transform.position);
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
