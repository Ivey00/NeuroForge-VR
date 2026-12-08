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
using NeuroForge.Laboratory;

// Temporary input devices and pose fixtures exercise the saved furnished scene.
// Pose placement is test setup; all measured walking uses the production input path.
public class Phase02MainPlayValidation : MonoBehaviour
{
    [InitializeOnLoadMethod] static void Register() { EditorApplication.playModeStateChanged += OnState; }
    static void OnState(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("NF.P02Validate",false))
        {SessionState.SetBool("NF.P02Validate",false);new GameObject("Temporary Phase02 validation").AddComponent<Phase02MainPlayValidation>();}
    }
    public static void Begin()
    {
        if(EditorApplication.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="NeuroForge_Main")throw new InvalidOperationException("Open Main outside Play Mode first");
        SessionState.SetBool("NF.P02Validate",true);EditorApplication.isPlaying=true;
    }
    [Serializable] public class Result {public string check;public bool passed;public string evidence;}
    [Serializable] public class Report {public string mode="Main scene Play Mode, synthetic keyboard/mouse, XRI input and explicit pose fixtures; no physical headset validation";public List<Result> results=new List<Result>();}
    Report report=new Report();Keyboard keyboard;Mouse mouse;
    readonly List<InputDevice> suspended=new List<InputDevice>();
    InputSettings.EditorInputBehaviorInPlayMode focusPolicy;
    bool ownsInput;
    void OnDisable(){RestoreInput();}
    void RestoreInput()
    {
        if(!ownsInput)return;ownsInput=false;
        if(keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);
        if(mouse!=null && mouse.added)InputSystem.RemoveDevice(mouse);
        foreach(var device in suspended)if(device.added){InputSystem.EnableDevice(device);device.MakeCurrent();}
        suspended.Clear();InputSystem.settings.editorInputBehaviorInPlayMode=focusPolicy;
    }
    PlayerSafety safety;XROrigin origin;CharacterController body;
    void Record(string check,bool passed,string evidence){report.results.Add(new Result{check=check,passed=passed,evidence=evidence});}
    void Keys(params Key[] keys){InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));}
    void Place(Vector3 feet)
    {
        body.enabled=false;safety.transform.SetPositionAndRotation(feet,Quaternion.identity);origin.CameraFloorOffsetObject.transform.localPosition=Vector3.zero;origin.Camera.transform.localPosition=new Vector3(0,1.6f,0);origin.Camera.transform.localRotation=Quaternion.identity;body.enabled=true;safety.ResetSafeHead();Physics.SyncTransforms();
    }
    IEnumerator Start()
    {
        focusPolicy=InputSystem.settings.editorInputBehaviorInPlayMode;ownsInput=true;
        keyboard=InputSystem.AddDevice<Keyboard>("Phase02Keyboard");mouse=InputSystem.AddDevice<Mouse>("Phase02Mouse");
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        foreach(var device in InputSystem.devices.ToArray())if(device.enabled && device!=keyboard && device!=mouse && (device is Keyboard || device is Pointer)){suspended.Add(device);InputSystem.DisableDevice(device);}
        var checks=Checks();
        while(true)
        {
            bool more;object current=null;
            try{more=checks.MoveNext();if(more)current=checks.Current;}catch(Exception e){Record("Execution exception",false,e.ToString());break;}
            if(!more)break;yield return current;
        }
        Keys();RestoreInput();
        File.WriteAllText("Documentation/Phase02/Main-PlayMode-Validation.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    IEnumerator Checks()
    {
        yield return new WaitForSeconds(1);
        safety=FindObjectOfType<PlayerSafety>();origin=safety.GetComponent<XROrigin>();body=safety.GetComponent<CharacterController>();
        var preview=FindObjectOfType<LabPreview>();var doors=FindObjectsOfType<LabDoor>();var rooms=FindObjectsOfType<LabRoom>().OrderBy(r=>r.stage).ToArray();
        Record("Main spawn above floor",safety.transform.position.y>-.02f && safety.transform.position.y<.15f,"feet="+safety.transform.position+" head="+origin.Camera.transform.position);
        Record("Editor preview automatically opens all six doors",preview.IsOpen && doors.Length==6 && doors.All(d=>!d.IsLocked),"doors="+doors.Length+" open="+preview.IsOpen);
        Record("Preview objects tagged EditorOnly; serialized doors start locked",preview.CompareTag("EditorOnly") && doors.All(d=>d.startsLocked),"Production strips tagged objects; runtime preview method bodies are UNITY_EDITOR guarded");
        Keys(Key.F8);yield return null;yield return null;Keys();yield return null;
        Record("F8 closes all six doors",!preview.IsOpen && doors.All(d=>d.IsLocked),"locked="+doors.Count(d=>d.IsLocked));
        // Freeze tracking only for deterministic body/head fixtures; simulator hand input remains active.
        origin.Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().enabled=false;
        Place(new Vector3(0,.03f,0));yield return null;Keys(Key.D);yield return new WaitForSeconds(2.8f);Keys();yield return null;
        Record("Real strafe input stops at closed progression door",safety.transform.position.x>2 && safety.transform.position.x<3.1f,safety.transform.position.ToString());
        var far=rooms[1].GetComponentInChildren<SafeTeleportAnchor>();
        Record("Teleport cannot cross locked room boundary",!far.CanReach(),"CanReach="+far.CanReach());
        Place(new Vector3(0,.03f,0));yield return null;Keys(Key.F8);yield return null;yield return null;Keys();yield return null;
        Record("F8 reopens all rooms",preview.IsOpen && doors.All(d=>!d.IsLocked),"open="+preview.IsOpen);
        var cameraLocal=origin.Camera.transform.localPosition;
        for(int i=1;i<rooms.Length;i++)
        {
            var target=rooms[i].transform.position;var delta=target-origin.Camera.transform.position;delta.y=0;
            origin.RotateAroundCameraUsingOriginUp(Vector3.SignedAngle(Vector3.ProjectOnPlane(origin.Camera.transform.forward,Vector3.up),delta,Vector3.up));
            float deadline=Time.unscaledTime+7;
            Keys(Key.W);
            // A 35 cm arrival radius tolerates Editor rendering hitches at the room center.
            while(Vector2.Distance(new Vector2(origin.Camera.transform.position.x,origin.Camera.transform.position.z),new Vector2(target.x,target.z))>.35f && Time.unscaledTime<deadline)yield return null;
            Keys();yield return null;
            var distance=Vector2.Distance(new Vector2(origin.Camera.transform.position.x,origin.Camera.transform.position.z),new Vector2(target.x,target.z));
            Record("Keyboard continuous route reaches room "+rooms[i].stage,distance<.4f,"distance="+distance+" position="+safety.transform.position);
        }
        Record("Walking leaves tracked camera local position unchanged",Vector3.Distance(cameraLocal,origin.Camera.transform.localPosition)<.02f,"local delta="+(origin.Camera.transform.localPosition-cameraLocal));
        Place(new Vector3(-2.2f,.03f,-1.5f));yield return null;Keys(Key.A);yield return new WaitForSeconds(1.4f);Keys();yield return null;
        Record("Held keyboard cannot exit outer wall",safety.transform.position.x> -3.1f && safety.transform.position.x< -2.7f,safety.transform.position.ToString());
        Place(new Vector3(.2f,.03f,0));yield return null;Keys(Key.W);yield return new WaitForSeconds(1.6f);Keys();yield return null;
        Record("Held keyboard stops at solid reception desk",safety.transform.position.z>.2f && safety.transform.position.z<1.3f,safety.transform.position.ToString());
        // Real simulator grip input, with hand poses aimed at the new imported cartridge.
        Place(rooms[1].transform.position+new Vector3(0,.03f,0));yield return null;
        foreach(var controller in safety.GetComponentsInChildren<ActionBasedController>(true))controller.enableInputTracking=false;
        var grab=FindObjectsOfType<XRGrabInteractable>().First(g=>g.name=="DataCartridge");var rb=grab.GetComponent<Rigidbody>();grab.throwOnDetach=false;
        var hands=safety.GetComponentsInChildren<XRDirectInteractor>(true);
        foreach(var hand in hands)
        {
            var modifier=hand.transform.parent.name.Contains("Left")?Key.LeftShift:Key.Space;
            rb.isKinematic=true;grab.transform.position=origin.Camera.transform.position+new Vector3(0,-.25f,.65f);hand.transform.position=grab.transform.position;Physics.SyncTransforms();
            Keys(modifier);yield return new WaitForSeconds(.15f);Keys(modifier,Key.G);yield return new WaitForSeconds(.2f);
            Record("Cartridge direct grab "+hand.transform.parent.name,hand.IsSelecting(grab),"selected="+hand.IsSelecting(grab));
            Keys(modifier);yield return new WaitForSeconds(.12f);Keys();yield return null;
        }
        foreach(var hand in hands)hand.gameObject.SetActive(false);
        var ray=safety.GetComponentsInChildren<XRRayInteractor>(true).First(r=>r.name=="Ray Interactor" && r.transform.parent.name.Contains("Right"));
        ray.rayOriginTransform=ray.transform;ray.transform.SetPositionAndRotation(origin.Camera.transform.position,Quaternion.identity);
        rb.isKinematic=true;grab.transform.position=ray.transform.position+Vector3.forward*.85f;Physics.SyncTransforms();
        Keys(Key.Space);yield return new WaitForSeconds(.15f);Keys(Key.Space,Key.G);yield return new WaitForSeconds(.2f);
        Record("Imported cartridge ray grab",ray.IsSelecting(grab),"selected="+ray.IsSelecting(grab));
        Keys(Key.Space);yield return new WaitForSeconds(.12f);Keys();yield return null;
        var socket=FindObjectOfType<XRSocketInteractor>();rb.isKinematic=true;grab.transform.position=socket.transform.position;Physics.SyncTransforms();yield return new WaitForSeconds(.4f);
        Record("Cartridge inserts into physical reader socket",socket.IsSelecting(grab),"selected="+socket.IsSelecting(grab));
        Record("Socket updates ready display",socket.GetComponent<SocketDisplay>().display.text=="CARTRIDGE READY",socket.GetComponent<SocketDisplay>().display.text);
        var left=hands.First(h=>h.transform.parent.name.Contains("Left"));left.gameObject.SetActive(true);left.transform.position=grab.transform.position;Physics.SyncTransforms();
        Keys(Key.LeftShift);yield return new WaitForSeconds(.15f);Keys(Key.LeftShift,Key.G);yield return new WaitForSeconds(.2f);left.transform.position+=Vector3.back*.6f;yield return new WaitForSeconds(.15f);
        Record("Grip extracts imported cartridge from socket",left.IsSelecting(grab) && !socket.IsSelecting(grab),"hand="+left.IsSelecting(grab)+" socket="+socket.IsSelecting(grab));
        Keys(Key.LeftShift);yield return new WaitForSeconds(.12f);Keys();left.gameObject.SetActive(false);yield return null;
        var block=FindObjectsOfType<XRGrabInteractable>().First(g=>g.name.Contains("NaN"));block.GetComponent<Rigidbody>().isKinematic=true;block.transform.position=socket.transform.position;Physics.SyncTransforms();yield return new WaitForSeconds(.3f);
        Record("Reader rejects data blocks via interaction layers",!socket.IsSelecting(block),"socket mask="+socket.interactionLayers.value+" block mask="+block.interactionLayers.value);
        // Actual trigger ray path against the Editor-only preview button.
        Place(new Vector3(0,.03f,0));yield return null;
        var button=preview.status.GetComponentInParent<UnityEngine.UI.Button>();ray.transform.position=origin.Camera.transform.position;ray.transform.rotation=Quaternion.LookRotation(button.transform.position-ray.transform.position);Physics.SyncTransforms();
        Keys(Key.Space);yield return new WaitForSeconds(.2f);UnityEngine.EventSystems.RaycastResult hit;
        bool found=ray.TryGetCurrentUIRaycastResult(out hit);Record("Main preview UI reachable through XR ray",found,"hit="+(found?hit.gameObject.name:"none"));
        InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return new WaitForSeconds(.12f);InputSystem.QueueStateEvent(mouse,new MouseState());yield return new WaitForSeconds(.2f);Keys();
        Record("Simulator trigger clicks preview button",!preview.IsOpen && doors.All(d=>d.IsLocked),"open="+preview.IsOpen);preview.SetOpen(true);
        // Optional teleport goes through the production T + trigger selection path.
        var tele=safety.GetComponent<TeleportMode>().teleportRay.GetComponent<XRRayInteractor>();var anchor=rooms[0].GetComponentInChildren<SafeTeleportAnchor>();
        Place(new Vector3(0,.03f,-1));yield return null;Keys(Key.T);yield return null;yield return null;
        tele.rayOriginTransform=tele.transform;tele.transform.position=origin.Camera.transform.position;tele.transform.rotation=Quaternion.LookRotation(anchor.transform.position-tele.transform.position);Physics.SyncTransforms();yield return new WaitForSeconds(.2f);
        Record("Main optional teleport destination is safe",anchor.CanReach(),"destination="+anchor.teleportAnchorTransform.position);
        InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return new WaitForSeconds(.12f);InputSystem.QueueStateEvent(mouse,new MouseState());yield return new WaitForSeconds(.4f);Keys();yield return null;
        var targetFeet=anchor.teleportAnchorTransform.position;Record("T and trigger teleport to Main pad",Vector2.Distance(new Vector2(origin.Camera.transform.position.x,origin.Camera.transform.position.z),new Vector2(targetFeet.x,targetFeet.z))<.2f,"head="+origin.Camera.transform.position+" target="+targetFeet);
        Place(new Vector3(-2.8f,.03f,-1));yield return null;origin.Camera.transform.localPosition+=Vector3.left*.55f;yield return new WaitForSeconds(.25f);
        var tracked=origin.Camera.transform.localPosition;Record("Main wall head clipping fades without overriding tracking",safety.HeadBlocked && safety.FadeAlpha>.9f && tracked.x<-.5f,"blocked="+safety.HeadBlocked+" alpha="+safety.FadeAlpha+" local="+tracked);
        origin.Camera.transform.localPosition=new Vector3(0,1.6f,0);yield return new WaitForSeconds(.25f);
        Record("Head fade recovers after retreat",!safety.HeadBlocked && safety.FadeAlpha<.1f,"blocked="+safety.HeadBlocked+" alpha="+safety.FadeAlpha);
    }
}
#endif
