using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public static class Room06Assets
{
    public const string Prefabs="Assets/_NeuroForge/Prefabs/Training";
    public const string Materials="Assets/_NeuroForge/Materials/Training";
    public static Material Adapt(Material source,string name,Texture fallback=null)
    {
        var material=new Material(Shader.Find("Universal Render Pipeline/Lit"));material.name=name;
        material.color=source && source.HasProperty("_Color")?source.color:Color.white;
        material.SetTexture("_BaseMap",source && source.mainTexture?source.mainTexture:fallback);
        material.SetFloat("_Smoothness",.18f);material.SetFloat("_Metallic",0);
        bool glass=source && (source.name.ToLowerInvariant().Contains("glass") || source.shader.name.Contains("Transparent") || material.color.a<.95f);
        if(glass){material.SetFloat("_Surface",1);material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);material.SetFloat("_ZWrite",0);material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");material.renderQueue=3000;}
        return material;
    }
    static GameObject Model(string source,float width,bool turn,bool persist,string name)
    {
        var root=new GameObject(name);var visual=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(source),root.transform);visual.name="Preserved source visual";
        if(turn)visual.transform.localRotation=Quaternion.Euler(0,180,0)*visual.transform.localRotation;
        var bounds=Phase02Assets.Bounds(visual);visual.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);root.transform.localScale=Vector3.one*(width/bounds.size.x);
        var map=new Dictionary<Material,Material>();int number=0;var fallback=AssetDatabase.LoadAssetAtPath<Texture2D>(Path.ChangeExtension(source,".png"));
        foreach(var renderer in visual.GetComponentsInChildren<Renderer>(true))
        {
            renderer.sharedMaterials=renderer.sharedMaterials.Select(original=>{
                Material copy;if(original && map.TryGetValue(original,out copy))return copy;
                string id=name+"-"+(number++);copy=Adapt(original,id,fallback);
                if(persist){copy.EnableKeyword("_EMISSION");AssetDatabase.CreateAsset(copy,Materials+"/"+id+".mat");}
                if(original)map[original]=copy;return copy;
            }).ToArray();renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            if(source.Contains("brain-in-a-jar") && renderer.name=="Cylinder")
                foreach(var glass in renderer.sharedMaterials){glass.SetColor("_BaseColor",new Color(.78f,.91f,.93f,.12f));glass.SetFloat("_Surface",1);glass.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);glass.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);glass.SetFloat("_ZWrite",0);glass.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");glass.renderQueue=3000;}
            if(persist)foreach(var material in renderer.sharedMaterials)EditorUtility.SetDirty(material);
        }
        return root;
    }
    public static void Inspect()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play first");
        Directory.CreateDirectory("Documentation/Room06/AssetInspection");var original=SceneManager.GetActiveScene();
        var sources=new[]{Phase02Assets.Find("Training-Control-Consol"),Phase02Assets.Find("brain-in-a-jar"),Phase02Assets.Find("jar-brain"),Phase02Assets.Find("brain")};
        var names=new[]{"Console","CompleteBrainJar","JarBrain","Brain"};
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
        var cameraObject=new GameObject("Temporary asset camera");var camera=cameraObject.AddComponent<Camera>();camera.orthographic=true;camera.cullingMask=1<<31;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.94f,.94f,.94f);
        var lightObject=new GameObject("Temporary asset light");var light=lightObject.AddComponent<Light>();light.type=LightType.Directional;light.intensity=.8f;light.cullingMask=1<<31;light.transform.rotation=Quaternion.Euler(45,-25,0);
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.65f,.65f,.65f);var entries=new List<object>();
        try
        {
            for(int i=0;i<sources.Length;i++)
            {
                var source=AssetDatabase.LoadAssetAtPath<GameObject>(sources[i]);var root=Model(sources[i],i==0?1.45f:.85f,i==0,false,names[i]);
                foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;var bounds=Phase02Assets.Bounds(root);
                entries.Add(new {name=names[i],source=sources[i],originalRootRotation=source.transform.localEulerAngles.ToString("F3"),originalRootScale=source.transform.localScale.ToString("F3"),normalizedSize=bounds.size.ToString("F4"),center=bounds.center.ToString("F4"),triangles=root.GetComponentsInChildren<MeshFilter>(true).Sum(f=>f.sharedMesh.triangles.Length/3),meshNames=root.GetComponentsInChildren<MeshFilter>(true).Select(f=>f.name).ToArray(),materials=root.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Distinct().Select(m=>new {m.name,texture=AssetDatabase.GetAssetPath(m.mainTexture),shader=m.shader.name}).ToArray()});
                camera.orthographicSize=Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z)*.66f;
                foreach(int side in new[]{-1,1})
                {
                    camera.transform.position=bounds.center+new Vector3(0,.20f,side*3);camera.transform.LookAt(bounds.center);
                    var rt=RenderTexture.GetTemporary(1200,900,24);var old=RenderTexture.active;
                    try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var image=new Texture2D(1200,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1200,900),0,0);image.Apply();File.WriteAllBytes("Documentation/Room06/AssetInspection/"+names[i]+(side<0?"-Front":"-Back")+".png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);}
                    finally{camera.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);}
                }
                foreach(var material in root.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Distinct())UnityEngine.Object.DestroyImmediate(material);
                UnityEngine.Object.DestroyImmediate(root);
            }
            File.WriteAllText("Documentation/Room06/AssetInspection/Geometry.json",Newtonsoft.Json.JsonConvert.SerializeObject(entries,Newtonsoft.Json.Formatting.Indented));
        }
        finally{UnityEngine.Object.DestroyImmediate(cameraObject);UnityEngine.Object.DestroyImmediate(lightObject);EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(original);}
    }
    public static void Prepare(string brainSource)
    {
        Directory.CreateDirectory(Prefabs);Directory.CreateDirectory(Materials);AssetDatabase.Refresh();
        foreach(var entry in new[]{new {name="TrainingConsole",source=Phase02Assets.Find("Training-Control-Consol"),width=1.45f,turn=true},new {name="TrainingBrainChamber",source=brainSource,width=.75f,turn=false}})
        {
            string path=Prefabs+"/"+entry.name+".prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path))continue;
            var root=Model(entry.source,entry.width,entry.turn,true,entry.name);try{PrefabUtility.SaveAsPrefabAsset(root,path);}finally{UnityEngine.Object.DestroyImmediate(root);}
        }
        AssetDatabase.SaveAssets();
    }
}
