#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using Unity.XR.CoreUtils;
using TMPro;
using NeuroForge.Laboratory;
using NeuroForge.Laboratory.EDA;
using NeuroForge.XR;

public sealed class Room04PlayValidation : MonoBehaviour
{
    [Serializable] public class Entry{public string check,evidence;public bool passed;}
    [Serializable] public class Report{public string mode;public List<Entry> results=new List<Entry>();}
    [InitializeOnLoadMethod] static void Register(){EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.EnteredPlayMode && SessionState.GetInt("NF.EDA.Test",-1)>=0){int requested=SessionState.GetInt("NF.EDA.Test",0);SessionState.SetInt("NF.EDA.Test",-1);new GameObject("EDA validation - temporary").AddComponent<Room04PlayValidation>().strategy=requested;}};}
    public static void Begin(int strategy=0){if(EditorApplication.isPlaying)throw new Exception("Stop Play first");SessionState.SetInt("NF.EDA.Test",strategy);EditorApplication.isPlaying=true;}
    readonly Report report=new Report{mode="Editor Play Mode: actual XR UI raycasts with synthetic mouse/keyboard and pose fixtures. No physical headset claim."};
    readonly List<InputDevice> suspended=new List<InputDevice>();
    Keyboard keyboard;Mouse mouse;InputSettings.EditorInputBehaviorInPlayMode policy;bool owns;int strategy;
    EDAExperience e;PlayerSafety safety;XROrigin origin;CharacterController capsule;XRRayInteractor right,left;
    void Check(string name,bool pass,string evidence){report.results.Add(new Entry{check=name,passed=pass,evidence=evidence});}
    void Keys(bool leftHand=false){InputSystem.QueueStateEvent(keyboard,new KeyboardState(leftHand?Key.LeftShift:Key.Space));}
    void MouseButton(bool down){InputSystem.QueueStateEvent(mouse,new MouseState{buttons=(ushort)(down?1:0)});}
    void OnDisable(){Cleanup();}
    void Cleanup()
    {
        if(!owns)return;owns=false;if(keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);if(mouse!=null && mouse.added)InputSystem.RemoveDevice(mouse);
        foreach(var d in suspended)if(d.added){InputSystem.EnableDevice(d);d.MakeCurrent();}InputSystem.settings.editorInputBehaviorInPlayMode=policy;
    }
    IEnumerator Start()
    {
        policy=InputSystem.settings.editorInputBehaviorInPlayMode;owns=true;
        keyboard=InputSystem.AddDevice<Keyboard>("Room04ValidationKeyboard");mouse=InputSystem.AddDevice<Mouse>("Room04ValidationMouse");InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        foreach(var d in InputSystem.devices.ToArray())if(d.enabled && d!=keyboard && d!=mouse && (d is Keyboard || d is Pointer)){suspended.Add(d);InputSystem.DisableDevice(d);}
        var run=Checks();while(true){bool more;object next=null;try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception ex){Check("Exception",false,ex.ToString());break;}if(!more)break;yield return next;}
        Cleanup();Directory.CreateDirectory("Documentation/Room04");File.WriteAllText("Documentation/Room04/Play-"+new[]{"Mean","Median","Drop"}[strategy]+".json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    void Place(Transform machine)
    {
        capsule.enabled=false;var feet=machine.TransformPoint(Vector3.back*1.2f);feet.y=e.room.position.y+.03f;safety.transform.SetPositionAndRotation(feet,Quaternion.identity);
        origin.CameraFloorOffsetObject.transform.localPosition=Vector3.zero;origin.Camera.transform.localPosition=new Vector3(0,1.6f,0);origin.Camera.transform.localRotation=Quaternion.identity;capsule.enabled=true;safety.ResetSafeHead();Physics.SyncTransforms();
    }
    IEnumerator AimAndClick(Transform machine,Vector3 point,GameObject expected,string label,bool leftHand=false)
    {
        Place(machine);origin.Camera.transform.rotation=Quaternion.LookRotation(point-origin.Camera.transform.position);var ray=leftHand?left:right;
        ray.transform.position=origin.Camera.transform.position+Vector3.down*.12f+machine.right*(leftHand?-.10f:.10f);
        ray.transform.rotation=Quaternion.LookRotation(point-ray.transform.position);Physics.SyncTransforms();
        var simulator=FindObjectOfType<UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator>();
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());MouseButton(false);yield return null;yield return null;
        Keys(leftHand);float handDeadline=Time.realtimeSinceStartup+1.5f;
        while(!(leftHand?simulator.manipulatingLeftController:simulator.manipulatingRightController) && Time.realtimeSinceStartup<handDeadline)yield return null;
        yield return new WaitForSeconds(.12f);
        RaycastResult hit;bool got=ray.TryGetCurrentUIRaycastResult(out hit);
        Check(label+" actual UI ray hit",got && hit.gameObject==expected,"Expected="+expected.name+" hit="+(got?hit.gameObject.name:"none")+" enabled="+ray.enabled);
        int clicks=0;var button=expected.GetComponent<Button>();UnityEngine.Events.UnityAction listener=()=>clicks++;if(button)button.onClick.AddListener(listener);
        MouseButton(true);var controller=ray.GetComponentInParent<ActionBasedController>();float press=0;float pressDeadline=Time.realtimeSinceStartup+1.5f;
        do{yield return null;press=controller.uiPressAction.action==null?-1:controller.uiPressAction.action.ReadValue<float>();}while(press<.5f && Time.realtimeSinceStartup<pressDeadline);
        yield return new WaitForSeconds(.12f);
        string trace=" UI enabled="+controller.uiPressAction.action.enabled+" simulator trigger="+simulator.triggerAction.action.enabled+":"+simulator.triggerAction.action.ReadValue<float>()+" mouse="+mouse.enabled+":"+mouse.leftButton.ReadValue()+" mode="+simulator.deviceMode+" selected="+simulator.manipulatingLeftController+"/"+simulator.manipulatingRightController;
        MouseButton(false);yield return new WaitForSeconds(.25f);
        if(button){button.onClick.RemoveListener(listener);Check(label+" XR click dispatch",clicks==1,"click events="+clicks+" held UI press="+press+trace);}
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return new WaitForSeconds(.10f);
    }
    IEnumerator Click(int action,bool leftHand=false)
    {
        var b=e.GetComponentsInChildren<EDAButton>().Single(x=>x.action==action);yield return AimAndClick(b.transform.parent,b.transform.position,b.gameObject,"Action "+action,leftHand);
    }
    string Signature()=>string.Join(";",e.state.CleanedRows.Select(r=>r.RecordId+":"+r.StudyHours.ToString("R",CultureInfo.InvariantCulture)+":"+r.Absences.ToString("R",CultureInfo.InvariantCulture)+":"+r.Result).ToArray());
    bool DistributionLabelsClear()
    {
        var d=e.distribution;var eye=d.machine.TransformPoint(new Vector3(0,.84f,-1.65f));
        var targets=d.IntervalLabels.Take(d.Frequencies.Length).Select(t=>t.transform.parent.position).Concat(new[]{d.chartOrigin.Find("X axis label").position}).ToArray();bool clear=true;
        foreach(var mesh in d.machine.GetComponentsInChildren<MeshFilter>())
        {
            var collider=mesh.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=mesh.sharedMesh;
            try{foreach(var point in targets){RaycastHit hit;var delta=point-eye;if(collider.Raycast(new Ray(eye,delta.normalized),out hit,delta.magnitude-.003f))clear=false;}}
            finally{collider.enabled=false;Destroy(collider);}
        }
        return clear;
    }
    void Capture(string name,Transform machine,Vector3 localEye,Vector3 localTarget)
    {
        Canvas.ForceUpdateCanvases();var go=new GameObject("EDA documentation camera - temporary");var c=go.AddComponent<Camera>();c.enabled=false;c.fieldOfView=60;c.nearClipPlane=.025f;go.transform.position=machine.TransformPoint(localEye);go.transform.LookAt(machine.TransformPoint(localTarget));var rt=RenderTexture.GetTemporary(1400,1100,24);var prior=RenderTexture.active;
        try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;var t=new Texture2D(1400,1100,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1400,1100),0,0);t.Apply();Directory.CreateDirectory("Documentation/Room04/Screenshots");File.WriteAllBytes("Documentation/Room04/Screenshots/"+name+".png",t.EncodeToPNG());Destroy(t);}finally{c.targetTexture=null;RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);Destroy(go);}
    }
    IEnumerator Checks()
    {
        yield return new WaitForSeconds(.7f);e=FindObjectOfType<EDAExperience>();safety=FindObjectOfType<PlayerSafety>();origin=safety.GetComponent<XROrigin>();capsule=safety.GetComponent<CharacterController>();
        origin.Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().enabled=false;
        foreach(var c in safety.GetComponentsInChildren<ActionBasedController>(true))c.enableInputTracking=false;
        right=safety.GetComponentsInChildren<XRRayInteractor>(true).First(r=>r.name=="Ray Interactor" && r.transform.parent.name.Contains("Right"));left=safety.GetComponentsInChildren<XRRayInteractor>(true).First(r=>r.name=="Ray Interactor" && r.transform.parent.name.Contains("Left"));right.rayOriginTransform=right.transform;left.rayOriginTransform=left.transform;
        Check("No dataset fallback or premature station access",!e.Ready && e.GetComponentsInChildren<EDAButton>().All(b=>!b.GetComponent<Button>().interactable) && e.splitDoor.IsLocked,"Import and clean the actual data before EDA");
        foreach(var machine in new[]{e.statistics.machine,e.distribution.machine,e.relationships.machine})
        {
            Place(machine);var start=safety.transform.position;
            for(int step=0;step<35;step++){capsule.Move(machine.forward*.06f);Physics.SyncTransforms();}
            float moved=Vector3.Dot(safety.transform.position-start,machine.forward);
            Check(machine.name+" collision-aware furniture stop",moved>.05f && moved<.7f,"Actual CharacterController.Move progress="+moved+"; no locomotion provider disabled");
        }
        e.state.Import(FindObjectOfType<DataImportExperience>().dataset);var cleaning=FindObjectOfType<CleaningExperience>();var p=cleaning.Practice;
        if(strategy==2)p.Drop(CleaningOperation.Missing,10);else{p.Impute(10,1,strategy==1);p.Return(10,1);}p.ConvertFormat(5,0);p.Return(5,0);
        while(p.Stage==2)p.Drop(CleaningOperation.Duplicate,p.Records.First(r=>p.IsDuplicate(r.Id)).Id);p.Drop(CleaningOperation.Outlier,11);cleaning.Refresh();yield return new WaitForSeconds(.2f);
        Check("Actual cleaning snapshot received",e.Ready && ReferenceEquals(e.Rows,e.state.CleanedRows) && e.Rows.Count==(strategy==0?10:9),"Existing CleaningPractice and PublishCleaned; no replacement dataset");
        string signature=Signature();Check("Sequential station guards",!e.distribution.Show(EDAView.Results) && !e.relationships.Show() && e.Stage==0 && !e.statistics.Analyze(),"No completion before the required interactions");
        Check("Initial statistics placeholders",e.statistics.minimum.text=="--" && e.statistics.average.text=="--" && e.statistics.maximum.text=="--","No fabricated initial values");
        yield return Click(0,true);Check("Clock selects Study Hours",e.statistics.Selected==EDAFeature.StudyHours,"Actual left-controller UI click");
        yield return Click(2);yield return new WaitForSeconds(.45f);var h=e.statistics.Displayed.Value;
        Check("Hours statistics correct",h.Minimum==1 && Math.Abs(h.Average-(strategy==0?4.2:38d/9))<1e-12 && h.Maximum==8,"Min/mean/max derived from current cleaned rows");
        Check("One feature does not advance",e.statistics.HoursAnalyzed && !e.statistics.AbsencesAnalyzed && e.Stage==0,"Independent analyzed-feature flags");
        yield return Click(1);Check("Feature switch clears stale values",e.statistics.Selected==EDAFeature.Absences && e.statistics.average.text=="--" && !e.statistics.Displayed.HasValue,"People icon selects Absences");
        yield return Click(2);yield return new WaitForSeconds(.45f);var a=e.statistics.Displayed.Value;
        Check("Fractional absences retained",a.Minimum==0 && Math.Abs(a.Average-(strategy==0?202d/55:11d/3))<1e-12 && a.Maximum==8 && e.statistics.average.text==(strategy==0?"3.67":"3.67"),"Full precision internally; invariant two-decimal display");
        Check("Both analyses advance exactly once",e.statistics.Complete && e.Stage==1 && !e.Complete && e.splitDoor.IsLocked,"Distribution is now enabled");
        if(strategy==0)Capture("Statistics",e.statistics.machine,new Vector3(0,.65f,-1.35f),new Vector3(0,.40f,-.05f));
        int common=0,renderers=0;
        for(int view=0;view<3;view++)
        {
            yield return Click(3+view);yield return new WaitForSeconds(.72f);var d=e.distribution;var expected=EDAAnalysis.Counts(e.Rows,(EDAView)view);
            Check("View "+view+" exact frequencies and total",d.Frequencies.SequenceEqual(expected) && d.Frequencies.Sum()==e.Rows.Count && d.FrequencyLabels.Take(expected.Length).Select(t=>t.text).SequenceEqual(expected.Select(v=>v.ToString())),string.Join(",",d.Frequencies));
            Check("View "+view+" requested colors",d.Bars.Take(expected.Length).Select((bar,i)=>bar.GetComponent<Renderer>().sharedMaterial==(view==2?(i==0?e.passMaterial:e.failMaterial):view==1?e.absencesHistogramMaterial:e.histogramMaterial)).All(v=>v),"Cyan Study Hours, purple Absences, green Pass and red Fail");
            if(view==0){common=d.CountMaximum;renderers=d.chartOrigin.GetComponentsInChildren<Renderer>(true).Length;}
            Check("View "+view+" common scale and bar geometry",d.CountMaximum==common && d.Bars.Take(expected.Length).Select((bar,i)=>Mathf.Abs(bar.localScale.y-d.chartSize.y*expected[i]/common)<.001f && Mathf.Abs(bar.localScale.x-(view==2?d.chartSize.x/expected.Length*.58f:d.chartSize.x/expected.Length))<.001f).All(v=>v),"Adjacent numeric bins; separated categorical bars");
            Check("View "+view+" no object accumulation",d.chartOrigin.GetComponentsInChildren<Renderer>(true).Length==renderers,"Four pooled bars; labels and axes reused");
            Check("View "+view+" labels clear original mesh",DistributionLabelsClear(),"Actual supplied mesh ray test from the normal viewing position, not just text bounds");
            if(strategy==0)Capture("Distribution-"+(EDAView)view,d.machine,new Vector3(0,.84f,-1.65f),new Vector3(0,.63f,-.05f));
            if(view<2)Check("Partial distributions do not advance "+view,e.Stage==1 && !e.distribution.Complete,"Each view tracked independently");
        }
        Check("Three views enable Relationships",e.distribution.Complete && e.Stage==2 && !e.relationships.Complete && e.splitDoor.IsLocked,"No NOVA dependency");
        for(int i=0;i<8;i++)e.distribution.Show((EDAView)(i%3));yield return new WaitForSeconds(.75f);
        Check("Rapid switching cancels safely",e.distribution.chartOrigin.GetComponentsInChildren<Renderer>(true).Length==renderers && e.Stage==2 && e.distribution.Frequencies.Sum()==e.Rows.Count,"No overlapping charts or duplicate objects");
        yield return Click(6);yield return new WaitForSeconds(1f);var relation=e.relationships;
        Check("One sphere per real student",relation.PlotReady && relation.Points.Length==e.Rows.Count && relation.Points.Select(t=>t.Record.RecordId).SequenceEqual(e.Rows.Select(r=>r.RecordId)),"Stable source IDs; no extra data dimension");
        Check("White backgrounds remain decorative",new[]{e.distribution.chartOrigin,relation.plotOrigin}.All(root=>{var t=root.Find("White graph background");return t && t.GetComponent<Image>().color==Color.white && !t.GetComponent<Image>().raycastTarget && t.GetComponents<Collider>().Length==0 && t.localPosition.z>0;}),"Axes and points are in front of the white backing; XRI selection plane remains unobstructed");
        Check("Exact positions and outcome colors",relation.Points.All(point=>Vector3.Distance(point.transform.localPosition,relation.Project(point.Record))<.0001f && Mathf.Abs(point.transform.localPosition.z)<.00001f && point.GetComponent<Renderer>().sharedMaterial==(point.Record.Result==1?e.passMaterial:e.failMaterial)),"Actual hours/absences mapped into the chart plane");
        var knownLow=relation.Points.Single(point=>point.Record.RecordId==1);var knownHigh=relation.Points.Single(point=>point.Record.RecordId==5);
        var fractional=relation.Points.FirstOrDefault(point=>point.Record.RecordId==10);
        Check("Independent known coordinate anchors",relation.HoursMaximum==8 && relation.AbsencesMaximum==8 && Vector3.Distance(knownLow.transform.localPosition,new Vector3(-relation.plotSize.x*.375f,relation.plotSize.y,0))<.000001f && Vector3.Distance(knownHigh.transform.localPosition,new Vector3(relation.plotSize.x*.5f,0,0))<.000001f && (strategy==2 || (fractional && Mathf.Abs(fractional.transform.localPosition.y-relation.plotSize.y*(float)(strategy==0?41d/88:3d/8))<.000001f)),"Known (1,8), (8,0), and imputed coordinates checked independently of Project()");
        var selected=relation.Points.Where(point=>point.Record.RecordId==1 || point.Record.RecordId==5 || point.Record.RecordId==9).ToArray();
        var surface=relation.plotOrigin.Find("Scatter selection surface").gameObject;
        for(int i=0;i<selected.Length;i++)
        {
            yield return AimAndClick(relation.machine,selected[i].transform.position,surface,"Student "+selected[i].Record.RecordId,i==1);
            var row=selected[i].Record;Check("Student "+row.RecordId+" selected data correct",relation.SelectedId==row.RecordId && relation.information.text.Contains("Student: "+row.RecordId+"\n") && relation.information.text.Contains("Absences: "+EDAAnalysis.Number(row.Absences)) && relation.information.text.Contains(row.Result==1?"Pass":"Fail"),"Actual controller trigger updates the integrated display");
            if(i==0){yield return AimAndClick(relation.machine,selected[i].transform.position,surface,"Repeat student");Check("Repeat selection does not count twice",relation.InspectedCount==1 && !relation.Complete,"Distinct RecordId set");}
            if(i<2)Check("Inspection threshold enforced "+i,!relation.Complete && e.Stage==2 && e.splitDoor.IsLocked,"Start plus fewer than three distinct records is insufficient");
        }
        Check("EDA completion and Data Split transition",e.Complete && relation.Complete && e.state.EDAComplete && !e.splitDoor.IsLocked,"Three distinct records; no voice/dialogue gate");
        var count=relation.Points.Length;relation.Show();e.statistics.SelectFeature(EDAFeature.StudyHours);e.statistics.Analyze();yield return new WaitForSeconds(.45f);
        Check("Completed stations remain revisitable",relation.Points.Length==count && e.Stage==3 && !e.splitDoor.IsLocked && !e.state.CompleteEDA(),"No duplicate points, progress reset or repeated completion");
        Check("Cleaned dataset unchanged",ReferenceEquals(e.Rows,e.state.CleanedRows) && Signature()==signature,"IDs, full-precision values, ordering and shared snapshot retained");
        bool allInformation=true;
        foreach(var row in e.Rows){relation.SelectRecord(row.RecordId);allInformation&=relation.information.text.Contains("Student: "+row.RecordId+"\n") && relation.information.text.Contains("Study Hours: "+EDAAnalysis.Number(row.StudyHours)) && relation.information.text.Contains("Absences: "+EDAAnalysis.Number(row.Absences));}
        Check("Every real record has accurate information",allInformation,"Includes the fractional imputed student, stable IDs and either retained duplicate");
        // Isolated selection fixture uses the actual original duplicate pair 2/12.
        // It never replaces, publishes or changes the adventure's cleaned snapshot.
        var originalPoints=relation.Points;var fixture=new CleaningPractice();var temporary=new List<GameObject>();
        try
        {
            var pair=new[]{2,12}.Select(id=>{var raw=fixture.Find(id);var go=new GameObject("Test-only coincident original record "+id);go.transform.SetParent(relation.plotOrigin,false);var point=go.AddComponent<EDAStudentPoint>();point.Initialize(new CleanedStudentRow(id,(double)raw.Value(0),(double)raw.Value(1),(int)(double)raw.Value(2)));go.transform.localPosition=relation.Project(point.Record);temporary.Add(go);return point;}).ToArray();
            typeof(EDARelationshipStation).GetProperty("Points").SetValue(relation,pair,null);
            relation.SelectRecord(2);relation.SelectNearest(pair[0].transform.localPosition);int first=relation.SelectedId;relation.SelectNearest(pair[0].transform.localPosition);
            Check("Coincident original records cycle without jitter",first==12 && relation.SelectedId==2 && pair[0].transform.localPosition==pair[1].transform.localPosition,"Uncleaned source duplicate pair used only in this test; true feature coordinates preserved");
        }
        finally{typeof(EDARelationshipStation).GetProperty("Points").SetValue(relation,originalPoints,null);foreach(var go in temporary)Destroy(go);}
        relation.SelectRecord(9);
        Check("Overlap fixture does not alter adventure data",ReferenceEquals(e.Rows,e.state.CleanedRows) && Signature()==signature,"No test records published");
        Check("Original imported dataset unchanged",e.state.Rows.Count==10 && e.state.Rows[9].Absences==4,"Official reference preserved");
        foreach(var t in e.GetComponentsInChildren<TMP_Text>(true))t.ForceMeshUpdate(true);
        var overflow=e.GetComponentsInChildren<TMP_Text>(true).Where(t=>t.isTextOverflowing).Select(t=>t.transform.parent.name).ToArray();
        Check("Dynamic typography and fitting",overflow.Length==0 && e.GetComponentsInChildren<TMP_Text>(true).All(t=>t.font==e.font && t.fontSharedMaterial==e.fontPreset),string.Join(",",overflow));
        if(strategy==0){Capture("Relationships",relation.machine,new Vector3(0,1.02f,-1.85f),new Vector3(0,.98f,0));Capture("Room-Overview",e.room,new Vector3(0,2.3f,.2f),new Vector3(0,1.2f,-2.5f));}
    }
}
#endif
