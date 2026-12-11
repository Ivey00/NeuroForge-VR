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
using TMPro;
using NeuroForge.Laboratory;
using NeuroForge.XR;

public class Room02PlayValidation : MonoBehaviour
{
    [InitializeOnLoadMethod] static void Register(){EditorApplication.playModeStateChanged+=OnState;}
    static void OnState(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("NF.Room02Test",false)){SessionState.SetBool("NF.Room02Test",false);new GameObject("Room02 validation").AddComponent<Room02PlayValidation>();}}
    public static void Begin(){if(EditorApplication.isPlaying)throw new Exception("Stop Play first");SessionState.SetBool("NF.Room02Test",true);EditorApplication.isPlaying=true;}
    Phase02MainPlayValidation.Report report=new Phase02MainPlayValidation.Report{mode="Room 02 synthetic simulator input, pose fixtures and actual XRI socket/physics. Not physical Quest testing."};
    Keyboard keyboard;Mouse mouse;InputSettings.EditorInputBehaviorInPlayMode policy;bool owns;readonly List<InputDevice> suspended=new List<InputDevice>();
    void Keys(params Key[] keys){InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));}
    void Record(string check,bool passed,string evidence){report.results.Add(new Phase02MainPlayValidation.Result{check=check,passed=passed,evidence=evidence});}
    void OnDisable(){Cleanup();}
    void Cleanup(){if(!owns)return;owns=false;if(keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);if(mouse!=null && mouse.added)InputSystem.RemoveDevice(mouse);foreach(var d in suspended)if(d.added){InputSystem.EnableDevice(d);d.MakeCurrent();}InputSystem.settings.editorInputBehaviorInPlayMode=policy;}
    static void Capture(string name,Vector3 position,Vector3 target)
    {
        var go=new GameObject("Room02 documentation camera");var camera=go.AddComponent<Camera>();camera.enabled=false;camera.transform.position=position;camera.transform.LookAt(target);camera.fieldOfView=67;camera.nearClipPlane=.03f;
        var rt=RenderTexture.GetTemporary(1440,900,24);camera.targetTexture=rt;camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(1440,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1440,900),0,0);image.Apply();File.WriteAllBytes("Documentation/Room02/Screenshots/"+name+".png",image.EncodeToPNG());RenderTexture.active=previous;camera.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Destroy(image);Destroy(go);
    }
    IEnumerator Start()
    {
        policy=InputSystem.settings.editorInputBehaviorInPlayMode;owns=true;keyboard=InputSystem.AddDevice<Keyboard>("Room02ValidationKeyboard");mouse=InputSystem.AddDevice<Mouse>("Room02ValidationMouse");
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        foreach(var d in InputSystem.devices.ToArray())if(d.enabled && d!=keyboard && d!=mouse && (d is Keyboard || d is Pointer)){suspended.Add(d);InputSystem.DisableDevice(d);}
        var checks=Checks();while(true){bool more;object value=null;try{more=checks.MoveNext();if(more)value=checks.Current;}catch(Exception e){Record("Test exception",false,e.ToString());break;}if(!more)break;yield return value;}
        Cleanup();File.WriteAllText("Documentation/Room02/Play-Validation.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    IEnumerator Checks()
    {
        yield return new WaitForSeconds(.6f);var e=FindObjectOfType<DataImportExperience>();var rows=e.dataset.Read();var doors=FindObjectsOfType<LabDoor>().OrderBy(d=>d.name).ToArray();
        var authoredPosition=e.sheet.transform.position;var authoredRotation=e.sheet.transform.rotation;var authoredScale=e.sheet.transform.lossyScale;
        var support=e.sheet.home.parent;var supportPosition=support.position;var supportRotation=support.rotation;var supportScale=support.localScale;
        var dockLocal=e.sheet.home.localPosition;support.position+=new Vector3(.10f,.05f,0);support.Rotate(Vector3.up,15,Space.World);support.localScale*=1.1f;yield return null;yield return null;
        Record("Recovery follows moved rotated resized holder",Vector3.Distance(e.sheet.transform.position,support.TransformPoint(dockLocal))<.005f && Vector3.Distance(e.sheet.transform.lossyScale,authoredScale*1.1f)<.005f,"Holder-relative home and scale");
        support.SetPositionAndRotation(supportPosition,supportRotation);support.localScale=supportScale;yield return null;yield return null;
        var machinePosition=e.machine.position;var machineRotation=e.machine.rotation;var mouthLocal=e.socket.transform.localPosition;
        e.machine.position+=Vector3.right*.1f;e.machine.Rotate(Vector3.up,20,Space.World);Physics.SyncTransforms();
        Record("Slot and solid frame follow box edits",e.socket.transform.parent==e.machine && Vector3.Distance(e.socket.transform.position,e.machine.TransformPoint(mouthLocal))<.001f && e.machine.Find("Import collision frame"),"Machine-local opening and collision frame");
        e.machine.SetPositionAndRotation(machinePosition,machineRotation);Physics.SyncTransforms();
        var safety=FindObjectOfType<PlayerSafety>();var origin=safety.GetComponent<XROrigin>();var body=safety.GetComponent<CharacterController>();
        Action<Vector3> place=point=>{body.enabled=false;safety.transform.SetPositionAndRotation(point,Quaternion.identity);origin.CameraFloorOffsetObject.transform.localPosition=Vector3.zero;origin.Camera.transform.localPosition=new Vector3(0,1.6f,0);origin.Camera.transform.localRotation=Quaternion.identity;body.enabled=true;safety.ResetSafeHead();Physics.SyncTransforms();};
        Record("Exact official rows available",rows.Count==10 && rows[0].StudyHours==1 && rows[9].Absences==4,"Canonical Read validates all 30 values and order");
        Record("Six pass and four fail",rows.Count(r=>r.Result==1)==6 && rows.Count(r=>r.Result==0)==4,"Row index excluded from three data columns");
        Record("No premature import",!e.state.Imported && !e.CanImport && doors.All(d=>d.IsLocked),"Welcome initially incomplete");
        Record("DataFrame initially hidden",!e.dataframe.activeSelf,"One main import action");
        e.welcome.CompleteWelcome();origin.Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().enabled=false;place(new Vector3(6.6f,.03f,0));yield return null;yield return null;
        Record("Welcome progression retained",e.welcome.WelcomeCompleted && !doors[0].IsLocked && doors[1].IsLocked,"Data Import accessible, Cleaning locked");
        var cameraLocal=origin.Camera.transform.localPosition;var before=safety.transform.position;Keys(Key.W);yield return new WaitForSeconds(.4f);Keys();yield return null;
        Record("Keyboard walking works",Vector3.Distance(before,safety.transform.position)>.2f,safety.transform.position.ToString());
        Record("Walking does not move tracked camera locally",Vector3.Distance(cameraLocal,origin.Camera.transform.localPosition)<.01f,"Body-only collision movement");place(new Vector3(6.6f,.03f,0));yield return null;
        float yaw=safety.transform.eulerAngles.y;Keys(Key.E);yield return new WaitForSeconds(.12f);Keys();yield return null;Record("Snap turning retained",Mathf.Abs(Mathf.DeltaAngle(yaw,safety.transform.eulerAngles.y)-30)<1,"30 degree snap");place(new Vector3(6.6f,.03f,0));yield return null;
        foreach(var controller in safety.GetComponentsInChildren<ActionBasedController>(true))controller.enableInputTracking=false;
        var grab=e.sheet.GetComponent<XRGrabInteractable>();var rb=e.sheet.GetComponent<Rigidbody>();var hand=safety.GetComponentsInChildren<XRDirectInteractor>(true).First(h=>h.transform.parent.name.Contains("Right"));
        var holder=e.transform.Find("Room02Holder");var holderPose=holder.position;hand.transform.position=e.sheet.transform.position;Physics.SyncTransforms();Keys(Key.Space);yield return new WaitForSeconds(.15f);Keys(Key.Space,Key.G);yield return new WaitForSeconds(.25f);
        Record("Sheet grabs independently using simulator grip",hand.IsSelecting(grab),"Direct selection="+hand.IsSelecting(grab));Record("Holder remains stationary",holder.position==holderPose && !holder.GetComponent<Rigidbody>(),"No movable holder body");
        Record("Held sheet cannot be consumed",!e.socket.CanSelect(grab) && !e.Processing,"Release is required before import");
        Keys(Key.Space);yield return new WaitForSeconds(.15f);Keys();yield return new WaitForSeconds(.15f);
        foreach(var h in safety.GetComponentsInChildren<XRDirectInteractor>(true))h.gameObject.SetActive(false);
        e.sheet.Recover();var ray=safety.GetComponentsInChildren<XRRayInteractor>(true).First(r=>r.name=="Ray Interactor" && r.transform.parent.name.Contains("Right"));ray.rayOriginTransform=ray.transform;ray.transform.position=origin.Camera.transform.position;ray.transform.rotation=Quaternion.LookRotation(e.sheet.transform.position-ray.transform.position);Physics.SyncTransforms();
        Keys(Key.Space);yield return new WaitForSeconds(.15f);Keys(Key.Space,Key.G);yield return new WaitForSeconds(.25f);Record("Sheet ray grabbing works",ray.IsSelecting(grab),"Ray selected="+ray.IsSelecting(grab));Keys(Key.Space);yield return new WaitForSeconds(.15f);Keys();yield return new WaitForSeconds(.15f);
        int previousRecoveries=e.sheet.RecoveryCount;rb.constraints=RigidbodyConstraints.None;rb.isKinematic=false;rb.position=new Vector3(10.2f,-1,0);rb.velocity=Vector3.zero;Physics.SyncTransforms();float recoveryDeadline=Time.unscaledTime+4;
        while((e.sheet.RecoveryCount<=previousRecoveries || Vector3.Distance(e.sheet.transform.position,e.sheet.home.position)>.03f) && Time.unscaledTime<recoveryDeadline)yield return null;
        Record("Lost sheet automatically recovers",Vector3.Distance(e.sheet.transform.position,e.sheet.home.position)<.03f && e.sheet.RecoveryCount>previousRecoveries,"Recoveries="+e.sheet.RecoveryCount+" distance="+Vector3.Distance(e.sheet.transform.position,e.sheet.home.position));
        Record("Recovery preserves authored pose and readable size",Vector3.Distance(e.sheet.transform.position,authoredPosition)<.005f && Quaternion.Angle(e.sheet.transform.rotation,authoredRotation)<.1f && Vector3.Distance(e.sheet.transform.lossyScale,authoredScale)<.005f,"Original user pose, rotation and enlarged scale restored");
        var wrongObject=GameObject.CreatePrimitive(PrimitiveType.Cube);wrongObject.name="Room02 wrong-object validation fixture";wrongObject.transform.position=new Vector3(6.6f,2.5f,-2f);wrongObject.AddComponent<Rigidbody>().isKinematic=true;var wrong=wrongObject.AddComponent<XRGrabInteractable>();wrong.interactionLayers=grab.interactionLayers;
        Record("Wrong object cannot hover or import",!e.socket.CanHover(wrong) && !e.socket.CanSelect(wrong) && !e.state.Imported,"Independent fixture: no dependency on another room's retired NaN prop");Destroy(wrongObject);
        Record("Cleaning teleport locked before import",!FindObjectsOfType<LabRoom>().Single(r=>r.stage==3).GetComponentInChildren<SafeTeleportAnchor>().CanReach(),"Locked boundary not bypassed");
        hand.gameObject.SetActive(true);hand.interactionManager.SelectEnter((IXRSelectInteractor)hand,(IXRSelectInteractable)grab);yield return null;hand.interactionManager.SelectExit((IXRSelectInteractor)hand,(IXRSelectInteractable)grab);hand.gameObject.SetActive(false);yield return new WaitForFixedUpdate();yield return null;
        rb.constraints=RigidbodyConstraints.None;rb.isKinematic=true;
        rb.rotation=e.socket.transform.rotation*Quaternion.Euler(0,25,0);
        rb.position=e.socket.transform.position+e.socket.transform.up*(e.sheet.WorldSize.y*.5f+.04f)-rb.rotation*Vector3.Scale(e.sheet.PaperCollider.center,e.sheet.transform.lossyScale);
        Physics.SyncTransforms();yield return new WaitForSeconds(.3f);
        Record("Correct sheet starts import without button",e.Processing && e.sheet.Consumed,"visible="+e.SlotVisible()+" can="+e.socket.CanSelect(grab)+" paper="+e.sheet.GeometryCenter+" mouth="+e.socket.transform.position+" closest="+e.sheet.PaperCollider.ClosestPoint(e.socket.transform.position)+" hovered="+e.socket.interactablesHovered.Count+" held="+e.sheet.HeldByHand);
        Record("Enlarged released edge accepted above opening",e.Processing && e.socket.ReleaseScale.x>3,"Full-size sheet released bottom-edge first with 25 degree yaw, rather than root centered inside box");
        yield return new WaitForSeconds(1.4f);
        Record("Paper fits slot and finishes entirely inside",e.sheet.WorldSize.x<=e.socket.OpeningWidth*.89f && Vector3.Dot(e.sheet.GeometryCenter-e.socket.transform.position,e.socket.transform.up)+e.sheet.WorldSize.y*.5f<-.07f,"Temporary feed scale, upper edge below mouth before deactivation");
        Record("Import publishes actual adventure data",e.state.Imported && e.state.Dataset==e.dataset && e.state.Rows.Count==10,"Reusable state, not UI-only");
        Record("Import happens exactly once",e.state.ImportCount==1 && !e.state.Import(e.dataset),"Duplicate import rejected");
        Record("Successful import shows DataFrame",e.dataframe.activeSelf && e.successIndicator.activeSelf && e.instruction.text.Contains("SUCCESSFUL"),"Green feedback, table, summary");
        Capture("Imported",new Vector3(6.6f,1.65f,-2.5f),new Vector3(6.6f,1.4f,1.8f));Capture("DataFrame",new Vector3(6.4f,1.65f,2),new Vector3(3.44f,1.65f,2));
        Record("Python instruction exact",e.dataframe.GetComponentsInChildren<TMP_Text>(true).Any(t=>t.text==StudentDataset.Python),StudentDataset.Python);
        bool cells=true;for(int r=0;r<10;r++){int[] values={r+1,rows[r].StudyHours,rows[r].Absences,rows[r].Result};for(int c=0;c<4;c++)cells&=e.dataframe.transform.Find("Cell "+r+" "+c).GetComponent<TMP_Text>().text==values[c].ToString();}
        Record("DataFrame displays all exact rows",cells,"40 displayed cells, including non-feature index");
        Record("Only next door unlocks",!doors[0].IsLocked && !doors[1].IsLocked && doors.Skip(2).All(d=>d.IsLocked),"Rooms 04-07 remain locked");
        Record("Sheet consumed after insertion",!e.sheet.gameObject.activeSelf && !e.socket.enabled,"No repeated physical import");Record("No extra confirmation task",e.GetComponentsInChildren<UnityEngine.UI.Button>(true).Length==0,"Import is the only educational action");
        bool textFits=true;foreach(var t in e.dataframe.GetComponentsInChildren<TMP_Text>(true)){t.ForceMeshUpdate(true);textFits&=!t.isTextOverflowing;}Record("DataFrame text fits",textFits,"All text elements checked");
        place(new Vector3(6.6f,.03f,0));yield return null;var anchor=e.room.GetComponentInChildren<SafeTeleportAnchor>();var tele=safety.GetComponent<TeleportMode>().teleportRay.GetComponent<XRRayInteractor>();
        Keys(Key.T);yield return null;yield return null;tele.rayOriginTransform=tele.transform;tele.transform.position=origin.Camera.transform.position;tele.transform.rotation=Quaternion.LookRotation(anchor.transform.position-tele.transform.position);Physics.SyncTransforms();yield return new WaitForSeconds(.2f);
        InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return new WaitForSeconds(.12f);InputSystem.QueueStateEvent(mouse,new MouseState());yield return new WaitForSeconds(.4f);Keys();yield return null;
        Record("Optional T and trigger teleport retained",Vector2.Distance(new Vector2(origin.Camera.transform.position.x,origin.Camera.transform.position.z),new Vector2(anchor.teleportAnchorTransform.position.x,anchor.teleportAnchorTransform.position.z))<.2f,"Own-room safe landing");
        place(new Vector3(9.1f,.03f,0));yield return null;float limit=Time.unscaledTime+5;Keys(Key.D);while(safety.transform.position.x<10.3f && Time.unscaledTime<limit)yield return null;Keys();yield return null;Record("Walk through newly opened Cleaning doorway",safety.transform.position.x>10,safety.transform.position.ToString());
        place(new Vector3(6.6f,.03f,0));yield return null;Keys(Key.W);yield return new WaitForSeconds(1.3f);Keys();yield return null;Record("Custom table blocks movement",safety.transform.position.z>.3f && safety.transform.position.z<1.0f,safety.transform.position.ToString());
    }
}
#endif
