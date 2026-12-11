using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// New derivatives only. Never rebuild an authored room or overwrite source models.
public static class Room03AssetPreparation
{
    public static readonly string[] Sources={"missing_values_converters","Format_converter","Recycling_Bin","mean_button","median_button","row_tray"};
    public static readonly string[] Names={"Room03MissingVisual","Room03FormatVisual","Room03RecyclerVisual","Room03MeanVisual","Room03CommaVisual","Room03TrayVisual"};
    public static void Prepare()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Prepare assets outside Play Mode");
        for(int i=0;i<Names.Length;i++)
        {
            if(AssetDatabase.LoadAssetAtPath<GameObject>(Phase02Assets.Output+"/"+Names[i]+".prefab"))continue;
            var source=Directory.GetFiles("Assets/_NeuroForge/Models/Room03Sources/"+Sources[i],"*.fbx",SearchOption.AllDirectories).Single().Replace('\\','/');
            Phase02Assets.Adapt(Names[i],source,i==3 || i==4?.22f:i==5?.52f:.64f);
        }
        AssetDatabase.SaveAssets();Preview();
    }
    public static void Preview()
    {
        Directory.CreateDirectory("Documentation/Room03/AssetPreviews");
        var original=SceneManager.GetActiveScene();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        var camObject=new GameObject("Room03 audit camera");SceneManager.MoveGameObjectToScene(camObject,scene);var camera=camObject.AddComponent<Camera>();
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.84f,.95f,.89f);camera.orthographic=true;camera.orthographicSize=.5f;camera.cullingMask=1<<31;
        camera.nearClipPlane=.01f;camera.farClipPlane=20;
        var sunObject=new GameObject("Room03 audit light");SceneManager.MoveGameObjectToScene(sunObject,scene);var sun=sunObject.AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.5f;sun.shadows=LightShadows.None;sun.cullingMask=1<<31;sun.transform.rotation=Quaternion.Euler(45,-30,0);
        var atlas=new Texture2D(384*3,384*4,TextureFormat.RGB24,false);var entries=new System.Collections.Generic.List<object>();
        try
        {
            for(int i=0;i<Names.Length;i++)
            {
                var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Phase02Assets.Output+"/"+Names[i]+".prefab"));SceneManager.MoveGameObjectToScene(model,scene);
                foreach(var t in model.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
                var b=Phase02Assets.Bounds(model);entries.Add(new{name=Names[i],size=b.size.ToString("F4"),pivot=b.center.ToString("F4"),triangles=model.GetComponentsInChildren<MeshFilter>(true).Sum(f=>f.sharedMesh?f.sharedMesh.triangles.Length/3:0)});
                model.transform.position-=b.center;camera.orthographicSize=Mathf.Max(b.size.x,b.size.y,b.size.z)*.8f;
                for(int side=0;side<2;side++)
                {
                    camera.transform.position=new Vector3(side==0?1.2f:-1.2f,.8f,side==0?-1.6f:1.6f);camera.transform.LookAt(Vector3.zero);
                    var target=RenderTexture.GetTemporary(384,384,24);var previous=RenderTexture.active;
                    try{camera.targetTexture=target;camera.Render();RenderTexture.active=target;var image=new Texture2D(384,384,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,384,384),0,0);image.Apply();atlas.SetPixels((i%3)*384,(3-(i/3)*2-side)*384,384,384,image.GetPixels());UnityEngine.Object.DestroyImmediate(image);}
                    finally{RenderTexture.active=previous;camera.targetTexture=null;RenderTexture.ReleaseTemporary(target);}
                }
                UnityEngine.Object.DestroyImmediate(model);
            }
            atlas.Apply();File.WriteAllBytes("Documentation/Room03/AssetPreviews/Models.png",atlas.EncodeToPNG());File.WriteAllText("Documentation/Room03/AssetPreviews/Geometry.json",Newtonsoft.Json.JsonConvert.SerializeObject(entries,Newtonsoft.Json.Formatting.Indented));
        }
        finally{UnityEngine.Object.DestroyImmediate(atlas);EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(original);}
    }
}
