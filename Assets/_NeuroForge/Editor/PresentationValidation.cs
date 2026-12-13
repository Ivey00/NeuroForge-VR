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

public static class PresentationValidation
{
    [Serializable] public class Item {public string check,evidence;public bool passed;}
    [Serializable] public class Report {public string mode="Saved Editor integration and isolated feedback/hand-display/door fixtures; no real grip, controller or headset claim.";public List<Item> results=new List<Item>();public int passed,total;}
    const string Folder="Documentation/Presentation";
    static readonly Color Blue=new Color(165/255f,223/255f,245/255f),Green=new Color(22/255f,134/255f,84/255f),Red=new Color(200/255f,63/255f,79/255f);
    public static string Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play first.");Directory.CreateDirectory(Folder);var report=new Report();Action<string,bool,string> check=(name,pass,evidence)=>report.results.Add(new Item{check=name,passed=pass,evidence=evidence});
        var panels=UnityEngine.Object.FindObjectsOfType<FeedbackPanel>(true);var artwork=UnityEngine.Object.FindObjectsOfType<InstructionArtwork>(true);var h=UnityEngine.Object.FindObjectOfType<HandLearningDisplay>(true);
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var preset=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat");
        check("Styled feedback references",panels.Length>=18 && panels.All(p=>p.source && p.display && p.surface && p.background && !p.source.enabled),"Runtime owners still write original TMP fields; separate styled renderers mirror them.");
        check("Bold, size 40 minimum, exact Drop Shadow",panels.All(p=>p.display.font==font && p.display.fontSharedMaterial==preset && p.display.fontSize>=40 && !p.display.enableAutoSizing && (p.display.fontStyle&FontStyles.Bold)!=0),"World-TMP units are converted to Canvas pixels; existing larger lettering is retained.");
        check("Noninteractive feedback",panels.All(p=>!p.background.raycastTarget && !p.display.raycastTarget && !p.GetComponentInChildren<Button>(true)),"No feedback surface captures mission clicks.");
        check("Five supplied instruction placements",artwork.Length==5 && artwork.All(a=>a.source && a.image && a.artwork && !a.source.enabled && !a.image.raycastTarget && a.image.color==Color.white && Mathf.Abs(a.image.rectTransform.rect.width/a.image.rectTransform.rect.height-(float)a.image.texture.width/a.image.texture.height)<.001f),"Welcome, import, optional incomplete row, and two recycler signs; original PNG aspect and alpha preserved.");
        var doors=UnityEngine.Object.FindObjectsOfType<LabDoor>();
        check("All twelve door sides use artwork",doors.Length==6 && doors.All(d=>d.stateBadges.Length==2 && d.lockedBadge && d.openedBadge && d.indicators.All(t=>!t.enabled) && d.stateBadges.All(i=>i && !i.raycastTarget)),"Existing door state strings retained for compatibility, original labels visually replaced.");
        check("Cartoon unlit doors",doors.All(d=>d.GetComponentsInChildren<MeshRenderer>(true).Where(r=>!r.GetComponent<TMP_Text>()).All(r=>r.sharedMaterial.shader.name=="Universal Render Pipeline/Unlit")),"Six light colors, alternate frame accents and white seams; no lighting tint or intensity changes.");
        check("Hand anchor and compact dimensions",h && h.hand.name=="Left Controller" && h.transform.parent==h.hand && Mathf.Abs(h.dataframe.GetComponent<RectTransform>().rect.width*h.dataframe.transform.lossyScale.x-.30f)<.001f && Mathf.Abs(h.completion.GetComponent<RectTransform>().rect.width*h.completion.transform.lossyScale.x-.28f)<.001f,"30cm DataFrame and 28cm completion card, with independent editable hand offset.");
        check("No wall duplicates",!UnityEngine.Object.FindObjectOfType<DataImportExperience>().showWallDataframe && !UnityEngine.Object.FindObjectOfType<CleaningExperience>().showWallSummary,"Original authored objects retained but wall display is suppressed.");
        var original=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
        var currentField=typeof(HandLearningDisplay).GetField("current",BindingFlags.Static|BindingFlags.NonPublic);var previousCurrent=currentField.GetValue(null);
        try
        {
            var root=new GameObject("Independent presentation fixture");root.SetActive(false);var state=root.AddComponent<AdventureDatasetState>();var clean=root.AddComponent<CleaningExperience>();clean.state=state;var practice=new CleaningPractice();typeof(CleaningExperience).GetProperty("Practice").SetValue(clean,practice,null);
            var label=new GameObject("Source instruction",typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();label.transform.SetParent(root.transform,false);label.rectTransform.sizeDelta=new Vector2(900,160);label.font=font;label.fontSharedMaterial=preset;label.fontSize=30;label.text="Try this mission.";
            var panel=UnifiedPresentation.Style(label,clean,FeedbackRole.CleaningProgress);
            panel.RenderAt(0);check("Instruction sky blue and black",panel.background.color==Blue && panel.display.color==Color.black && panel.display.fontSize>=40,"Actual styled renderer properties, not keywords baked into the source.");
            float now=Time.unscaledTime;panel.Pulse("Try again!",FeedbackTone.Error,3);panel.RenderAt(now+1);
            check("Error red and white",panel.background.color==Red && panel.display.color==Color.white && panel.display.text=="Try again!","Explicit invalid-drop pulse is visible.");
            label.text="New instructions.";panel.RenderAt(now+2);check("Notice survives source updates",panel.display.text=="Try again!" && label.text=="New instructions.","Mission code can refresh source text without erasing the visible notice.");
            panel.RenderAt(now+4);check("Notice expires to latest instruction",panel.display.text=="New instructions." && panel.background.color==Blue,"Transient duration does not stall mission logic.");
            state.Import(AssetDatabase.LoadAssetAtPath<StudentDataset>("Assets/_NeuroForge/Data/StudentResults.asset"));panel.RenderAt(now+10);practice.Impute(10,1,true);panel.RenderAt(now+11);
            check("No premature imputation success",panel.CurrentTone==FeedbackTone.Instruction && practice.Stage==0,"Putting/fixing a cube is not a complete mission until it returns to its cell.");
            practice.Return(10,1);panel.RenderAt(now+12);check("Actual mission completion green and white",panel.background.color==Green && panel.display.color==Color.white && panel.display.text=="Missing values handled!","Actual stage transition triggers a four-second success notice.");
            label.text="Begin format conversion.";panel.RenderAt(now+13);check("Success stays prominent",panel.display.text=="Missing values handled!" && panel.background.color==Green,"Next mission instruction does not instantly replace success.");panel.RenderAt(now+16.1f);
            check("Next mission returns to blue",panel.display.text=="Begin format conversion." && panel.background.color==Blue,"Green notice is finite.");
            practice.ConvertFormat(5,0);practice.Return(5,0);panel.RenderAt(now+20);panel.RenderAt(now+25);var firstDuplicate=practice.Records.First(r=>practice.IsDuplicate(r.Id)).Id;practice.Drop(CleaningOperation.Duplicate,firstDuplicate);panel.RenderAt(now+26);
            check("Median duplicate mission not completed early",practice.Stage==2 && panel.CurrentTone==FeedbackTone.Instruction,"First of the two duplicate pairs does not advance the mission.");
            practice.Drop(CleaningOperation.Duplicate,practice.Records.First(r=>practice.IsDuplicate(r.Id)).Id);panel.RenderAt(now+27);check("Final duplicate removal announces success",practice.Stage==3 && panel.display.text=="Duplicates removed!" && panel.background.color==Green,"Notice follows actual completion of all duplicate pairs.");
            var passed=UnityEngine.Object.Instantiate(panel.gameObject).GetComponent<FeedbackPanel>();passed.role=FeedbackRole.CleaningBadge;passed.mission=0;passed.owner=clean;passed.source.text="<color=#402466>FIXED!</color>";passed.RenderAt(100);
            check("Success cannot keep old purple rich-text color",passed.display.text=="FIXED!" && passed.display.color==Color.white,"Only obsolete inline color tags are stripped from the rendered copy.");
            var importRoot=new GameObject("Independent import artwork fixture");importRoot.SetActive(false);var importState=importRoot.AddComponent<AdventureDatasetState>();var import=importRoot.AddComponent<DataImportExperience>();import.state=importState;
            var importedArt=UnityEngine.Object.Instantiate(artwork.Single(a=>a.import).gameObject).GetComponent<InstructionArtwork>();importedArt.transform.position=new Vector3(1040,1,0);importedArt.import=import;var importPanel=importedArt.source.GetComponent<FeedbackPanel>();importPanel.owner=import;
            importedArt.Refresh();importPanel.RenderAt(0);check("Import PNG replaces initial text",importedArt.artwork.gameObject.activeSelf && !importPanel.surface.gameObject.activeSelf,"No duplicate sky-blue rectangle/text behind the supplied initial instruction badge.");
            importState.Import(AssetDatabase.LoadAssetAtPath<StudentDataset>("Assets/_NeuroForge/Data/StudentResults.asset"));importedArt.source.text="IMPORT SUCCESSFUL!\nYour data is now a DataFrame.";importedArt.Refresh();importPanel.RenderAt(1);
            check("Import PNG switches to success feedback",!importedArt.artwork.gameObject.activeSelf && importPanel.surface.gameObject.activeSelf && importPanel.background.color==Green && importPanel.display.color==Color.white,"The supplied pickup instruction disappears after actual import; success remains dynamic.");
            var door=UnityEngine.Object.Instantiate(doors[0].gameObject).GetComponent<LabDoor>();door.transform.position=new Vector3(1000,1000,1000);door.SetLocked(false);check("Opened badges track actual state",!door.IsLocked && door.stateBadges.All(i=>i.texture==door.openedBadge),"Both sides update from the same guarded LabDoor state.");door.SetLocked(true);
            check("Locked badges and collider state retained",door.IsLocked && door.stateBadges.All(i=>i.texture==door.lockedBadge) && door.slab.GetComponent<Collider>().enabled,"Presentation never disables door collision as a workaround.");
            var fixture=UnityEngine.Object.Instantiate(h.gameObject).GetComponent<HandLearningDisplay>();fixture.state=state;fixture.cleaning=clean;
            Func<string,Vector3,Transform> point=(name,pos)=>{var g=new GameObject(name);g.transform.position=pos;return g.transform;};
            fixture.hand=point("Fixture left hand",new Vector3(1000,1.3f,0));fixture.head=point("Fixture head",new Vector3(1000,1.6f,.5f));fixture.importRoom=point("Fixture Import room",new Vector3(1000,0,0));fixture.cleaningRoom=point("Fixture Cleaning room",new Vector3(1010,0,0));fixture.edaRoom=point("Fixture EDA room",new Vector3(1020,0,0));fixture.cleaningStarted=fixture.edaStarted=false;
            fixture.Refresh();check("Actual imported rows on left hand",fixture.dataframe.enabled && ReferenceEquals(fixture.DisplayedRows,state.Rows) && fixture.DisplayedRows.Count==10 && fixture.rowContainer.GetComponentsInChildren<TMP_Text>(true).Length==44,"Actual immutable import reference, four headers and 40 data/index cells.");
            check("Hand display cannot grab or obstruct input",fixture.GetComponentsInChildren<Collider>(true).Length==0 && fixture.GetComponentsInChildren<Button>(true).Length==0 && fixture.GetComponentsInChildren<Graphic>(true).All(g=>!g.raycastTarget),"No colliders or interactive graphics on either card.");
            var rotation=fixture.hand.rotation;var position=fixture.head.position;fixture.Refresh();check("Physical tracking untouched",fixture.hand.rotation==rotation && fixture.head.position==position,"Only the UI transform follows/faces the user.");
            fixture.head.position=new Vector3(1010,1.6f,.5f);fixture.hand.position=new Vector3(1010,1.3f,0);fixture.Refresh();check("DataFrame available on Cleaning entry",fixture.dataframe.enabled,"Context uses the actual head location.");
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.name="Temporary UI occlusion fixture";wall.layer=8;wall.transform.position=(fixture.head.position+fixture.transform.position)*.5f;wall.transform.localScale=Vector3.one*.1f;Physics.SyncTransforms();fixture.Refresh();
            check("Hand display hides behind solid geometry",!fixture.dataframe.enabled,"Uses the existing safety linecast; cannot draw the hand table through a wall.");UnityEngine.Object.DestroyImmediate(wall);Physics.SyncTransforms();fixture.Refresh();
            typeof(HandLearningDisplay).GetMethod("OnEnable",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(fixture,null);HandLearningDisplay.Interaction(3);fixture.Refresh();check("First Cleaning interaction dismisses table",!fixture.dataframe.enabled && fixture.cleaningStarted,"Same notification used by cube/row pickup and cleaning buttons.");
            practice.Drop(CleaningOperation.Outlier,11);state.PublishCleaned(practice);fixture.head.position=new Vector3(1020,1.6f,.5f);fixture.hand.position=new Vector3(1020,1.3f,0);fixture.Refresh();
            check("Actual completion count on EDA entry",fixture.completion.enabled && fixture.completionText.text.Contains(state.CleanedRows.Count+" rows") && state.CleanedRows.Count==9,"Median path output is used, not the original dataset size.");
            HandLearningDisplay.Interaction(4);fixture.Refresh();check("First EDA interaction dismisses handoff",!fixture.completion.enabled && fixture.edaStarted,"Same notification used by accepted EDA button actions.");
            check("Import source and cleaned copy remain separate",state.Rows.Count==10 && state.CleanedRows.Count==9 && state.Rows[9].Absences==4,"Hand display never mutates data or replaces cleaned output with the reference table.");
            // Make the compact panel visible for a controlled Editor readability capture.
            fixture.head.position=new Vector3(1000,1.6f,.5f);fixture.hand.position=new Vector3(1000,1.3f,0);fixture.cleaningStarted=false;fixture.dataframe.enabled=true;fixture.completion.enabled=false;
            var card=fixture.dataframe.transform;card.position=new Vector3(1000,1.6f,0);card.rotation=Quaternion.identity;
            Phase02Builder.Capture("Hand-DataFrame-Fixture",new Vector3(1000,1.6f,-.42f),new Vector3(1000,1.6f,0),1200,900);File.Copy("Documentation/Phase02/Screenshots/Hand-DataFrame-Fixture.png",Folder+"/Hand-DataFrame-Fixture.png",true);File.Delete("Documentation/Phase02/Screenshots/Hand-DataFrame-Fixture.png");
        }
        finally{EditorSceneManager.CloseScene(scene,true);UnityEngine.SceneManagement.SceneManager.SetActiveScene(original);currentField.SetValue(null,previousCurrent);}
        check("Native input and no synthetic devices",Keyboard.current!=null && Keyboard.current.enabled && Mouse.current!=null && Mouse.current.enabled && !InputSystem.devices.Any(d=>d.name.Contains("Validation")) && !EditorApplication.isPlaying,"Editor fixtures create no virtual keyboard/mouse/controller.");
        report.total=report.results.Count;report.passed=report.results.Count(r=>r.passed);File.WriteAllText(Folder+"/Validation.json",JsonUtility.ToJson(report,true));return report.passed+"/"+report.total;
    }
    public static void CaptureScene()
    {
        var room=UnityEngine.Object.FindObjectsOfType<LabRoom>().Single(r=>r.stage==3);var door=UnityEngine.Object.FindObjectsOfType<LabDoor>().Single(d=>d.name.StartsWith("Door 02"));
        var target=door.transform.TransformPoint(new Vector3(0,1.55f,0));Phase02Builder.Capture("Cartoon-Door",door.transform.TransformPoint(new Vector3(0,1.65f,-3.5f)),target,1200,1000);File.Copy("Documentation/Phase02/Screenshots/Cartoon-Door.png",Folder+"/Door.png",true);File.Delete("Documentation/Phase02/Screenshots/Cartoon-Door.png");
        Phase02Builder.Capture("Cleaning-Feedback",room.transform.TransformPoint(new Vector3(-2.65f,1.65f,.8f)),room.transform.TransformPoint(new Vector3(-1.5f,1.3f,2.5f)),1440,900);File.Copy("Documentation/Phase02/Screenshots/Cleaning-Feedback.png",Folder+"/Cleaning.png",true);File.Delete("Documentation/Phase02/Screenshots/Cleaning-Feedback.png");
    }
}
#endif
