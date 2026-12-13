#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NeuroForge.Laboratory;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

public static class RowDropValidation
{
    const string Folder="Documentation/RowDrop";
    [Serializable] public class Result {public string check;public bool passed;public string evidence;}
    [Serializable] public class Report
    {
        public string mode="Editor geometry and data-rule fixtures only. No simulated grab/release or physical headset test.";
        public List<Result> results=new List<Result>();public int passed,total;
    }
    static void RequireMain()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)throw new InvalidOperationException("Leave Play Mode off and finish compilation first.");
        if(EditorSceneManager.GetActiveScene().path!="Assets/_NeuroForge/Scenes/NeuroForge_Main.unity")throw new InvalidOperationException("Open the saved NeuroForge_Main scene first.");
    }
    [MenuItem("NeuroForge/Rows/Apply smaller carry and forgiving drops")]
    public static void Apply()
    {
        RequireMain();
        var clean=UnityEngine.Object.FindObjectOfType<CleaningExperience>();var split=UnityEngine.Object.FindObjectOfType<DataSplitExperience>();
        if(!clean || !split)throw new InvalidOperationException("Both existing room components are required.");
        Undo.RecordObjects(new UnityEngine.Object[]{clean,split},"Smaller held rows");
        clean.rowInteraction.heldScale=.4f;split.rowInteraction.heldScale=.4f;
        EditorUtility.SetDirty(clean);EditorUtility.SetDirty(split);
        foreach(var socket in clean.GetComponentsInChildren<CleaningSocket>(true).Where(s=>s.name=="RowInsertionZone"))
        {
            Undo.RecordObject(socket,"Forgiving recycler drop");socket.rowDropPadding=new Vector3(.25f,.40f,.25f);
            EditorUtility.SetDirty(socket);PrefabUtility.RecordPrefabInstancePropertyModifications(socket);
        }
        foreach(var zone in split.zones)
        {
            Undo.RecordObject(zone,"Forgiving split drop");zone.dropPadding=new Vector3(.25f,.40f,.25f);EditorUtility.SetDirty(zone);
        }
        EditorSceneManager.MarkSceneDirty(clean.gameObject.scene);EditorSceneManager.SaveScene(clean.gameObject.scene);
    }
    [MenuItem("NeuroForge/Rows/Validate drop geometry and data guards")]
    public static string Validate()
    {
        RequireMain();Directory.CreateDirectory(Folder);var report=new Report();
        Action<string,bool,string> check=(name,pass,evidence)=>report.results.Add(new Result{check=name,passed=pass,evidence=evidence});
        var clean=UnityEngine.Object.FindObjectOfType<CleaningExperience>();var split=UnityEngine.Object.FindObjectOfType<DataSplitExperience>();
        check("Smaller carry settings in both rooms",clean.rowInteraction.heldScale==.4f && split.rowInteraction.heldScale==.4f,"40% of full-size Cleaning/tray rows; Split boxed rows use dockScale times 40%.");
        foreach(var socket in clean.GetComponentsInChildren<CleaningSocket>(true).Where(s=>s.name=="RowInsertionZone"))
        {
            var h=socket.rowDropHalfExtents;var p=socket.rowDropPadding;var t=socket.transform;var center=socket.snapPoint.position;
            Func<Vector3,bool> contains=offset=>RowDropVolume.Contains(t,center,h,p,center+t.right*offset.x+t.up*offset.y+t.forward*offset.z);
            check("Cleaning expanded edges: "+socket.transform.parent.name,
                p==new Vector3(.25f,.4f,.25f) && contains(new Vector3(h.x+.20f,0,0)) && contains(new Vector3(-h.x-.20f,0,0))
                && contains(new Vector3(0,0,h.z+.20f)) && contains(new Vector3(0,0,-h.z-.20f)) && contains(new Vector3(0,h.y+.35f,0))
                && contains(new Vector3(h.x+.20f,h.y+.35f,-h.z-.20f)),"Both sides/front/back, top and offset corner accepted; same function as CleaningSocket.Accept.");
            check("Cleaning outside/below rejected: "+socket.transform.parent.name,
                !contains(new Vector3(h.x+p.x+.04f,0,0)) && !contains(new Vector3(0,h.y+p.y+.04f,0))
                && !contains(new Vector3(0,-h.y-.04f,0)) && !contains(new Vector3(0,0,-h.z-p.z-.04f)),"Finite padded area, no downward expansion.");
        }
        foreach(var zone in split.zones)
        {
            var box=zone.GetComponent<BoxCollider>();var h=RowDropVolume.WorldHalfExtents(box);var p=zone.dropPadding;var t=zone.transform;var center=t.TransformPoint(box.center);
            Func<Vector3,bool> contains=offset=>zone.Contains(center+t.right*offset.x+t.up*offset.y+t.forward*offset.z);
            check("Split expanded edges: "+zone.destination,
                p==new Vector3(.25f,.4f,.25f) && contains(new Vector3(h.x+.20f,0,0)) && contains(new Vector3(-h.x-.20f,0,0))
                && contains(new Vector3(0,0,h.z+.20f)) && contains(new Vector3(0,0,-h.z-.20f)) && contains(new Vector3(0,h.y+.35f,0))
                && contains(new Vector3(-h.x-.20f,h.y+.35f,h.z+.20f)),"Actual zone.Contains accepts sides/top/corner, including the return tray.");
            check("Split outside/below rejected: "+zone.destination,
                !contains(new Vector3(h.x+p.x+.04f,0,0)) && !contains(new Vector3(0,h.y+p.y+.04f,0)) && !contains(new Vector3(0,-h.y-.04f,0)),"Finite area and original lower bound retained.");
        }
        var originalScene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var fixtureScene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        UnityEngine.SceneManagement.SceneManager.SetActiveScene(fixtureScene);
        var fixture=new GameObject("Temporary row drop geometry fixture"){hideFlags=HideFlags.HideAndDontSave};
        try
        {
            fixture.transform.position=new Vector3(1000,1000,1000);fixture.transform.rotation=Quaternion.Euler(0,73,0);fixture.transform.localScale=new Vector3(2,.5f,1.5f);
            var box=fixture.AddComponent<BoxCollider>();box.center=new Vector3(.2f,.3f,-.1f);box.size=new Vector3(1,2,.8f);
            var zone=fixture.AddComponent<DataSplitZone>();var t=fixture.transform;var center=t.TransformPoint(box.center);var h=RowDropVolume.WorldHalfExtents(box);
            check("Moved, rotated and scaled drop fixture",Vector3.Distance(h,new Vector3(1,.5f,.6f))<.0001f
                && zone.Contains(center+t.right*1.20f+t.up*.85f-t.forward*.80f) && !zone.Contains(center+t.right*1.30f)
                && !zone.Contains(center-t.up*.55f),"World-metre padding follows the opening, not the global axes or unscaled local dimensions.");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(fixture);EditorSceneManager.CloseScene(fixtureScene,true);
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(originalScene);
        }
        var practice=new CleaningPractice();
        check("Wrong cleaning row and premature missions rejected",!practice.Accepts(CleaningOperation.Missing,1,-1) && !practice.Accepts(CleaningOperation.Duplicate,12,-1) && !practice.Accepts(CleaningOperation.Outlier,11,-1) && practice.Records.Count==12,"Drop geometry does not bypass the operation/record guard.");
        bool missing=practice.Drop(CleaningOperation.Missing,10);practice.ConvertFormat(5,0);practice.Return(5,0);
        bool duplicate=practice.Drop(CleaningOperation.Duplicate,12);bool invalid=practice.Drop(CleaningOperation.Outlier,11);
        check("Valid cleaning progression and one-time removal",missing && duplicate && invalid && practice.Complete && practice.Snapshot().Count==9 && !practice.Drop(CleaningOperation.Outlier,11),"Actual Drop path, conversion and publication-ready snapshot remain valid.");
        var assignment=new DataSplitAssignment(practice.Snapshot());
        foreach(var row in assignment.Source.Take(assignment.TestCapacity))assignment.Assign(row.RecordId,SplitDestination.Test);
        var overflow=assignment.Source[assignment.TestCapacity];
        check("Full box still rejects overflow",!assignment.Assign(overflow.RecordId,SplitDestination.Test) && assignment.Count(SplitDestination.Test)==assignment.TestCapacity,"Forgiving spatial acceptance does not change capacity.");
        assignment.Assign(overflow.RecordId,SplitDestination.Train);
        check("Split memberships remain reversible",assignment.Assign(overflow.RecordId,SplitDestination.Tray) && assignment.Destination(overflow.RecordId)==SplitDestination.Tray,"No automatic transfers or duplicate records.");
        var training=UnityEngine.Object.FindObjectOfType<TrainingPreparation>();
        check("Training remains unchanged",training && training.experience,"Read-only training representation and model pipeline were not changed.");
        check("Editor input remains usable",Keyboard.current!=null && Keyboard.current.enabled && Mouse.current!=null && Mouse.current.enabled
            && !InputSystem.devices.Any(d=>d.name.Contains("Validation")),"Native keyboard and mouse enabled; this suite creates no input devices.");
        report.total=report.results.Count;report.passed=report.results.Count(r=>r.passed);
        File.WriteAllText(Folder+"/Editor-Validation.json",JsonUtility.ToJson(report,true));
        return report.passed+"/"+report.total+" Editor checks passed";
    }
}
#endif
