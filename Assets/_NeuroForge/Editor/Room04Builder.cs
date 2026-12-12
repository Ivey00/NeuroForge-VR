using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;
using TMPro;
using Newtonsoft.Json.Linq;
using NeuroForge.Laboratory;
using NeuroForge.Laboratory.EDA;

// Explicit one-time authoring. Never rebuild an authored EDA experience.
public static class Room04Builder
{
    static JArray surfaces;
    static Material Paint(string name,string hex)
    {
        string p="Assets/_NeuroForge/Materials/EDA/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);
        if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Unlit"));AssetDatabase.CreateAsset(m,p);}
        Color c;ColorUtility.TryParseHtmlString(hex,out c);m.color=c;EditorUtility.SetDirty(m);return m;
    }
    static Transform Empty(Transform p,string n,Vector3 pos)=>EDAVisual.Empty(p,n,pos);
    static void Solid(Transform parent,string name,Vector3 p,Vector3 size)
    {var t=Empty(parent,name,p);t.gameObject.layer=8;var c=t.gameObject.AddComponent<BoxCollider>();c.size=size;}
    static Transform Machine(Transform station,int index)
    {
        var root=Empty(station,Room04Assets.Names[index]+" machine (move this root)",new Vector3(0,.74f,0));
        var visual=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Room04Assets.Folder+"/"+Room04Assets.Names[index]+".prefab"),root);
        visual.name="Original textured machine";visual.transform.localPosition=Vector3.zero;
        Solid(root,"Solid base",new Vector3(0,.10f,0),new Vector3(index==1?1.10f:1.18f,.20f,index==0?.54f:index==1?1.04f:.86f));
        if(index==0)Solid(root,"Display back",new Vector3(0,.54f,.12f),new Vector3(1.05f,.54f,.13f));
        if(index==1)Solid(root,"Platform body",new Vector3(0,.35f,.04f),new Vector3(.70f,.28f,.64f));
        if(index==2)foreach(float x in new[]{-.47f,.47f})Solid(root,"Side support",new Vector3(x,.54f,.07f),new Vector3(.11f,.78f,.35f));
        return root;
    }
    static void Table(Transform station)
    {
        var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_NeuroForge/Prefabs/Laboratory/Room02Table.prefab"),station);
        go.name="Reused laboratory table";go.transform.localPosition=Vector3.zero;var b=Phase02Assets.Bounds(go);
        go.transform.localScale=Vector3.Scale(go.transform.localScale,new Vector3(2.15f/b.size.x,.74f/b.size.y,1.25f/b.size.z));
        Solid(station,"Table collision top",new Vector3(0,.70f,0),new Vector3(2.15f,.08f,1.25f));
        foreach(float x in new[]{-.88f,.88f})foreach(float z in new[]{-.45f,.45f})Solid(station,"Table collision leg",new Vector3(x,.35f,z),new Vector3(.11f,.70f,.11f));
    }
    static void Surface(Transform t,int machine,string label)
    {
        var entry=surfaces.First(s=>(string)s["machine"]==Room04Assets.Names[machine] && (string)s["label"]==label);
        if(entry["missing"]!=null)throw new InvalidOperationException("Unmeasured surface "+label);
        var p=entry["position"].Values<float>().ToArray();var n=entry["normal"].Values<float>().ToArray();var normal=new Vector3(n[0],n[1],n[2]).normalized;
        t.localPosition=new Vector3(p[0],p[1],p[2])+normal*.008f;t.localRotation=Quaternion.LookRotation(-normal,Vector3.up);
    }
    static TMP_Text Readout(EDAExperience e,Transform machine,int index,string label,string value,Vector2 size,float font,bool white)
    {var text=EDAVisual.Text(e,machine,label+" readout",value,Vector3.zero,size,font,white);Surface(text.transform.parent,index,label);return text;}
    static void Button(EDAExperience e,Transform machine,int index,string surface,int action,Vector2 size,string caption)
    {
        var go=new GameObject("Invisible button - "+surface,typeof(RectTransform));go.transform.SetParent(machine,false);var t=go.transform;Surface(t,index,surface);
        var rect=go.GetComponent<RectTransform>();rect.sizeDelta=size*1000;rect.localScale=Vector3.one*.001f;
        go.AddComponent<Canvas>().renderMode=RenderMode.WorldSpace;var image=go.AddComponent<Image>();image.color=Color.clear;image.raycastTarget=true;
        var raycaster=go.AddComponent<TrackedDeviceGraphicRaycaster>();raycaster.checkFor3DOcclusion=true;raycaster.blockingMask=1<<8;
        var button=go.AddComponent<UnityEngine.UI.Button>();button.targetGraphic=image;button.transition=Selectable.Transition.None;
        var colors=button.colors;colors.normalColor=colors.highlightedColor=colors.pressedColor=colors.selectedColor=colors.disabledColor=Color.clear;button.colors=colors;
        var binding=go.AddComponent<EDAButton>();binding.experience=e;binding.action=action;
        var text=EDAVisual.Text(e,machine,surface+" operational label",caption,Vector3.zero,new Vector2(index==2?.18f:.19f,.06f),.022f);
        text.transform.parent.localPosition=t.localPosition-(t.localRotation*Vector3.up)*(index==1?.065f:.085f);text.transform.parent.localRotation=t.localRotation;
    }
    static void Poster(EDAExperience e,string file,Vector3 position,float yaw,float width)
    {
        string path="Assets/_NeuroForge/UI/"+file;var importer=AssetImporter.GetAtPath(path) as TextureImporter;
        if(!importer)throw new InvalidOperationException("Missing educational illustration: "+path);
        importer.npotScale=TextureImporterNPOTScale.None;importer.sRGBTexture=true;importer.mipmapEnabled=true;importer.maxTextureSize=2048;importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        var go=new GameObject(file,typeof(RectTransform),typeof(Canvas),typeof(RawImage));go.transform.SetParent(e.transform,false);go.transform.localPosition=position;go.transform.localRotation=Quaternion.Euler(0,yaw,0);go.transform.localScale=Vector3.one*.001f;
        go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;var image=go.GetComponent<RawImage>();image.texture=texture;image.color=Color.white;image.raycastTarget=false;
        float height=width*texture.height/texture.width;go.GetComponent<RectTransform>().sizeDelta=new Vector2(width,height)*1000;
        // The supplied figures contain example results and additional topics, not live data.
        var caption=EDAVisual.Text(e,e.transform,file+" example note","EXAMPLE",position+Quaternion.Euler(0,yaw,0)*new Vector3(0,-height/2-.04f,-.012f),new Vector2(.40f,.06f),.024f);
        caption.transform.parent.localRotation=go.transform.localRotation;
    }
    static void Snapshot(LabRoom room)
    {
        Directory.CreateDirectory("Documentation/Room04");File.Copy(room.gameObject.scene.path,"Temp/Room04-Before.unity",true);
        var ids=new System.Collections.Generic.HashSet<string>();
        foreach(var go in UnityEngine.Object.FindObjectsOfType<GameObject>(true).Where(g=>g.scene==room.gameObject.scene && !g.transform.IsChildOf(room.transform)))
        {
            ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(go).targetObjectId.ToString());
            foreach(var c in go.GetComponents<Component>())if(c)ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(c).targetObjectId.ToString());
            var handle=PrefabUtility.GetPrefabInstanceHandle(go);if(handle)ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(handle).targetObjectId.ToString());
        }
        File.WriteAllText("Documentation/Room04/Protected-Scene-Ids.json",Newtonsoft.Json.JsonConvert.SerializeObject(ids.ToArray()));
    }
    public static void BuildOnce()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play first");
        var room=UnityEngine.Object.FindObjectsOfType<LabRoom>().Single(r=>r.stage==4);
        if(room.transform.Find("EDA Experience"))throw new InvalidOperationException("EDA already authored. Edit the existing scene; do not rebuild it.");
        EditorSceneManager.SaveScene(room.gameObject.scene);Snapshot(room);
        surfaces=JArray.Parse(File.ReadAllText("Documentation/Room04/AssetInspection/Surfaces.json"));
        var old=room.transform.Find("Station");if(old)old.gameObject.SetActive(false);
        var root=Empty(room.transform,"EDA Experience",Vector3.zero);var e=root.gameObject.AddComponent<EDAExperience>();e.room=room.transform;e.state=UnityEngine.Object.FindObjectOfType<AdventureDatasetState>();e.splitDoor=UnityEngine.Object.FindObjectsOfType<LabDoor>().Single(d=>d.name.StartsWith("Door 04"));
        e.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");e.fontPreset=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat");
        e.axisMaterial=Paint("ChartAxis","#216D65");e.histogramMaterial=Paint("Histogram","#26B5C5");e.passMaterial=Paint("Pass","#28A66F");e.failMaterial=Paint("Fail","#E45B65");e.selectionMaterial=Paint("Selected","#FFD54F");
        var stations=new Transform[3];var machines=new Transform[3];
        var positions=new[]{new Vector3(-2.1f,0,1.85f),new Vector3(0,0,-1.5f),new Vector3(2.1f,0,1.85f)};
        for(int i=0;i<3;i++){stations[i]=Empty(root,"Station 0"+(i+1)+" - "+Room04Assets.Names[i],positions[i]);Table(stations[i]);machines[i]=Machine(stations[i],i);}
        var stats=stations[0].gameObject.AddComponent<EDAStatisticsStation>();e.statistics=stats;stats.experience=e;stats.machine=machines[0];
        stats.minimum=Readout(e,machines[0],0,"Minimum","--",new Vector2(.15f,.06f),.031f,false);
        stats.average=Readout(e,machines[0],0,"Average","--",new Vector2(.15f,.06f),.031f,false);
        stats.maximum=Readout(e,machines[0],0,"Maximum","--",new Vector2(.15f,.06f),.031f,false);
        stats.feature=Readout(e,machines[0],0,"Feature","Choose a feature",new Vector2(.42f,.055f),.025f,false);
        stats.feedback=Readout(e,machines[0],0,"Feedback","Finish Data Cleaning first",new Vector2(.43f,.065f),.023f,false);
        Button(e,machines[0],0,"Hours",0,new Vector2(.13f,.10f),"Study Hours");Button(e,machines[0],0,"Absences",1,new Vector2(.13f,.10f),"Absences");Button(e,machines[0],0,"Analyze",2,new Vector2(.13f,.10f),"Analyze");
        var dist=stations[1].gameObject.AddComponent<EDADistributionStation>();e.distribution=dist;dist.experience=e;dist.machine=machines[1];dist.chartOrigin=Empty(machines[1],"Chart origin - above cyan platform",new Vector3(0,.51f,-.30f));
        dist.feedback=Readout(e,machines[1],1,"Feedback","Explore all three views",new Vector2(.50f,.065f),.023f,false);
        dist.feedback.transform.parent.localPosition+=Vector3.back*.025f;
        Button(e,machines[1],1,"Hours",3,new Vector2(.095f,.075f),"Study Hours");Button(e,machines[1],1,"Absences",4,new Vector2(.095f,.075f),"Absences");Button(e,machines[1],1,"Results",5,new Vector2(.095f,.075f),"Results");
        var relation=stations[2].gameObject.AddComponent<EDARelationshipStation>();e.relationships=relation;relation.experience=e;relation.machine=machines[2];relation.plotOrigin=Empty(machines[2],"Scatter origin - above opaque supplied hologram",new Vector3(0,1.15f,-.09f));
        relation.information=Readout(e,machines[2],2,"Information","Student: --\nStudy Hours: --\nAbsences: --\nResult: --",new Vector2(.44f,.17f),.025f,true);
        var panel=relation.information.transform.parent.gameObject.AddComponent<Image>();panel.sprite=UnityEngine.Object.FindObjectOfType<CleaningExperience>().rounded;panel.type=Image.Type.Sliced;panel.color=new Color(.045f,.20f,.22f);panel.raycastTarget=false;
        relation.progress=EDAVisual.Text(e,machines[2],"Investigation progress","Press Start, then select three students",new Vector3(0,.10f,-.47f),new Vector2(.76f,.07f),.023f,true);
        Button(e,machines[2],2,"Start",6,new Vector2(.145f,.11f),"Start");
        for(int i=0;i<3;i++)stations[i].localRotation=Quaternion.Euler(0,i==0?-90:i==1?180:90,0);
        Poster(e,"Descriptive-Statistics.png",new Vector3(-3.11f,2.13f,1.90f),-90,1.65f);
        Poster(e,"Data-Distribution.png",new Vector3(0,2.40f,-3.11f),180,1.80f);
        Poster(e,"Explore-Relationship.png",new Vector3(3.11f,2.25f,.10f),90,1.60f);
        var badge=room.GetComponentsInChildren<RawImage>().FirstOrDefault(i=>i.texture && i.texture.name.StartsWith("Badge 04"));
        if(badge){badge.transform.localPosition=new Vector3(-2.15f,2.55f,3.11f);badge.transform.localRotation=Quaternion.identity;}
        EditorUtility.SetDirty(e);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(room.gameObject.scene);
    }
}
