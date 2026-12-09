using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;
using TMPro;
using NeuroForge.Laboratory;

public static class WelcomeBuilder
{
    const string Output="Assets/_NeuroForge/Materials/Welcome";
    static Color ink=new Color(.012f,.045f,.05f);
    static Material cream,mint,violet,gold;
    static GameObject Empty(Transform parent,string name,Vector3 point)
    {var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=point;return go;}
    static GameObject Shape(Transform parent,string name,PrimitiveType type,Vector3 point,Vector3 scale,Material material)
    {return Phase02Builder.Shape(parent,name,type,point,scale,material);}
    static Material Paint(string name,Color color)
    {
        string path=Output+"/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Unlit"));AssetDatabase.CreateAsset(material,path);}material.SetColor("_BaseColor",color);EditorUtility.SetDirty(material);return material;
    }
    static Texture2D Artwork(string starts,string name)
    {
        var source=Directory.GetFiles("Assets/_NeuroForge/UI","*.png").Single(p=>Path.GetFileName(p).StartsWith(starts,StringComparison.Ordinal));
        var path=Output+"/"+name+".png";File.Copy(source,path,false);AssetDatabase.ImportAsset(path);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=4096;
        importer.alphaIsTransparency=true;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Trilinear;
        importer.textureCompression=TextureImporterCompression.CompressedHQ;
        importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings{name="Android",overridden=true,maxTextureSize=4096,format=TextureImporterFormat.ASTC_4x4});
        importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static RawImage Graphic(Transform parent,string name,Texture texture,Vector3 point,float width)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Canvas),typeof(RawImage));go.transform.SetParent(parent,false);go.transform.localPosition=point;
        go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
        var rect=go.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(width*1000,width*1000*texture.height/texture.width);rect.localScale=Vector3.one*.001f;
        var image=go.GetComponent<RawImage>();image.texture=texture;image.raycastTarget=false;return image;
    }
    static void Interactive(RawImage image, UnityEngine.Events.UnityAction action)
    {
        image.raycastTarget=true;var cast=image.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();cast.checkFor3DOcclusion=true;cast.blockingMask=1<<8;
        var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;var colors=button.colors;colors.highlightedColor=new Color(1,.97f,.76f);colors.pressedColor=new Color(.55f,1,.8f);colors.disabledColor=new Color(.7f,.8f,.75f);button.colors=colors;
        UnityEventTools.AddPersistentListener(button.onClick,action);
    }
    static Button SmallButton(Transform parent,string title,Vector3 point,UnityEngine.Events.UnityAction action)
    {
        var go=new GameObject(title,typeof(RectTransform),typeof(Canvas),typeof(Image),typeof(Button),typeof(TrackedDeviceGraphicRaycaster));go.transform.SetParent(parent,false);go.transform.localPosition=point;
        go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;var rect=go.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(740,220);rect.localScale=Vector3.one*.001f;
        go.GetComponent<Image>().color=new Color(.92f,.95f,.88f);var cast=go.GetComponent<TrackedDeviceGraphicRaycaster>();cast.blockingMask=1<<8;cast.checkFor3DOcclusion=true;
        var label=new GameObject("Label",typeof(RectTransform),typeof(TextMeshProUGUI));label.transform.SetParent(go.transform,false);label.GetComponent<RectTransform>().sizeDelta=new Vector2(710,200);
        var text=label.GetComponent<TextMeshProUGUI>();text.text=title;text.fontSize=76;text.fontStyle=FontStyles.Bold;text.fontWeight=FontWeight.Bold;text.color=ink;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;
        var button=go.GetComponent<Button>();button.targetGraphic=go.GetComponent<Image>();UnityEventTools.AddPersistentListener(button.onClick,action);return button;
    }
    static void DeskFront(Transform parent,Texture2D texture)
    {
        var mesh=new Mesh{name="Welcome desk planar UV fascia"};mesh.vertices=new[]{new Vector3(-.96f,-.48f,0),new Vector3(-.96f,.48f,0),new Vector3(.96f,.48f,0),new Vector3(.96f,-.48f,0)};
        mesh.uv=new[]{new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector2(1,0)};mesh.triangles=new[]{0,1,2,0,2,3};mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,Output+"/DeskFascia.asset");
        var material=Paint("DeskFascia",Color.white);material.SetTexture("_BaseMap",texture);
        var go=Empty(parent,"Reception desk textured front",new Vector3(.2f,.52f,1.074f));go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=material;
    }
    static WelcomeTimeline Timeline()
    {
        var data=ScriptableObject.CreateInstance<WelcomeTimeline>();data.voice=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_NeuroForge/Audio/Voice/NOVA-Speech.mp3");
        data.greeting=0;data.discovery=9.7f;data.callToAction=33.88f;data.workflow=new[]{20.92f,21.92f,22.72f,23.78f,24.14f,25.72f};
        float[] starts={0,2.26f,3.56f,4.36f,6.76f,8.38f,9.7f,11.94f,14.62f,15.88f,17.74f,20.66f,21.92f,22.72f,24.14f,25,25.72f,28.08f,29.98f,31.96f,33.88f,35.32f};
        float[] ends={1.98f,3.35f,4.35f,6.45f,8.12f,9.7f,11.5f,14.5f,15.8f,17.74f,20.4f,21.8f,22.6f,24.0f,24.9f,25.72f,27.9f,29.98f,31.8f,33.65f,35.32f,37.5f};
        string[] lines={"Oh! A new scientist!","Hello, explorer!","I'm NOVA,","your personal AI lab assistant.","Welcome to NeuroForge!","Have you ever wondered","how a machine learns\nto make decisions?","Well... machines aren't born smart.","We have to teach them!","And today, YOU are going to","train your very own\nartificial intelligence!","We'll collect data,","clean it,","discover hidden patterns,","train a model,","and finally...","put its intelligence to the test!","Don't worry, you don't\nneed to be a genius.","That's why I'm here!","Ready to become an AI scientist?","Press the Start Adventure button,","and let's make something intelligent!"};
        data.subtitles=starts.Select((t,i)=>new WelcomeTimeline.Subtitle{start=t,end=ends[i],text=lines[i]}).ToArray();AssetDatabase.CreateAsset(data,"Assets/_NeuroForge/Settings/WelcomeTimeline.asset");return data;
    }
    [MenuItem("NeuroForge/Welcome/Finalize existing Welcome room")]
    public static void Build()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode first");
        if(UnityEngine.Object.FindObjectOfType<WelcomeExperience>())throw new InvalidOperationException("Welcome already authored; edit existing objects instead of rebuilding");
        Directory.CreateDirectory(Output);AssetDatabase.Refresh();
        cream=Paint("Cream",new Color(.96f,.95f,.92f));mint=Paint("Mint",new Color(.2f,.78f,.65f));violet=Paint("Violet",new Color(.65f,.53f,.93f));gold=Paint("Gold",new Color(1,.72f,.2f));
        var roadmap=Artwork("Neuroforge VR","Roadmap");var startArt=Artwork("Bouton","Start");var sign=Artwork("Badge","ImportSign");var deskArt=Artwork("Bannière","Desk");
        var room=UnityEngine.Object.FindObjectsOfType<LabRoom>().Single(r=>r.stage==1);var station=room.transform.Find("Station");
        var root=Empty(room.transform,"Welcome experience",Vector3.zero);var director=root.AddComponent<WelcomeExperience>();director.timeline=Timeline();director.room=room.transform;director.playerHead=Camera.main.transform;
        director.audioHooks=root.AddComponent<WelcomeAudio>();director.audioHooks.voice=root.AddComponent<AudioSource>();director.audioHooks.effects=root.AddComponent<AudioSource>();director.audioHooks.ambientSource=root.AddComponent<AudioSource>();
        foreach(var audio in root.GetComponents<AudioSource>()){audio.playOnAwake=false;audio.dopplerLevel=0;audio.spatialBlend=0;}
        director.audioHooks.voice.clip=director.timeline.voice;director.audioHooks.voice.priority=8;director.audioHooks.voice.volume=.9f;
        director.audioHooks.effects.priority=96;director.audioHooks.ambientSource.priority=220;
        foreach(Transform child in station)
            if(child.name=="NeuroForge title" || child.name=="Welcome invitation" || child.name=="NOVA name" || child.name.StartsWith("Adventure stage") || child.name=="Stage number" || child.name=="Stage name")child.gameObject.SetActive(false);
        room.transform.Find("Room title").gameObject.SetActive(false);room.transform.Find("Color identity rail").gameObject.SetActive(false);
        Graphic(root.transform,"Welcome roadmap artwork",roadmap,new Vector3(.35f,2.06f,3.1f),4.45f);
        DeskFront(root.transform,deskArt);
        var buttonRoot=station.Find("Future button - START ADVENTURE");buttonRoot.name="Start Adventure";buttonRoot.localPosition=new Vector3(.2f,1.16f,1.0f);director.buttonMotion=buttonRoot;
        buttonRoot.Find("Control face").gameObject.SetActive(false);buttonRoot.Find("Control label").gameObject.SetActive(false);
        var housing=buttonRoot.Find("Control housing");housing.localScale=new Vector3(1.12f,.39f,.09f);housing.gameObject.layer=10;var collider=housing.GetComponent<BoxCollider>();if(!collider)collider=housing.gameObject.AddComponent<BoxCollider>();
        housing.GetComponent<Renderer>().enabled=false;
        var image=Graphic(buttonRoot,"Start Adventure artwork",startArt,new Vector3(0,0,-.07f),1.08f);Interactive(image,director.CompleteWelcome);director.startButton=image.GetComponent<Button>();
        director.directButton=buttonRoot.gameObject.AddComponent<XRSimpleInteractable>();director.directButton.colliders.Add(collider);UnityEventTools.AddPersistentListener(director.directButton.selectEntered,director.OnDirectStart);
        buttonRoot.gameObject.AddComponent<NeuroForge.XR.ObstructionFilter>().safety=UnityEngine.Object.FindObjectOfType<NeuroForge.XR.PlayerSafety>();
        Shape(root.transform,"Intro controls housing",PrimitiveType.Cube,new Vector3(1.9f,1.035f,1.02f),new Vector3(.86f,.7f,.08f),cream);
        SmallButton(root.transform,"REPLAY INTRO",new Vector3(1.9f,1.18f,.95f),director.ReplayIntro);
        SmallButton(root.transform,"SKIP INTRO",new Vector3(1.9f,.89f,.95f),director.SkipIntro);
        director.status=Phase02Builder.Text(root.transform,"Welcome status","",new Vector3(1.9f,.5f,.94f),new Vector2(1.3f,.3f),.95f);
        director.invitation=Empty(root.transform,"Start interaction instruction",new Vector3(.2f,1.51f,.95f));
        Phase02Builder.Text(director.invitation.transform,"Instruction","POINT + PRESS TRIGGER",Vector3.zero,new Vector2(1.75f,.22f),1.0f);
        director.invitation.SetActive(false);
        var doors=UnityEngine.Object.FindObjectsOfType<LabDoor>().OrderBy(d=>d.name).ToArray();director.importDoor=doors[0];
        foreach(var label in doors[0].GetComponentsInChildren<TMP_Text>(true))if(label.name=="Next room number" && label.transform.localPosition.z<0)label.gameObject.SetActive(false);
        foreach(var label in doors[0].GetComponentsInChildren<TMP_Text>(true))if(label.name=="Door state" && label.transform.localPosition.z<0){var p=label.rectTransform.anchoredPosition3D;p.y=2.0f;label.rectTransform.anchoredPosition3D=p;EditorUtility.SetDirty(label.rectTransform);}
        Graphic(doors[0].transform,"Room 02 supplied sign",sign,new Vector3(0,2.58f,-.2f),1.8f);
        var preview=UnityEngine.Object.FindObjectOfType<LabPreview>();preview.openOnStart=false;preview.enabled=false;room.transform.Find("Editor Preview Controls").gameObject.SetActive(false);
        foreach(var door in doors)door.SetLocked(true);
        director.floorGuide=room.transform.Find("Follow this route").gameObject;director.floorGuide.SetActive(false);
        var motion=Empty(station,"NOVA procedural greeting",station.Find("NOVA").localPosition).transform;
        var nova=station.Find("NOVA");nova.SetParent(motion,true);director.novaMotion=motion;
        director.eyeGlow=new GameObject[2];for(int i=0;i<2;i++)director.eyeGlow[i]=Shape(motion,"Eye illumination "+i,PrimitiveType.Sphere,new Vector3(i==0?-.17f:.17f,1.05f,-.34f),Vector3.one*.022f,mint);
        director.subtitlesPanel=Empty(root.transform,"NOVA subtitles",new Vector3(-1.8f,1.92f,.65f));
        Shape(director.subtitlesPanel.transform,"Subtitle cream backing",PrimitiveType.Cube,Vector3.zero,new Vector3(2.25f,.48f,.025f),cream);
        director.subtitle=Phase02Builder.Text(director.subtitlesPanel.transform,"Synchronized subtitle","",new Vector3(0,0,-.025f),new Vector2(2.15f,.42f),1.35f);director.subtitle.enableAutoSizing=true;director.subtitle.fontSizeMin=1.05f;director.subtitle.fontSizeMax=1.35f;
        var brain=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Phase02Assets.Output+"/Brain.prefab"),root.transform);brain.name="Learning brain hologram";brain.transform.localPosition=new Vector3(1.15f,1.12f,1.45f);brain.transform.localScale*=.55f;
        foreach(var renderer in brain.GetComponentsInChildren<Renderer>(true))renderer.sharedMaterial=violet;
        brain.GetComponent<LODGroup>().ForceLOD(1);director.hologram=brain.transform;
        Shape(root.transform,"Hologram projector",PrimitiveType.Cylinder,new Vector3(1.15f,1.04f,1.45f),new Vector3(.32f,.025f,.32f),mint);
        director.workflow=new Transform[6];director.roadmapHighlights=new GameObject[7];
        for(int i=0;i<6;i++)
        {
            var icon=Empty(root.transform,"Workflow preview "+(i+1),new Vector3(-.85f+i*.30f,1.19f,2.25f)).transform;director.workflow[i]=icon;
            if(i==0){Shape(icon,"Data",PrimitiveType.Cube,Vector3.zero,new Vector3(.14f,.1f,.06f),gold);Shape(icon,"Record",PrimitiveType.Cube,new Vector3(.07f,.06f,.02f),new Vector3(.09f,.12f,.04f),mint);}
            if(i==1){Shape(icon,"Scanner",PrimitiveType.Cube,Vector3.zero,new Vector3(.2f,.04f,.13f),cream);Shape(icon,"Scan arch",PrimitiveType.Cube,new Vector3(0,.08f,.02f),new Vector3(.18f,.1f,.03f),mint);}
            if(i==2)for(int b=0;b<3;b++)Shape(icon,"Chart bar",PrimitiveType.Cube,new Vector3((b-1)*.07f,b*.025f,0),new Vector3(.045f,.07f+b*.05f,.04f),b==1?violet:gold);
            if(i==3){Shape(icon,"Training data",PrimitiveType.Cube,new Vector3(-.065f,0,0),Vector3.one*.09f,mint);Shape(icon,"Test data",PrimitiveType.Cube,new Vector3(.065f,0,0),Vector3.one*.09f,violet);}
            if(i==4){Shape(icon,"Learning",PrimitiveType.Sphere,new Vector3(-.04f,0,0),new Vector3(.13f,.11f,.12f),violet);Shape(icon,"Model",PrimitiveType.Sphere,new Vector3(.04f,0,0),new Vector3(.13f,.11f,.12f),mint);}
            if(i==5){Shape(icon,"Trophy cup",PrimitiveType.Cylinder,new Vector3(0,.035f,0),new Vector3(.13f,.055f,.13f),gold);Shape(icon,"Trophy stem",PrimitiveType.Cube,new Vector3(0,-.05f,0),new Vector3(.035f,.08f,.035f),gold);}
            icon.gameObject.SetActive(false);
        }
        float[] normalized={.09f,.228f,.365f,.503f,.641f,.778f,.915f};
        for(int i=0;i<7;i++)
        {
            var highlight=Empty(root.transform,"Roadmap overlay "+(i+1),new Vector3(.35f+(normalized[i]-.5f)*4.45f,1.58f,3.075f));director.roadmapHighlights[i]=highlight;
            Shape(highlight.transform,"Highlight underline",PrimitiveType.Cube,new Vector3(0,-.255f,0),new Vector3(.52f,.018f,.008f),gold);
            Shape(highlight.transform,"Highlight pointer",PrimitiveType.Sphere,new Vector3(0,.31f,0),new Vector3(.045f,.045f,.01f),gold);highlight.SetActive(false);
        }
        brain.SetActive(false);director.subtitlesPanel.SetActive(false);foreach(var eye in director.eyeGlow)eye.SetActive(false);
        foreach(var component in root.GetComponentsInChildren<Component>(true))EditorUtility.SetDirty(component);
        EditorUtility.SetDirty(preview);EditorSceneManager.MarkSceneDirty(room.gameObject.scene);EditorSceneManager.SaveScene(room.gameObject.scene);AssetDatabase.SaveAssets();
    }
    public static void Capture(string name)
    {
        Phase02Builder.Capture("Welcome-"+name,new Vector3(.2f,1.65f,-2.7f),new Vector3(.05f,1.35f,1.85f));
        File.Copy("Documentation/Phase02/Screenshots/Welcome-"+name+".png","Documentation/Welcome/Screenshots/"+name+".png",true);
        File.Delete("Documentation/Phase02/Screenshots/Welcome-"+name+".png");
    }
}
