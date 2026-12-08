using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;
using TMPro;
using NeuroForge.XR;
using NeuroForge.Laboratory;

public static partial class Phase02Builder
{
    static GameObject Model(Transform parent,string asset,Vector3 position,bool solid=true,float yaw=0)
    {
        var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Phase02Assets.Output+"/"+asset+".prefab"),parent);g.name=asset;g.transform.localPosition=position;g.transform.localRotation=Quaternion.Euler(0,yaw,0);
        if(solid)BoxAround(g,8);return g;
    }
    static BoxCollider BoxAround(GameObject g,int layer)
    {
        var bounds=Phase02Assets.Bounds(g);var box=g.AddComponent<BoxCollider>();box.center=g.transform.InverseTransformPoint(bounds.center);var scale=g.transform.lossyScale;box.size=new Vector3(bounds.size.x/Mathf.Abs(scale.x),bounds.size.y/Mathf.Abs(scale.y),bounds.size.z/Mathf.Abs(scale.z));g.layer=layer;return box;
    }
    static void Workbench(Transform parent,Vector3 center,float width=2.4f,float depth=1.4f)
    {
        Shape(parent,"Rounded worktop",PrimitiveType.Cube,center+Vector3.up*.86f,new Vector3(width,.14f,depth),white,true);
        foreach(var x in new[]{-.5f,.5f})foreach(var z in new[]{-.5f,.5f})Shape(parent,"Rounded table leg",PrimitiveType.Capsule,center+new Vector3(x*(width-.22f),.42f,z*(depth-.2f)),new Vector3(.12f,.42f,.12f),mint,true);
        Shape(parent,"Worktop edge",PrimitiveType.Cube,center+new Vector3(0,.84f,-depth*.5f-.012f),new Vector3(width,.07f,.04f),mint);
    }
    static void FutureButton(Transform parent,string label,Vector3 position,Material color)
    {
        var root=Empty(parent,"Future button - "+label,position);Shape(root.transform,"Control housing",PrimitiveType.Cube,Vector3.zero,new Vector3(.85f,.28f,.09f),white);
        Shape(root.transform,"Control face",PrimitiveType.Cube,new Vector3(0,0,-.055f),new Vector3(.8f,.23f,.035f),color);
        Text(root.transform,"Control label",label=="START ADVENTURE"?"START\nADVENTURE":label,new Vector3(0,0,-.08f),new Vector2(.76f,.23f),label=="START ADVENTURE"?.9f:1.0f);
    }
    static GameObject DataBlock(Transform parent,string label,Vector3 position,Material color)
    {
        var block=Shape(parent,"Data block - "+label,PrimitiveType.Cube,position,Vector3.one*.19f,color);block.layer=10;block.AddComponent<BoxCollider>();var rb=block.AddComponent<Rigidbody>();rb.mass=.15f;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
        var grab=block.AddComponent<XRGrabInteractable>();grab.movementType=XRBaseInteractable.MovementType.VelocityTracking;block.AddComponent<ObstructionFilter>().safety=safety;
        var labelText=Text(block.transform,"Value",label,new Vector3(0,0,-.51f),new Vector2(.92f,.9f),4f);var data=block.AddComponent<DataBlockLabel>();data.value=label;data.label=labelText;return block;
    }
    static void OpenBin(Transform parent,string name,Vector3 point,Material color,bool showVisual=true)
    {
        var bin=Empty(parent,name,point);float size=.85f,height=.58f;
        Shape(bin.transform,"Bin bottom",PrimitiveType.Cube,new Vector3(0,.04f,0),new Vector3(size,.08f,size),color,true);
        foreach(var x in new[]{-1,1})Shape(bin.transform,"Bin side",PrimitiveType.Cube,new Vector3(x*(size*.5f-.04f),height*.5f,0),new Vector3(.08f,height,size),color,true);
        foreach(var z in new[]{-1,1})Shape(bin.transform,"Bin side",PrimitiveType.Cube,new Vector3(0,height*.5f,z*(size*.5f-.04f)),new Vector3(size-.16f,height,.08f),color,true);
        var volume=Empty(bin.transform,"Future collection trigger",new Vector3(0,.3f,0));var trigger=volume.AddComponent<BoxCollider>();trigger.size=new Vector3(.65f,.4f,.65f);trigger.isTrigger=true;
        Text(bin.transform,"Bin name",name,new Vector3(0,.34f,-.45f),new Vector2(.8f,.45f),1.25f);
    }
    [MenuItem("NeuroForge/Phase 02/2 Furnish validated blockout")]
    public static void Decorate()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode first.");Palette();safety=UnityEngine.Object.FindObjectOfType<PlayerSafety>();
        var rooms=UnityEngine.Object.FindObjectsOfType<LabRoom>().OrderBy(r=>r.stage).ToArray();if(rooms.Length!=7)throw new InvalidOperationException("Build and validate the blockout first.");
        if(rooms.Any(r=>r.transform.Find("Station")))throw new InvalidOperationException("Stations already exist; preserve manual work and edit existing objects.");
        RenderSettings.ambientLight=new Color(.58f,.63f,.61f);UnityEngine.Object.FindObjectOfType<Light>().intensity=.85f;
        var glow=Material("SoftLight","#F5F3ED");glow.EnableKeyword("_EMISSION");glow.SetColor("_EmissionColor",Color.white*.5f);
        for(int i=0;i<rooms.Length;i++)
        {
            var room=rooms[i];var station=Empty(room.transform,"Station",Vector3.zero).transform;
            var ceiling=Material("CeilingWarm","#F5F3ED");ceiling.EnableKeyword("_EMISSION");ceiling.SetColor("_EmissionColor",new Color(.18f,.17f,.15f));
            Shape(room.transform,"Ceiling",PrimitiveType.Cube,new Vector3(0,3.02f,0),new Vector3(Cell,.14f,Cell),ceiling,true);
            foreach(var x in new[]{-1.5f,1.5f})Shape(room.transform,"Ceiling light strip",PrimitiveType.Cube,new Vector3(x,2.93f,.6f),new Vector3(.8f,.035f,.25f),glow);
            Model(room.transform,i%2==0?"PlantTall":"PlantSmall",new Vector3(-2.7f,0,-2.65f),true);
            var audio=Empty(station,"Future audio and guidance anchor",new Vector3(0,1.5f,1.3f));
            switch(i)
            {
                case 0:Welcome(station);break;
                case 1:Import(station);break;
                case 2:Cleaning(station);break;
                case 3:EDA(station);break;
                case 4:Split(station);break;
                case 5:Training(station);break;
                case 6:Evaluation(station);break;
            }
            room.futureMissionLocation.position=station.TransformPoint(new Vector3(0,1.05f,1.25f));
            var pad=Shape(room.transform,"Optional teleport pad",PrimitiveType.Cylinder,new Vector3(1.9f,.015f,-1.7f),new Vector3(.65f,.015f,.65f),accents[i]);pad.AddComponent<BoxCollider>();
            var anchor=pad.AddComponent<SafeTeleportAnchor>();anchor.safety=safety;anchor.interactionLayers=1<<1;
            var landing=Empty(room.transform,"Teleport landing",new Vector3(1.9f,.035f,-1.7f)).transform;anchor.teleportAnchorTransform=landing;pad.AddComponent<ObstructionFilter>().safety=safety;
            Text(room.transform,"Teleport pad marking","T",new Vector3(1.9f,.05f,-1.7f),new Vector2(.4f,.4f),2.5f,Quaternion.Euler(90,0,0));
        }
        PreviewPanel(rooms[0].transform);
        // Tool-driven changes do not reliably mark scenes dirty. Persist explicitly.
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());AssetDatabase.SaveAssets();
    }
    static void Welcome(Transform station)
    {
        Model(station,"ReceptionDesk",new Vector3(.2f,0,1.9f));Model(station,"NOVA",new Vector3(-1.9f,0,1.15f),true,180);
        Text(station,"NeuroForge title","NEUROFORGE VR",new Vector3(.45f,2.25f,2.8f),new Vector2(4.6f,.45f),3.2f);
        Text(station,"Welcome invitation","BIG IDEAS. SMALL EXPERIMENTS.",new Vector3(.45f,1.85f,2.8f),new Vector2(4.2f,.25f),1.6f);
        var labels=new[]{"Welcome","Import","Clean","Explore","Split","Train","Evaluate"};
        for(int n=0;n<7;n++)
        {
            float x=-1.35f+n*.55f;Shape(station,"Adventure stage "+(n+1),PrimitiveType.Sphere,new Vector3(x,1.48f,2.95f),new Vector3(.36f,.36f,.07f),accents[n]);
            Text(station,"Stage number",(n+1).ToString(),new Vector3(x,1.48f,2.89f),new Vector2(.3f,.3f),2f);
            Text(station,"Stage name",labels[n],new Vector3(x,1.17f,2.89f),new Vector2(.53f,.25f),.95f);
        }
        FutureButton(station,"START ADVENTURE",new Vector3(.2f,1.13f,1.22f),yellow);
        Text(station,"NOVA name","NOVA",new Vector3(-1.9f,1.68f,1.1f),new Vector2(.9f,.25f),2.0f);
    }
    static void Import(Transform station)
    {
        Workbench(station,new Vector3(0,0,1.9f));Model(station,"DataReader",new Vector3(0,.93f,2.12f));
        Text(station,"Import instruction","GIVE THE LAB SOME DATA",new Vector3(0,1.65f,2.7f),new Vector2(4f,.3f),2.1f);
        var display=Text(station,"Data display","INSERT CARTRIDGE",new Vector3(0,1.4f,1.61f),new Vector2(1.6f,.27f),1.45f);
        Shape(station,"Reader slot rim",PrimitiveType.Cube,new Vector3(.35f,1.01f,1.64f),new Vector3(.36f,.08f,.07f),mint);
        Shape(station,"Reader slot",PrimitiveType.Cube,new Vector3(.35f,1.012f,1.59f),new Vector3(.3f,.05f,.035f),ink);
        Shape(station,"Cartridge tray",PrimitiveType.Cube,new Vector3(.35f,.96f,1.44f),new Vector3(.38f,.04f,.31f),mint,true);
        var socketObject=Empty(station,"Cartridge Socket",new Vector3(.35f,1.005f,1.45f));var trigger=socketObject.AddComponent<SphereCollider>();trigger.radius=.18f;trigger.isTrigger=true;var socket=socketObject.AddComponent<XRSocketInteractor>();socket.interactionLayers=1<<2;socket.attachTransform=socketObject.transform;socketObject.AddComponent<SocketDisplay>().display=display;
        var card=Model(station,"DataCartridge",new Vector3(-.65f,1.01f,1.5f),false);var box=BoxAround(card,10);box.size=new Vector3(box.size.x,Mathf.Max(box.size.y,.055f/card.transform.lossyScale.y),box.size.z);
        var rb=card.AddComponent<Rigidbody>();rb.mass=.12f;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;var grab=card.AddComponent<XRGrabInteractable>();grab.movementType=XRBaseInteractable.MovementType.VelocityTracking;grab.interactionLayers=1|(1<<2);card.AddComponent<ObstructionFilter>().safety=safety;
    }
    static void Cleaning(Transform station)
    {
        Model(station,"DataScanner",new Vector3(-1.2f,0,1.8f));Workbench(station,new Vector3(1.25f,0,1.8f),1.7f,1.3f);
        Text(station,"Cleaning instruction","KEEP THE USEFUL BITS",new Vector3(0,1.85f,2.85f),new Vector2(4.2f,.3f),2.1f);
        DataBlock(station,"NaN",new Vector3(.75f,1.07f,1.7f),orange);DataBlock(station,"7.2",new Vector3(1.2f,1.07f,1.7f),sky);DataBlock(station,"12",new Vector3(1.65f,1.07f,1.7f),violet);
        Shape(station,"Clean-data tray",PrimitiveType.Cube,new Vector3(1.25f,.95f,1.3f),new Vector3(.95f,.03f,.3f),mint);
        Text(station,"Clean tray label","CLEAN",new Vector3(1.25f,.84f,1.12f),new Vector2(.8f,.2f),1.2f);
        var recycler=Model(station,"Recycler",new Vector3(2.35f,0,-1.65f),false);var r=Phase02Assets.Bounds(recycler);float w=.58f,h=.68f;
        Shape(station,"Recycler bottom",PrimitiveType.Cube,new Vector3(2.35f,.06f,-1.65f),new Vector3(w,.12f,w),orange,true);
        foreach(var sign in new[]{-1,1}){Shape(station,"Recycler solid side",PrimitiveType.Cube,new Vector3(2.35f+sign*.31f,h*.5f,-1.65f),new Vector3(.07f,h,.68f),white,true);Shape(station,"Recycler solid side",PrimitiveType.Cube,new Vector3(2.35f,h*.5f,-1.65f+sign*.31f),new Vector3(.55f,h,.07f),white,true);}
        Text(station,"Recycler label","RECYCLE",new Vector3(2.35f,.48f,-2.03f),new Vector2(.65f,.25f),1.1f);
        Text(station,"Demo values label","PRACTICE DATA",new Vector3(1.2f,1.25f,2.58f),new Vector2(1.8f,.25f),1.2f);
    }
    static void EDA(Transform station)
    {
        station.localPosition=new Vector3(-1.55f,0,0);
        Model(station,"EDATable",new Vector3(0,.18f,1.8f));
        Text(station,"EDA prompt","LOOK FOR PATTERNS",new Vector3(-1.61f,1.7f,1.65f),new Vector2(2.4f,.3f),1.8f,Quaternion.Euler(0,-90,0));
        Text(station,"Placeholder legend","DEMO DATA",new Vector3(0,.65f,1.12f),new Vector2(1.5f,.25f),1.4f);
        var bars=Empty(station,"Editable Bar Chart",new Vector3(-.62f,.94f,1.55f));
        float[] heights={.2f,.35f,.48f,.28f};for(int i=0;i<4;i++)Shape(bars.transform,"Bar "+i,PrimitiveType.Cube,new Vector3((i-1.5f)*.16f,heights[i]*.5f,0),new Vector3(.1f,heights[i],.13f),i%2==0?mint:orange);
        Text(station,"Bars label","BARS",new Vector3(-.6f,.87f,1.12f),new Vector2(.7f,.2f),1.1f);
        var scatter=Empty(station,"Editable Scatter Plot",new Vector3(.62f,1.2f,1.9f));Shape(scatter.transform,"Plot backdrop",PrimitiveType.Cube,Vector3.zero,new Vector3(.95f,.65f,.035f),white);
        Shape(scatter.transform,"X axis",PrimitiveType.Cube,new Vector3(0,-.27f,-.03f),new Vector3(.85f,.014f,.01f),ink);Shape(scatter.transform,"Y axis",PrimitiveType.Cube,new Vector3(-.4f,0,-.03f),new Vector3(.014f,.55f,.01f),ink);
        for(int i=0;i<8;i++)Shape(scatter.transform,"Point "+i,PrimitiveType.Sphere,new Vector3(-.3f+i*.085f,-.18f+i*.044f+(i%2)*.07f,-.04f),Vector3.one*.06f,violet);
        Text(station,"Scatter label","SCATTER",new Vector3(.65f,.87f,1.12f),new Vector2(.9f,.2f),1.1f);
        Text(station,"Dataset statistics location","SAMPLES  --\nFEATURES  --",new Vector3(4.71f,1.6f,1.8f),new Vector2(1.6f,.65f),1.3f,Quaternion.Euler(0,90,0));
    }
    static void Split(Transform station)
    {
        Model(station,"SortingMachine",new Vector3(0,.2f,1.9f));Shape(station,"Sorter plinth",PrimitiveType.Cube,new Vector3(0,.1f,1.9f),new Vector3(1.95f,.2f,1.18f),white,true);
        Text(station,"Split prompt","ONE DATASET. TWO JOBS.",new Vector3(0,1.85f,2.9f),new Vector2(4f,.3f),2.1f);
        FutureButton(station,"START SPLIT",new Vector3(0,1.45f,1.21f),yellow);Shape(station,"Dataset insertion tray",PrimitiveType.Cube,new Vector3(0,.95f,1.04f),new Vector3(.6f,.04f,.4f),sky,true);
        foreach(var sign in new[]{-1,1})
        {
            var ramp=Shape(station,"Independent sorting ramp",PrimitiveType.Cube,new Vector3(sign*1.2f,.84f,1.65f),new Vector3(.36f,.06f,.9f),sign<0?mint:violet,true);ramp.transform.localRotation=Quaternion.Euler(-18,0,0);
        }
        OpenBin(station,"TRAIN 70%",new Vector3(-1.35f,0,1.05f),mint);OpenBin(station,"TEST 30%",new Vector3(1.35f,0,1.05f),violet);
        Text(station,"Training count location","COUNT --",new Vector3(-1.35f,.78f,.62f),new Vector2(1.3f,.25f),1.25f);Text(station,"Testing count location","COUNT --",new Vector3(1.35f,.78f,.62f),new Vector2(1.3f,.25f),1.25f);
        DataBlock(station,"A",new Vector3(-.22f,1.12f,1.03f),mint);DataBlock(station,"B",new Vector3(.22f,1.12f,1.03f),violet);
    }
    static void Training(Transform station)
    {
        Shape(station,"Brain chamber base",PrimitiveType.Cylinder,new Vector3(0,.34f,1.8f),new Vector3(1.25f,.34f,1.25f),white,true);
        Shape(station,"Lower chamber ring",PrimitiveType.Cylinder,new Vector3(0,.72f,1.8f),new Vector3(1.4f,.06f,1.4f),mint);
        Shape(station,"Upper chamber ring",PrimitiveType.Cylinder,new Vector3(0,1.65f,1.8f),new Vector3(1.4f,.05f,1.4f),violet);
        foreach(var x in new[]{-.64f,.64f})Shape(station,"Chamber rounded support",PrimitiveType.Capsule,new Vector3(x,1.18f,2.05f),new Vector3(.1f,.47f,.1f),white);
        Model(station,"Brain",new Vector3(0,.98f,1.8f),false);
        var safetyCollider=Empty(station,"Chamber safety volume",new Vector3(0,.85f,1.8f));safetyCollider.layer=8;var box=safetyCollider.AddComponent<BoxCollider>();box.size=new Vector3(1.4f,1.7f,1.4f);
        Text(station,"Learning model identity","LOGISTIC REGRESSION",new Vector3(0,1.95f,2.9f),new Vector2(3.8f,.3f),2.0f);
        Text(station,"Brain metaphor explanation","BRAIN = LEARNING METAPHOR",new Vector3(0,.48f,1.13f),new Vector2(1.95f,.25f),1.05f);
        Model(station,"Console",new Vector3(1.9f,0,1.2f));FutureButton(station,"TRAIN MODEL",new Vector3(1.9f,1.0f,.85f),yellow);
        Text(station,"Model status location","AWAITING TRAINING",new Vector3(1.9f,1.4f,1.05f),new Vector2(1.45f,.35f),1.2f);
        var progress=Empty(station,"Future progress indicator",new Vector3(1.9f,.7f,.84f));for(int i=0;i<6;i++)Shape(progress.transform,"Unfilled progress segment "+i,PrimitiveType.Cube,new Vector3((i-2.5f)*.12f,0,0),new Vector3(.09f,.08f,.02f),white);
    }
    static void Evaluation(Transform station)
    {
        Workbench(station,new Vector3(-.25f,0,1.9f),3.5f,1.3f);
        string[] headings={"PREDICTION","RECALL","CLASSIFICATION\nREPORT"};
        for(int i=0;i<3;i++)
        {
            float x=-1.4f+i*1.15f;Shape(station,"Evaluation monitor "+i,PrimitiveType.Cube,new Vector3(x,1.38f,2.1f),new Vector3(1.1f,.72f,.06f),sky);
            Text(station,headings[i]+" location",headings[i]+"\n--",new Vector3(x,1.38f,2.055f),new Vector2(1.03f,.65f),1f);
        }
        Text(station,"Evaluation prompt","SEE WHAT YOUR MODEL LEARNS",new Vector3(0,1.95f,2.9f),new Vector2(4f,.3f),2f);
        Shape(station,"Trophy podium",PrimitiveType.Cylinder,new Vector3(2.1f,.33f,1.75f),new Vector3(.85f,.33f,.85f),yellow,true);var trophy=Model(station,"Trophy",new Vector3(2.1f,.67f,1.75f),false);
        foreach(var renderer in trophy.GetComponentsInChildren<Renderer>())renderer.sharedMaterial=yellow;
        Text(station,"Completion location label","KEEP\nEXPLORING",new Vector3(2.1f,.4f,1.28f),new Vector2(.95f,.35f),1.0f);Empty(station,"Future adventure completion location",new Vector3(2.1f,1.4f,1.75f));
    }
    static void PreviewPanel(Transform room)
    {
        var preview=UnityEngine.Object.FindObjectOfType<LabPreview>();var panel=Empty(room,"Editor Preview Controls",new Vector3(2.35f,1.25f,1.1f));panel.tag="EditorOnly";
        var canvasObject=new GameObject("Preview button",typeof(RectTransform),typeof(Canvas),typeof(TrackedDeviceGraphicRaycaster));canvasObject.transform.SetParent(panel.transform,false);var canvas=canvasObject.GetComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;var rect=canvasObject.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(650,220);rect.localScale=Vector3.one*.0018f;
        var caster=canvasObject.GetComponent<TrackedDeviceGraphicRaycaster>();caster.checkFor3DOcclusion=true;caster.blockingMask=1<<8;
        var buttonObject=new GameObject("Toggle preview",typeof(RectTransform),typeof(Image),typeof(Button));buttonObject.transform.SetParent(canvasObject.transform,false);buttonObject.GetComponent<RectTransform>().sizeDelta=rect.sizeDelta;buttonObject.GetComponent<Image>().color=new Color(.72f,.91f,.84f);
        var labelObject=new GameObject("Preview state",typeof(RectTransform),typeof(TextMeshProUGUI));labelObject.transform.SetParent(buttonObject.transform,false);labelObject.GetComponent<RectTransform>().sizeDelta=new Vector2(610,200);var label=labelObject.GetComponent<TextMeshProUGUI>();label.fontSize=35;label.fontStyle=FontStyles.Bold;label.fontWeight=FontWeight.Bold;label.alignment=TextAlignmentOptions.Center;label.color=Ink;label.raycastTarget=false;label.text="EXPLORE ALL ROOMS\nF8: test locked doors";preview.status=label;
        UnityEditor.Events.UnityEventTools.AddPersistentListener(buttonObject.GetComponent<Button>().onClick,preview.Toggle);
        Text(panel.transform,"Preview mode label","EDITOR PREVIEW",new Vector3(0,.32f,-.01f),new Vector2(1.6f,.25f),1.5f);
    }
    public static void CaptureRooms()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Capture the saved scene outside Play Mode");
        var roofs=UnityEngine.Object.FindObjectsOfType<Transform>().Where(t=>t.name=="Ceiling").ToArray();
        var doors=UnityEngine.Object.FindObjectsOfType<LabDoor>();var states=doors.Select(d=>d.IsLocked).ToArray();
        try
        {
            foreach(var door in doors)door.SetLocked(false);
            foreach(var roof in roofs)roof.gameObject.SetActive(false);
            Capture("00-Laboratory-Cutaway",new Vector3(9.9f,18,-13),new Vector3(9.9f,0,3.3f),1920,1080);
            foreach(var roof in roofs)roof.gameObject.SetActive(true);
            for(int i=0;i<7;i++)Capture($"{i+1:00}-{Titles[i].Replace(' ','-')}",Centers[i]+new Vector3(.45f,1.65f,-2.45f),Centers[i]+new Vector3(i==3?-.9f:0,1.4f,1.9f));
            Capture("08-Cartridge-Dock",Centers[1]+new Vector3(1.1f,1.55f,.2f),Centers[1]+new Vector3(0,1.05f,1.65f));
            Capture("09-Editable-EDA",Centers[3]+new Vector3(-1.15f,1.65f,-.25f),Centers[3]+new Vector3(-1.55f,1.05f,1.8f));
        }
        finally{foreach(var roof in roofs)roof.gameObject.SetActive(true);for(int i=0;i<doors.Length;i++)doors[i].SetLocked(states[i]);}
    }
}
