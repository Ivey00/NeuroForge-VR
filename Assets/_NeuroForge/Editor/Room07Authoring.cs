#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NeuroForge.Laboratory;
using NeuroForge.Laboratory.EDA;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

public static class Room07Authoring
{
    static EDAExperience style;static Sprite rounded;
    public const string Folder="Documentation/Room07";
    static Transform Empty(Transform parent,string name,Vector3 pos){var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=pos;return g.transform;}
    static Transform Canvas(Transform parent,string name,Vector3 pos,Vector2 size,float scale=.001f)
    {
        var g=new GameObject(name,typeof(RectTransform),typeof(Canvas));g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=Vector3.one*scale;
        g.GetComponent<RectTransform>().sizeDelta=size;var canvas=g.GetComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;canvas.sortingOrder=1;return g.transform;
    }
    static TMP_Text Text(Transform parent,string name,string value,Vector2 center,Vector2 size,float font,Color color)
    {
        var g=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(parent,false);var t=g.GetComponent<TextMeshProUGUI>();
        t.rectTransform.anchoredPosition=center;t.rectTransform.sizeDelta=size;t.font=style.font;t.fontSharedMaterial=style.fontPreset;t.fontSize=font;t.fontStyle=FontStyles.Bold;t.fontWeight=FontWeight.Bold;t.color=color;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;t.text=value;t.enableWordWrapping=true;return t;
    }
    static Image Patch(Transform parent,string name,Vector2 center,Vector2 size,Color color)
    {
        var g=new GameObject(name,typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);var i=g.GetComponent<Image>();i.rectTransform.anchoredPosition=center;i.rectTransform.sizeDelta=size;i.sprite=rounded;i.type=Image.Type.Sliced;i.pixelsPerUnitMultiplier=.3f;i.color=color;i.raycastTarget=false;return i;
    }
    static Texture2D Artwork(string file)
    {
        string path="Assets/_NeuroForge/UI/"+file;var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(!importer)throw new InvalidOperationException("Missing "+path);
        importer.npotScale=TextureImporterNPOTScale.None;importer.sRGBTexture=true;importer.alphaIsTransparency=true;importer.maxTextureSize=2048;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static Transform Illustration(Transform parent,Texture2D image,string name,Vector3 pos,float width,float yaw)
    {
        var t=Canvas(parent,name,pos,new Vector2(image.width,image.height),width/image.width);t.localRotation=Quaternion.Euler(0,yaw,0);
        var raw=t.gameObject.AddComponent<RawImage>();raw.texture=image;raw.color=Color.white;raw.raycastTarget=false;return t;
    }
    static Transform Card(Transform parent,Texture2D image,string name,Vector3 pos,float width,string title)
    {
        var t=Illustration(parent,image,name,pos,width,0);
        // Cover only the three baked placeholder areas, with rounded colors sampled
        // to match the supplied panel. Preserve its target icon, trim and frame.
        Patch(t,"Header placeholder cover",new Vector2(120,195),new Vector2(600,150),new Color(.025f,.25f,.47f));
        Patch(t,"Body and description placeholder cover",new Vector2(0,-105),new Vector2(890,395),new Color(.87f,.95f,.985f));
        Text(t,"Card title",title,new Vector2(120,195),new Vector2(580,115),title.Length>18?42:52,Color.white);
        return t;
    }
    static Vector3 Measure(Transform machine,float x,float y,out Vector3 normal)
    {
        var filter=machine.GetComponentInChildren<MeshFilter>();var collider=filter.GetComponent<MeshCollider>();RaycastHit hit;
        if(!collider.Raycast(new Ray(machine.TransformPoint(new Vector3(x,y,-2)),machine.forward),out hit,5))throw new InvalidOperationException("No mesh surface at "+x+","+y);
        normal=machine.InverseTransformDirection(hit.normal).normalized;return machine.InverseTransformPoint(hit.point);
    }
    static Texture2D ReadTexture(Texture source)
    {
        var rt=RenderTexture.GetTemporary(source.width,source.height,0);var old=RenderTexture.active;
        try{Graphics.Blit(source,rt);RenderTexture.active=rt;var result=new Texture2D(source.width,source.height,TextureFormat.RGBA32,false);result.ReadPixels(new Rect(0,0,source.width,source.height),0,0);result.Apply();return result;}
        finally{RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);}
    }
    static Vector3 ButtonSurface(Transform machine,int index,Texture2D colors,out Vector3 normal,out int samples)
    {
        float expected=-.291f+index*.194f;var points=new List<Vector2>();
        var filter=machine.GetComponentInChildren<MeshFilter>();var collider=filter.GetComponent<MeshCollider>();
        for(int row=0;row<=38;row++)for(int col=0;col<=28;col++)
        {
            float x=expected+(col/28f-.5f)*.13f,y=.16f+row/38f*.24f;RaycastHit hit;
            if(!collider.Raycast(new Ray(machine.TransformPoint(new Vector3(x,y,-2)),machine.forward),out hit,5))continue;
            var c=colors.GetPixelBilinear(hit.textureCoord.x,hit.textureCoord.y);float h,s,v;Color.RGBToHSV(c,out h,out s,out v);
            bool match=index==0?h>.53f && h<.69f:index==1?h>.69f && h<.91f:index==2?h>.23f && h<.48f:h>.045f && h<.17f;
            if(match && s>.55f && v>.45f)points.Add(new Vector2(x,y));
        }
        samples=points.Count;if(samples<8)throw new InvalidOperationException("Cannot identify colored button "+index+"; inspect geometry first.");
        return Measure(machine,points.Average(p=>p.x),points.Average(p=>p.y),out normal);
    }
    static void Solid(Transform parent,string name,Vector3 center,Vector3 size)
    {var t=Empty(parent,name,center);t.gameObject.layer=8;var box=t.gameObject.AddComponent<BoxCollider>();box.size=size;}
    [MenuItem("NeuroForge/Room 07/Integrate supplied evaluation station once")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode first.");
        var scene=EditorSceneManager.GetActiveScene();if(scene.path!="Assets/_NeuroForge/Scenes/NeuroForge_Main.unity")throw new InvalidOperationException("Open Main.");
        var room=UnityEngine.Object.FindObjectsOfType<LabRoom>().Single(r=>r.stage==7);if(room.GetComponentInChildren<ModelEvaluationExperience>(true))throw new InvalidOperationException("Already integrated. Preserve authored work; do not rebuild.");
        Directory.CreateDirectory(Folder);Room07Assets.Prepare();style=UnityEngine.Object.FindObjectOfType<EDAExperience>();rounded=UnityEngine.Object.FindObjectOfType<DataSplitExperience>().rounded;
        var root=Empty(room.transform,"Model Evaluation Experience",Vector3.zero);var e=root.gameObject.AddComponent<ModelEvaluationExperience>();e.state=UnityEngine.Object.FindObjectOfType<AdventureDatasetState>();e.room=room.transform;e.head=UnityEngine.Object.FindObjectOfType<DataSplitExperience>().head;e.returnDoor=UnityEngine.Object.FindObjectsOfType<LabDoor>().Single(d=>d.name.StartsWith("Door 06"));
        var station=room.transform.Find("Station");e.trophy=station.Find("Trophy").gameObject;e.trophy.SetActive(false);
        foreach(Transform child in station)if(child.name.StartsWith("Evaluation monitor") || child.name.EndsWith(" location") || child.name=="Evaluation prompt" || child.name=="Completion location label")child.gameObject.SetActive(false);
        var supplied=Artwork("metric-card.png");var illustration=Artwork("evalution.png");
        Illustration(root,illustration,"Supplied evaluation illustration",new Vector3(0,1.65f,-3.06f),3.9f,180);
        e.cards=root.gameObject.AddComponent<EvaluationCards>();var cards=e.cards;
        var selected=Card(root,supplied,"Selected metric card",new Vector3(-2.0f,2.25f,3.04f),1.7f,"");
        cards.metricTitle=selected.Find("Card title").GetComponent<TMP_Text>();
        cards.metricValue=Text(selected,"Dynamic percentage","—",new Vector2(0,0),new Vector2(760,115),100,new Color(.035f,.20f,.31f));
        cards.metricCalculation=Text(selected,"Dynamic count calculation","",new Vector2(0,-90),new Vector2(800,70),38,new Color(.035f,.20f,.31f));
        cards.metricExplanation=Text(selected,"Metric meaning","Save your model in Training.",new Vector2(0,-220),new Vector2(820,125),36,new Color(.035f,.20f,.31f));
        var matrix=Card(root,supplied,"Confusion matrix card",new Vector3(-.15f,2.40f,3.04f),1.8f,"Confusion Matrix");cards.matrixCounts=new TMP_Text[4];
        Text(matrix,"Predicted axis","PREDICTED",new Vector2(90,55),new Vector2(560,50),29,Color.black);
        Text(matrix,"Predicted Fail","Fail (0)",new Vector2(-70,0),new Vector2(230,65),33,Color.black);Text(matrix,"Predicted Pass","Pass (1)",new Vector2(230,0),new Vector2(230,65),33,Color.black);
        Text(matrix,"Actual axis","ACTUAL",new Vector2(-397,-135),new Vector2(180,50),26,Color.black).rectTransform.localEulerAngles=new Vector3(0,0,90);
        for(int r=0;r<2;r++)
        {
            Text(matrix,"Actual "+r,r==0?"Fail (0)":"Pass (1)",new Vector2(-265,-80-r*110),new Vector2(230,65),31,Color.black);
            for(int c=0;c<2;c++){var center=new Vector2(-70+c*300,-80-r*110);Patch(matrix,"Matrix cell "+r+c,center,new Vector2(245,93),r==c?new Color(.72f,.92f,.79f):new Color(1,.79f,.77f));cards.matrixCounts[r*2+c]=Text(matrix,"Count "+r+c,"—",center,new Vector2(220,85),49,Color.black);}
        }
        Text(matrix,"Matrix legend","Green: correct · Red: incorrect",new Vector2(0,-280),new Vector2(810,45),26,Color.black);
        var report=Card(root,supplied,"Classification report card",new Vector3(1.95f,2.25f,3.04f),2.2f,"Classification Report");
        float[] x={-340,-140,70,275,415};string[] names={"Class","Precision","Recall","F1","Support"};float[] widths={160,190,180,160,145};
        for(int c=0;c<5;c++)Text(report,"Column "+names[c],names[c],new Vector2(x[c],30),new Vector2(widths[c],65),c==4?27:29,Color.black);
        cards.reportCells=new TMP_Text[8];for(int r=0;r<2;r++)
        {
            float y=-50-r*90;Text(report,"Class "+r,r==0?"Fail (0)":"Pass (1)",new Vector2(x[0],y),new Vector2(170,70),29,Color.black);
            for(int c=0;c<4;c++)cards.reportCells[r*4+c]=Text(report,"Report value "+r+c,"—",new Vector2(x[c+1],y),new Vector2(widths[c+1],70),32,Color.black);
        }
        cards.accuracySummary=Text(report,"Overall accuracy","",new Vector2(0,-230),new Vector2(850,55),29,Color.black);
        cards.reportNote=Text(report,"Report convention","",new Vector2(0,-280),new Vector2(850,50),23,Color.black);
        var machine=Empty(root,"Evaluation console - move this root",new Vector3(-.25f,.93f,1.90f));PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Room07Assets.Prefab),machine);
        var filter=machine.GetComponentInChildren<MeshFilter>();var mesh=filter.gameObject.AddComponent<MeshCollider>();mesh.sharedMesh=filter.sharedMesh;Physics.SyncTransforms();
        var colors=ReadTexture(machine.GetComponentInChildren<Renderer>().sharedMaterial.mainTexture);var measured=new List<object>();e.controls=new EvaluationMetricControl[4];
        try
        {
            for(int i=0;i<4;i++)
            {
                Vector3 normal;int samples;var pos=ButtonSurface(machine,i,colors,out normal,out samples);var metric=(EvaluationMetric)i;
                var zone=Canvas(machine,"Invisible "+metric+" button",pos+normal*.012f,new Vector2(170,135));zone.localRotation=Quaternion.LookRotation(-normal,Vector3.up);
                var image=zone.gameObject.AddComponent<Image>();image.color=Color.clear;image.raycastTarget=true;
                var caster=zone.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();caster.checkFor3DOcclusion=true;caster.blockingMask=1<<8;
                var button=zone.gameObject.AddComponent<Button>();button.targetGraphic=image;button.transition=Selectable.Transition.None;var navigation=button.navigation;navigation.mode=Navigation.Mode.None;button.navigation=navigation;
                var cb=button.colors;cb.normalColor=cb.highlightedColor=cb.pressedColor=cb.selectedColor=cb.disabledColor=Color.clear;button.colors=cb;button.interactable=false;
                var control=zone.gameObject.AddComponent<EvaluationMetricControl>();control.experience=e;control.metric=metric;e.controls[i]=control;
                Text(zone,"Operational label",i==3?"F1-score":metric.ToString(),new Vector2(0,-99),new Vector2(175,42),23,new Color(.035f,.20f,.25f));
                measured.Add(new{metric=metric.ToString(),color=new[]{"Blue","Purple","Green","Orange"}[i],position=pos.ToString("F6"),normal=normal.ToString("F6"),coloredSamples=samples});
            }
            Vector3 statusNormal;var point=Measure(machine,0,.14f,out statusNormal);var statusRoot=Canvas(machine,"Dynamic evaluation readout",point+statusNormal*.012f,new Vector2(590,85));statusRoot.localRotation=Quaternion.LookRotation(-statusNormal,Vector3.up);
            cards.status=Text(statusRoot,"Session status","Save your trained model in Room 06.",Vector2.zero,new Vector2(580,80),24,Color.white);
        }
        finally{UnityEngine.Object.DestroyImmediate(colors);UnityEngine.Object.DestroyImmediate(mesh);}
        Solid(machine,"Console solid base",new Vector3(0,.045f,0),new Vector3(.93f,.09f,.58f));Solid(machine,"Console solid back",new Vector3(0,.48f,.19f),new Vector3(.70f,.72f,.12f));Solid(machine,"Console solid body",new Vector3(0,.48f,.06f),new Vector3(.70f,.55f,.30f));
        var badge=room.GetComponentsInChildren<RawImage>(true).Single(i=>i.texture && i.texture.name.StartsWith("Badge 07"));badge.rectTransform.anchoredPosition=new Vector2(-3.11f,2.55f);badge.transform.localPosition=new Vector3(-3.11f,2.55f,1.2f);badge.transform.localRotation=Quaternion.Euler(0,-90,0);EditorUtility.SetDirty(badge.rectTransform);
        cards.Waiting("Save your trained model in Room 06.");File.WriteAllText(Folder+"/Button-Surfaces.json",Newtonsoft.Json.JsonConvert.SerializeObject(measured,Newtonsoft.Json.Formatting.Indented));
        EditorUtility.SetDirty(e);EditorUtility.SetDirty(cards);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    }
    public static void Capture()
    {
        var e=UnityEngine.Object.FindObjectOfType<ModelEvaluationExperience>();var room=e.room;
        Phase02Builder.Capture("Room07-Station",room.TransformPoint(new Vector3(-.15f,1.7f,-1.2f)),room.TransformPoint(new Vector3(-.1f,1.95f,2.2f)),1600,1000);
        File.Copy("Documentation/Phase02/Screenshots/Room07-Station.png",Folder+"/Station.png",true);File.Delete("Documentation/Phase02/Screenshots/Room07-Station.png");
        Phase02Builder.Capture("Room07-Illustration",room.TransformPoint(new Vector3(0,1.7f,.3f)),room.TransformPoint(new Vector3(0,1.65f,-3)),1600,1000);
        File.Copy("Documentation/Phase02/Screenshots/Room07-Illustration.png",Folder+"/Illustration.png",true);File.Delete("Documentation/Phase02/Screenshots/Room07-Illustration.png");
    }
}
#endif
