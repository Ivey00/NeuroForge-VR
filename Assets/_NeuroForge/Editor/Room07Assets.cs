#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class Room07Assets
{
    public const string Prefab="Assets/_NeuroForge/Prefabs/Evaluation/EvaluationConsole.prefab";
    public static GameObject Build(bool persist)
    {
        string source=Phase02Assets.Find("evaluation-machine");var root=new GameObject("EvaluationConsole");
        var visual=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(source),root.transform);
        visual.transform.localRotation=Quaternion.Euler(0,180,0)*visual.transform.localRotation;
        var b=Phase02Assets.Bounds(visual);visual.transform.position-=new Vector3(b.center.x,b.min.y,b.center.z);root.transform.localScale=Vector3.one*(1.0f/b.size.x);
        var fallback=AssetDatabase.LoadAssetAtPath<Texture2D>(Path.ChangeExtension(source,".png"));int n=0;
        foreach(var r in visual.GetComponentsInChildren<Renderer>())
        {
            r.sharedMaterials=r.sharedMaterials.Select(original=>{
                var mat=Room06Assets.Adapt(original,"EvaluationConsole-"+(n++),fallback);
                if(persist)AssetDatabase.CreateAsset(mat,"Assets/_NeuroForge/Materials/Evaluation/"+mat.name+".mat");return mat;
            }).ToArray();r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        }
        return root;
    }
    public static void Inspect()
    {
        Directory.CreateDirectory("Documentation/Room07/AssetInspection");var original=SceneManager.GetActiveScene();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
        try
        {
            var root=Build(false);foreach(var t in root.GetComponentsInChildren<Transform>())t.gameObject.layer=31;
            var light=new GameObject("Inspection light").AddComponent<Light>();light.type=LightType.Directional;light.intensity=.8f;light.cullingMask=1<<31;light.transform.rotation=Quaternion.Euler(40,-25,0);
            RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.65f,.65f,.65f);
            var b=Phase02Assets.Bounds(root);var source=AssetDatabase.LoadAssetAtPath<GameObject>(Phase02Assets.Find("evaluation-machine"));
            File.WriteAllText("Documentation/Room07/AssetInspection/Geometry.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{source=Phase02Assets.Find("evaluation-machine"),size=b.size.ToString("F5"),sourceRotation=source.transform.localEulerAngles.ToString(),sourceScale=source.transform.localScale.ToString(),triangles=root.GetComponentsInChildren<MeshFilter>().Sum(f=>f.sharedMesh.triangles.Length/3)},Newtonsoft.Json.Formatting.Indented));
            var camera=new GameObject("Inspection camera").AddComponent<Camera>();camera.enabled=false;camera.orthographic=true;camera.orthographicSize=Mathf.Max(b.size.x,b.size.y)*.65f;camera.cullingMask=1<<31;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.94f,.94f,.94f);
            foreach(int side in new[]{-1,1})
            {
                camera.transform.position=b.center+new Vector3(0,.25f,side*3);camera.transform.LookAt(b.center);
                var rt=RenderTexture.GetTemporary(1200,900,24);var previous=RenderTexture.active;
                try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var image=new Texture2D(1200,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1200,900),0,0);image.Apply();File.WriteAllBytes("Documentation/Room07/AssetInspection/"+(side<0?"Front":"Back")+".png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);}
                finally{camera.targetTexture=null;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}
            }
            foreach(var mat in root.GetComponentsInChildren<Renderer>().SelectMany(r=>r.sharedMaterials).Distinct())UnityEngine.Object.DestroyImmediate(mat);
        }
        finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(original);}
    }
    public static void Prepare()
    {
        if(AssetDatabase.LoadAssetAtPath<GameObject>(Prefab))return;
        Directory.CreateDirectory("Assets/_NeuroForge/Prefabs/Evaluation");Directory.CreateDirectory("Assets/_NeuroForge/Materials/Evaluation");AssetDatabase.Refresh();
        var root=Build(true);try{PrefabUtility.SaveAsPrefabAsset(root,Prefab);}finally{UnityEngine.Object.DestroyImmediate(root);}AssetDatabase.SaveAssets();
    }
}
#endif
