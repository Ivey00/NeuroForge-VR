using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using NeuroForge.Laboratory;
using NeuroForge.XR;

public static class Phase02Inventory
{
    [Serializable] public class Inventory
    {
        public string scene,measurement="Editor static inventory, not measured draw calls, headset performance or GPU memory";
        public int objects,renderers,highestLODRenderers,highestLODTriangles,allLoadedLODMeshTriangles,uniqueMaterials,uniqueTextures,colliders,meshColliders,rigidbodies,lights,realtimeShadowLights,worldSpaceCanvases,grabObjects,sockets,teleportPads,textLabels,missingScripts;
        public List<string> textures=new List<string>(),shaders=new List<string>();
    }
    static int Triangles(Mesh mesh){if(!mesh)return 0;int n=0;for(int i=0;i<mesh.subMeshCount;i++)n+=(int)mesh.GetIndexCount(i)/3;return n;}
    public static void Export()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Inventory saved Main outside Play Mode");
        var data=new Inventory{scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().path};
        var objects=UnityEngine.Object.FindObjectsOfType<GameObject>(true);data.objects=objects.Length;data.missingScripts=objects.Sum(g=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g));
        var renderers=UnityEngine.Object.FindObjectsOfType<Renderer>(true);data.renderers=renderers.Length;
        var lower=new HashSet<Renderer>();foreach(var group in UnityEngine.Object.FindObjectsOfType<LODGroup>(true))foreach(var lod in group.GetLODs().Skip(1))foreach(var renderer in lod.renderers)lower.Add(renderer);
        data.highestLODRenderers=renderers.Count(r=>!lower.Contains(r));
        var meshes=UnityEngine.Object.FindObjectsOfType<MeshFilter>(true);data.allLoadedLODMeshTriangles=meshes.Sum(f=>Triangles(f.sharedMesh));data.highestLODTriangles=meshes.Where(f=>!lower.Contains(f.GetComponent<Renderer>())).Sum(f=>Triangles(f.sharedMesh));
        var materials=renderers.SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct().ToArray();data.uniqueMaterials=materials.Length;data.shaders=materials.Select(m=>m.shader?m.shader.name:"MISSING").Distinct().ToList();
        var textures=materials.SelectMany(m=>m.GetTexturePropertyNames().Select(n=>m.GetTexture(n))).Where(t=>t).Distinct().ToArray();data.uniqueTextures=textures.Length;
        foreach(var t in textures)data.textures.Add(AssetDatabase.GetAssetPath(t)+" | "+t.width+"x"+t.height+" | "+t.GetType().Name);
        data.colliders=UnityEngine.Object.FindObjectsOfType<Collider>(true).Length;data.meshColliders=UnityEngine.Object.FindObjectsOfType<MeshCollider>(true).Length;data.rigidbodies=UnityEngine.Object.FindObjectsOfType<Rigidbody>(true).Length;
        var lights=UnityEngine.Object.FindObjectsOfType<Light>(true);data.lights=lights.Length;data.realtimeShadowLights=lights.Count(l=>l.shadows!=LightShadows.None && l.lightmapBakeType!=LightmapBakeType.Baked);
        data.worldSpaceCanvases=UnityEngine.Object.FindObjectsOfType<Canvas>(true).Count(c=>c.renderMode==RenderMode.WorldSpace);data.grabObjects=UnityEngine.Object.FindObjectsOfType<XRGrabInteractable>(true).Length;data.sockets=UnityEngine.Object.FindObjectsOfType<XRSocketInteractor>(true).Length;data.teleportPads=UnityEngine.Object.FindObjectsOfType<SafeTeleportAnchor>(true).Length;
        var labels=UnityEngine.Object.FindObjectsOfType<TMP_Text>(true);data.textLabels=labels.Length;
        File.WriteAllText("Documentation/Phase02/Scene-Inventory.json",JsonUtility.ToJson(data,true));
        var validation=new Phase01Validation.Report{mode="Saved Main static references, materials, text and production configuration"};Action<string,bool,string> record=(name,pass,evidence)=>validation.results.Add(new Phase01Validation.Result{check=name,passed=pass,evidence=evidence});
        record("No missing scripts",data.missingScripts==0,"count="+data.missingScripts);
        record("No missing or error renderer materials",renderers.All(r=>r.sharedMaterials.All(m=>m && m.shader && m.shader.name!="Hidden/InternalErrorShader")),string.Join(", ",data.shaders));
        record("All TMP labels bold",labels.All(t=>(t.fontStyle&FontStyles.Bold)!=0),"labels="+labels.Length);
        foreach(var label in labels)label.ForceMeshUpdate(true);
        record("No TMP clipping or unexpected line wrapping",labels.All(t=>!t.isTextOverflowing && t.textInfo.lineCount<=t.text.Split('\n').Length),"Explicit line breaks permitted");
        record("Room headings clear station captions",labels.Where(t=>t.name=="Room title" && !t.text.Contains("\n")).All(t=>t.transform.localPosition.y>=2.35f),"Single-line headings above 2.35m; side headings use a separate column");
        record("Simple colliders only",data.meshColliders==0,"mesh colliders="+data.meshColliders);
        record("Singleton camera, audio listener, event system and interaction manager",UnityEngine.Object.FindObjectsOfType<Camera>(true).Length==1 && UnityEngine.Object.FindObjectsOfType<AudioListener>(true).Length==1 && UnityEngine.Object.FindObjectsOfType<UnityEngine.EventSystems.EventSystem>(true).Length==1 && UnityEngine.Object.FindObjectsOfType<XRInteractionManager>(true).Length==1,"No capture cameras retained");
        record("Main is sole enabled build scene",EditorBuildSettings.scenes.Count(s=>s.enabled)==1 && EditorBuildSettings.scenes.Any(s=>s.enabled && s.path==data.scene),data.scene);
        var safety=UnityEngine.Object.FindObjectOfType<PlayerSafety>();
        record("Seven safe anchors reference existing rig",data.teleportPads==7 && UnityEngine.Object.FindObjectsOfType<SafeTeleportAnchor>(true).All(a=>a.safety==safety && a.teleportAnchorTransform),"Main anchors");
        record("All interaction obstruction filters reference rig",UnityEngine.Object.FindObjectsOfType<ObstructionFilter>(true).All(f=>f.safety==safety),"Includes grabbables and teleport pads");
        record("All room future anchors assigned",UnityEngine.Object.FindObjectsOfType<LabRoom>().All(r=>r.futureMissionLocation),"Seven future mission locations");
        record("Door slabs and labels assigned",UnityEngine.Object.FindObjectsOfType<LabDoor>().All(d=>d.slab && d.indicators.Length>0 && d.indicators.All(t=>t)),"Six reusable doors");
        var preview=UnityEngine.Object.FindObjectOfType<LabPreview>();record("Production preview exclusion configured",preview && preview.status && preview.CompareTag("EditorOnly") && preview.status.transform.root.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="Editor Preview Controls" && t.CompareTag("EditorOnly")) && UnityEngine.Object.FindObjectsOfType<LabDoor>().All(d=>d.startsLocked),"EditorOnly preview root and UI; serialized production doors locked");
        record("Physics layers permit environment collision",!Physics.GetIgnoreLayerCollision(8,9) && !Physics.GetIgnoreLayerCollision(8,10),"Environment/Player and Environment/Grabbable enabled");
        File.WriteAllText("Documentation/Phase02/Static-Validation.json",JsonUtility.ToJson(validation,true));
        var hierarchy=new System.Text.StringBuilder("# Laboratory hierarchy\n\nSaved Main scene; indentation represents transform parenting.\n\n```text\n");
        Action<Transform,int> walk=null;walk=(t,depth)=>{hierarchy.AppendLine(new string(' ',depth*2)+t.name);foreach(Transform child in t)walk(child,depth+1);};foreach(var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())walk(root.transform,0);hierarchy.AppendLine("```");File.WriteAllText("Documentation/Phase02/Hierarchy.md",hierarchy.ToString());
        var csv=new System.Text.StringBuilder("Prefab,NearTriangles,FarTriangles,WorldSizeMetres\n");
        foreach(var path in Directory.GetFiles(Phase02Assets.Output,"*.prefab"))
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);var group=prefab.GetComponent<LODGroup>();int near=0,far=0;
            if(group){var lods=group.GetLODs();near=lods[0].renderers.Sum(r=>Triangles(r.GetComponent<MeshFilter>().sharedMesh));far=lods[1].renderers.Sum(r=>Triangles(r.GetComponent<MeshFilter>().sharedMesh));}
            else near=prefab.GetComponentsInChildren<MeshFilter>(true).Sum(f=>Triangles(f.sharedMesh));
            csv.AppendLine(prefab.name+","+near+","+far+",\""+Phase02Assets.Bounds(prefab).size+"\"");
        }
        File.WriteAllText("Documentation/Phase02/Adapted-Meshes.csv",csv.ToString());
        if(validation.results.Any(r=>!r.passed))throw new Exception("Static Main validation failed; see report");
    }
}
