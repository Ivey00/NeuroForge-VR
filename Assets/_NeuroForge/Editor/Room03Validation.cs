using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TMPro;
using NeuroForge.Laboratory;

public static class Room03Validation
{
    public static void Logic()
    {
        var report=new Phase01Validation.Report{mode="Pure C# cleaning calculations and state guards; no headset claims"};
        Action<string,bool,string> check=(name,pass,details)=>report.results.Add(new Phase01Validation.Result{check=name,passed=pass,evidence=details});
        for(int strategy=0;strategy<3;strategy++)
        {
            string prefix=new[]{"Mean","Median","Drop"}[strategy];var p=new CleaningPractice();
            check(prefix+" exact simulated problems",p.Records.Count==12 && p.Find(10).Value(1)==null && (string)p.Find(5).Value(0)=="8,0" && (double)p.Find(11).Value(0)==60 && p.IsDuplicate(2) && p.IsDuplicate(12),"Stable IDs; exact 12 ordered practice rows");
            check(prefix+" wrong and future operations rejected",!p.Drop(CleaningOperation.Outlier,11) && !p.Drop(CleaningOperation.Duplicate,2) && !p.ConvertFormat(5,0) && !p.Impute(1,1,false),"Current stage only; no mutation on wrong object");
            if(strategy<2)
            {
                check(prefix+" dynamic replacement",p.Impute(10,1,strategy==1) && Math.Abs((double)p.Find(10).Value(1)-(strategy==0?41d/11:3))<1e-12,"Exact supplied values total 41; mean 41/11 or median 3; full precision");
                check(prefix+" return gate",p.Stage==0 && !p.Return(10,0) && !p.Return(9,1) && p.Return(10,1) && p.Stage==1,"Correct record and column required");
                check(prefix+" repeat repair blocked",!p.Impute(10,1,strategy==1) && !p.Return(10,1),"Exactly once");
            }
            else check(prefix+" drop incomplete row",p.Drop(CleaningOperation.Missing,10) && p.Find(10)==null && p.Stage==1,"Other records retain their IDs");
            var oldCulture=System.Globalization.CultureInfo.CurrentCulture;
            try{System.Globalization.CultureInfo.CurrentCulture=new System.Globalization.CultureInfo("fr-FR");check(prefix+" culture-independent conversion",p.ConvertFormat(5,0) && p.Find(5).Value(0) is double d && d==8,"French host culture does not change parsing");}
            finally{System.Globalization.CultureInfo.CurrentCulture=oldCulture;}
            check(prefix+" converted cube return gate",p.Stage==1 && p.Return(5,0) && p.Stage==2,"Output correction must return to original cell");
            int remove=strategy==1?2:12;check(prefix+" keep either duplicate",p.Drop(CleaningOperation.Duplicate,remove) && !p.IsDuplicate(remove==2?12:2) && p.Find(remove)==null,"Index is excluded; exactly one of (2,6,0) remains");
            if(strategy==1)check("Median detects and removes new duplicate",p.Stage==2 && p.DuplicateExtras==1 && p.Drop(CleaningOperation.Duplicate,3) && p.Stage==3,"Imputed row 10 duplicates row 3; keep one of each pair");
            check(prefix+" non-outlier rejected",!p.Drop(CleaningOperation.Outlier,1),"No valid row deletion");
            check(prefix+" invalid hours removed",p.Drop(CleaningOperation.Outlier,11) && p.Complete && p.Valid(),"0–24 hours/day, numeric, nonnegative absences, binary target, no missing/duplicates");
            var snapshot=p.Snapshot();check(prefix+" actual cleaned results",snapshot.Count==(strategy==0?10:9) && snapshot.All(r=>r.StudyHours<=24) && (strategy==2 || snapshot.Single(r=>r.RecordId==10).Absences==(double)p.Find(10).Value(1)),"User strategy retained; not forced back to official reference");
            check(prefix+" completed operations blocked",!p.Drop(CleaningOperation.Outlier,11) && !p.ConvertFormat(5,0),"No repeated execution");
        }
        var dynamic=new CleaningPractice();dynamic.Drop(CleaningOperation.Missing,10);
        check("Incomplete snapshots rejected",Throws(()=>new CleaningPractice().Snapshot()),"Cannot publish invalid data");
        var official=AssetDatabase.LoadAssetAtPath<StudentDataset>("Assets/_NeuroForge/Data/StudentResults.asset").Read();check("Official reference unchanged",official.Count==10 && official[9].Absences==4 && official[4].StudyHours==8,"Canonical Read checks every exact original value");
        File.WriteAllText("Documentation/Room03/Logic-Validation.json",JsonUtility.ToJson(report,true));if(report.results.Any(r=>!r.passed))throw new Exception("Room 03 logic failures");
    }
    static bool Throws(Action action){try{action();return false;}catch(InvalidOperationException){return true;}}
    public static void Static()
    {
        if(EditorApplication.isPlaying)throw new Exception("Use Edit Mode");var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();var report=new Phase01Validation.Report{mode="Saved Room 03 references and UI"};
        Action<string,bool,string> check=(name,pass,details)=>report.results.Add(new Phase01Validation.Result{check=name,passed=pass,evidence=details});
        check("Four independent stations",e.transform.Cast<Transform>().Count(t=>t.name.StartsWith("Workstation"))==4,"Separate tables and badges");
        check("Required references",e.state && e.edaDoor && e.safety && e.room && e.head && e.frame && e.formatOutput && e.rowTray && e.rounded,"Serialized scene refs");
        check("Surviving optional labels belong to this room",new[]{e.instructions,e.codes,e.checks}.All(a=>a==null || a.All(t=>!t || t.transform.IsChildOf(e.transform))),"Deleted instruction/code/status panels are allowed; mission slots retain their indices");
        check("All text has rounded background",e.GetComponentsInChildren<TMP_Text>(true).All(t=>t.transform.parent.GetComponent<UnityEngine.UI.Image>()?.sprite==e.rounded),"No unstyled floating text");
        check("Bold readable typography",e.GetComponentsInChildren<TMP_Text>(true).All(t=>(t.fontStyle & FontStyles.Bold)!=0 && t.fontSize>=26),"Dynamic value labels use same panel system");
        var sockets=e.GetComponentsInChildren<CleaningSocket>(true);check("Six configured machine sockets",sockets.Length==6 && sockets.All(s=>s.experience==e && s.attachTransform && s.snapPoint && s.GetComponent<SphereCollider>().isTrigger),"Two missing-value paths, format input/output, duplicate, outlier");
        check("Recycler prefab reused",sockets.Count(s=>s.name=="RowInsertionZone")==3,"Same functional prefab, three guarded operations");
        check("Original 10-row dataset still valid",e.state.GetComponent<DataImportExperience>().dataset.Read().Count==10,"Practice separate from imported data");
        check("No new audio logic",e.GetComponentsInChildren<AudioSource>(true).Length==0,"NOVA preserved");
        check("No missing scripts",UnityEngine.Object.FindObjectsOfType<GameObject>(true).All(g=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g)==0),"Includes inactive original station");
        check("URP materials",new[]{e.cubeMaterial,e.activeMaterial,e.quietMaterial}.All(m=>m && m.shader.name.StartsWith("Universal Render Pipeline/")),"No incompatible shaders");
        File.WriteAllText("Documentation/Room03/Static-Validation.json",JsonUtility.ToJson(report,true));if(report.results.Any(r=>!r.passed))throw new Exception("Room 03 static failures");
    }
}
