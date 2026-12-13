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

public class Room03RowCarryPlayValidation : MonoBehaviour
{
    [InitializeOnLoadMethod] static void Register(){EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("NF.RowCarryTest",false)){SessionState.SetBool("NF.RowCarryTest",false);new GameObject("Row carry validation").AddComponent<Room03RowCarryPlayValidation>();}};}
    public static void Begin(){if(EditorApplication.isPlaying)throw new Exception("Stop Play first");SessionState.SetBool("NF.RowCarryTest",true);EditorApplication.isPlaying=true;}
    Phase02MainPlayValidation.Report report=new Phase02MainPlayValidation.Report{mode="Synthetic simulator grip with real XRI raycasts and controller trajectories. No row teleport/forced selection for these checks. Not physical Quest validation."};
    Keyboard keyboard;Mouse mouse;bool owns;InputSettings.EditorInputBehaviorInPlayMode policy;readonly List<InputDevice> suspended=new List<InputDevice>();
    CleaningExperience e;XRRayInteractor ray;CharacterController cc;XROrigin origin;float range;
    void Check(string name,bool pass,string details){report.results.Add(new Phase02MainPlayValidation.Result{check=name,passed=pass,evidence=details});}
    void Keys(params Key[] keys){InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));}
    void OnDisable(){Cleanup();}
    void Cleanup(){if(!owns)return;owns=false;if(keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);if(mouse!=null && mouse.added)InputSystem.RemoveDevice(mouse);foreach(var d in suspended)if(d.added){InputSystem.EnableDevice(d);d.MakeCurrent();}InputSystem.settings.editorInputBehaviorInPlayMode=policy;}
    IEnumerator Start()
    {
        policy=InputSystem.settings.editorInputBehaviorInPlayMode;owns=true;keyboard=InputSystem.AddDevice<Keyboard>("Room03ValidationRowKeyboard");mouse=InputSystem.AddDevice<Mouse>("Room03ValidationRowMouse");InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        foreach(var d in InputSystem.devices.ToArray())if(d.enabled && d!=keyboard && d!=mouse && (d is Keyboard || d is Pointer)){suspended.Add(d);InputSystem.DisableDevice(d);}
        var run=Checks();while(true){bool more;object next=null;try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception ex){Check("Exception",false,ex.ToString());break;}if(!more)break;yield return next;}
        Cleanup();File.WriteAllText("Documentation/Room03/Fixes/Row-Carry-Play.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    void Place(Vector3 local)
    {cc.enabled=false;e.safety.transform.SetPositionAndRotation(e.room.TransformPoint(local),Quaternion.identity);origin.CameraFloorOffsetObject.transform.localPosition=Vector3.zero;origin.Camera.transform.localPosition=new Vector3(0,1.6f,0);origin.Camera.transform.localRotation=Quaternion.identity;cc.enabled=true;e.safety.ResetSafeHead();Physics.SyncTransforms();}
    CleaningPiece Row(int id)=>e.Pieces.Single(p=>p.recordId==id && p.column<0);
    IEnumerator Grab(CleaningPiece row,string label)
    {
        Place(new Vector3(0,.03f,-1.05f));ray.transform.position=e.head.position+new Vector3(.15f,-.12f,-.15f);ray.transform.rotation=Quaternion.LookRotation(row.transform.TransformPoint(new Vector3(-.67f,.035f,-.12f))-ray.transform.position);Physics.SyncTransforms();
        float distance=Vector3.Distance(ray.transform.position,row.transform.position);Keys(Key.Space);yield return new WaitForSeconds(.15f);Keys(Key.Space,Key.G);yield return new WaitForSeconds(.45f);
        Check(label+" distant ray selection",distance>1.5f && ray.IsSelecting(row.Grab),"selection distance="+distance+" held="+ray.IsSelecting(row.Grab));
        Check(label+" near-hand reduced representation",Vector3.Distance(row.transform.position,ray.transform.position)<e.rowInteraction.controllerDistance+.10f && Mathf.Abs(row.transform.localScale.x-e.rowInteraction.heldScale)<.025f,"holding distance="+Vector3.Distance(row.transform.position,ray.transform.position)+" scale="+row.transform.localScale);
        Check(label+" values and detection colliders preserved",e.Pieces.Where(p=>p.recordId==row.recordId && p.column>=0).All(p=>p.transform.parent==row.transform && p.label.text==CleaningPractice.Display(e.Practice.Find(p.recordId).Value(p.column)) && p.GetComponent<Collider>().enabled && p.GetComponent<Collider>().isTrigger),"Whole record shrinks together; three labels remain synchronized");
    }
    IEnumerator MoveTo(CleaningPiece row,CleaningSocket socket,Vector3 offset)
    {
        var approach=e.room.InverseTransformPoint(socket.snapPoint.position-socket.transform.forward*1.1f);approach.y=.03f;Place(approach);
        ray.transform.rotation=socket.transform.rotation;ray.transform.position=socket.snapPoint.position+offset-ray.transform.forward*e.rowInteraction.controllerDistance;Physics.SyncTransforms();yield return new WaitForSeconds(.20f);
        Check("Controller controls record "+row.recordId,ray.IsSelecting(row.Grab) && Vector3.Distance(row.transform.position,socket.snapPoint.position+offset)<.08f,"Only controller moved, not the row rigidbody");
    }
    IEnumerator Release(){Keys(Key.Space);yield return new WaitForSeconds(e.rowInteraction.releaseGrace+e.rowInteraction.returnDuration+.15f);Keys();yield return null;}
    IEnumerator Checks()
    {
        yield return new WaitForSeconds(.7f);e=FindObjectOfType<CleaningExperience>();e.state.Import(FindObjectOfType<DataImportExperience>().dataset);e.Refresh();cc=e.safety.GetComponent<CharacterController>();origin=e.safety.GetComponent<XROrigin>();origin.Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().enabled=false;
        foreach(var controller in e.safety.GetComponentsInChildren<ActionBasedController>(true))controller.enableInputTracking=false;
        foreach(var direct in e.safety.GetComponentsInChildren<XRDirectInteractor>(true))direct.gameObject.SetActive(false);
        ray=e.safety.GetComponentsInChildren<XRRayInteractor>(true).First(r=>r.name=="Ray Interactor" && r.transform.parent.name.Contains("Right"));ray.rayOriginTransform=ray.transform;range=ray.maxRaycastDistance;
        var bins=e.GetComponentsInChildren<CleaningSocket>().Where(s=>s.name=="RowInsertionZone").ToArray();var missing=bins.Single(s=>s.operation==CleaningOperation.Missing);
        for(int i=0;i<3;i++)
        {
            var wrong=Row(1);yield return Grab(wrong,"Repeated incorrect drop "+i);yield return MoveTo(wrong,missing,Vector3.zero);
            Check("Incorrect row is not highlighted "+i,!missing.compatibleGlow.enabled && !missing.Accept(wrong,true),"No silent deletion of valid record");yield return Release();
            Check("Incorrect drop restores exact home "+i,wrong.AtHome && Vector3.Distance(wrong.transform.position,wrong.home.position)<.005f && Vector3.Distance(wrong.transform.localScale,wrong.rowCarry.OriginalScale)<.001f && e.Practice.Find(1)!=null && e.Practice.Records.Count==12,"Immediately selectable again, no record mutation");
        }
        for(int i=0;i<3;i++)
        {
            var row=Row(10);yield return Grab(row,"Repeated outside drop "+i);yield return MoveTo(row,missing,missing.transform.right*(missing.rowDropHalfExtents.x+missing.rowDropPadding.x+.18f));
            Check("Outside drop zone rejected "+i,!missing.Accept(row,true),"Release outside boundary must not be recycled while returning");yield return Release();
            Check("Outside release restores family state "+i,row.AtHome && !row.GetComponent<Collider>().isTrigger && e.Pieces.Where(p=>p.recordId==10 && p.column>=0).All(p=>p.AtHome && p.transform.parent==e.frame && !p.GetComponent<Collider>().isTrigger) && e.Practice.Stage==0,"Exact home scale, collider flags and independent cell ownership restored");
        }
        var incomplete=Row(10);yield return Grab(incomplete,"Incomplete record");
        ray.transform.position=e.room.TransformPoint(new Vector3(-1.7f,.50f,2.45f));yield return new WaitForSeconds(.20f);
        Check("Furniture does not cancel the held row",ray.IsSelecting(incomplete.Grab) && incomplete.GetComponent<Rigidbody>().isKinematic && !incomplete.GetComponent<Rigidbody>().useGravity,"Controller trajectory through a table; all detection colliders remain enabled");
        yield return MoveTo(incomplete,missing,missing.transform.right*.24f+missing.transform.up*.13f+missing.transform.forward*.18f);
        Check("Compatible row highlights bin before release",missing.compatibleGlow.enabled && missing.Accept(incomplete,true),"Deliberately offset release, not precise center insertion");yield return Release();yield return new WaitForSeconds(.5f);
        Check("Incomplete row recycled once",e.Practice.Stage==1 && e.Practice.Find(10)==null && e.Practice.Records.Count==11,"Actual ray release invokes shared validated recycler");
        // Fixture setup for subsequent row operations. Full cube/button paths are
        // independently exercised by all three Room03PlayValidation suites.
        e.Practice.ConvertFormat(5,0);e.Practice.Return(5,0);e.Pieces.Single(p=>p.recordId==5 && p.column==0).label.text=CleaningPractice.Display(e.Practice.Find(5).Value(0));e.Refresh();
        var duplicate=Row(12);yield return Grab(duplicate,"Duplicate record");var dup=bins.Single(s=>s.operation==CleaningOperation.Duplicate);yield return MoveTo(duplicate,dup,dup.transform.right*.20f+dup.transform.up*.12f);Check("Duplicate recycler highlights",dup.compatibleGlow.enabled,"Only current valid operation");yield return Release();yield return new WaitForSeconds(.5f);
        Check("Duplicate recycled exactly once",e.Practice.Stage==3 && e.Practice.Find(12)==null && e.Practice.Find(2)!=null,"One copy kept");
        var invalid=Row(11);yield return Grab(invalid,"Impossible record");var outlier=bins.Single(s=>s.operation==CleaningOperation.Outlier);yield return MoveTo(invalid,outlier,-outlier.transform.right*.20f+outlier.transform.up*.10f);Check("Impossible recycler highlights",outlier.compatibleGlow.enabled,"Valid row in a generous zone");yield return Release();yield return new WaitForSeconds(.5f);
        Check("Actual cleaned data reaches EDA",e.Practice.Complete && e.state.CleaningComplete && e.state.CleanedRows.Count==9 && e.state.Rows.Count==10,"No changes to educational operations or imported data");
        Check("Ray range unchanged",ray.maxRaycastDistance==range,"Original distant selection range="+range);
        Check("No duplicate processing after waiting",e.Practice.Stage==4 && !e.Practice.Drop(CleaningOperation.Outlier,11) && !e.Practice.Drop(CleaningOperation.Duplicate,12),"Completed records cannot be deleted again");
    }
}
#endif
