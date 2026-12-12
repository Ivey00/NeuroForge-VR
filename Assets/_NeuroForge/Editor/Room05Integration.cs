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
using NeuroForge.XR;

public static class Room05Authoring
{
    static Color C(string value){Color color;ColorUtility.TryParseHtmlString(value,out color);return color;}
    static Transform Empty(Transform parent,string name,Vector3 position)
    {var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=position;return go.transform;}
    static void Hide(Transform parent,string name){var child=parent.Find(name);if(child)child.gameObject.SetActive(false);}
    static TMP_Text Panel(DataSplitExperience e,Transform parent,string name,string value,Vector3 position,Vector2 size,Color background,float height=.030f)
    {
        var text=CleaningUI.Panel(parent,name,value,position,size,e.rounded,background,height);text.font=e.font;text.fontSharedMaterial=e.fontPreset;text.color=Color.white;
        text.rectTransform.offsetMin=new Vector2(5,3);text.rectTransform.offsetMax=new Vector2(-5,-3);return text;
    }
    static void Graphic(Transform parent,string file,Vector3 position,float yaw,float width)
    {
        string path="Assets/_NeuroForge/UI/"+file;var importer=AssetImporter.GetAtPath(path) as TextureImporter;
        if(!importer)throw new InvalidOperationException("Missing supplied artwork "+path);
        importer.npotScale=TextureImporterNPOTScale.None;importer.sRGBTexture=true;importer.mipmapEnabled=true;importer.maxTextureSize=2048;importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);var root=new GameObject(file,typeof(RectTransform),typeof(Canvas),typeof(RawImage));root.transform.SetParent(parent,false);root.transform.localPosition=position;root.transform.localRotation=Quaternion.Euler(0,yaw,0);root.transform.localScale=Vector3.one*.001f;
        root.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;root.GetComponent<RectTransform>().sizeDelta=new Vector2(width,width*texture.height/texture.width)*1000;
        var image=root.GetComponent<RawImage>();image.texture=texture;image.color=Color.white;image.raycastTarget=false;
    }
    static DataSplitZone Zone(DataSplitExperience e,Transform parent,SplitDestination destination,Vector3 center,Vector3 size,Vector3 entrance)
    {
        var t=Empty(parent,destination+" drop zone",center);t.gameObject.layer=2;var collider=t.gameObject.AddComponent<BoxCollider>();collider.isTrigger=true;collider.size=size;
        var zone=t.gameObject.AddComponent<DataSplitZone>();zone.experience=e;zone.destination=destination;zone.entrance=Empty(parent,destination+" visible opening",entrance);
        return zone;
    }
    static Vector3 FindOrangeControl(Transform machine,out Vector3 normal)
    {
        var visual=machine.Find("Visual");var filter=visual.GetComponent<MeshFilter>();var renderer=visual.GetComponent<Renderer>();
        var texture=renderer.sharedMaterial.mainTexture;var readable=new Texture2D(2,2);ImageConversion.LoadImage(readable,File.ReadAllBytes(AssetDatabase.GetAssetPath(texture)));
        var collider=visual.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=filter.sharedMesh;
        var bounds=renderer.bounds;var candidates=new List<Vector3>();var normals=new List<Vector3>();int hits=0;
        try
        {
            Physics.SyncTransforms();
            // Inspect real textured geometry in the lower central front area; exclude the hopper.
            for(int y=0;y<=28;y++)for(int x=0;x<=30;x++)
            {
                var start=new Vector3(bounds.center.x+((float)x/30-.5f)*bounds.size.x*.38f,bounds.min.y+bounds.size.y*(.025f+y/28f*.48f),bounds.min.z-.5f);
                RaycastHit hit;if(!collider.Raycast(new Ray(start,Vector3.forward),out hit,bounds.size.z+1))continue;
                hits++;
                var color=readable.GetPixelBilinear(hit.textureCoord.x,hit.textureCoord.y);
                if(color.r>.55f && color.g>.25f && color.b<color.g*.70f && color.r>color.g*1.04f && Vector3.Dot(hit.normal,Vector3.back)>.20f)
                {candidates.Add(machine.InverseTransformPoint(hit.point));normals.Add(machine.InverseTransformDirection(hit.normal));}
            }
            if(candidates.Count<2)throw new InvalidOperationException("Cannot identify the existing orange control. Mesh hits: "+hits+", orange samples: "+candidates.Count);
            normal=normals.Aggregate(Vector3.zero,(a,b)=>a+b).normalized;
            var point=candidates.Aggregate(Vector3.zero,(a,b)=>a+b)/candidates.Count;
            File.WriteAllText("Documentation/Room05/Control-Geometry.json",Newtonsoft.Json.JsonConvert.SerializeObject(new {orangeSurfaceSamples=candidates.Count,position=point.ToString("F5"),normal=normal.ToString("F5")},Newtonsoft.Json.Formatting.Indented));
            return point;
        }
        finally{UnityEngine.Object.DestroyImmediate(collider);UnityEngine.Object.DestroyImmediate(readable);}
    }
    static void Snapshot(LabRoom room)
    {
        File.Copy(room.gameObject.scene.path,"Temp/Room05-Before.unity",true);var ids=new HashSet<string>();
        foreach(var go in UnityEngine.Object.FindObjectsOfType<GameObject>(true).Where(g=>g.scene==room.gameObject.scene && !g.transform.IsChildOf(room.transform)))
        {
            ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(go).targetObjectId.ToString());foreach(var component in go.GetComponents<Component>())if(component)ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(component).targetObjectId.ToString());
            var handle=PrefabUtility.GetPrefabInstanceHandle(go);if(handle)ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(handle).targetObjectId.ToString());
        }
        File.WriteAllText("Documentation/Room05/Protected-Scene-Ids.json",Newtonsoft.Json.JsonConvert.SerializeObject(ids));
    }
    [MenuItem("NeuroForge/Room 05/Integrate existing Data Split room once")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode first");
        var scene=EditorSceneManager.GetActiveScene();if(scene.path!="Assets/_NeuroForge/Scenes/NeuroForge_Main.unity" || scene.isDirty)throw new InvalidOperationException("Save Main before integrating Room 05");
        var room=UnityEngine.Object.FindObjectsOfType<LabRoom>().Single(r=>r.stage==5);
        if(room.GetComponentInChildren<DataSplitExperience>(true))throw new InvalidOperationException("Room 05 is already integrated. Preserve its authored changes; do not rerun.");
        Directory.CreateDirectory("Documentation/Room05");Snapshot(room);
        var station=room.transform.Find("Station");var machine=station.Find("SortingMachine");var train=station.Find("TRAIN 70%");var test=station.Find("TEST 30%");
        if(!machine || !train || !test)throw new InvalidOperationException("Preserved sorter and both boxes are required");
        Vector3 normal;var surface=FindOrangeControl(machine,out normal);
        var cleaning=UnityEngine.Object.FindObjectOfType<CleaningExperience>();
        var root=Empty(room.transform,"Data Split Experience",Vector3.zero);var e=root.gameObject.AddComponent<DataSplitExperience>();e.state=UnityEngine.Object.FindObjectOfType<AdventureDatasetState>();e.trainingDoor=UnityEngine.Object.FindObjectsOfType<LabDoor>().Single(d=>d.name.StartsWith("Door 05"));e.safety=UnityEngine.Object.FindObjectOfType<PlayerSafety>();e.head=e.safety.GetComponent<Unity.XR.CoreUtils.XROrigin>().Camera.transform;
        e.rowTray=cleaning.rowTray;e.rounded=cleaning.rounded;e.cubeMaterial=cleaning.cubeMaterial;e.rowInteraction=JsonUtility.FromJson<CleaningRowSettings>(JsonUtility.ToJson(cleaning.rowInteraction));
        e.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");e.fontPreset=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat");
        e.frame=UnityEngine.Object.Instantiate(cleaning.frame.gameObject,root).transform;e.frame.name="Data Tray - reused Cleaning layout";e.frame.localPosition=new Vector3(-2.42f,0,-1.65f);e.frame.localRotation=Quaternion.Euler(0,-90,0);e.frame.localScale=Vector3.one;
        var support=Empty(e.frame,"Tray safety support",new Vector3(0,1.1f,.25f));support.gameObject.layer=8;var supportBox=support.gameObject.AddComponent<BoxCollider>();supportBox.size=new Vector3(1.38f,2.2f,.12f);
        foreach(var label in e.frame.GetComponentsInChildren<TMP_Text>(true)){label.font=e.font;label.fontSharedMaterial=e.fontPreset;}
        e.trainSlots=Empty(train,"Assigned row slots",Vector3.zero);e.testSlots=Empty(test,"Assigned row slots",Vector3.zero);
        Hide(train,"Bin name");Hide(test,"Bin name");Hide(train,"Future collection trigger");Hide(test,"Future collection trigger");
        e.trainCounter=Panel(e,train,"Dynamic Train counter","TRAIN SET - 70% target\nFinish EDA first",new Vector3(0,.32f,-.45f),new Vector2(.77f,.24f),C("#156D72"),.040f);
        e.testCounter=Panel(e,test,"Dynamic Test counter","TEST SET - 30% target\nFinish EDA first",new Vector3(0,.32f,-.45f),new Vector2(.77f,.24f),C("#402466"),.040f);
        e.zones=new[]{Zone(e,train,SplitDestination.Train,new Vector3(0,.70f,0),new Vector3(.98f,.90f,.98f),new Vector3(0,1.12f,0)),Zone(e,test,SplitDestination.Test,new Vector3(0,.70f,0),new Vector3(.98f,.90f,.98f),new Vector3(0,1.12f,0)),Zone(e,e.frame,SplitDestination.Tray,new Vector3(0,1.25f,-.05f),new Vector3(1.50f,1.65f,.60f),new Vector3(0,1.25f,-.30f))};
        foreach(var zone in e.zones.Where(z=>z.destination!=SplitDestination.Tray))
        {
            var glow=GameObject.CreatePrimitive(PrimitiveType.Cube);glow.name="Compatible row highlight";glow.transform.SetParent(zone.transform,false);glow.transform.localPosition=new Vector3(0,-.06f,0);glow.transform.localScale=new Vector3(.68f,.012f,.68f);UnityEngine.Object.DestroyImmediate(glow.GetComponent<Collider>());zone.compatibleGlow=glow.GetComponent<Renderer>();zone.compatibleGlow.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/_NeuroForge/Materials/EDA/Selected.mat");zone.compatibleGlow.enabled=false;
        }
        e.status=Panel(e,root,"Split status","Finish EDA first",new Vector3(0,.16f,1.28f),new Vector2(1.55f,.16f),C("#156D72"),.032f);
        Graphic(root,"Data-Split.png",new Vector3(3.11f,1.95f,-.30f),90,3.3f);
        Graphic(machine,"Badge-Data-Splitter-of-machine.png",new Vector3(0,1.47f,-.12f),0,1.65f);
        var button=new GameObject("Invisible original orange control zone",typeof(RectTransform),typeof(Canvas),typeof(Image),typeof(Button),typeof(TrackedDeviceGraphicRaycaster),typeof(DataSplitControl));button.transform.SetParent(machine,false);
        // Match the visible orange control in X/Y. Stay just in front of the existing solid safety envelope.
        var point=surface+normal*.012f;var envelope=machine.GetComponent<BoxCollider>();point.z=Mathf.Min(point.z,envelope.center.z-envelope.size.z*.5f-.012f-Mathf.Abs(normal.y)*.055f);
        button.transform.localPosition=point;button.transform.localRotation=Quaternion.LookRotation(-normal,Vector3.up);button.transform.localScale=Vector3.one*.001f;button.GetComponent<RectTransform>().sizeDelta=new Vector2(200,110);button.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
        var image=button.GetComponent<Image>();image.color=Color.clear;image.raycastTarget=true;var ui=button.GetComponent<Button>();ui.transition=Selectable.Transition.None;ui.targetGraphic=image;var colors=ui.colors;colors.normalColor=colors.highlightedColor=colors.pressedColor=colors.selectedColor=colors.disabledColor=Color.clear;ui.colors=colors;
        var caster=button.GetComponent<TrackedDeviceGraphicRaycaster>();caster.checkFor3DOcclusion=true;caster.blockingMask=1<<8;button.GetComponent<DataSplitControl>().experience=e;
        foreach(var name in new[]{"Future button - START SPLIT","Dataset insertion tray","Split prompt","Training count location","Testing count location","Data block A","Data block B"})Hide(station,name);
        // Retire demo record blocks regardless of authored display names; never touch other rooms.
        foreach(var demo in station.GetComponentsInChildren<DataBlockLabel>(true))demo.gameObject.SetActive(false);
        string machinePath=AnimationUtility.CalculateTransformPath(machine,room.transform);
        EditorUtility.SetDirty(e);EditorSceneManager.MarkSceneDirty(scene);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
        EditorSceneManager.OpenScene(scene.path);
        var saved=UnityEngine.Object.FindObjectOfType<DataSplitExperience>();
        if(!saved || !saved.state || !saved.trainingDoor || !saved.rowTray || saved.zones.Length!=3 || saved.transform.parent.GetComponentsInChildren<RawImage>().Count(i=>i.name=="Data-Split.png" || i.name=="Badge-Data-Splitter-of-machine.png")!=2)throw new InvalidOperationException("Saved Room 05 references are incomplete");
        File.WriteAllText("Documentation/Room05/Integration-Receipt.json",Newtonsoft.Json.JsonConvert.SerializeObject(new {scene=saved.gameObject.scene.path,savedAndReopened=true,playMode=EditorApplication.isPlaying,dirty=EditorSceneManager.GetActiveScene().isDirty,sourceTray=AssetDatabase.GetAssetPath(saved.rowTray),machine=machinePath,trainCapacity="N - ceil(0.30*N)",testCapacity="ceil(0.30*N)",manualFinalTests="Reserved for user; no Play Mode tests run"},Newtonsoft.Json.Formatting.Indented));
        if(File.Exists("Documentation/Room05/Authoring-Error.txt"))File.Delete("Documentation/Room05/Authoring-Error.txt");
    }
    [MenuItem("NeuroForge/Room 05/Export my manual split result")]
    public static void ExportManualResult()
    {
        if(!EditorApplication.isPlaying)throw new InvalidOperationException("Run your manual session before exporting its result.");
        var e=UnityEngine.Object.FindObjectOfType<DataSplitExperience>();if(!e || !e.Ready)throw new InvalidOperationException("Complete Cleaning and EDA first.");
        Directory.CreateDirectory("Documentation/Room05");
        string path="Documentation/Room05/Manual-Result-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".json";
        File.WriteAllText(path,Newtonsoft.Json.JsonConvert.SerializeObject(new {cleaned=e.state.CleanedRows,train=e.assignment.Rows(SplitDestination.Train),test=e.assignment.Rows(SplitDestination.Test),tray=e.assignment.Rows(SplitDestination.Tray),trainCapacity=e.assignment.TrainCapacity,testCapacity=e.assignment.TestCapacity,valid=e.assignment.Valid,published=e.state.SplitComplete,trainingDoorLocked=e.trainingDoor.IsLocked},Newtonsoft.Json.Formatting.Indented));
        Debug.Log("Manual split result exported: "+path);
    }
    [MenuItem("NeuroForge/Room 05/Use supplied Split Data button")]
    public static void UseSplitButton()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play before editing the button.");
        var e=UnityEngine.Object.FindObjectOfType<DataSplitExperience>();
        if(!e || e.gameObject.scene.path!="Assets/_NeuroForge/Scenes/NeuroForge_Main.unity")throw new InvalidOperationException("Open the integrated Main scene.");
        const string path="Assets/_NeuroForge/UI/Split-Data-Button.png";
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);if(!importer)throw new InvalidOperationException("Missing supplied Split Data button.");
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.npotScale=TextureImporterNPOTScale.None;importer.sRGBTexture=true;importer.alphaIsTransparency=true;importer.mipmapEnabled=true;importer.SaveAndReimport();
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(!sprite)throw new InvalidOperationException("The supplied button sprite did not import.");
        var control=e.transform.parent.GetComponentsInChildren<DataSplitControl>(true).Single();var root=control.transform;
        Undo.RegisterFullObjectHierarchyUndo(root.gameObject,"Use supplied Split Data button");root.name="Split Data button";
        var image=root.GetComponent<Image>();image.sprite=sprite;image.type=Image.Type.Simple;image.preserveAspect=true;image.material=null;image.color=Color.white;image.raycastTarget=true;
        var rect=root.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(720,720*sprite.rect.height/sprite.rect.width);rect.localScale=Vector3.one*.001f;
        var envelope=root.parent.GetComponent<BoxCollider>();root.localPosition=new Vector3(0,.24f,envelope.center.z-envelope.size.z*.5f-.025f);root.localRotation=Quaternion.identity;
        var button=root.GetComponent<Button>();button.targetGraphic=image;button.transition=Selectable.Transition.None;
        EditorUtility.SetDirty(control);EditorUtility.SetDirty(image);EditorUtility.SetDirty(rect);EditorUtility.SetDirty(button);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);EditorSceneManager.OpenScene(e.gameObject.scene.path);
        var saved=UnityEngine.Object.FindObjectOfType<DataSplitExperience>();var savedControl=saved.transform.parent.GetComponentsInChildren<DataSplitControl>(true).Single();var savedImage=savedControl.GetComponent<Image>();
        File.WriteAllText("Documentation/Room05/Button-Update.json",Newtonsoft.Json.JsonConvert.SerializeObject(new {source=AssetDatabase.GetAssetPath(savedImage.sprite),visible=savedImage.color==Color.white,aspectPreserved=savedImage.preserveAspect && Mathf.Abs(savedImage.rectTransform.rect.width/savedImage.rectTransform.rect.height-savedImage.sprite.rect.width/savedImage.sprite.rect.height)<.001f,clickAreaIsTheVisibleImage=savedControl.GetComponent<Button>().targetGraphic==savedImage && savedImage.raycastTarget,sameSplitExperience=savedControl.experience==saved,savedOutsidePlay=!EditorApplication.isPlaying && !saved.gameObject.scene.isDirty,finalInteractionTests="Left to user as requested"},Newtonsoft.Json.Formatting.Indented));
    }
    public static void InspectSaved()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Editor inspection only; final Play tests belong to the user.");
        var e=UnityEngine.Object.FindObjectOfType<DataSplitExperience>();
        var room=e.transform.parent;var machine=room.Find("Station/SortingMachine");var zone=room.GetComponentsInChildren<DataSplitControl>(true).Single().transform;
        var devices=UnityEngine.InputSystem.InputSystem.devices;
        var receipt=new {
            scene=e.gameObject.scene.path,savedOutsidePlay=!e.gameObject.scene.isDirty && !EditorApplication.isPlaying,
            referencesAssigned=e.state && e.trainingDoor && e.safety && e.head && e.frame && e.rowTray && e.trainSlots && e.testSlots && e.trainCounter && e.testCounter && e.status && e.font && e.fontPreset && e.zones.Length==3 && e.zones.All(z=>z && z.entrance),
            originalTray=AssetDatabase.GetAssetPath(e.rowTray),font=AssetDatabase.GetAssetPath(e.font),fontPreset=AssetDatabase.GetAssetPath(e.fontPreset),trainingDoorStartsLocked=e.trainingDoor.startsLocked,
            controlPosition=zone.localPosition.ToString("F5"),controlSize=zone.GetComponent<RectTransform>().sizeDelta.ToString("F2"),invisibleControl=zone.GetComponent<Image>().color.a==0 && zone.GetComponent<Button>().transition==Selectable.Transition.None,
            artwork=room.GetComponentsInChildren<RawImage>(true).Where(i=>i.name=="Data-Split.png" || i.name=="Badge-Data-Splitter-of-machine.png").Select(i=>new {i.name,source=AssetDatabase.GetAssetPath(i.texture),aspectPreserved=Mathf.Abs(i.rectTransform.rect.width/i.rectTransform.rect.height-(float)i.texture.width/i.texture.height)<.001f,whiteTint=i.color==Color.white,shader=i.material.shader.name}).ToArray(),
            missingScripts=UnityEngine.Object.FindObjectsOfType<GameObject>(true).Sum(g=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g)),
            nativeKeyboardEnabled=devices.Any(d=>d.native && d is UnityEngine.InputSystem.Keyboard && d.enabled),nativeMouseEnabled=devices.Any(d=>d.native && d is UnityEngine.InputSystem.Mouse && d.enabled),validationDevices=devices.Count(d=>ValidationInputRecovery.IsValidationDevice(d)),
            finalInteractionTests="Not run, as requested. User will test both 9-row and 10-row cases."
        };
        File.WriteAllText("Documentation/Room05/Editor-Checks.json",Newtonsoft.Json.JsonConvert.SerializeObject(receipt,Newtonsoft.Json.Formatting.Indented));
        Phase02Builder.Capture("Room05-Integration-Overview",room.TransformPoint(new Vector3(0,1.8f,-2.9f)),room.TransformPoint(new Vector3(0,1.15f,1.2f)));
        Phase02Builder.Capture("Room05-Supplied-Illustration",room.TransformPoint(new Vector3(.9f,1.95f,-.3f)),room.TransformPoint(new Vector3(3.11f,1.95f,-.3f)));
        Directory.CreateDirectory("Documentation/Room05/Screenshots");
        foreach(string name in new[]{"Room05-Integration-Overview","Room05-Supplied-Illustration"})
        {string target="Documentation/Room05/Screenshots/"+name+".png";if(File.Exists(target))File.Delete(target);File.Move("Documentation/Phase02/Screenshots/"+name+".png",target);}
    }
}
