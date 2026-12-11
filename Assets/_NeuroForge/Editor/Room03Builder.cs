using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;
using TMPro;
using NeuroForge.Laboratory;
using NeuroForge.XR;

public static class Room03Builder
{
    const string Materials="Assets/_NeuroForge/Materials/Room03";
    const string Prefabs="Assets/_NeuroForge/Prefabs/Laboratory/";
    static Sprite rounded;
    static Material mint,coral,cream,teal,yellow;
    static Material badgeMaterial;
    static Color C(string hex){ColorUtility.TryParseHtmlString(hex,out var c);return c;}
    static Transform Empty(Transform parent,string name,Vector3 local)
    {var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=local;return go.transform;}
    static Material Paint(string name,string hex)
    {
        var path=Materials+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}m.color=C(hex);m.SetFloat("_Smoothness",.15f);return m;
    }
    static TMP_Text Panel(Transform parent,string name,string text,Vector3 point,Vector2 size,float font=.045f,string hex="#FFF5E4")=>CleaningUI.Panel(parent,name,text,point,size,rounded,C(hex),font);
    static void Collider(Transform parent,string name,Vector3 point,Vector3 size)
    {var t=Empty(parent,name,point);t.gameObject.layer=8;var c=t.gameObject.AddComponent<BoxCollider>();c.size=size;}
    static void SolidModel(GameObject model)
    {
        var bounds=new Bounds();bool first=true;
        foreach(var renderer in model.GetComponentsInChildren<Renderer>(true))
        {
            var b=renderer.bounds;for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2)
            {var p=model.transform.InverseTransformPoint(b.center+Vector3.Scale(b.extents,new Vector3(x,y,z)));if(first){bounds=new Bounds(p,Vector3.zero);first=false;}else bounds.Encapsulate(p);}
        }
        var collider=model.GetComponent<BoxCollider>();if(!collider)collider=model.AddComponent<BoxCollider>();collider.center=bounds.center;collider.size=bounds.size;model.layer=8;
    }
    static GameObject Model(Transform parent,string name,Vector3 point)
    {var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+name+".prefab"),parent);g.transform.localPosition=point;return g;}
    static void Table(Transform parent)
    {
        var g=Model(parent,"Room02Table",Vector3.zero);var b=Phase02Assets.Bounds(g);g.transform.localScale=Vector3.Scale(g.transform.localScale,new Vector3(2.30f/b.size.x,.72f/b.size.y,.82f/b.size.z));
        Collider(g.transform.parent,"Table solid top",new Vector3(0,.68f,0),new Vector3(2.30f,.08f,.82f));
        foreach(float x in new[]{-.95f,.95f})foreach(float z in new[]{-.29f,.29f})Collider(parent,"Table leg",new Vector3(x,.32f,z),new Vector3(.12f,.64f,.12f));
    }
    static void Badge(Transform parent,string file,Vector3 point,float width)
    {
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_NeuroForge/UI/"+file);
        if(!texture)throw new InvalidOperationException("Missing badge "+file);
        var go=new GameObject(file,typeof(RectTransform),typeof(Canvas),typeof(RawImage));go.transform.SetParent(parent,false);go.transform.localPosition=point;go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
        var image=go.GetComponent<RawImage>();image.texture=texture;image.material=badgeMaterial;image.raycastTarget=false;var rect=image.rectTransform;rect.sizeDelta=new Vector2(width*1000,width*1000*texture.height/texture.width);rect.localScale=Vector3.one*.001f;
    }
    static GameObject MachinePrefab(string name,string visual,bool recycle,bool format=false)
    {
        string path=Prefabs+name+".prefab";var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(existing)return existing;
        var root=new GameObject(name);var model=Model(root.transform,visual,Vector3.zero);model.name="Preserved visual child";model.transform.localRotation=Quaternion.Euler(0,180,0);
        if(recycle)
        {
            Collider(root.transform,"Bottom",new Vector3(0,.025f,0),new Vector3(.61f,.05f,.47f));
            foreach(float sign in new[]{-1f,1f}){Collider(root.transform,"Side",new Vector3(sign*.30f,.16f,0),new Vector3(.035f,.27f,.48f));Collider(root.transform,"Front back",new Vector3(0,.16f,sign*.23f),new Vector3(.61f,.27f,.035f));}
        }
        else
        {
            float height=format?.43f:.50f;Collider(root.transform,"Back",new Vector3(0,height*.5f,.13f),new Vector3(.62f,height,.07f));
            Collider(root.transform,"Base",new Vector3(0,.025f,0),new Vector3(.63f,.05f,.33f));
            foreach(float x in new[]{-.30f,.30f})Collider(root.transform,"Side",new Vector3(x,height*.5f,0),new Vector3(.035f,height,.33f));
        }
        var socket=CleaningExperience.MakeSocket(root.transform,recycle?"RowInsertionZone":"InputSocket",recycle?new Vector3(0,.34f,0):new Vector3(format?-.17f:0,format?.20f:.18f,-.20f),null,recycle?CleaningOperation.Duplicate:format?CleaningOperation.Format:CleaningOperation.Missing,recycle?.85f:.19f);
        var glow=Phase02Builder.Shape(socket.transform,"Compatible socket glow",PrimitiveType.Sphere,Vector3.zero,new Vector3(recycle?.34f:.15f,.018f,recycle?.26f:.15f),yellow);socket.compatibleGlow=glow.GetComponent<Renderer>();socket.compatibleGlow.enabled=false;
        Empty(root.transform,"OutputSpawnPoint",new Vector3(format?.17f:0,.14f,-.24f));Empty(root.transform,"OutputZone",new Vector3(format?.17f:0,.08f,-.24f));Empty(root.transform,"GrabAttachPoint",Vector3.zero);
        Empty(root.transform,"InstructionPanelAnchor",new Vector3(0,.62f,0));Empty(root.transform,"FeedbackAnchor",new Vector3(0,.55f,0));
        var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);UnityEngine.Object.DestroyImmediate(root);return prefab;
    }
    static GameObject Machine(Transform parent,string name,GameObject prefab,Vector3 local,CleaningExperience e,CleaningOperation op,float scale=1)
    {var g=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);g.name=name;g.transform.localPosition=local;g.transform.localScale*=scale;var s=g.GetComponentInChildren<CleaningSocket>();s.experience=e;s.operation=op;return g;}
    static void Control(Transform parent,string name,int action,Vector3 local,CleaningExperience e,string visual)
    {
        var model=Model(parent,visual,local);model.name=name+" supplied button visual";
        var label=Panel(parent,name,name,local+new Vector3(0,.07f,-.14f),new Vector2(action==2?.48f:.28f,.12f),.032f,"#FFE188");
        var canvas=label.transform.parent.gameObject;canvas.GetComponent<Image>().raycastTarget=true;canvas.AddComponent<TrackedDeviceGraphicRaycaster>().blockingMask=1<<8;canvas.GetComponent<TrackedDeviceGraphicRaycaster>().checkFor3DOcclusion=true;
        canvas.AddComponent<Button>().targetGraphic=canvas.GetComponent<Image>();var control=canvas.AddComponent<CleaningControl>();control.experience=e;control.action=action;
        var zone=Empty(model.transform,"ButtonInteractionZone",Vector3.zero);zone.position=model.transform.position+parent.up*.08f;zone.localScale=new Vector3(1/model.transform.lossyScale.x,1/model.transform.lossyScale.y,1/model.transform.lossyScale.z);
        var shape=zone.gameObject.AddComponent<BoxCollider>();shape.size=new Vector3(.20f,.09f,.17f);shape.isTrigger=true;var touch=zone.gameObject.AddComponent<XRSimpleInteractable>();touch.colliders.Clear();touch.colliders.Add(shape);var physical=zone.gameObject.AddComponent<CleaningControl>();physical.experience=e;physical.action=action;
        zone.gameObject.AddComponent<ObstructionFilter>().safety=e.safety;
    }
    [MenuItem("NeuroForge/Room 03/Build cleaning room once")]
    public static void Build()
    {
        if(EditorApplication.isPlaying || UnityEngine.Object.FindObjectOfType<CleaningExperience>())throw new InvalidOperationException("Do not rebuild authored Room 03. Open saved Main outside Play Mode.");
        Directory.CreateDirectory(Materials);AssetDatabase.Refresh();
        rounded=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ThirdParty/XRI/Starter Assets/DemoSceneAssets/Sprites/Round Radius 4.png");if(!rounded)throw new Exception("Rounded sprite missing");
        mint=Paint("Mint","#D5F2E3");coral=Paint("Coral","#EF967C");cream=Paint("Cream","#FFF5E4");teal=Paint("Teal","#216D65");yellow=Paint("YourTurn","#FFE188");
        PrepareBadgeMaterial();
        var room=UnityEngine.Object.FindObjectsOfType<LabRoom>().Single(r=>r.stage==3);
        foreach(var name in new[]{"Station","Room title","Color identity rail","Floor room number","PlantTall"}){var child=room.transform.Find(name);if(child)child.gameObject.SetActive(false);}
        var root=Empty(room.transform,"Data Cleaning Experience",Vector3.zero);var e=root.gameObject.AddComponent<CleaningExperience>();e.room=room.transform;e.state=UnityEngine.Object.FindObjectOfType<AdventureDatasetState>();e.safety=UnityEngine.Object.FindObjectOfType<PlayerSafety>();e.head=Camera.main.transform;e.edaDoor=UnityEngine.Object.FindObjectsOfType<LabDoor>().OrderBy(d=>d.name).ElementAt(2);e.rounded=rounded;e.cubeMaterial=mint;e.activeMaterial=yellow;e.quietMaterial=teal;
        e.rowTray=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"Room03TrayVisual.prefab");
        room.transform.Find("Floor").GetComponent<Renderer>().sharedMaterial=cream;room.transform.Find("Ceiling").GetComponent<Renderer>().sharedMaterial=cream;
        foreach(Transform t in room.transform)if(t.name=="Rounded corner column")t.GetComponent<Renderer>().sharedMaterial=coral;
        foreach(float z in new[]{-3.195f,3.195f})Phase02Builder.Shape(root,"Mint interior skin",PrimitiveType.Cube,new Vector3(0,1.4f,z),new Vector3(6.35f,2.8f,.012f),mint);
        foreach(float x in new[]{-3.195f,3.195f}){foreach(float z in new[]{-2.18f,2.18f})Phase02Builder.Shape(root,"Mint door-side skin",PrimitiveType.Cube,new Vector3(x,1.4f,z),new Vector3(.012f,2.8f,2.03f),mint);Phase02Builder.Shape(root,"Mint door crown skin",PrimitiveType.Cube,new Vector3(x,2.6f,0),new Vector3(.012f,.4f,2.35f),mint);}
        Badge(root,"Badge 03 Nettoyage des données.png",new Vector3(0,2.5f,3.12f),1.4f);
        e.progress=Panel(root,"Progress","Complete DATA IMPORT first.",new Vector3(0,2.32f,.65f),new Vector2(1.6f,.22f),.042f,"#D5F2E3");
        Panel(root,"Practice label","PRACTICE COPY\nThese problems are simulated. Your imported data is safe.",new Vector3(0,.27f,.45f),new Vector2(1.55f,.30f),.031f);
        e.frame=Empty(root,"Central practice DataFrame",new Vector3(0,0,.80f));
        Panel(e.frame,"DataFrame background","",new Vector3(0,1.25f,.18f),new Vector2(1.38f,1.95f),.04f,"#EF967C");
        Collider(root,"DataFrame safety support",new Vector3(0,1.10f,1.02f),new Vector3(1.38f,2.20f,.12f));
        e.instructions=new TMP_Text[4];e.codes=new TMP_Text[4];e.checks=new TMP_Text[4];e.stationLights=new Renderer[4];
        string[] badges={"missing_values.png","format_converter.png","remove_duplicates.png","handle_outliers.png"};
        Vector3[] locations={new Vector3(-1.7f,0,2.45f),new Vector3(1.7f,0,2.45f),new Vector3(1.7f,0,-2.45f),new Vector3(-1.7f,0,-2.45f)};
        var repair=MachinePrefab("Room03RepairStation","Room03MissingVisual",false);var format=MachinePrefab("Room03FormatStation","Room03FormatVisual",false,true);var recycler=MachinePrefab("Room03RowRecycler","Room03RecyclerVisual",true);
        for(int i=0;i<4;i++)
        {
            var station=Empty(root,"Workstation "+(i+1)+" — "+((CleaningOperation)i),locations[i]);if(i>=2)station.localRotation=Quaternion.Euler(0,180,0);Table(station);
            Badge(station,badges[i],new Vector3(0,2.40f,.67f),.70f);
            e.instructions[i]=Panel(station,"Short instruction","",new Vector3(0,1.75f,.64f),new Vector2(2.2f,.40f),.052f);
            e.codes[i]=Panel(station,"Python example",CleaningExperience.Python[i],new Vector3(0,1.35f,.63f),new Vector2(2.2f,.28f),.032f,"#D5F2E3");
            e.checks[i]=Panel(station,"Mission badge state","NEXT",new Vector3(.79f,2.22f,.61f),new Vector2(.55f,.16f),.040f,"#FFE188");
            e.stationLights[i]=Phase02Builder.Shape(station,"Active station light",PrimitiveType.Sphere,new Vector3(-.9f,1.15f,.25f),new Vector3(.10f,.10f,.10f),teal).GetComponent<Renderer>();
            if(i==0)
            {
                Machine(station,"Missing value repair",repair,new Vector3(-.55f,.73f,0),e,CleaningOperation.Missing);
                Machine(station,"Optional incomplete row recycler",recycler,new Vector3(.82f,.73f,.04f),e,CleaningOperation.Missing,.70f);
                Control(station,"MEAN",0,new Vector3(.02f,.73f,-.10f),e,"Room03MeanVisual");Control(station,"MEDIAN",1,new Vector3(.37f,.73f,-.10f),e,"Room03CommaVisual");
                Panel(station,"Optional drop row","OR: recycle incomplete row\ndf = df.dropna()",new Vector3(.72f,1.15f,.24f),new Vector2(.80f,.24f),.030f);
                Panel(station,"Repair slot label","REPAIR SLOT",new Vector3(-.55f,.81f,-.34f),new Vector2(.52f,.10f),.030f);
            }
            else if(i==1)
            {
                var converter=Machine(station,"Format converter",format,new Vector3(-.30f,.73f,0),e,CleaningOperation.Format);e.formatOutput=converter.transform.Find("OutputSpawnPoint");
                Control(station,"COMMA → DOT",2,new Vector3(.53f,.73f,0),e,"Room03CommaVisual");
                Panel(station,"Input label","INPUT",new Vector3(-.47f,.78f,-.38f),new Vector2(.27f,.10f),.027f);Panel(station,"Output label","OUTPUT",new Vector3(-.13f,.78f,-.38f),new Vector2(.30f,.10f),.027f);
            }
            else{Machine(station,"Row recycler",recycler,new Vector3(0,.73f,0),e,(CleaningOperation)i);Panel(station,"Recycler label","DROP WHOLE ROW HERE",new Vector3(0,.86f,-.35f),new Vector2(.85f,.12f),.033f);}
        }
        var plant=Model(root,"Room02CozyPlant",new Vector3(2.95f,0,.95f));plant.transform.localScale*=.65f;
        var shelf=Model(root,"Room02Bookshelf",new Vector3(-2.95f,0,-1.55f));shelf.transform.localScale*=.5f;shelf.transform.localRotation=Quaternion.Euler(0,90,0);SolidModel(shelf);
        e.summary=Panel(root,"Cleaning success","",new Vector3(0,1.60f,-1.50f),new Vector2(2.0f,.80f),.043f,"#D5F2E3");e.summary.transform.parent.localRotation=Quaternion.Euler(0,180,0);e.summary.transform.parent.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(room.gameObject.scene);EditorSceneManager.SaveScene(room.gameObject.scene);AssetDatabase.SaveAssets();
        FitTrayAcceptance();FinishControls();FitOutputSocket();
    }
    public static void FitTrayAcceptance()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Use Edit Mode");
        var prefab=PrefabUtility.LoadPrefabContents(Prefabs+"Room03RowRecycler.prefab");
        prefab.GetComponentInChildren<CleaningSocket>().GetComponent<SphereCollider>().radius=.85f;PrefabUtility.SaveAsPrefabAsset(prefab,Prefabs+"Room03RowRecycler.prefab");PrefabUtility.UnloadPrefabContents(prefab);
        var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();
        foreach(var socket in e.GetComponentsInChildren<CleaningSocket>(true).Where(s=>s.name=="RowInsertionZone")){socket.GetComponent<SphereCollider>().radius=.85f;EditorUtility.SetDirty(socket.GetComponent<SphereCollider>());}
        foreach(var image in e.GetComponentsInChildren<Image>(true).Where(i=>i.sprite==e.rounded)){image.pixelsPerUnitMultiplier=.3f;EditorUtility.SetDirty(image);}
        EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);AssetDatabase.SaveAssets();
    }
    static void PrepareBadgeMaterial()
    {
        var path=Materials+"/ImportedBadge.mat";badgeMaterial=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!badgeMaterial){badgeMaterial=new Material(Shader.Find("NeuroForge/UI/Imported Badge"));AssetDatabase.CreateAsset(badgeMaterial,path);}
    }
    public static void PolishPanels()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Use Edit Mode");PrepareBadgeMaterial();var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();
        e.progress.transform.parent.localPosition=new Vector3(0,2.32f,.65f);
        foreach(var image in e.GetComponentsInChildren<RawImage>(true))
        {
            image.material=badgeMaterial;
            if(image.transform.parent.name.StartsWith("Workstation")){var t=image.rectTransform;t.sizeDelta=new Vector2(700,700*image.texture.height/image.texture.width);t.localPosition=new Vector3(0,2.40f,.67f);}
            EditorUtility.SetDirty(image);
        }
        for(int i=0;i<4;i++)
        {
            var t=e.instructions[i].transform.parent.GetComponent<RectTransform>();t.localPosition=new Vector3(0,1.75f,.64f);t.sizeDelta=new Vector2(2200,400);e.instructions[i].fontSize=52;
            t=e.codes[i].transform.parent.GetComponent<RectTransform>();t.localPosition=new Vector3(0,1.35f,.63f);t.sizeDelta=new Vector2(2200,280);e.codes[i].fontSize=32;
            EditorUtility.SetDirty(e.instructions[i]);EditorUtility.SetDirty(e.codes[i]);
        }
        EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);AssetDatabase.SaveAssets();
    }
    public static void FinishControls()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Use Edit Mode");var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();
        foreach(var canvasControl in e.GetComponentsInChildren<CleaningControl>(true).Where(c=>c.GetComponent<Button>()).ToArray())
        {
            string name=new[]{"MEAN","MEDIAN","COMMA → DOT"}[canvasControl.action];var station=canvasControl.transform.parent;
            if(!station.name.StartsWith("Workstation"))continue;var model=station.Find(name+" supplied button visual");
            var wrapper=Empty(station,name+" functional button",model.localPosition);model.SetParent(wrapper,true);canvasControl.transform.SetParent(wrapper,true);
            var controls=wrapper.GetComponentsInChildren<CleaningControl>(true);foreach(var c in controls)c.experience=null;
            PrefabUtility.SaveAsPrefabAsset(wrapper.gameObject,Prefabs+new[]{"Room03MeanButton","Room03MedianButton","Room03FormatButton"}[canvasControl.action]+".prefab");
            foreach(var c in controls){c.experience=e;EditorUtility.SetDirty(c);}
        }
        var oldMark=e.room.Find("Teleport pad marking");if(oldMark)oldMark.gameObject.SetActive(false);
        if(!e.transform.Find("Rounded safe teleport label"))
        {
            var label=CleaningUI.Panel(e.transform,"Rounded safe teleport label","SAFE PAD",new Vector3(1.9f,.06f,-1.7f),new Vector2(.65f,.17f),e.rounded,C("#D5F2E3"),.04f);
            label.transform.parent.localRotation=Quaternion.Euler(90,0,0);
        }
        EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);AssetDatabase.SaveAssets();
    }
    public static void FitOutputSocket()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Use Edit Mode");var path=Prefabs+"Room03FormatStation.prefab";var prefab=PrefabUtility.LoadPrefabContents(path);
        var zone=prefab.transform.Find("OutputZone");
        if(!zone.GetComponent<CleaningSocket>())
        {
            zone.localPosition=new Vector3(.17f,.14f,-.24f);zone.gameObject.layer=2;var trigger=zone.gameObject.AddComponent<SphereCollider>();trigger.radius=.16f;trigger.isTrigger=true;
            var socket=zone.gameObject.AddComponent<CleaningSocket>();socket.output=true;socket.operation=CleaningOperation.Return;socket.interactionLayers=1<<5;socket.showInteractableHoverMeshes=false;socket.snapPoint=Empty(zone,"OutputSnapPoint",Vector3.zero);socket.attachTransform=socket.snapPoint;
        }
        PrefabUtility.SaveAsPrefabAsset(prefab,path);PrefabUtility.UnloadPrefabContents(prefab);
        var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();foreach(var socket in e.GetComponentsInChildren<CleaningSocket>(true)){socket.experience=e;EditorUtility.SetDirty(socket);}
        EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);AssetDatabase.SaveAssets();
    }
    public static void FitShelfCollision()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Use Edit Mode");var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();var shelf=e.transform.Find("Room02Bookshelf").gameObject;SolidModel(shelf);
        EditorUtility.SetDirty(shelf);EditorUtility.SetDirty(shelf.GetComponent<BoxCollider>());EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);
    }
}
