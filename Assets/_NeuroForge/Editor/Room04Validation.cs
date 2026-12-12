using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NeuroForge.Laboratory;
using NeuroForge.Laboratory.EDA;

public static class Room04Validation
{
    static void Save(Room04PlayValidation.Report report,string name)
    {File.WriteAllText("Documentation/Room04/"+name+".json",JsonUtility.ToJson(report,true));if(report.results.Any(r=>!r.passed))throw new Exception("EDA "+name+" check failed; inspect report");}
    public static void Logic()
    {
        var report=new Room04PlayValidation.Report{mode="Pure C# calculations using all three existing CleaningPractice paths"};
        Action<string,bool,string> check=(n,p,d)=>report.results.Add(new Room04PlayValidation.Entry{check=n,passed=p,evidence=d});
        for(int strategy=0;strategy<3;strategy++)
        {
            var p=new CleaningPractice();if(strategy==2)p.Drop(CleaningOperation.Missing,10);else{p.Impute(10,1,strategy==1);p.Return(10,1);}p.ConvertFormat(5,0);p.Return(5,0);while(p.Stage==2)p.Drop(CleaningOperation.Duplicate,p.Records.First(r=>p.IsDuplicate(r.Id)).Id);p.Drop(CleaningOperation.Outlier,11);var rows=p.Snapshot();string prefix=p.MissingStrategy+": ";
            var h=EDAAnalysis.Statistics(rows,EDAFeature.StudyHours);var a=EDAAnalysis.Statistics(rows,EDAFeature.Absences);
            check(prefix+"snapshot and precise statistics",EDAAnalysis.Valid(rows) && rows.Count==(strategy==0?10:9) && h.Minimum==1 && h.Maximum==8 && Math.Abs(h.Average-(strategy==0?4.2:38d/9))<1e-12 && a.Minimum==0 && a.Maximum==8 && Math.Abs(a.Average-(strategy==0?202d/55:11d/3))<1e-12,"No rounded values enter calculations");
            check(prefix+"hours bins",EDAAnalysis.Counts(rows,EDAView.StudyHours).SequenceEqual(strategy==0?new[]{3,3,2,2}:new[]{3,2,2,2}),"Contiguous [1,3), [3,5), [5,7), [7,9)");
            check(prefix+"absence bins",EDAAnalysis.Counts(rows,EDAView.Absences).SequenceEqual(strategy==0?new[]{4,3,3}:new[]{4,2,3}),"Fractional replacement belongs to [3,6)");
            check(prefix+"categories",EDAAnalysis.Counts(rows,EDAView.Results).SequenceEqual(strategy==0?new[]{6,4}:new[]{5,4}),"Pass then Fail");
            check(prefix+"every view totals actual rows",Enum.GetValues(typeof(EDAView)).Cast<EDAView>().All(v=>EDAAnalysis.Counts(rows,v).Sum()==rows.Count),"No record dropped from charts");
            check(prefix+"common scale",EDAAnalysis.CommonMaximum(rows)==(strategy==0?6:5),"Data-derived scale shared across views");
            var culture=System.Globalization.CultureInfo.CurrentCulture;try{System.Globalization.CultureInfo.CurrentCulture=new System.Globalization.CultureInfo("fr-FR");check(prefix+"culture-safe display",EDAAnalysis.Number(a.Average)=="3.67","Invariant decimal point");}finally{System.Globalization.CultureInfo.CurrentCulture=culture;}
        }
        var subset=new CleaningPractice();subset.Drop(CleaningOperation.Missing,10);subset.ConvertFormat(5,0);subset.Return(5,0);subset.Drop(CleaningOperation.Duplicate,12);subset.Drop(CleaningOperation.Outlier,11);var sample=subset.Snapshot().Take(2).ToArray();
        check("Empty intervals retained",EDAAnalysis.Counts(sample,EDAView.StudyHours).SequenceEqual(new[]{2,0,0,0}),"Actual source subset, no invented records");
        check("Empty snapshot rejected",!EDAAnalysis.Valid(new CleanedStudentRow[0]),"No divide-by-zero or fake fallback");
        check("Zero range has safe positive extent",EDAAnalysis.UpperBound(0)==1,"No scatter division by zero");
        check("Small datasets use all available students",EDAAnalysis.RequiredInspections(1)==1 && EDAAnalysis.RequiredInspections(2)==2 && EDAAnalysis.RequiredInspections(10)==3,"Threshold adapts without inventing records");
        check("Honest fractional interval labels",EDAAnalysis.Labels(EDAView.Absences).SequenceEqual(new[]{"0–<3","3–<6","6–<9"}),"No gaps implied by integer-only labels");Save(report,"Logic");
    }
    public static void Static()
    {
        var e=UnityEngine.Object.FindObjectOfType<EDAExperience>();var report=new Room04PlayValidation.Report{mode="Saved Room 04 integration"};Action<string,bool,string> check=(n,p,d)=>report.results.Add(new Room04PlayValidation.Entry{check=n,passed=p,evidence=d});
        check("Assigned integration references",e && e.state && e.splitDoor && e.room && e.statistics && e.distribution && e.relationships && e.statistics.minimum && e.statistics.average && e.statistics.maximum && e.relationships.information && e.distribution.chartOrigin && e.relationships.plotOrigin,"No required Inspector setup left");
        var buttons=e.GetComponentsInChildren<EDAButton>(true);check("Seven exact physical mappings",buttons.Length==7 && buttons.Select(b=>b.action).OrderBy(i=>i).SequenceEqual(Enumerable.Range(0,7)),"Clock/people/play; cyan/orange/green; orange Start");
        check("Every interaction state invisible",buttons.All(b=>b.GetComponent<Image>().color.a==0 && b.GetComponent<Button>().transition==Selectable.Transition.None && b.GetComponent<Button>().colors.normalColor.a==0 && b.GetComponent<Button>().colors.highlightedColor.a==0 && b.GetComponent<Button>().colors.pressedColor.a==0 && b.GetComponent<Button>().colors.selectedColor.a==0 && b.GetComponent<Button>().colors.disabledColor.a==0 && b.GetComponentsInChildren<TMP_Text>().Length==0 && b.GetComponent<Image>().raycastTarget),"Only the original physical caps are visible");
        check("Button zones follow machine roots",buttons.All(b=>b.transform.parent== (b.Station==0?e.statistics.machine:b.Station==1?e.distribution.machine:e.relationships.machine)),"Local positions/rotations remain editable");
        check("Exact existing Drop Shadow preset",e.font && e.fontPreset && AssetDatabase.GetAssetPath(e.fontPreset)=="Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat" && e.fontPreset.IsKeywordEnabled("UNDERLAY_ON") && e.GetComponentsInChildren<TMP_Text>(true).All(t=>t.font==e.font && t.fontSharedMaterial==e.fontPreset),"No duplicated font/preset");
        var posters=e.GetComponentsInChildren<RawImage>(true);check("Three correct unlit full-aspect illustrations",posters.Length==3 && posters.All(i=>i.color==Color.white && !i.raycastTarget && Mathf.Abs(i.rectTransform.rect.width/i.rectTransform.rect.height-(float)i.texture.width/i.texture.height)<.001f && i.material.shader.name=="UI/Default"),"Source art unchanged; no colored frames or substitutes");
        check("All walls stay white",WallColorAccuracy.Walls().All(r=>r.sharedMaterial.GetColor("_BaseColor")==Color.white),"Verified shared wall material retained");
        check("Uniform original machine scales",new[]{e.statistics.machine,e.distribution.machine,e.relationships.machine}.All(m=>m.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Original textured machine" || t.name=="Supplied Meshy visual").All(t=>Mathf.Abs(t.localScale.x-t.localScale.y)<.001f && Mathf.Abs(t.localScale.x-t.localScale.z)<.001f)),"No source mesh simplification or nonuniform machine scaling");
        check("No NOVA or audio added",e.GetComponentsInChildren<AudioSource>(true).Length==0 && e.GetComponentsInChildren<WelcomeExperience>(true).Length==0,"Progression is independent of dialogue");
        check("No missing scripts",UnityEngine.Object.FindObjectsOfType<GameObject>(true).All(g=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g)==0),"All scenes' current objects");
        check("Original colors linked directly",new[]{e.statistics.machine,e.distribution.machine,e.relationships.machine}.All(m=>m.GetComponentsInChildren<Renderer>(true).Where(r=>r.sharedMaterial.mainTexture).All(r=>AssetDatabase.GetAssetPath(r.sharedMaterial.mainTexture).StartsWith("Assets/_NeuroForge/Models/"))),"Original PNG albedo references; no repainting/resampling");Save(report,"Static");
    }
}
