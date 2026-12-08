using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class Phase02Assets
{
    public const string Root="Assets/_NeuroForge/Models";
    public const string Output="Assets/_NeuroForge/Prefabs/Laboratory";
    [Serializable] public class Entry {public string path;public int triangles,vertices,materials;public Vector3 size,center;public string[] shaders,textures;}
    [Serializable] public class Audit {public List<Entry> models=new List<Entry>();}
    public static string Find(string directory,string file="") => Directory.GetFiles(Root+"/"+directory,"*",SearchOption.AllDirectories).First(p=>(p.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase)||p.EndsWith(".obj",StringComparison.OrdinalIgnoreCase)) && (file=="" || Path.GetFileName(p).Equals(file,StringComparison.OrdinalIgnoreCase))).Replace('\\','/');
    public static Bounds Bounds(GameObject g)
    {
        var renderers=g.GetComponentsInChildren<Renderer>(true);var b=renderers[0].bounds;foreach(var r in renderers)b.Encapsulate(r.bounds);return b;
    }
    public static void AuditModels()
    {
        var audit=new Audit();foreach(var path in Directory.GetFiles(Root,"*",SearchOption.AllDirectories))
        {
            if(!(path.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase)||path.EndsWith(".obj",StringComparison.OrdinalIgnoreCase)))continue;
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(!model)continue;
            var e=new Entry {path=path.Replace('\\','/')};var materials=new HashSet<Material>();
            foreach(var mf in model.GetComponentsInChildren<MeshFilter>(true))if(mf.sharedMesh){e.vertices+=mf.sharedMesh.vertexCount;for(int s=0;s<mf.sharedMesh.subMeshCount;s++)e.triangles+=(int)mf.sharedMesh.GetIndexCount(s)/3;}
            foreach(var r in model.GetComponentsInChildren<Renderer>(true))foreach(var m in r.sharedMaterials)if(m)materials.Add(m);
            e.materials=materials.Count;e.shaders=materials.Select(m=>m.shader.name).Distinct().ToArray();
            e.textures=materials.Where(m=>m.mainTexture).Select(m=>AssetDatabase.GetAssetPath(m.mainTexture)+" "+m.mainTexture.width+"x"+m.mainTexture.height).Distinct().ToArray();
            var b=Bounds(model);e.size=b.size;e.center=b.center;audit.models.Add(e);
        }
        File.WriteAllText("Documentation/Phase02/Asset-Audit.json",JsonUtility.ToJson(audit,true));
    }
    public static void RenderAssetPreviews(bool adapted=false)
    {
        var names=adapted?new[]{"Brain","NOVA","DataCartridge","DataReader","DataScanner","SortingMachine","EDATable","Recycler","Trophy","ReceptionDesk","PlantTall","PlantSmall","LabTable","Console"}:new[]{"brain","brain-in-a-jar","jar-brain","NOVA","data-cartridge","Data-Reader","data-scanner","Data-Sorting-Machine","eda-table","trash","trophy","plant4","Lab-Desk","pack-laboratory","LowPolySciFiLabPack"};
        var originalScene=SceneManager.GetActiveScene();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);var camObject=new GameObject("Asset audit camera");SceneManager.MoveGameObjectToScene(camObject,scene);var cam=camObject.AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.94f,.95f,.92f);cam.orthographic=true;cam.orthographicSize=1.3f;cam.cullingMask=1<<31;
        cam.transform.position=new Vector3(3,2,-3);cam.transform.LookAt(Vector3.zero);cam.nearClipPlane=.01f;cam.farClipPlane=30;
        var lightObject=new GameObject("Asset audit light");SceneManager.MoveGameObjectToScene(lightObject,scene);var light=lightObject.AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.6f;light.shadows=LightShadows.None;light.cullingMask=1<<31;light.transform.rotation=Quaternion.Euler(40,-30,0);
        var atlas=new Texture2D(512*4,512*4,TextureFormat.RGB24,false);
        int index=0;
        foreach(var name in names)
        {
            var source=adapted?Output+"/"+name+".prefab":Find(name,name=="LowPolySciFiLabPack" ? "worker_bot.fbx" : "");var holder=new GameObject(name);SceneManager.MoveGameObjectToScene(holder,scene);var visual=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(source),holder.transform);var b=Bounds(visual);visual.transform.position-=b.center;holder.transform.localScale=Vector3.one*(1.8f/Mathf.Max(b.size.x,b.size.y,b.size.z));foreach(var t in holder.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
            var target=RenderTexture.GetTemporary(512,512,24,RenderTextureFormat.ARGB32);cam.targetTexture=target;cam.Render();var previous=RenderTexture.active;RenderTexture.active=target;var texture=new Texture2D(512,512,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,512,512),0,0);texture.Apply();File.WriteAllBytes("Documentation/Phase02/AssetPreviews/"+name+".png",texture.EncodeToPNG());atlas.SetPixels((index%4)*512,(3-index/4)*512,512,512,texture.GetPixels());index++;
            RenderTexture.active=previous;cam.targetTexture=null;RenderTexture.ReleaseTemporary(target);UnityEngine.Object.DestroyImmediate(texture);UnityEngine.Object.DestroyImmediate(holder);
        }
        atlas.Apply();File.WriteAllBytes("Documentation/Phase02/AssetPreviews/"+(adapted?"Adapted-Comparison.png":"Comparison.png"),atlas.EncodeToPNG());UnityEngine.Object.DestroyImmediate(atlas);EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(originalScene);
    }
    // Non-destructive vertex-cluster LODs. Originals and UV seams remain intact.
    static Mesh Cluster(Mesh source,int cells)
    {
        var vertices=source.vertices;var normals=source.normals;var uv=source.uv;var extent=source.bounds.size;float cell=Mathf.Max(extent.x,extent.y,extent.z)/cells;
        var lookup=new Dictionary<string,int>();var output=new List<Vector3>();var outNormals=new List<Vector3>();var outUV=new List<Vector2>();var counts=new List<int>();var remap=new int[vertices.Length];
        for(int i=0;i<vertices.Length;i++)
        {
            var p=vertices[i];var t=uv.Length==vertices.Length?uv[i]:Vector2.zero;
            // Coarse UV cells prevent joining unrelated parts across an atlas seam.
            string key=Mathf.RoundToInt(p.x/cell)+","+Mathf.RoundToInt(p.y/cell)+","+Mathf.RoundToInt(p.z/cell)+","+Mathf.FloorToInt(t.x*16)+","+Mathf.FloorToInt(t.y*16);
            if(!lookup.TryGetValue(key,out int id)){id=output.Count;lookup.Add(key,id);output.Add(Vector3.zero);outNormals.Add(Vector3.zero);outUV.Add(Vector2.zero);counts.Add(0);}
            remap[i]=id;output[id]+=p;outUV[id]+=t;outNormals[id]+=normals.Length==vertices.Length?normals[i]:Vector3.up;counts[id]++;
        }
        for(int i=0;i<output.Count;i++){output[i]/=counts[i];outUV[i]/=counts[i];outNormals[i]=outNormals[i].normalized;}
        var mesh=new Mesh{name=source.name+"_cluster"+cells,indexFormat=IndexFormat.UInt32};mesh.SetVertices(output);mesh.SetNormals(outNormals);mesh.SetUVs(0,outUV);mesh.subMeshCount=source.subMeshCount;
        for(int s=0;s<source.subMeshCount;s++){var old=source.GetTriangles(s);var next=new List<int>();for(int i=0;i<old.Length;i+=3){int a=remap[old[i]],b=remap[old[i+1]],c=remap[old[i+2]];if(a==b||a==c||b==c)continue;next.Add(a);next.Add(b);next.Add(c);}mesh.SetTriangles(next,s);}
        mesh.RecalculateBounds();return mesh;
    }
    public static void Adapt(string name,string sourcePath,float maximumSize)
    {
        var root=new GameObject(name);var visual=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath),root.transform);visual.name="Visual";var bounds=Bounds(visual);visual.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);root.transform.localScale=Vector3.one*(maximumSize/Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z));
        var matCache=new Dictionary<Material,Material>();
        foreach(var r in root.GetComponentsInChildren<Renderer>(true))
        {
            var mats=r.sharedMaterials;for(int i=0;i<mats.Length;i++)
            {
                var original=mats[i];if(!original)continue;if(!matCache.TryGetValue(original,out var copy))
                {
                    string path="Assets/_NeuroForge/Materials/Laboratory/"+name+"_"+matCache.Count+".mat";
                    copy=AssetDatabase.LoadAssetAtPath<Material>(path);if(!copy){copy=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(copy,path);}
                    copy.color=original.HasProperty("_BaseColor") ? original.GetColor("_BaseColor") : original.color;
                    copy.SetFloat("_Smoothness",.18f);copy.SetFloat("_Metallic",0);
                    var texture=original.mainTexture as Texture2D;
                    if(!texture && original.HasProperty("_MainTex"))texture=original.GetTexture("_MainTex") as Texture2D;
                    if(!texture)texture=AssetDatabase.LoadAssetAtPath<Texture2D>(Path.ChangeExtension(sourcePath,".png"));
                    if(texture)
                    {
                        string texPath="Assets/_NeuroForge/Materials/Laboratory/"+name+"_"+matCache.Count+"_Base.png";
                        int w=Mathf.Min(1024,texture.width),h=Mathf.Min(1024,texture.height);var rt=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32);Graphics.Blit(texture,rt);var previous=RenderTexture.active;RenderTexture.active=rt;var read=new Texture2D(w,h,TextureFormat.RGBA32,false);read.ReadPixels(new Rect(0,0,w,h),0,0);read.Apply();File.WriteAllBytes(texPath,read.EncodeToPNG());RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);UnityEngine.Object.DestroyImmediate(read);AssetDatabase.ImportAsset(texPath);copy.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texPath));copy.color=Color.white;
                    }
                    // Glass derivatives are opaque pale mint, avoiding layered transparency on Quest.
                    if(original.name.ToLowerInvariant().Contains("glass")){copy.color=new Color(.63f,.91f,.85f);copy.SetFloat("_Smoothness",.25f);}
                    EditorUtility.SetDirty(copy);matCache.Add(original,copy);
                }
                mats[i]=copy;
            }
            r.sharedMaterials=mats;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        }
        foreach(var collider in root.GetComponentsInChildren<Collider>(true))UnityEngine.Object.DestroyImmediate(collider);
        var filters=visual.GetComponentsInChildren<MeshFilter>(true);int originalTriangles=filters.Sum(f=>f.sharedMesh ? f.sharedMesh.triangles.Length/3:0);
        if(originalTriangles>30000)
        {
            var low=UnityEngine.Object.Instantiate(visual,root.transform);low.name="Distant LOD";
            int index=0;foreach(var mf in filters){var mesh=Cluster(mf.sharedMesh,72);string p=Output+"/"+name+"_Near_"+index+".asset";if(AssetDatabase.LoadAssetAtPath<Mesh>(p))AssetDatabase.DeleteAsset(p);AssetDatabase.CreateAsset(mesh,p);mf.sharedMesh=mesh;index++;}
            index=0;foreach(var mf in low.GetComponentsInChildren<MeshFilter>(true)){var mesh=Cluster(mf.sharedMesh,28);string p=Output+"/"+name+"_Far_"+index+".asset";if(AssetDatabase.LoadAssetAtPath<Mesh>(p))AssetDatabase.DeleteAsset(p);AssetDatabase.CreateAsset(mesh,p);mf.sharedMesh=mesh;index++;}
            var group=root.AddComponent<LODGroup>();group.SetLODs(new[]{new LOD(.16f,visual.GetComponentsInChildren<Renderer>(true)),new LOD(.008f,low.GetComponentsInChildren<Renderer>(true))});group.RecalculateBounds();
        }
        PrefabUtility.SaveAsPrefabAsset(root,Output+"/"+name+".prefab");UnityEngine.Object.DestroyImmediate(root);
    }
}
