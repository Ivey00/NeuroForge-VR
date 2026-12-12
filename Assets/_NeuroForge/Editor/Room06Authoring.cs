using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;
using TMPro;
using NeuroForge.Laboratory;
using NeuroForge.Laboratory.EDA;

public static class Room06Authoring
{
    static EDAExperience style;static Sprite rounded;
    static readonly List<object> measured=new List<object>();
    static Transform Empty(Transform parent,string name,Vector3 local)=>EDAVisual.Empty(parent,name,local);
    static void Solid(Transform parent,string name,Vector3 position,Vector3 size)
    {var root=Empty(parent,name,position);root.gameObject.layer=8;root.gameObject.AddComponent<BoxCollider>().size=size;}
    static TMP_Text Panel(Transform parent,string name,string value,Vector3 position,Vector2 size,float height,Color background,bool white=false)
    {
        var text=CleaningUI.Panel(parent,name,value,position,size,rounded,background,height);text.font=style.font;text.fontSharedMaterial=style.fontPreset;text.color=white?Color.white:Color.black;text.margin=Vector4.zero;text.rectTransform.offsetMin=new Vector2(4,3);text.rectTransform.offsetMax=new Vector2(-4,-3);return text;
    }
    static TMP_Text CanvasText(Transform parent,string name,string value,Vector2 center,Vector2 size,float font,TextAlignmentOptions alignment)
    {
        var root=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));root.transform.SetParent(parent,false);var text=root.GetComponent<TextMeshProUGUI>();text.rectTransform.sizeDelta=size;text.rectTransform.anchoredPosition=center;text.font=style.font;text.fontSharedMaterial=style.fontPreset;text.fontSize=font;text.fontStyle=FontStyles.Bold;text.fontWeight=FontWeight.Bold;text.alignment=alignment;text.color=Color.white;text.raycastTarget=false;text.enableWordWrapping=true;text.text=value;return text;
    }
    static Image CanvasImage(Transform parent,string name,Vector2 center,Vector2 size,Color color)
    {var root=new GameObject(name,typeof(RectTransform),typeof(Image));root.transform.SetParent(parent,false);var image=root.GetComponent<Image>();image.rectTransform.sizeDelta=size;image.rectTransform.anchoredPosition=center;image.sprite=rounded;image.type=Image.Type.Sliced;image.pixelsPerUnitMultiplier=.3f;image.color=color;image.raycastTarget=false;return image;}
    static void Bind(Transform root,ModelTrainingExperience e,TrainingAction action,int column=-1)
    {
        var image=root.GetComponent<Image>();image.raycastTarget=true;
        var caster=root.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();caster.checkFor3DOcclusion=true;caster.blockingMask=1<<8;
        var button=root.gameObject.AddComponent<Button>();button.targetGraphic=image;button.transition=Selectable.Transition.None;var navigation=button.navigation;navigation.mode=Navigation.Mode.None;button.navigation=navigation;
        var colors=button.colors;colors.normalColor=colors.highlightedColor=colors.pressedColor=colors.selectedColor=colors.disabledColor=Color.clear;button.colors=colors;
        var control=root.gameObject.AddComponent<TrainingControl>();control.experience=e;control.action=action;control.column=column;
    }
    static Vector3 Surface(Transform machine,string label,float x,float y,out Vector3 normal)
    {
        var filter=machine.GetComponentsInChildren<MeshFilter>().First();var collider=filter.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=filter.sharedMesh;
        try
        {
            Physics.SyncTransforms();RaycastHit hit;
            if(!collider.Raycast(new Ray(machine.TransformPoint(new Vector3(x,y,-2)),machine.forward),out hit,5))throw new InvalidOperationException("Cannot measure console surface "+label);
            normal=machine.InverseTransformDirection(hit.normal).normalized;var local=machine.InverseTransformPoint(hit.point);
            measured.Add(new {label,position=local.ToString("F5"),normal=normal.ToString("F5")});return local;
        }
        finally{UnityEngine.Object.DestroyImmediate(collider);}
    }
    static void PhysicalControl(ModelTrainingExperience e,TrainingAction action,float x,float y,Vector2 size)
    {
        Vector3 normal;var point=Surface(e.console,action.ToString(),x,y,out normal);
        var root=new GameObject("Invisible "+action+" control",typeof(RectTransform),typeof(Canvas),typeof(Image));root.transform.SetParent(e.console,false);root.transform.localPosition=point+normal*.012f;root.transform.localRotation=Quaternion.LookRotation(-normal,Vector3.up);root.transform.localScale=Vector3.one*.001f;root.GetComponent<RectTransform>().sizeDelta=size*1000;root.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;root.GetComponent<Image>().color=Color.clear;Bind(root.transform,e,action);
    }
    static void Table(Transform parent,string name,Vector3 position,Vector3 size)
    {
        var root=Empty(parent,name,position);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_NeuroForge/Prefabs/Laboratory/Room02Table.prefab");var visual=(GameObject)PrefabUtility.InstantiatePrefab(prefab,root);var bounds=Phase02Assets.Bounds(visual);visual.transform.localScale=Vector3.Scale(visual.transform.localScale,new Vector3(size.x/bounds.size.x,size.y/bounds.size.y,size.z/bounds.size.z));
        Solid(root,"Solid table top",new Vector3(0,size.y-.04f,0),new Vector3(size.x,.08f,size.z));foreach(float x in new[]{-.5f,.5f})foreach(float z in new[]{-.5f,.5f})Solid(root,"Solid table leg",new Vector3(x*(size.x-.25f),size.y*.5f,z*(size.z-.25f)),new Vector3(.10f,size.y,.10f));
    }
    static void Illustration(Transform parent,string prefix,string label,Vector3 position,float yaw,float width)
    {
        var matches=Directory.GetFiles("Assets/_NeuroForge/UI","*.png").Where(p=>Path.GetFileName(p).StartsWith(prefix,StringComparison.OrdinalIgnoreCase)).ToArray();
        if(matches.Length!=1){Empty(parent,"Missing illustration anchor - "+label,position);Debug.LogWarning("Room 06 illustration not uniquely found: "+prefix);return;}
        string path=matches[0].Replace('\\','/');var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.npotScale=TextureImporterNPOTScale.None;importer.sRGBTexture=true;importer.mipmapEnabled=true;importer.maxTextureSize=2048;importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);var root=new GameObject(label+" - "+Path.GetFileName(path),typeof(RectTransform),typeof(Canvas),typeof(RawImage));root.transform.SetParent(parent,false);root.transform.localPosition=position;root.transform.localRotation=Quaternion.Euler(0,yaw,0);root.transform.localScale=Vector3.one*.001f;root.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;root.GetComponent<RectTransform>().sizeDelta=new Vector2(width,width*texture.height/texture.width)*1000;var image=root.GetComponent<RawImage>();image.texture=texture;image.color=Color.white;image.raycastTarget=false;
    }
    static void Snapshot(LabRoom room)
    {
        File.Copy(room.gameObject.scene.path,"Temp/Room06-Before.unity",true);var ids=new HashSet<string>();
        foreach(var go in UnityEngine.Object.FindObjectsOfType<GameObject>(true).Where(g=>g.scene==room.gameObject.scene && !g.transform.IsChildOf(room.transform)))
        {ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(go).targetObjectId.ToString());foreach(var component in go.GetComponents<Component>())if(component)ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(component).targetObjectId.ToString());var handle=PrefabUtility.GetPrefabInstanceHandle(go);if(handle)ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(handle).targetObjectId.ToString());}
        File.WriteAllText("Documentation/Room06/Protected-Scene-Ids.json",Newtonsoft.Json.JsonConvert.SerializeObject(ids));
    }
    [MenuItem("NeuroForge/Room 06/Integrate training once")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play first.");var scene=EditorSceneManager.GetActiveScene();if(scene.path!="Assets/_NeuroForge/Scenes/NeuroForge_Main.unity")throw new InvalidOperationException("Open Main.");
        var room=UnityEngine.Object.FindObjectsOfType<LabRoom>().Single(r=>r.stage==6);if(room.GetComponentInChildren<ModelTrainingExperience>(true))throw new InvalidOperationException("Training is already integrated. Do not rebuild authored work.");
        Directory.CreateDirectory("Documentation/Room06");EditorSceneManager.SaveScene(scene);Snapshot(room);Room06Assets.Prepare(Phase02Assets.Find("brain-in-a-jar"));
        style=UnityEngine.Object.FindObjectOfType<EDAExperience>();var split=UnityEngine.Object.FindObjectOfType<DataSplitExperience>();rounded=split.rounded;
        var root=Empty(room.transform,"Model Training Experience",Vector3.zero);var e=root.gameObject.AddComponent<ModelTrainingExperience>();e.state=UnityEngine.Object.FindObjectOfType<AdventureDatasetState>();e.evaluationDoor=UnityEngine.Object.FindObjectsOfType<LabDoor>().Single(d=>d.name.StartsWith("Door 06"));e.settings.maximumIterations=500;
        var prepRoot=Empty(root,"Step 1 - Prepare Train Set",Vector3.zero);var prep=prepRoot.gameObject.AddComponent<TrainingPreparation>();e.preparation=prep;prep.experience=e;
        prep.frame=UnityEngine.Object.Instantiate(split.frame.gameObject,prepRoot).transform;prep.frame.name="Reused Data Tray - Train rows only";prep.frame.localPosition=new Vector3(-2.42f,0,-1.65f);prep.frame.localRotation=Quaternion.Euler(0,-90,0);prep.frame.localScale=Vector3.one;prep.frame.gameObject.SetActive(true);
        foreach(var oldZone in prep.frame.GetComponentsInChildren<DataSplitZone>(true))UnityEngine.Object.DestroyImmediate(oldZone.gameObject);
        var oldOpening=prep.frame.Find("Tray visible opening");if(oldOpening)UnityEngine.Object.DestroyImmediate(oldOpening.gameObject);
        prep.headers=new TMP_Text[3];prep.headerBackgrounds=new Image[3];float[] columns={-.17f,.11f,.39f};string[] names={"Heures d'étude","Absences","Résultat"};
        Panel(prep.frame,"Record index header","# / ROW",new Vector3(-.45f,2.08f,-.18f),new Vector2(.27f,.16f),.023f,new Color(1,.96f,.89f));
        for(int i=0;i<3;i++){var text=Panel(prep.frame,"Selectable column "+i,names[i]+"\n—",new Vector3(columns[i],2.08f,-.18f),new Vector2(.27f,.16f),.023f,new Color(1,.96f,.89f));prep.headers[i]=text;prep.headerBackgrounds[i]=text.transform.parent.GetComponent<Image>();Bind(text.transform.parent,e,TrainingAction.Train,i);}
        var consoleStation=Empty(root,"Step 2 - Real model training",Vector3.zero);Table(consoleStation,"Reused console table",new Vector3(1.65f,0,1.55f),new Vector3(2.10f,.74f,1.45f));
        e.console=Empty(consoleStation,"Training console (move this root)",new Vector3(1.65f,.74f,1.55f));var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Room06Assets.Prefabs+"/TrainingConsole.prefab"),e.console);model.name="Original textured training console";
        Solid(e.console,"Console solid base",new Vector3(0,.08f,0),new Vector3(1.43f,.16f,1.30f));Solid(e.console,"Console solid rear",new Vector3(0,.52f,.30f),new Vector3(1.08f,.68f,.20f));
        Solid(e.console,"Console screen body",new Vector3(0,.54f,-.05f),new Vector3(1.08f,.48f,.60f));
        foreach(float x in new[]{-.63f,.63f})Solid(e.console,"Console side body",new Vector3(x,.36f,0),new Vector3(.18f,.56f,1.10f));
        PhysicalControl(e,TrainingAction.Train,0,.255f,new Vector2(.19f,.14f));PhysicalControl(e,TrainingAction.Reset,-.215f,.255f,new Vector2(.13f,.10f));PhysicalControl(e,TrainingAction.Save,.205f,.255f,new Vector2(.13f,.10f));
        Vector3 normal;var surface=Surface(e.console,"Complete dynamic display",0,.52f,out normal);
        var screen=Panel(e.console,"Real training display overlay","",surface+normal*.070f,new Vector2(1.05f,.39f),.02f,new Color(.055f,.19f,.23f),true).transform.parent;
        screen.localRotation=Quaternion.LookRotation(-normal,Vector3.up);UnityEngine.Object.DestroyImmediate(screen.GetComponentInChildren<TMP_Text>().gameObject);
        var display=screen.gameObject.AddComponent<TrainingConsoleDisplay>();e.display=display;
        display.readout=CanvasText(screen,"Actual training measurements","Train rows: 0\nFeatures: 2\nStatus: Waiting\nIteration: 0 / 500\nBCE: —\nProgress: 0%",new Vector2(-200,25),new Vector2(560,280),29,TextAlignmentOptions.TopLeft);
        display.feedback=CanvasText(screen,"Contextual feedback","Complete Data Split first.",new Vector2(0,-146),new Vector2(970,70),23,TextAlignmentOptions.Center);
        display.curveCaption=CanvasText(screen,"Measured BCE caption","BCE",new Vector2(310,140),new Vector2(310,50),23,TextAlignmentOptions.Center);
        CanvasImage(screen,"Actual progress track",new Vector2(0,-99),new Vector2(970,13),new Color(.15f,.34f,.36f));display.progressFill=CanvasImage(screen,"Actual progress fill",new Vector2(0,-99),new Vector2(970,13),new Color(.25f,.82f,.70f));display.progressFill.type=Image.Type.Filled;display.progressFill.fillMethod=Image.FillMethod.Horizontal;display.progressFill.fillAmount=0;
        var curve=Empty(screen,"Actual BCE curve",new Vector3(170,-35,-3));display.lossCurve=curve.gameObject.AddComponent<LineRenderer>();display.lossCurve.useWorldSpace=false;display.lossCurve.startWidth=display.lossCurve.endWidth=2.5f;display.lossCurve.sharedMaterial=style.selectionMaterial;display.lossCurve.positionCount=0;
        var station=room.transform.Find("Station");var baseRenderer=station.Find("Brain chamber base").GetComponent<Renderer>();var baseBounds=baseRenderer.bounds;var jarPosition=room.transform.InverseTransformPoint(new Vector3(baseBounds.center.x,baseBounds.max.y+.02f,baseBounds.center.z));
        e.brainChamber=Empty(root,"Single complete brain chamber",jarPosition);var jar=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Room06Assets.Prefabs+"/TrainingBrainChamber.prefab"),e.brainChamber);jar.name="Preserved complete brain-in-a-jar";
        var pulse=e.brainChamber.gameObject.AddComponent<TrainingBrainPulse>();pulse.experience=e;pulse.brainRenderers=jar.GetComponentsInChildren<Renderer>().Where(r=>r.name.ToLowerInvariant().Contains("cerveau")).ToArray();var lamp=Empty(e.brainChamber,"Subtle training light",new Vector3(0,.45f,-.25f));pulse.softLight=lamp.gameObject.AddComponent<Light>();pulse.softLight.type=LightType.Point;pulse.softLight.range=1.1f;pulse.softLight.color=new Color(.6f,1,.88f);pulse.softLight.intensity=0;pulse.softLight.shadows=LightShadows.None;
        var plotRoot=Empty(root,"Step 3 - Actual training decision boundary",Vector3.zero);Table(plotRoot,"Reused visualization table",new Vector3(-1.60f,0,1.65f),new Vector3(1.70f,.74f,1.0f));
        var plot=plotRoot.gameObject.AddComponent<TrainingDecisionPlot>();e.plot=plot;plot.experience=e;plot.visualStyle=style;plot.rounded=rounded;plot.chartOrigin=Empty(plotRoot,"Editable chart origin",new Vector3(-1.60f,1.16f,1.18f));
        string boundaryPath=Room06Assets.Materials+"/DecisionBoundary.mat";var boundary=AssetDatabase.LoadAssetAtPath<Material>(boundaryPath);if(!boundary){boundary=new Material(Shader.Find("Universal Render Pipeline/Unlit"));boundary.color=new Color(.40f,.19f,.70f);AssetDatabase.CreateAsset(boundary,boundaryPath);}plot.boundaryMaterial=boundary;
        plot.information=Panel(plotRoot,"Selected training record","Train a model to explore its boundary.",new Vector3(-1.60f,.88f,1.10f),new Vector2(.95f,.23f),.026f,new Color(.055f,.19f,.23f),true);
        plot.equation=Panel(plotRoot,"Actual learned equation","",new Vector3(-1.60f,.69f,1.10f),new Vector2(1.05f,.12f),.021f,Color.white);
        Illustration(root,"Préparer","Step 1",new Vector3(0,1.95f,-3.11f),180,3.1f);Illustration(root,"Étape 2","Step 2",new Vector3(1.4f,2.40f,3.06f),0,1.6f);Illustration(root,"Comprendre","Step 3",new Vector3(-1.4f,2.40f,3.06f),0,1.6f);
        foreach(Transform child in station)if(new[]{"Brain","Console","Lower chamber ring","Upper chamber ring","Chamber rounded support","Learning model identity","Brain metaphor explanation","Future button - TRAIN MODEL","Model status location","Future progress indicator"}.Contains(child.name))child.gameObject.SetActive(false);
        var badge=room.GetComponentsInChildren<RawImage>(true).FirstOrDefault(i=>i.texture && i.texture.name.StartsWith("Badge 06"));if(badge){badge.rectTransform.anchoredPosition=new Vector2(3.11f,2.55f);badge.transform.localPosition=new Vector3(3.11f,2.55f,-1.85f);badge.transform.localRotation=Quaternion.Euler(0,90,0);EditorUtility.SetDirty(badge.rectTransform);}
        e.hasSaveControl=true;EditorUtility.SetDirty(e);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);EditorSceneManager.OpenScene(scene.path);
        File.WriteAllText("Documentation/Room06/Console-Surfaces.json",Newtonsoft.Json.JsonConvert.SerializeObject(measured,Newtonsoft.Json.Formatting.Indented));
    }
    [MenuItem("NeuroForge/Room 06/Export my saved trained model")]
    public static void ExportManualModel()
    {
        if(!EditorApplication.isPlaying)throw new InvalidOperationException("Run your manual training session first.");var e=UnityEngine.Object.FindObjectOfType<ModelTrainingExperience>();
        if(!e || e.state.TrainedModel==null || !e.state.TrainingComplete)throw new InvalidOperationException("Train, inspect a point and SAVE MODEL first.");
        string path="Documentation/Room06/Manual-Trained-Model-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".json";
        File.WriteAllText(path,Newtonsoft.Json.JsonConvert.SerializeObject(new {model=e.state.TrainedModel,trainingRows=e.state.TrainRows,scatterPointCount=e.plot.PointCount,pointInspected=e.plot.Inspected,roomComplete=e.state.TrainingComplete,evaluationDoorLocked=e.evaluationDoor.IsLocked},Newtonsoft.Json.Formatting.Indented));Debug.Log("Saved model evidence exported: "+path);
    }
    public static void Capture()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Editor previews only.");var e=UnityEngine.Object.FindObjectOfType<ModelTrainingExperience>();var room=e.transform.parent;
        Directory.CreateDirectory("Documentation/Room06/Screenshots");
        Phase02Builder.Capture("Room06-Final-Console",room.TransformPoint(new Vector3(1.65f,1.40f,-.10f)),room.TransformPoint(new Vector3(1.65f,1.13f,1.55f)));
        Phase02Builder.Capture("Room06-Final-Overview",room.TransformPoint(new Vector3(.3f,1.85f,-2.6f)),room.TransformPoint(new Vector3(0,1.25f,1.7f)));
        Phase02Builder.Capture("Room06-Final-Preparation",room.TransformPoint(new Vector3(-.9f,1.65f,-1.65f)),room.TransformPoint(new Vector3(-2.42f,1.65f,-1.65f)));
        foreach(var entry in new[]{new {source="Room06-Final-Console",target="Console"},new {source="Room06-Final-Overview",target="Room-Overview"},new {source="Room06-Final-Preparation",target="Preparation"}})
        {string target="Documentation/Room06/Screenshots/"+entry.target+".png";if(File.Exists(target))File.Delete(target);File.Move("Documentation/Phase02/Screenshots/"+entry.source+".png",target);}
    }
}
