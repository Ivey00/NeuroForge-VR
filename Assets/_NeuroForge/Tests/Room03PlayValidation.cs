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
using NeuroForge.Laboratory;
using NeuroForge.XR;

public class Room03PlayValidation : MonoBehaviour
{
    [InitializeOnLoadMethod] static void Register(){EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.EnteredPlayMode && SessionState.GetInt("NF.Room03Test",-1)>=0)new GameObject("Room03 validation").AddComponent<Room03PlayValidation>();};}
    public static void Begin(int strategy=0,bool omitOptionalPanels=false){if(EditorApplication.isPlaying)throw new Exception("Stop Play first");SessionState.SetBool("NF.Room03OmitPanels",omitOptionalPanels);SessionState.SetInt("NF.Room03Test",strategy);EditorApplication.isPlaying=true;}
    Phase02MainPlayValidation.Report report=new Phase02MainPlayValidation.Report{mode="Room 03 actual XRI/physics in Editor; synthetic input and pose fixtures. Not human or physical Quest validation."};
    Keyboard keyboard;Mouse mouse;bool owns;InputSettings.EditorInputBehaviorInPlayMode policy;readonly List<InputDevice> suspended=new List<InputDevice>();int strategy;
    CleaningExperience e;XRDirectInteractor hand;
    void Check(string name,bool pass,string details){report.results.Add(new Phase02MainPlayValidation.Result{check=name,passed=pass,evidence=details});}
    void Keys(params Key[] keys){InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));}
    void Capture(string name,Vector3 point,Vector3 target)
    {
        Canvas.ForceUpdateCanvases();
        Directory.CreateDirectory("Documentation/Room03/Screenshots");var go=new GameObject("Cleaning documentation camera");var camera=go.AddComponent<Camera>();camera.enabled=false;camera.fieldOfView=80;camera.nearClipPlane=.025f;camera.transform.position=e.room.TransformPoint(point);camera.transform.LookAt(e.room.TransformPoint(target));var rt=RenderTexture.GetTemporary(1440,1000,24);var previous=RenderTexture.active;
        try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var image=new Texture2D(1440,1000,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1440,1000),0,0);image.Apply();File.WriteAllBytes("Documentation/Room03/Screenshots/"+name+".png",image.EncodeToPNG());Destroy(image);}
        finally{RenderTexture.active=previous;camera.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Destroy(go);}
    }
    void OnDisable(){Cleanup();}
    void Cleanup(){if(!owns)return;owns=false;if(keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);if(mouse!=null && mouse.added)InputSystem.RemoveDevice(mouse);foreach(var d in suspended)if(d.added){InputSystem.EnableDevice(d);d.MakeCurrent();}InputSystem.settings.editorInputBehaviorInPlayMode=policy;}
    IEnumerator Start()
    {
        strategy=SessionState.GetInt("NF.Room03Test",0);SessionState.SetInt("NF.Room03Test",-1);policy=InputSystem.settings.editorInputBehaviorInPlayMode;owns=true;
        keyboard=InputSystem.AddDevice<Keyboard>("Room03ValidationKeyboard");mouse=InputSystem.AddDevice<Mouse>("Room03ValidationMouse");InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        foreach(var d in InputSystem.devices.ToArray())if(d.enabled && d!=keyboard && d!=mouse && (d is Keyboard || d is Pointer)){suspended.Add(d);InputSystem.DisableDevice(d);}
        var run=Checks();while(true){bool more;object next=null;try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception ex){Check("Exception",false,ex.ToString());break;}if(!more)break;yield return next;}
        Cleanup();File.WriteAllText("Documentation/Room03/Play-"+new[]{"Mean","Median","Drop"}[strategy]+".json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    IEnumerator Drop(CleaningPiece piece,CleaningSocket socket)
    {
        var playerBody=e.safety.GetComponent<CharacterController>();playerBody.enabled=false;var approach=socket.transform.position-socket.transform.forward*.9f;e.safety.transform.position=new Vector3(approach.x,.03f,approach.z);playerBody.enabled=true;e.safety.ResetSafeHead();Physics.SyncTransforms();
        if(piece.column<0)
        {
            hand.gameObject.SetActive(true);hand.transform.position=piece.Grab.colliders[0].bounds.center;Keys(Key.Space,Key.G);hand.interactionManager.SelectEnter((IXRSelectInteractor)hand,(IXRSelectInteractable)piece.Grab);yield return new WaitForSeconds(.35f);
            hand.transform.position+=socket.snapPoint.position-piece.transform.position;yield return new WaitForSeconds(.18f);Keys(Key.Space);if(hand.IsSelecting(piece.Grab))hand.interactionManager.SelectExit((IXRSelectInteractor)hand,(IXRSelectInteractable)piece.Grab);yield return null;hand.gameObject.SetActive(false);Keys();yield return new WaitForSeconds(.28f);yield break;
        }
        // Exercise the select/exit lifecycle, then place the released rigidbody at the authored socket.
        hand.gameObject.SetActive(true);hand.interactionManager.SelectEnter((IXRSelectInteractor)hand,(IXRSelectInteractable)piece.Grab);yield return null;
        hand.transform.position+=socket.snapPoint.position-piece.transform.position;piece.transform.SetPositionAndRotation(socket.snapPoint.position,socket.snapPoint.rotation);piece.GetComponent<Rigidbody>().position=socket.snapPoint.position;Physics.SyncTransforms();yield return null;
        if(hand.IsSelecting(piece.Grab))hand.interactionManager.SelectExit((IXRSelectInteractor)hand,(IXRSelectInteractable)piece.Grab);hand.gameObject.SetActive(false);yield return new WaitForFixedUpdate();yield return null;
        var rb=piece.GetComponent<Rigidbody>();rb.constraints=RigidbodyConstraints.None;rb.isKinematic=true;piece.transform.SetPositionAndRotation(socket.snapPoint.position,socket.snapPoint.rotation);rb.position=socket.snapPoint.position;rb.rotation=socket.snapPoint.rotation;Physics.SyncTransforms();yield return new WaitForSeconds(.28f);
    }
    IEnumerator Return(CleaningPiece piece)
    {
        var target=piece.home.GetComponentInChildren<CleaningSocket>();yield return Drop(piece,target);yield return new WaitForSeconds(.15f);
    }
    IEnumerator Checks()
    {
        yield return new WaitForSeconds(.6f);e=FindObjectOfType<CleaningExperience>();var doors=FindObjectsOfType<LabDoor>().OrderBy(d=>d.name).ToArray();
        Check("Locked until import",!e.Ready && doors[2].IsLocked,"No premature cleaning or EDA unlock");
        Check("Dynamic DataFrame generated",e.Pieces.Count==48 && e.Pieces.Count(p=>p.column<0)==12 && e.Pieces.Count(p=>p.column>=0)==36,"12 original trays, 36 independent cubes and stable IDs");
        if(SessionState.GetBool("NF.Room03OmitPanels",false))
        {
            // Play-only fixture: preserve authored objects, simulate deleted references.
            e.instructions=null;e.codes=null;e.checks=new TMPro.TMP_Text[]{null};e.progress=null;e.summary=null;
            e.Refresh();Check("Deleted and short UI arrays do not stop missions",e.Pieces.Count==48 && !e.Ready,"No replacement panels created; no early return from mission state updates");
        }
        e.state.Import(FindObjectOfType<DataImportExperience>().dataset);e.Refresh();
        if(strategy==0){Capture("North-Stations",new Vector3(0,2.1f,-.8f),new Vector3(0,1.3f,2.45f));Capture("South-Stations",new Vector3(0,2.0f,.1f),new Vector3(0,1.3f,-2.45f));Capture("Practice-DataFrame",new Vector3(0,1.30f,-.9f),new Vector3(0,1.3f,.8f));Capture("Missing-Station",new Vector3(-1.7f,1.65f,.80f),new Vector3(-1.7f,1.55f,2.45f));Capture("Format-Station",new Vector3(1.7f,1.65f,.80f),new Vector3(1.7f,1.55f,2.45f));}
        var safety=e.safety;var body=safety.GetComponent<CharacterController>();var origin=safety.GetComponent<XROrigin>();origin.Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().enabled=false;
        foreach(var controller in safety.GetComponentsInChildren<ActionBasedController>(true))controller.enableInputTracking=false;
        body.enabled=false;safety.transform.SetPositionAndRotation(e.room.position+new Vector3(0,.03f,0),Quaternion.identity);origin.CameraFloorOffsetObject.transform.localPosition=Vector3.zero;origin.Camera.transform.localPosition=new Vector3(0,1.6f,0);origin.Camera.transform.localRotation=Quaternion.identity;body.enabled=true;safety.ResetSafeHead();Physics.SyncTransforms();yield return null;
        Check("Import activates only missing mission",e.Ready && e.Practice.Stage==0 && !e.Practice.Accepts(CleaningOperation.Format,5,0),"Future stations visible, operations gated");
        hand=safety.GetComponentsInChildren<XRDirectInteractor>(true).First(h=>h.transform.parent.name.Contains("Right"));var missing=e.Pieces.Single(p=>p.recordId==10 && p.column==1);var row=e.Pieces.Single(p=>p.recordId==10 && p.column<0);
        hand.transform.position=missing.transform.position;Physics.SyncTransforms();Keys(Key.Space);yield return new WaitForSeconds(.12f);Keys(Key.Space,Key.G);yield return new WaitForSeconds(.2f);
        Check("Direct cube grab using simulator grip",hand.IsSelecting(missing.Grab),"Space+G synthetic keyboard, real XRI direct overlap");
        Check("Whole row blocked while cube held",!row.Process(hand,row.Grab),"Nested selection guard");
        Keys(Key.Space);yield return new WaitForSeconds(.12f);Keys();yield return new WaitForSeconds(.12f);hand.gameObject.SetActive(false);missing.Recover();yield return null;
        var ray=safety.GetComponentsInChildren<XRRayInteractor>(true).First(r=>r.name=="Ray Interactor" && r.transform.parent.name.Contains("Right"));ray.rayOriginTransform=ray.transform;ray.transform.position=origin.Camera.transform.position;ray.transform.rotation=Quaternion.LookRotation(missing.transform.position-ray.transform.position);Physics.SyncTransforms();
        Keys(Key.Space);yield return new WaitForSeconds(.12f);Keys(Key.Space,Key.G);yield return new WaitForSeconds(.2f);Check("Ray cube grab using simulator grip",ray.IsSelecting(missing.Grab),"Real raycast on independently grabbable cube");Keys(Key.Space);yield return new WaitForSeconds(.12f);Keys();yield return new WaitForSeconds(.12f);missing.Recover();ray.gameObject.SetActive(false);
        hand.gameObject.SetActive(true);hand.transform.position=row.transform.TransformPoint(new Vector3(-.67f,.035f,0));Physics.SyncTransforms();Keys(Key.Space);yield return new WaitForSeconds(.12f);Keys(Key.Space,Key.G);yield return new WaitForSeconds(.20f);
        Check("Whole tray grab using simulator grip",hand.IsSelecting(row.Grab),"Dedicated ROW handle collider");Check("Cube blocked while tray held",!missing.Process(hand,missing.Grab),"No simultaneous parent/child grabbing");Keys(Key.Space);yield return new WaitForSeconds(.12f);Keys();yield return new WaitForSeconds(.55f);hand.gameObject.SetActive(false);row.Recover();
        yield return Drop(missing,e.GetComponentsInChildren<CleaningSocket>().First(s=>s.operation==CleaningOperation.Return && s.recordId==10 && s.column==0));
        Check("Wrong cell cannot change data",e.Practice.Stage==0 && e.Practice.Find(10).Value(1)==null && !e.Pieces.Single(p=>p.recordId==10 && p.column==0).home.GetComponentInChildren<CleaningSocket>().Accept(missing),"Cell identifiers protect return targets");
        // Released lost object must recover without deleting any data.
        var rb=missing.GetComponent<Rigidbody>();rb.position=e.room.position+Vector3.down;rb.isKinematic=false;Physics.SyncTransforms();yield return new WaitForSeconds(1.0f);
        Check("Dropped cube recovery",missing.AtHome && missing.Recoveries>0 && Vector3.Distance(missing.transform.position,missing.home.position)<.01f,"Outside-room loss restores original cell");
        var machineSockets=e.GetComponentsInChildren<CleaningSocket>().Where(s=>s.operation!=CleaningOperation.Return).ToArray();var repair=machineSockets.Single(s=>s.operation==CleaningOperation.Missing && s.name=="InputSocket");
        var recycler=machineSockets.Single(s=>s.operation==CleaningOperation.Missing && s.name=="RowInsertionZone");
        if(strategy<2)
        {
            yield return Drop(missing,repair);Check("Repair input snaps released cube",missing.Docked,"Generous actual trigger socket");
            Check("Cube fits visible repair opening",missing.transform.localScale.x<.15f,"Temporary dock fit, readable hand size restored on pickup");
            e.GetComponentsInChildren<CleaningControl>().First(c=>c.action==strategy && c.GetComponent<UnityEngine.UI.Button>()).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Check("Mean or median UI button works",e.Practice.PendingRecord==10 && !e.Apply(strategy),"Actual Unity Button listener; calculation executes once, repeat blocked");
            Check("Imputation waits for return",e.Practice.Stage==0 && Math.Abs((double)e.Practice.Find(10).Value(1)-(strategy==0?41d/11:3))<1e-12,"41/11 or 3, full precision; stage="+e.Practice.Stage);
            yield return Return(missing);Check("Correct return completes missing mission",missing.AtHome && e.Practice.Stage==1,"Same record and column");
            Check("Original reading size restored",Mathf.Abs(missing.transform.localScale.x-.235f)<.001f,"Dock fit never persists into the DataFrame");
        }
        else{yield return Drop(row,recycler);yield return new WaitForSeconds(.8f);Check("Incomplete tray recycled",e.Practice.Stage==1 && e.Practice.Find(10)==null && !row.gameObject.activeSelf,"Entire row removed, not one cell");}
        var formatted=e.Pieces.Single(p=>p.recordId==5 && p.column==0);var converter=machineSockets.Single(s=>s.operation==CleaningOperation.Format);
        Check("Wrong object rejected by converter",!converter.Accept(e.Pieces.Single(p=>p.recordId==1 && p.column==0)),"No mutation");
        yield return Drop(formatted,converter);Check("Converter input snapped",formatted.Docked,"Actual input socket");
        var control=e.GetComponentsInChildren<CleaningControl>().First(c=>c.action==2 && c.GetComponent<XRSimpleInteractable>());var button=control.GetComponent<XRSimpleInteractable>();hand.gameObject.SetActive(true);hand.transform.position=button.transform.position;hand.interactionManager.SelectEnter((IXRSelectInteractor)hand,(IXRSelectInteractable)button);yield return null;if(hand.IsSelecting(button))hand.interactionManager.SelectExit((IXRSelectInteractor)hand,(IXRSelectInteractable)button);hand.gameObject.SetActive(false);
        Check("Output tray contains corrected numeric cube",Vector3.Distance(formatted.transform.position,e.formatOutput.position)<.01f && e.Practice.Find(5).Value(0) is double && e.Practice.Stage==1,"Physical output; no early completion");
        var output=e.GetComponentsInChildren<CleaningSocket>().Single(s=>s.output);yield return Drop(formatted,output);Check("Output socket accepts corrected cube",formatted.Docked && e.Practice.Stage==1,"Output can be picked up and re-docked without completing the mission");
        yield return Return(formatted);Check("Format return completes mission",e.Practice.Stage==2 && formatted.AtHome,"Stable record 5 column 0");
        int duplicate=strategy==1?2:12;var dup=e.Pieces.Single(p=>p.recordId==duplicate && p.column<0);yield return Drop(dup,machineSockets.Single(s=>s.operation==CleaningOperation.Duplicate));yield return new WaitForSeconds(.8f);
        Check("Either duplicate row can be removed",e.Practice.Stage==(strategy==1?2:3) && e.Practice.Find(duplicate)==null && e.Practice.Find(duplicate==2?12:2)!=null,"Exactly one record survives; stage="+e.Practice.Stage+" busy="+e.Busy+" row home="+dup.AtHome);
        if(strategy==1){var second=e.Pieces.Single(p=>p.recordId==3 && p.column<0);yield return Drop(second,machineSockets.Single(s=>s.operation==CleaningOperation.Duplicate));yield return new WaitForSeconds(.8f);Check("Median-created duplicate also removed",e.Practice.Stage==3 && e.Practice.DuplicateExtras==0 && e.Practice.Find(10)!=null,"(4,3,1) retains corrected record 10; mission waits for every pair");}
        Check("Rows reorganized with stable IDs",e.Practice.Records.Select((r,n)=>Mathf.Abs(e.Pieces.Single(p=>p.recordId==r.Id && p.column<0).home.localPosition.y-(CleaningExperience.RowTop-n*CleaningExperience.RowStep))<.001f).All(v=>v),"Visual homes match current record order");
        var bad=e.Pieces.Single(p=>p.recordId==11 && p.column<0);yield return Drop(bad,machineSockets.Single(s=>s.operation==CleaningOperation.Outlier));yield return new WaitForSeconds(.8f);
        Check("Final validation and actual EDA transfer",e.Practice.Complete && e.state.CleaningComplete && e.state.CleanedRows.Count==(strategy==0?10:9),"Clean numeric snapshot, user's actual strategy; stage="+e.Practice.Stage+" valid="+e.Practice.Valid());
        Check("Only EDA newly unlocked",!doors[2].IsLocked && doors.Skip(3).All(d=>d.IsLocked),"Later rooms remain locked");
        if(SessionState.GetBool("NF.Room03OmitPanels",false))Check("Completion works without optional UI",e.state.CleaningComplete && !e.edaDoor.IsLocked,"Mean/median code display and completion panel are not gameplay dependencies");
        if(strategy==0){Capture("Cleaned-DataFrame",new Vector3(0,1.30f,-.9f),new Vector3(0,1.3f,.8f));Capture("Success",new Vector3(0,1.6f,-.25f),new Vector3(0,1.6f,-1.5f));}
        Check("Original imported rows preserved",e.state.Rows.Count==10 && e.state.Rows[9].Absences==4,"Practice never overwrites original data");
        Check("Completed operations rejected",!e.Apply(0) && !e.Apply(2) && !e.state.PublishCleaned(e.Practice),"No double publication or repeated operation");
        Check("Bold rounded labels on all values",e.Pieces.Where(p=>p.column>=0).All(p=>p.label && p.label.transform.parent.GetComponent<UnityEngine.UI.Image>().sprite==e.rounded),"Dynamic TMP values have backgrounds");
        foreach(var text in e.GetComponentsInChildren<TMPro.TMP_Text>(true))text.ForceMeshUpdate(true);
        var overflowing=e.GetComponentsInChildren<TMPro.TMP_Text>(true).Where(t=>t.isTextOverflowing).Select(t=>t.transform.parent.name).ToArray();
        Check("Text fits panels",overflowing.Length==0,string.Join(", ",overflowing));
    }
}
#endif
