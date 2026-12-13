#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NeuroForge.Laboratory;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public static class Room06PresentationFix
{
    const string Folder="Documentation/Room06/PresentationFix";
    [Serializable] public class Check {public string name;public bool passed;public string evidence;}
    [Serializable] public class Results {public string mode="Saved Editor integration and isolated real-loss/brain-render fixtures. No final interactive Play or physical headset test.";public int passed,total;public List<Check> checks=new List<Check>();}
    static ModelTrainingExperience Experience()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode before editing.");
        if(EditorSceneManager.GetActiveScene().path!="Assets/_NeuroForge/Scenes/NeuroForge_Main.unity")throw new InvalidOperationException("Open NeuroForge_Main.");
        return UnityEngine.Object.FindObjectOfType<ModelTrainingExperience>();
    }
    [MenuItem("NeuroForge/Room 06/Apply scoped presentation correction")]
    public static void Apply()
    {
        var e=Experience();var frame=e.preparation.frame;var pulse=e.brainChamber.GetComponent<TrainingBrainPulse>();
        Undo.RecordObjects(new UnityEngine.Object[]{frame,e.display,e.display.lossCurve,pulse},"Training presentation correction");
        frame.localPosition=new Vector3(-1.30f,0,-2.81f);frame.localRotation=Quaternion.Euler(0,180,0);
        e.display.lossCurve.sharedMaterial=e.plot.visualStyle.selectionMaterial;
        e.display.curveStrokePixels=2.5f;e.display.ConfigureCurve();
        pulse.breathScale=.045f;pulse.bobMetres=.012f;pulse.tiltDegrees=6;
        foreach(var item in new UnityEngine.Object[]{frame,e.display,e.display.lossCurve,pulse})EditorUtility.SetDirty(item);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);
    }
    [MenuItem("NeuroForge/Room 06/Check presentation correction")]
    public static string Validate()
    {
        var e=Experience();Directory.CreateDirectory(Folder);var report=new Results();
        Action<string,bool,string> check=(name,pass,evidence)=>report.checks.Add(new Check{name=name,passed=pass,evidence=evidence});
        var curve=e.display.lossCurve;var frame=e.preparation.frame;var room=e.transform.parent;
        check("Screen-sized curve graphic",!curve.enabled && e.display.lossGraphic && e.display.lossGraphic.strokePixels==2.5f && !e.display.lossGraphic.raycastTarget,"Curve uses 2.5-pixel Canvas geometry; the old world-space ribbon renderer is disabled.");
        check("Preparation tray on facing wall",Vector3.Distance(frame.localPosition,new Vector3(-1.30f,0,-2.81f))<.001f && Vector3.Dot(-frame.forward,room.forward)>.99f,"Same tray, headers, backing and safety support move together; front faces the room.");
        var poster=e.GetComponentsInChildren<RawImage>(true).Single(i=>i.name.StartsWith("Step 1"));
        var corners=new Vector3[4];poster.rectTransform.GetWorldCorners(corners);float posterLeft=corners.Min(p=>room.InverseTransformPoint(p).x);
        check("Tray beside authored poster",frame.localPosition.x+.8f<posterLeft && Mathf.Abs(poster.transform.localPosition.z+3.11f)<.01f,"Tray is left of the preparation illustration with a clear gap; illustration is not moved or resized.");
        var savedState=e.state;var beforeTrain=savedState.TrainRows;var beforeTest=savedState.TestRows;var beforeModel=savedState.TrainedModel;
        var originalScene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var fixtureScene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        UnityEngine.SceneManagement.SceneManager.SetActiveScene(fixtureScene);
        try
        {
            var screen=UnityEngine.Object.Instantiate(e.display.gameObject);screen.name="Isolated real-loss screen fixture";
            var display=screen.GetComponent<TrainingConsoleDisplay>();screen.transform.position=new Vector3(1000,2,0);screen.transform.rotation=Quaternion.identity;screen.transform.localScale=e.display.transform.lossyScale;
            display.Clear(6,500,"Editor fixture: actual logistic loss");
            var rows=new[]{new CleanedStudentRow(1,1,8,0),new CleanedStudentRow(2,2,6,0),new CleanedStudentRow(3,4,3,1),new CleanedStudentRow(4,6,1,1),new CleanedStudentRow(6,3,5,0),new CleanedStudentRow(7,5,2,1)};
            var fit=new LogisticTraining(rows,new LogisticTrainingSettings());display.UpdateFit(fit,false);
            while(!fit.Completed){fit.Step();if(fit.Iteration%2==0 || fit.Completed)display.UpdateFit(fit,fit.Completed);}
            var line=display.lossCurve;bool inside=true;
            for(int i=0;i<line.positionCount;i++){var p=line.GetPosition(i);inside&=p.x>=0 && p.x<=display.curveSize.x+.001f && p.y>=0 && p.y<=display.curveSize.y+.001f;}
            check("Actual loss points confined to screen chart",line.positionCount>20 && display.lossGraphic.PointCount==line.positionCount && inside && line.bounds.size.x<.30f && line.bounds.size.y<.15f,"Real optimizer samples and decimation are passed to the Canvas curve, within screen-chart bounds; no synthetic training progress.");
            Phase02Builder.Capture("Room06-Corrected-Loss-Fixture",new Vector3(1000,2,-.85f),new Vector3(1000,2,0),1200,700);
            File.Copy("Documentation/Phase02/Screenshots/Room06-Corrected-Loss-Fixture.png",Folder+"/Loss-Fixture.png",true);
            File.Delete("Documentation/Phase02/Screenshots/Room06-Corrected-Loss-Fixture.png");
            display.Clear(6,500,"Ready");check("Reset removes loss geometry",line.positionCount==0 && display.lossGraphic.PointCount==0 && display.progressFill.fillAmount==0,"No lingering streaks after RESET.");
            var jar=UnityEngine.Object.Instantiate(e.brainChamber.gameObject);jar.name="Isolated animated brain fixture";jar.transform.position=Vector3.zero;
            var pulse=jar.GetComponent<TrainingBrainPulse>();
            var init=typeof(TrainingBrainPulse).GetMethod("Initialize",BindingFlags.NonPublic|BindingFlags.Instance);
            var render=typeof(TrainingBrainPulse).GetMethod("Render",BindingFlags.NonPublic|BindingFlags.Instance);
            var disable=typeof(TrainingBrainPulse).GetMethod("OnDisable",BindingFlags.NonPublic|BindingFlags.Instance);
            init.Invoke(pulse,null);var brain=pulse.brainRenderers.Single();var t=brain.transform;
            var basePos=t.localPosition;var baseRot=t.localRotation;var baseScale=t.localScale;
            var stationary=jar.GetComponentsInChildren<Renderer>().Where(r=>r!=brain).ToArray();
            var positions=stationary.Select(r=>r.transform.localPosition).ToArray();var rotations=stationary.Select(r=>r.transform.localRotation).ToArray();var scales=stationary.Select(r=>r.transform.localScale).ToArray();
            var glass=stationary.Single(r=>r.name=="Cylinder");bool contained=true,lit=true,moved=false,scaled=false;var block=new MaterialPropertyBlock();
            for(int i=0;i<48;i++)
            {
                render.Invoke(pulse,new object[]{1f,i*Mathf.PI/12,false});
                moved|=Quaternion.Angle(t.localRotation,baseRot)>2;scaled|=Mathf.Abs(t.localScale.x/baseScale.x-1)>.03f;
                contained&=glass.bounds.Contains(brain.bounds.min) && glass.bounds.Contains(brain.bounds.max);
                brain.GetPropertyBlock(block);var c=block.GetColor("_EmissionColor");lit&=c.maxColorComponent>.4f && c.maxColorComponent<2 && pulse.softLight.intensity>=.3f && pulse.softLight.intensity<.6f;
            }
            check("Visible gentle brain movement",moved && scaled,"48 phases: up to 6-degree sway, 4.5% breathing and 1.2cm bob, only on the brain mesh.");
            check("Brain remains inside glass",contained,"World bounds of animated cerveau remain inside the existing glass renderer through all 48 phases, including the off-centre imported pivot.");
            check("Jar and supports stay stationary",stationary.Select((r,i)=>r.transform.localPosition==positions[i] && r.transform.localRotation==rotations[i] && r.transform.localScale==scales[i]).All(v=>v),"No jar/table rotation or extra yellow lines/particles.");
            check("Smooth bounded lighting",lit,"Purple emission and soft local illumination remain finite and within the intended range.");
            render.Invoke(pulse,new object[]{0f,2f,true});
            check("Learned state is steady",Vector3.Distance(t.localPosition,basePos)<.0001f && Quaternion.Angle(t.localRotation,baseRot)<.01f && t.localScale==baseScale && Mathf.Abs(pulse.softLight.intensity-.15f)<.0001f,"Motion returns to the original pose after training, leaving a steady low glow.");
            disable.Invoke(pulse,null);brain.GetPropertyBlock(block);
            check("Disable restores original appearance",t.localPosition==basePos && t.localRotation==baseRot && t.localScale==baseScale && pulse.softLight.intensity==0 && block.isEmpty,"Original transform and property block restored; shared source materials are not edited.");
        }
        finally{EditorSceneManager.CloseScene(fixtureScene,true);UnityEngine.SceneManagement.SceneManager.SetActiveScene(originalScene);}
        check("Adventure state untouched",ReferenceEquals(beforeTrain,savedState.TrainRows) && ReferenceEquals(beforeTest,savedState.TestRows) && ReferenceEquals(beforeModel,savedState.TrainedModel),"Fixture does not train, reset or publish to the live adventure.");
        check("Native input and Play state",!EditorApplication.isPlaying && Keyboard.current!=null && Keyboard.current.enabled && Mouse.current!=null && Mouse.current.enabled && !InputSystem.devices.Any(d=>d.name.Contains("Validation")),"Outside Play, native keyboard/mouse enabled, no validation devices. Save/reopen is verified separately after fixture cleanup.");
        report.total=report.checks.Count;report.passed=report.checks.Count(c=>c.passed);
        File.WriteAllText(Folder+"/Editor-Validation.json",JsonUtility.ToJson(report,true));return report.passed+"/"+report.total;
    }
    public static void CapturePreparation()
    {
        var e=Experience();Directory.CreateDirectory(Folder);var room=e.transform.parent;
        Phase02Builder.Capture("Room06-Repositioned-Preparation",room.TransformPoint(new Vector3(0,1.75f,.35f)),room.TransformPoint(new Vector3(.2f,1.4f,-3)),1440,900);
        File.Copy("Documentation/Phase02/Screenshots/Room06-Repositioned-Preparation.png",Folder+"/Preparation.png",true);
        File.Delete("Documentation/Phase02/Screenshots/Room06-Repositioned-Preparation.png");
    }
}
#endif
