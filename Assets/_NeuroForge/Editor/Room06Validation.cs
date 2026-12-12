using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NeuroForge.Laboratory;

public static class Room06Validation
{
    [Serializable] public class Entry{public string check,evidence;public bool passed;}
    [Serializable] public class Report{public string mode;public List<Entry> results=new List<Entry>();}
    static void Save(Report report,string file)
    {Directory.CreateDirectory("Documentation/Room06");File.WriteAllText("Documentation/Room06/"+file+".json",JsonUtility.ToJson(report,true));if(report.results.Any(r=>!r.passed))throw new Exception("Room 06 "+file+" failed; inspect its JSON.");}
    static CleaningPractice Practice(int strategy)
    {
        var p=new CleaningPractice();if(strategy==2)p.Drop(CleaningOperation.Missing,10);else{p.Impute(10,1,strategy==1);p.Return(10,1);}p.ConvertFormat(5,0);p.Return(5,0);
        while(p.Stage==2)p.Drop(CleaningOperation.Duplicate,p.Records.First(r=>p.IsDuplicate(r.Id)).Id);p.Drop(CleaningOperation.Outlier,11);return p;
    }
    static LogisticTraining Learn(IReadOnlyList<CleanedStudentRow> rows,LogisticTrainingSettings settings=null)
    {var fit=new LogisticTraining(rows,settings??new LogisticTrainingSettings());while(!fit.Completed)fit.Step();return fit;}
    static bool Throws(Action action){try{action();return false;}catch(ArgumentException){return true;}}
    public static void Mathematics()
    {
        var report=new Report{mode="Pure C# mathematics plus isolated Editor session fixture. All fixtures use explicit test data; the user's live adventure is untouched. No final interaction or physical headset tests."};
        Action<string,bool,string> check=(n,p,d)=>report.results.Add(new Entry{check=n,passed=p,evidence=d});
        check("Stable sigmoid extremes",LogisticTraining.Sigmoid(1000)==1 && LogisticTraining.Sigmoid(-1000)==0 && LogisticTraining.Sigmoid(0)==.5,"Overflow-safe positive/negative branches");
        check("Stable binary cross entropy",LogisticTraining.BinaryLoss(1000,0)==1000 && LogisticTraining.BinaryLoss(-1000,1)==1000 && LogisticTraining.BinaryLoss(1000,1)==0 && Math.Abs(LogisticTraining.BinaryLoss(0,1)-Math.Log(2))<1e-14,"Log-sum-exp identity; no log(0)");
        int total=0;
        for(int strategy=0;strategy<3;strategy++)
        {
            var rows=Practice(strategy).Snapshot();string before=LogisticTraining.Signature(rows);bool stable=true,normalization=true,preservation=true,persistence=true,boundary=true;int count=0;
            for(int i=0;i<rows.Count-2;i++)for(int j=i+1;j<rows.Count-1;j++)for(int k=j+1;k<rows.Count;k++)
            {
                var split=new DataSplitAssignment(rows);for(int n=0;n<rows.Count;n++)split.Assign(rows[n].RecordId,n==i || n==j || n==k?SplitDestination.Test:SplitDestination.Train);
                var train=split.Rows(SplitDestination.Train);var test=split.Rows(SplitDestination.Test);string testBefore=LogisticTraining.Signature(test);
                var fit=Learn(train);var model=fit.Snapshot();count++;total++;
                stable&=fit.Iteration>0 && fit.Iteration<=500 && fit.Loss<Math.Log(2) && LogisticTraining.Finite(fit.DataLoss) && train.All(r=>{double p=model.Probability(r.StudyHours,r.Absences);return LogisticTraining.Finite(p) && p>=0 && p<=1 && model.Classify(r.StudyHours,r.Absences)==(p>=.5?1:0);});
                normalization&=Math.Abs(model.Mean1-train.Average(r=>r.StudyHours))<1e-12 && Math.Abs(model.Mean2-train.Average(r=>r.Absences))<1e-12 && train.All(r=>Math.Abs(model.Probability(r.StudyHours,r.Absences)-LogisticTraining.Sigmoid(model.Weight1*r.StudyHours+model.Weight2*r.Absences+model.Bias))<1e-12);
                preservation&=ReferenceEquals(fit.Source,train) && LogisticTraining.Signature(rows)==before && LogisticTraining.Signature(test)==testBefore && !model.TrainingRecordIds.Intersect(test.Select(r=>r.RecordId)).Any();
                persistence&=model.TrainingRecordIds.SequenceEqual(train.Select(r=>r.RecordId)) && model.FeatureOrder.SequenceEqual(new[]{"StudyHours","Absences"}) && model.Threshold==.5 && model.MaximumIterations==500 && model.TrainingSignature==LogisticTraining.Signature(train);
                double x0,y0,x1,y1;if(LogisticBoundary.Clip(model.Weight1,model.Weight2,model.Bias,8,8,out x0,out y0,out x1,out y1))boundary&=Math.Abs(model.Weight1*x0+model.Weight2*y0+model.Bias)<1e-9 && Math.Abs(model.Weight1*x1+model.Weight2*y1+model.Bias)<1e-9;
            }
            string label=new[]{"Mean: 7 Train","Median: 6 Train","Drop: 6 Train"}[strategy]+" ("+count+" manual memberships): ";
            check(label+"real learning is finite and decreases objective",stable,"Actual gradient steps on every possible 3-record held-out selection; no Test probabilities calculated");
            check(label+"Train-only normalization and original-unit equation",normalization,"Means and original-space scores checked independently");
            check(label+"no Test leakage or source mutation",preservation,"Exact full-precision row signatures and disjoint original IDs");
            check(label+"inference metadata is complete",persistence,"Weights/bias, means/scales, feature order, threshold, settings, training IDs and signature");
            check(label+"clipped learned line has zero score",boundary,"Every visible endpoint satisfies the actual learned equation");
        }
        check("All manual 9/10-row paths covered",total==288,"120 mean + 84 median + 84 drop memberships; pure fixtures, not the user's current split");
        var sample=Practice(0).Snapshot().Take(7).ToArray();var reference=Learn(sample);var repeat=Learn(sample);check("Deterministic optimization",reference.Weight1==repeat.Weight1 && reference.Weight2==repeat.Weight2 && reference.Bias==repeat.Bias,"Same actual fixture and zero initialization, no reshuffle");
        var settings=new LogisticTrainingSettings();var first=new LogisticTraining(sample,settings);double expected1=-settings.learningRate*sample.Average(r=>(.5-r.Result)*((r.StudyHours-first.Mean1)/first.Scale1));double expected2=-settings.learningRate*sample.Average(r=>(.5-r.Result)*((r.Absences-first.Mean2)/first.Scale2));double expectedBias=-settings.learningRate*sample.Average(r=>.5-r.Result);first.Step();
        check("Independent first-step gradient",Math.Abs(first.Weight1-expected1)<1e-12 && Math.Abs(first.Weight2-expected2)<1e-12 && Math.Abs(first.Bias-expectedBias)<1e-12,"Expected derivative of BCE at zero weights; regularizer gradient initially zero");
        var invalid=new[]{new CleanedStudentRow(1,1,2,1),new CleanedStudentRow(2,2,1,1)};
        check("Single-class training rejected",Throws(()=>new LogisticTraining(invalid,new LogisticTrainingSettings())),"No artificial negative records and no Test fallback");
        check("Null and empty inputs rejected",LogisticTraining.Validate(null)!=null && LogisticTraining.Validate(new CleanedStudentRow[0])!=null,"Unavailable Train Set never replaced with reference Excel data");
        check("Invalid features, labels and duplicate IDs rejected",LogisticTraining.Validate(new[]{new CleanedStudentRow(1,double.NaN,2,0),new CleanedStudentRow(2,2,1,1)})!=null && LogisticTraining.Validate(new[]{new CleanedStudentRow(1,1,double.PositiveInfinity,0),new CleanedStudentRow(2,2,1,1)})!=null && LogisticTraining.Validate(new[]{new CleanedStudentRow(1,1,2,2),new CleanedStudentRow(2,2,1,1)})!=null && LogisticTraining.Validate(new[]{new CleanedStudentRow(1,1,2,0),new CleanedStudentRow(1,2,1,1)})!=null,"Explicit finite numerical validation and stable record IDs");
        check("Unsafe configuration rejected",Throws(()=>new LogisticTraining(sample,new LogisticTrainingSettings{learningRate=double.NaN})) && Throws(()=>new LogisticTraining(sample,new LogisticTrainingSettings{maximumIterations=0})),"No invalid loop or optimizer state");
        var constant=Learn(new[]{new CleanedStudentRow(1,4,2,0),new CleanedStudentRow(2,4,3,1)});check("Zero-variance feature safe",constant.Scale1==1 && constant.Weight1==0 && LogisticTraining.Finite(constant.Loss),"No normalization divide by zero");
        var early=Learn(sample,new LogisticTrainingSettings{tolerance=1,patience=2});check("Early completion is honest",early.Iteration==2 && early.StopReason=="Converged early" && early.Snapshot().MaximumIterations==500,"Actual 2/500 iterations, not a fake 100 percent");
        var mutable=new LogisticTrainingSettings();var copied=new LogisticTraining(sample,mutable);mutable.learningRate=9;check("Running settings are copied",copied.Settings.learningRate==.15,"Inspector/source edits cannot alter an in-flight configuration");
        double a,b,c,d;check("Vertical boundary",LogisticBoundary.Clip(1,0,-2,8,8,out a,out b,out c,out d) && a==2 && c==2 && Math.Abs(b-d)==8,"No division by weight 2");
        check("Horizontal boundary",LogisticBoundary.Clip(0,1,-3,8,8,out a,out b,out c,out d) && b==3 && d==3,"No division by weight 1");
        check("Degenerate and out-of-view boundary safe",!LogisticBoundary.Clip(0,0,0,8,8,out a,out b,out c,out d) && !LogisticBoundary.Clip(1,0,-20,8,8,out a,out b,out c,out d) && !LogisticBoundary.Clip(1,1,0,8,8,out a,out b,out c,out d),"No invented separator for undefined, invisible or corner-only cases");
        check("Non-finite inference input rejected",Throws(()=>reference.Snapshot().Probability(double.NaN,1)),"Invalid input does not produce a stored NaN prediction");
        var fixture=new GameObject("Room06 isolated session fixture");fixture.hideFlags=HideFlags.HideAndDontSave;
        try
        {
            var state=fixture.AddComponent<AdventureDatasetState>();var practice=Practice(0);state.Import(AssetDatabase.LoadAssetAtPath<StudentDataset>("Assets/_NeuroForge/Data/StudentResults.asset"));state.PublishCleaned(practice);state.CompleteEDA();var split=new DataSplitAssignment(state.CleanedRows);
            for(int i=0;i<split.Source.Count;i++)split.Assign(split.Source[i].RecordId,i<split.TestCapacity?SplitDestination.Test:SplitDestination.Train);state.PublishSplit(split);var test=state.TestRows;var train=state.TrainRows;string cleanSignature=LogisticTraining.Signature(state.CleanedRows),testSignature=LogisticTraining.Signature(test);
            var model=Learn(train).Snapshot();check("Session publishes actual trained model",state.PublishTrainedModel(model) && ReferenceEquals(state.TrainedModel,model) && !state.TrainingComplete,"Isolated state uses its real Train snapshot");
            check("Completion is one-time",state.CompleteTraining() && !state.CompleteTraining(),"No repeated progression increment");state.InvalidateTraining();
            check("Reset clears obsolete model, preserves split",state.TrainedModel==null && !state.TrainingComplete && ReferenceEquals(train,state.TrainRows) && ReferenceEquals(test,state.TestRows) && LogisticTraining.Signature(test)==testSignature,"No retraining or Test evaluation during reset");
            string membership=string.Join(";",split.Source.Select(r=>r.RecordId+":"+split.Destination(r.RecordId)));state.ReopenSplitForCorrection();split.ReopenForCorrection();
            check("Explicit correction keeps records and membership",!state.SplitComplete && state.TrainedModel==null && !split.Finalized && membership==string.Join(";",split.Source.Select(r=>r.RecordId+":"+split.Destination(r.RecordId))) && LogisticTraining.Signature(state.CleanedRows)==cleanSignature,"Only publication/finalization reset; no automatic transfers or source mutation");
        }
        finally{UnityEngine.Object.DestroyImmediate(fixture);}
        Save(report,"Mathematics");
    }
    public static void Static()
    {
        var e=UnityEngine.Object.FindObjectOfType<ModelTrainingExperience>();var report=new Report{mode="Saved Editor integration only; no interactive Play Mode or physical headset claim"};Action<string,bool,string> check=(n,p,d)=>report.results.Add(new Entry{check=n,passed=p,evidence=d});
        check("Required references assigned",e && e.state && e.evaluationDoor && e.preparation && e.preparation.frame && e.preparation.headers.Length==3 && e.preparation.headers.All(t=>t) && e.console && e.brainChamber && e.display && e.display.readout && e.display.feedback && e.display.progressFill && e.display.lossCurve && e.plot && e.plot.visualStyle && e.plot.chartOrigin && e.plot.information && e.plot.equation,"No required Inspector setup remaining");
        var controls=e.GetComponentsInChildren<TrainingControl>(true);var physical=controls.Where(c=>c.column<0).ToArray();check("Three native physical mappings",physical.Length==3 && physical.Select(c=>c.action).Distinct().Count()==3 && controls.Count(c=>c.column>=0)==3,"TRAIN / RESET / SAVE MODEL plus three selectable dataset headers");
        check("All physical button states invisible",physical.All(c=>c.GetComponent<Image>().color.a==0 && c.GetComponent<Button>().transition==Selectable.Transition.None && c.GetComponent<Button>().colors.normalColor.a==0 && c.GetComponent<Button>().colors.highlightedColor.a==0 && c.GetComponent<Button>().colors.pressedColor.a==0 && c.GetComponent<Button>().colors.selectedColor.a==0 && c.GetComponent<Button>().colors.disabledColor.a==0 && c.GetComponentsInChildren<TMP_Text>().Length==0 && c.GetComponent<Image>().raycastTarget),"Only imported physical controls are visible");
        var eye=e.console.TransformPoint(new Vector3(0,.86f,-1.7f));check("Control centres clear solid geometry",physical.All(c=>{var delta=c.transform.position-eye;return !Physics.Raycast(eye,delta.normalized,delta.magnitude-.004f,1<<8,QueryTriggerInteraction.Ignore);}),"Actual Environment-layer ray checks from normal standing view");
        var style=e.plot.visualStyle;check("Exact Drop Shadow typography",e.GetComponentsInChildren<TMP_Text>(true).All(t=>t.font==style.font && t.fontSharedMaterial==style.fontPreset) && style.fontPreset.IsKeywordEnabled("UNDERLAY_ON"),"Original shared asset, no preset replacement");
        var illustrations=e.GetComponentsInChildren<RawImage>(true);check("Three supplied unlit full-aspect images",illustrations.Length==3 && illustrations.All(i=>i.color==Color.white && !i.raycastTarget && i.material.shader.name=="UI/Default" && Mathf.Abs(i.rectTransform.rect.width/i.rectTransform.rect.height-(float)i.texture.width/i.texture.height)<.001f),"No decorative frames, stretching or recreated artwork");
        check("North illustrations clear the decorative rail",illustrations.Where(i=>!i.name.StartsWith("Step 1")).All(i=>i.transform.localPosition.z<3.10f),"Images sit just in front of the existing trim; architecture is not changed");
        var badge=e.transform.parent.GetComponentsInChildren<RawImage>(true).FirstOrDefault(i=>i.texture && i.texture.name.StartsWith("Badge 06"));check("Room badge remains wall-mounted",badge && Vector3.Distance(e.transform.parent.InverseTransformPoint(badge.transform.position),new Vector3(3.11f,2.55f,-1.85f))<.01f,"Explicit RectTransform anchors, no floating overhead sign");
        check("Only one active complete brain chamber",e.GetComponentsInChildren<TrainingBrainPulse>(true).Length==1 && e.brainChamber.GetComponentsInChildren<MeshFilter>().Count(f=>f.name=="cerveau")==1,"Complete source asset contains its own brain; standalone alternatives not added");
        check("Original source color texture linked",e.console.GetComponentsInChildren<Renderer>().Where(r=>r.sharedMaterial.mainTexture).All(r=>AssetDatabase.GetAssetPath(r.sharedMaterial.mainTexture).StartsWith("Assets/_NeuroForge/Models/Training-Control-Consol/")),"Console texture bytes untouched; local display overlay hides fake printed values/NN");
        check("White walls preserved",WallColorAccuracy.Walls().All(r=>r.sharedMaterial.GetColor("_BaseColor")==Color.white),"Shared architectural material remains pure white");
        check("No missing scripts or NOVA/audio additions",UnityEngine.Object.FindObjectsOfType<GameObject>(true).All(g=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g)==0) && e.GetComponentsInChildren<AudioSource>(true).Length==0 && e.GetComponentsInChildren<WelcomeExperience>(true).Length==0,"Current scene integration");
        check("Saved outside Play with native input enabled",!EditorApplication.isPlaying && !e.gameObject.scene.isDirty && UnityEngine.InputSystem.InputSystem.devices.Any(d=>d.native && d is UnityEngine.InputSystem.Keyboard && d.enabled) && UnityEngine.InputSystem.InputSystem.devices.Any(d=>d.native && d is UnityEngine.InputSystem.Mouse && d.enabled) && !UnityEngine.InputSystem.InputSystem.devices.Any(ValidationInputRecovery.IsValidationDevice),"No synthetic input devices were created by this task");
        Save(report,"Static");
    }
}
