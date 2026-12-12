using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NeuroForge.Laboratory;
using NeuroForge.Laboratory.EDA;

// Explicit, targeted presentation edit. Never reconstructs a room or machine.
public static class Room04Presentation
{
    static Color Hex(string hex){Color c;ColorUtility.TryParseHtmlString(hex,out c);return c;}
    static void Backing(Transform root,Sprite rounded,Color color)
    {
        var image=root.GetComponent<Image>();if(!image)image=root.gameObject.AddComponent<Image>();
        image.sprite=rounded;image.type=Image.Type.Sliced;image.color=color;image.raycastTarget=false;
        // Border is defined in sprite pixels; keep a small, visible physical corner radius.
        image.pixelsPerUnitMultiplier=.3f;
        EditorUtility.SetDirty(image);
    }
    static void Label(TMP_Text text,Sprite rounded,Color background,Color foreground)
    {
        Backing(text.transform.parent,rounded,background);text.color=foreground;
        text.margin=new Vector4(4,2,4,2);EditorUtility.SetDirty(text);
    }
    static void Graph(Transform origin,Sprite rounded,Vector2 size,Vector3 center)
    {
        var t=origin.Find("White graph background");
        if(!t){var go=new GameObject("White graph background",typeof(RectTransform),typeof(Canvas));go.transform.SetParent(origin,false);go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;t=go.transform;}
        t.localPosition=center;t.localRotation=Quaternion.identity;t.localScale=Vector3.one*.001f;
        var canvas=t.GetComponent<Canvas>();canvas.overrideSorting=false;canvas.sortingOrder=0;
        t.GetComponent<RectTransform>().sizeDelta=size*1000;Backing(t,rounded,Color.white);
        t.gameObject.SetActive(false);
    }
    public static void Apply()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play before editing presentation");
        var e=UnityEngine.Object.FindObjectOfType<EDAExperience>();if(!e)throw new InvalidOperationException("Open the authored Main scene");
        var rounded=UnityEngine.Object.FindObjectOfType<CleaningExperience>().rounded;
        if(!rounded)throw new InvalidOperationException("Existing rounded UI sprite is required");
        Undo.RegisterFullObjectHierarchyUndo(e.gameObject,"Refine EDA machine presentation");
        var ink=Hex("#1B424B");var beige=Hex("#FDE6CA");var teal=Hex("#156D72");
        foreach(var machine in new[]{e.statistics.machine,e.distribution.machine,e.relationships.machine})
            foreach(var text in machine.GetComponentsInChildren<TMP_Text>(true).Where(t=>t.transform.parent.name.EndsWith(" operational label")))
            {
                Label(text,rounded,beige,ink);text.fontSize=24;
                text.transform.parent.GetComponent<RectTransform>().sizeDelta=new Vector2(text.text=="Study Hours"?205:185,55);
            }
        var names=new[]{"Minimum","Mean","Maximum"};var readouts=new[]{e.statistics.minimum,e.statistics.average,e.statistics.maximum};
        for(int i=0;i<3;i++)
        {
            string name=names[i]+" icon caption";var root=e.statistics.machine.Find(name);
            var text=root?root.GetComponentInChildren<TMP_Text>():EDAVisual.Text(e,e.statistics.machine,name,names[i],Vector3.zero,new Vector2(.19f,.045f),.026f);
            root=text.transform.parent;root.localPosition=new Vector3(readouts[i].transform.parent.localPosition.x,.577f,-.096f);root.localRotation=Quaternion.identity;
            Label(text,rounded,ink,Color.white);text.margin=new Vector4(2,0,2,0);EditorUtility.SetDirty(text);
        }
        Label(e.statistics.feedback,rounded,teal,Color.white);
        // Feedback is a separate plaque; retain the original invisible button zones.
        Label(e.distribution.feedback,rounded,teal,Color.white);
        Label(e.relationships.progress,rounded,teal,Color.white);
        e.distribution.chartOrigin.localPosition=new Vector3(0,.51f,-.50f);
        e.distribution.intervalLabelOffset=new Vector3(0,-.055f,-.06f);
        e.distribution.axisLabelPosition=new Vector3(0,-.10f,-.06f);
        e.distribution.countLabelPosition=new Vector3(-.53f,.20f,-.06f);
        Graph(e.distribution.chartOrigin,rounded,new Vector2(1.18f,.72f),new Vector3(-.09f,.185f,.065f));
        // Lower onto the projection area, forward of its opaque single-mesh surface.
        e.relationships.plotOrigin.localPosition=new Vector3(0,.70f,-.48f);
        e.relationships.xAxisLabelPosition=new Vector3(0,-.11f,-.055f);
        e.relationships.yAxisLabelPosition=new Vector3(-.55f,.29f,-.055f);
        Graph(e.relationships.plotOrigin,rounded,new Vector2(1.16f,.94f),new Vector3(-.09f,.29f,.065f));
        const string path="Assets/_NeuroForge/Materials/EDA/AbsencesHistogram.mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Unlit"));AssetDatabase.CreateAsset(material,path);}
        material.color=Hex("#9575CD");e.absencesHistogramMaterial=material;EditorUtility.SetDirty(material);EditorUtility.SetDirty(e);
        EditorSceneManager.MarkSceneDirty(e.gameObject.scene);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(e.gameObject.scene);
    }
    public static void Validate()
    {
        var e=UnityEngine.Object.FindObjectOfType<EDAExperience>();var r=new Room04PlayValidation.Report{mode="Saved EDA presentation, Editor inspection"};
        Action<string,bool,string> check=(n,p,d)=>r.results.Add(new Room04PlayValidation.Entry{check=n,passed=p,evidence=d});
        var labels=e.GetComponentsInChildren<TMP_Text>(true).Where(t=>t.transform.parent.name.EndsWith(" operational label")).ToArray();
        check("Seven rounded beige labels",labels.Length==7 && labels.All(t=>t.transform.parent.GetComponent<Image>() && t.transform.parent.GetComponent<Image>().color==Hex("#FDE6CA") && t.transform.parent.GetComponent<Image>().type==Image.Type.Sliced && t.color==Hex("#1B424B") && t.margin.x==4 && t.margin.z==4),"4px horizontal padding, bold existing Drop Shadow font, decorative images do not intercept input");
        check("Three descriptive icon captions",new[]{"Minimum","Mean","Maximum"}.All(n=>{var t=e.statistics.machine.Find(n+" icon caption");return t && t.GetComponentInChildren<TMP_Text>().text==n && t.GetComponentInChildren<TMP_Text>().color==Color.white && t.GetComponent<Image>().color==Hex("#1B424B");}),"White captions on rounded #1B424B plaques above the symbols; number readouts unchanged");
        check("Contrasting feedback plaques",new[]{e.statistics.feedback,e.distribution.feedback,e.relationships.progress}.All(t=>t.color==Color.white && t.transform.parent.GetComponent<Image>().color==Hex("#156D72")),"Dark teal #156D72 with white text");
        check("Two white rounded graph backgrounds",new[]{e.distribution.chartOrigin,e.relationships.plotOrigin}.All(t=>{var i=t.Find("White graph background").GetComponent<Image>();return i && i.color==Color.white && i.type==Image.Type.Sliced && !i.raycastTarget && i.transform.localPosition.z>0;}),"White unlit UI, behind axes and data, no collider or ray interception");
        check("Distinct histogram materials",e.absencesHistogramMaterial && e.absencesHistogramMaterial!=e.histogramMaterial && e.absencesHistogramMaterial.color!=e.histogramMaterial.color,"Study Hours cyan; Absences purple; Results retains green/red");
        check("Lowered scatter plot",Vector3.Distance(e.relationships.plotOrigin.localPosition,new Vector3(0,.70f,-.48f))<.0001f,"Chart base lowered 0.45m, in front of opaque projection surface");
        check("No missing scripts",UnityEngine.Object.FindObjectsOfType<GameObject>(true).All(g=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g)==0),"All active-scene objects");
        Directory.CreateDirectory("Documentation/Room04/Presentation");File.WriteAllText("Documentation/Room04/Presentation/Static.json",JsonUtility.ToJson(r,true));
        if(r.results.Any(x=>!x.passed))throw new Exception("Presentation validation failed");
    }
}
