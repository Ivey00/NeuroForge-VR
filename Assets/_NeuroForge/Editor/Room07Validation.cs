#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NeuroForge.Laboratory;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public static class Room07Validation
{
    [Serializable] public class Item {public string check,evidence;public bool passed;}
    [Serializable] public class Report {public string mode="Pure metrics, isolated Editor session/UI-event fixtures and saved-scene static checks. Not physical ray/controller validation.";public int passed,total;public List<Item> results=new List<Item>();}
    static bool Near(double? value,double expected)=>value.HasValue && Math.Abs(value.Value-expected)<1e-12;
    static bool Throws(Action action){try{action();return false;}catch(ArgumentException){return true;}}
    public static string Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play first.");
        var report=new Report();Action<string,bool,string> check=(name,pass,evidence)=>report.results.Add(new Item{check=name,passed=pass,evidence=evidence});
        var perfect=EvaluationCounts.FromLabels(new[]{0,1,0,1},new[]{0,1,0,1});
        check("Perfect predictions",perfect.TP==2 && perfect.TN==2 && perfect.FP==0 && perfect.FN==0 && Enum.GetValues(typeof(EvaluationMetric)).Cast<EvaluationMetric>().All(m=>Near(perfect.Metric(m),1)),"All four metrics equal 1 from actual counts.");
        var wrong=EvaluationCounts.FromLabels(new[]{0,1,0,1},new[]{1,0,1,0});
        check("Completely wrong predictions",wrong.FP==2 && wrong.FN==2 && Enum.GetValues(typeof(EvaluationMetric)).Cast<EvaluationMetric>().All(m=>Near(wrong.Metric(m),0)),"No minimum score required for completion.");
        var mixed=EvaluationCounts.FromLabels(new[]{0,0,1,1,1},new[]{0,1,0,1,1});
        check("Mixed confusion orientation",mixed.TN==1 && mixed.FP==1 && mixed.FN==1 && mixed.TP==2 && mixed.Total==5,"Rows actual Fail/Pass; columns predicted Fail/Pass.");
        check("Mixed metric ratios",Near(mixed.Metric(EvaluationMetric.Accuracy),.6) && Near(mixed.Metric(EvaluationMetric.Precision),2d/3) && Near(mixed.Metric(EvaluationMetric.Recall),2d/3) && Near(mixed.Metric(EvaluationMetric.F1),2d/3),"Independent expected fractions, no rounded inputs.");
        check("Both one-versus-rest report rows",Near(mixed.Metric(EvaluationMetric.Precision,0),.5) && Near(mixed.Metric(EvaluationMetric.Recall,0),.5) && Near(mixed.Metric(EvaluationMetric.F1,0),.5) && mixed.Support(0)==2 && mixed.Support(1)==3,"Fail is independently treated as the positive class in its report row.");
        var none=EvaluationCounts.FromLabels(new[]{0,0,0},new[]{0,0,0});
        check("Undefined metric N/A and report zeros",none.Metric(EvaluationMetric.Precision)==null && none.Metric(EvaluationMetric.Recall)==null && none.Metric(EvaluationMetric.F1)==null && none.ReportMetric(EvaluationMetric.Precision,1)==0 && none.ReportMetric(EvaluationMetric.Recall,1)==0 && none.ReportMetric(EvaluationMetric.F1,1)==0,"Cards use N/A, classification report uses documented zero_division=0.");
        var missed=EvaluationCounts.FromLabels(new[]{1,1},new[]{0,0});
        check("No predicted positives",missed.Metric(EvaluationMetric.Precision)==null && Near(missed.Metric(EvaluationMetric.Recall),0) && Near(missed.Metric(EvaluationMetric.F1),0),"Count-based F1 is zero when positives were missed, not NaN.");
        var allPass=EvaluationCounts.FromLabels(new[]{1,1,1},new[]{1,1,1});
        check("Single-class Pass Test Set",allPass.Support(0)==0 && allPass.Support(1)==3 && Near(allPass.Metric(EvaluationMetric.Recall),1) && allPass.ReportMetric(EvaluationMetric.Recall,0)==0,"Both report rows are still available.");
        check("Empty and invalid labels handled",EvaluationCounts.FromLabels(new int[0],new int[0]).Metric(EvaluationMetric.Accuracy)==null && Throws(()=>EvaluationCounts.FromLabels(new[]{2},new[]{1})) && Throws(()=>EvaluationCounts.FromLabels(new[]{0},new int[0])),"No divide-by-zero, invalid labels or mismatched vectors accepted.");
        bool paths=true;
        for(int strategy=0;strategy<3;strategy++)
        {
            var p=new CleaningPractice();if(strategy==2)p.Drop(CleaningOperation.Missing,10);else{p.Impute(10,1,strategy==1);p.Return(10,1);}
            p.ConvertFormat(5,0);p.Return(5,0);while(p.Stage==2)p.Drop(CleaningOperation.Duplicate,p.Records.First(r=>p.IsDuplicate(r.Id)).Id);p.Drop(CleaningOperation.Outlier,11);
            var rows=p.Snapshot();int n=rows.Count-(int)Math.Ceiling(rows.Count*.3);var train=rows.Take(n).ToArray();var test=rows.Skip(n).ToArray();
            var fit=new LogisticTraining(train,new LogisticTrainingSettings());while(!fit.Completed)fit.Step();var result=ModelEvaluationResult.Evaluate(fit.Snapshot(),test);
            paths&=result.Predictions.Count==3 && result.Counts.Total==test.Length && result.Counts.Support(0)+result.Counts.Support(1)==test.Length && result.Predictions.Select(r=>r.Record.RecordId).SequenceEqual(test.Select(r=>r.RecordId));
        }
        check("All three actual cleaning paths",paths,"Mean 10 rows, median/drop 9 rows: actual Train-only fit and held-out inference; cohort IDs and support totals preserved.");
        var e=UnityEngine.Object.FindObjectOfType<ModelEvaluationExperience>();
        check("Scene references",e && e.state && e.cards && e.room && e.head && e.returnDoor && e.trophy && e.controls.Length==4 && e.controls.All(c=>c && c.experience==e),"No mandatory Inspector references missing. Prediction door is intentionally optional: no Room 08 exists.");
        check("Four distinct physical mappings",e.controls.Select(c=>c.metric).Distinct().Count()==4 && e.controls.Select(c=>c.transform.localPosition.x).SequenceEqual(e.controls.Select(c=>c.transform.localPosition.x).OrderBy(x=>x)),"Left to right Blue Accuracy, Purple Precision, Green Recall, Orange F1.");
        check("All button states invisible",e.controls.All(c=>{var b=c.GetComponent<Button>();var i=c.GetComponent<Image>();var colors=b.colors;return i.color.a==0 && i.raycastTarget && b.transition==Selectable.Transition.None && b.navigation.mode==Navigation.Mode.None && colors.normalColor.a==0 && colors.highlightedColor.a==0 && colors.pressedColor.a==0 && colors.selectedColor.a==0 && colors.disabledColor.a==0;}),"Native decorative caps are the visible controls; operational labels are separate text.");
        var console=e.controls[0].transform.parent;var eye=console.TransformPoint(new Vector3(0,.75f,-1.4f));Physics.SyncTransforms();
        check("Physical controls unobstructed",e.controls.All(c=>{var d=c.transform.position-eye;return !Physics.Raycast(eye,d.normalized,d.magnitude-.004f,1<<8,QueryTriggerInteraction.Ignore);}),"Actual Environment-layer rays from a standing interaction position.");
        var raw=e.GetComponentsInChildren<RawImage>(true);
        check("Supplied illustration and three original templates",raw.Count(i=>i.texture && i.texture.name=="metric-card")==3 && raw.Count(i=>i.texture && i.texture.name=="evalution")==1 && raw.All(i=>i.color==Color.white && !i.raycastTarget && Mathf.Abs(i.rectTransform.rect.width/i.rectTransform.rect.height-(float)i.texture.width/i.texture.height)<.001f),"No image stretching/cropping; original transparent card edges, pure-white poster and UI/Default rendering.");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var preset=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat");
        check("Exact Drop Shadow typography",e.GetComponentsInChildren<TMP_Text>(true).All(t=>t.font==font && t.fontSharedMaterial==preset && (t.fontStyle&FontStyles.Bold)!=0) && preset.IsKeywordEnabled("UNDERLAY_ON"),"Original font/preset reused unchanged.");
        check("No missing scripts",e.room.GetComponentsInChildren<Transform>(true).All(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0),"All Room 07 components resolve.");
        var original=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
        try
        {
            var root=new GameObject("Isolated evaluation session");var state=root.AddComponent<AdventureDatasetState>();
            state.Import(AssetDatabase.LoadAssetAtPath<StudentDataset>("Assets/_NeuroForge/Data/StudentResults.asset"));
            var practice=new CleaningPractice();practice.Drop(CleaningOperation.Missing,10);practice.ConvertFormat(5,0);practice.Return(5,0);practice.Drop(CleaningOperation.Duplicate,12);practice.Drop(CleaningOperation.Outlier,11);state.PublishCleaned(practice);state.CompleteEDA();
            var split=new DataSplitAssignment(state.CleanedRows);for(int i=0;i<split.Source.Count;i++)split.Assign(split.Source[i].RecordId,i<split.TrainCapacity?SplitDestination.Train:SplitDestination.Test);state.PublishSplit(split);
            var fit=new LogisticTraining(state.TrainRows,new LogisticTrainingSettings());while(!fit.Completed)fit.Step();var model=fit.Snapshot();state.PublishTrainedModel(model);state.CompleteTraining();
            string trainBefore=LogisticTraining.Signature(state.TrainRows),testBefore=LogisticTraining.Signature(state.TestRows);double w1=model.NormalizedWeight1,w2=model.NormalizedWeight2,bias=model.NormalizedBias;
            var result=ModelEvaluationResult.Evaluate(model,state.TestRows);
            check("Actual Test-only inference",result.Predictions.Count==state.TestRows.Count && result.Predictions.Select(p=>p.Record.RecordId).SequenceEqual(state.TestRows.Select(r=>r.RecordId)) && result.Predictions.All(p=>Math.Abs(p.PassProbability-LogisticTraining.Sigmoid(model.Weight1*p.Record.StudyHours+model.Weight2*p.Record.Absences+model.Bias))<1e-12 && p.Predicted==(p.PassProbability>=model.Threshold?1:0)),"Original-unit independent score agrees with stored preprocessing/inference and threshold.");
            check("Unavailable, empty, leakage and invalid records rejected",Throws(()=>ModelEvaluationResult.Evaluate(null,state.TestRows)) && Throws(()=>ModelEvaluationResult.Evaluate(model,new CleanedStudentRow[0])) && Throws(()=>ModelEvaluationResult.Evaluate(model,state.TrainRows)) && Throws(()=>ModelEvaluationResult.Evaluate(model,new[]{new CleanedStudentRow(100,double.NaN,0,1)})),"No fake results, Train substitution or invalid probabilities.");
            check("Single-class real inference",ModelEvaluationResult.Evaluate(model,new[]{new CleanedStudentRow(101,1,7,0),new CleanedStudentRow(102,2,6,0)}).Counts.Support(0)==2,"Model inference accepts a valid single-class held-out set.");
            var fixture=UnityEngine.Object.Instantiate(e.gameObject).GetComponent<ModelEvaluationExperience>();fixture.name="Independent evaluation UI fixture";fixture.transform.position=new Vector3(1000,0,0);fixture.state=state;fixture.returnDoor=null;fixture.predictionDoor=null;fixture.head=null;fixture.room=fixture.transform;fixture.trophy=new GameObject("Fixture trophy");fixture.trophy.transform.SetParent(fixture.transform,false);
            int completions=0;state.onEvaluationCompleted.AddListener(()=>completions++);fixture.Synchronize();var cached=fixture.Result;
            check("Default Accuracy without false exploration",fixture.Ready && fixture.Selected==EvaluationMetric.Accuracy && fixture.ExploredCount==0 && !state.EvaluationComplete,"Accuracy is displayed by default, but the blue control must also be explored.");
            var matrix=fixture.cards.matrixCounts.Select(t=>t.text).ToArray();var reportText=fixture.cards.reportCells.Select(t=>t.text).ToArray();bool stable=true;
            var onEnable=typeof(EvaluationMetricControl).GetMethod("OnEnable",BindingFlags.NonPublic|BindingFlags.Instance);
            foreach(var control in fixture.controls){onEnable.Invoke(control,null);control.GetComponent<Button>().onClick.Invoke();stable&=ReferenceEquals(cached,fixture.Result) && matrix.SequenceEqual(fixture.cards.matrixCounts.Select(t=>t.text)) && reportText.SequenceEqual(fixture.cards.reportCells.Select(t=>t.text)) && fixture.Selected==control.metric;}
            check("Four UI event mappings and cache",stable && fixture.EvaluationRuns==1 && fixture.ExploredCount==4,"Actual Button.onClick to control handler to experience/card, no retraining or recomputation when metrics change. Not a physical ray test.");
            check("Completion and trophy once",state.EvaluationComplete && state.PredictionUnlocked && fixture.trophy.activeSelf && completions==1,"All four metrics unlock the existing trophy and future Prediction session hook.");
            foreach(var feedback in fixture.GetComponentsInChildren<FeedbackPanel>(true))feedback.RenderAt(Time.unscaledTime);
            Phase02Builder.Capture("Room07-Cards-Fixture",new Vector3(1000,1.8f,-1.1f),new Vector3(1000,2.1f,2.9f),1600,1000);
            File.Copy("Documentation/Phase02/Screenshots/Room07-Cards-Fixture.png","Documentation/Room07/Cards-Fixture.png",true);File.Delete("Documentation/Phase02/Screenshots/Room07-Cards-Fixture.png");
            fixture.controls[0].GetComponent<Button>().onClick.Invoke();fixture.controls[0].GetComponent<Button>().onClick.Invoke();
            check("Repeated presses do not inflate progression",fixture.ExploredCount==4 && completions==1 && fixture.EvaluationRuns==1 && ReferenceEquals(cached,fixture.Result),"Same model/results and one completion event.");
            check("Model, assignments and precision unchanged",w1==model.NormalizedWeight1 && w2==model.NormalizedWeight2 && bias==model.NormalizedBias && trainBefore==LogisticTraining.Signature(state.TrainRows) && testBefore==LogisticTraining.Signature(state.TestRows) && ReferenceEquals(state.TrainedModel,model),"No updates to weights, means/scales, Train/Test rows or record ordering.");
            state.PublishTrainedModel(fit.Snapshot());state.CompleteTraining();fixture.Synchronize();
            check("New saved model replaces cache",fixture.Ready && !ReferenceEquals(cached,fixture.Result) && fixture.ExploredCount==0 && fixture.EvaluationRuns==2 && !state.EvaluationComplete && !fixture.trophy.activeSelf,"A changed model invalidates exploration/completion; metric switches alone do not.");
            var negativeResult=ModelEvaluationResult.Evaluate(model,new[]{new CleanedStudentRow(103,0,100,0),new CleanedStudentRow(104,0,101,0)});
            fixture.cards.Show(negativeResult);fixture.cards.Select(negativeResult,EvaluationMetric.Precision,0);
            check("Undefined metric rendered safely",negativeResult.Counts.Metric(EvaluationMetric.Precision)==null && fixture.cards.metricValue.text=="N/A" && fixture.cards.reportCells[4].text=="0.0%" && fixture.cards.metricCalculation.text.Contains("No students"),"Selected-card N/A explanation and the classification report zero convention are both visible in the actual TMP fields.");
            File.WriteAllText("Documentation/Room07/Fixture-Results.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{mode="Independent test fixture, not the user adventure",predictions=result.Predictions.Select(p=>new{id=p.Record.RecordId,p.Actual,p.Predicted,p.PassProbability}),counts=result.Counts},Newtonsoft.Json.Formatting.Indented));
            state.InvalidateTraining();fixture.Synchronize();
            check("Reset invalidates stale evaluation",!fixture.Ready && fixture.ExploredCount==0 && !state.EvaluationComplete && state.Evaluation==null && !fixture.trophy.activeSelf && fixture.controls.All(c=>!c.GetComponent<Button>().interactable) && fixture.cards.metricValue.text=="—","Missing model yields a clear waiting state, not old metrics.");
        }
        finally{EditorSceneManager.CloseScene(scene,true);UnityEngine.SceneManagement.SceneManager.SetActiveScene(original);}
        check("Native input and no physical claims",Keyboard.current!=null && Keyboard.current.enabled && Mouse.current!=null && Mouse.current.enabled && !InputSystem.devices.Any(d=>d.name.Contains("Validation")) && !EditorApplication.isPlaying,"No synthetic devices created, no headset needed or claimed.");
        report.total=report.results.Count;report.passed=report.results.Count(r=>r.passed);File.WriteAllText("Documentation/Room07/Validation.json",JsonUtility.ToJson(report,true));return report.passed+"/"+report.total;
    }
}
#endif
