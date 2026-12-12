using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public static class Room04Assets
{
    public const string Folder="Assets/_NeuroForge/Prefabs/EDA";
    public static readonly string[] Directories={"Statistics-Machine","Data-Distribution","Data-relationship"};
    public static readonly string[] Names={"StatisticsAnalyzer","DistributionVisualizer","RelationshipExplorer"};
    public static void Prepare()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play first");
        Directory.CreateDirectory(Folder);Directory.CreateDirectory("Assets/_NeuroForge/Materials/EDA");AssetDatabase.Refresh();
        for(int i=0;i<3;i++)
        {
            string output=Folder+"/"+Names[i]+".prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(output))continue;
            string source=Phase02Assets.Find(Directories[i]);var root=new GameObject(Names[i]);
            try
            {
                var visual=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(source),root.transform);visual.name="Supplied Meshy visual";visual.transform.localRotation=Quaternion.Euler(0,180,0)*visual.transform.localRotation;
                var b=Phase02Assets.Bounds(visual);visual.transform.position-=new Vector3(b.center.x,b.min.y,b.center.z);
                root.transform.localScale=Vector3.one*((i==1?1.12f:1.20f)/b.size.x);
                var material=new Material(Shader.Find("Universal Render Pipeline/Lit"));material.name=Names[i];material.color=Color.white;
                material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Path.ChangeExtension(source,".png")));
                material.SetFloat("_Smoothness",.18f);material.SetFloat("_Metallic",0);
                AssetDatabase.CreateAsset(material,"Assets/_NeuroForge/Materials/EDA/"+Names[i]+".mat");
                foreach(var renderer in visual.GetComponentsInChildren<Renderer>(true)){renderer.sharedMaterials=Enumerable.Repeat(material,renderer.sharedMaterials.Length).ToArray();renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;}
                PrefabUtility.SaveAsPrefabAsset(root,output);
            }
            finally{UnityEngine.Object.DestroyImmediate(root);}
        }
        AssetDatabase.SaveAssets();Preview();
    }
    public static void Preview()
    {
        Directory.CreateDirectory("Documentation/Room04/AssetInspection");var original=SceneManager.GetActiveScene();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
        var go=new GameObject("Asset inspection camera");SceneManager.MoveGameObjectToScene(go,scene);var camera=go.AddComponent<Camera>();camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.96f,.96f,.96f);camera.cullingMask=1<<31;
        var lightObject=new GameObject("Asset inspection light");SceneManager.MoveGameObjectToScene(lightObject,scene);var light=lightObject.AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.1f;light.cullingMask=1<<31;light.transform.rotation=Quaternion.Euler(45,-25,0);
        var entries=new System.Collections.Generic.List<object>();
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.62f,.62f,.62f);RenderSettings.ambientIntensity=1;
        try
        {
            for(int i=0;i<3;i++)
            {
                var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"/"+Names[i]+".prefab"));SceneManager.MoveGameObjectToScene(model,scene);
                foreach(var t in model.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
                var bounds=Phase02Assets.Bounds(model);entries.Add(new{name=Names[i],size=bounds.size.ToString("F4"),center=bounds.center.ToString("F4"),triangles=model.GetComponentsInChildren<MeshFilter>(true).Sum(f=>f.sharedMesh.triangles.Length/3)});
                camera.orthographicSize=Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z)*.63f;
                foreach(int side in new[]{-1,1})
                {
                    camera.transform.position=bounds.center+new Vector3(0,.24f,side*3);camera.transform.LookAt(bounds.center);
                    var rt=RenderTexture.GetTemporary(1000,800,24);var previous=RenderTexture.active;
                    try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var image=new Texture2D(1000,800,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1000,800),0,0);image.Apply();File.WriteAllBytes("Documentation/Room04/AssetInspection/"+Names[i]+(side<0?"-Front":"-Back")+".png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);}
                    finally{camera.targetTexture=null;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}
                }
                UnityEngine.Object.DestroyImmediate(model);
            }
            File.WriteAllText("Documentation/Room04/AssetInspection/Geometry.json",Newtonsoft.Json.JsonConvert.SerializeObject(entries,Newtonsoft.Json.Formatting.Indented));
        }
        finally{UnityEngine.Object.DestroyImmediate(go);UnityEngine.Object.DestroyImmediate(lightObject);EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(original);}
    }
}
