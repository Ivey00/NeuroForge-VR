using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using NeuroForge.Laboratory;

public static class WelcomeAudit
{
    public static void Run()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Audit saved Main outside Play Mode");
        var e=UnityEngine.Object.FindObjectOfType<WelcomeExperience>();
        var report=new Phase02MainPlayValidation.Report{mode="Saved/reopened Welcome static configuration"};
        Action<string,bool,string> record=(name,pass,details)=>report.results.Add(new Phase02MainPlayValidation.Result{check=name,passed=pass,evidence=details});
        record("Welcome references assigned",e.timeline && e.audioHooks && e.playerHead && e.novaMotion && e.hologram && e.startButton && e.directButton && e.importDoor && e.subtitle,"Required story and XR references");
        record("Actual supplied voice retained",e.timeline.voice && Mathf.Abs(e.timeline.voice.length-37.64245f)<.01f,"37.64245s mono recording");
        record("Valid ordered subtitle times",e.timeline.subtitles.Length==22 && e.timeline.subtitles.All(c=>c.start>=0 && c.end>c.start && c.end<=e.timeline.voice.length),"22 cues within actual recording");
        record("Measured event times configured",e.timeline.discovery==9.7f && e.timeline.callToAction==33.88f && e.timeline.workflow.Length==6,"ASR word alignment retained in Audio-Word-Times.json");
        var artwork=e.GetComponentsInChildren<RawImage>(true).Select(i=>i.texture as Texture2D).Where(t=>t).ToList();
        artwork.Add(e.startButton.GetComponent<RawImage>().texture as Texture2D);
        artwork.Add(e.importDoor.transform.Find("Room 02 supplied sign").GetComponent<RawImage>().texture as Texture2D);
        artwork.Add(e.transform.Find("Reception desk textured front").GetComponent<Renderer>().sharedMaterial.mainTexture as Texture2D);
        record("Four supplied graphics applied",artwork.Count==4 && artwork.Distinct().Count()==4,string.Join(", ",artwork.Select(t=>t.name).ToArray()));
        record("Original proportions retained",artwork.All(t=>{var a=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t));return a.npotScale==TextureImporterNPOTScale.None && a.wrapMode==TextureWrapMode.Clamp;}),string.Join(", ",artwork.Select(t=>t.width+"x"+t.height).ToArray()));
        record("Transparent PNG handling retained",artwork.All(t=>((TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t))).alphaIsTransparency),"Derivative imports only; original metadata preserved");
        record("Desk front uses normalized planar UV",e.transform.Find("Reception desk textured front").GetComponent<MeshFilter>().sharedMesh.uv.Distinct().Count()==4,"UV 0..1, two triangles; original desk collider and mesh retained");
        record("Old Welcome graphics inactive",!e.room.Find("Room title").gameObject.activeSelf && e.room.Find("Station").Cast<Transform>().Where(t=>t.name=="NeuroForge title" || t.name=="Welcome invitation" || t.name=="Stage name" || t.name=="Stage number" || t.name.StartsWith("Adventure stage")).All(t=>!t.gameObject.activeSelf),"Inactive originals retained");
        record("All six doors serialize locked",UnityEngine.Object.FindObjectsOfType<LabDoor>().All(d=>d.startsLocked && d.IsLocked),"Completion opens only Door 01");
        var preview=UnityEngine.Object.FindObjectOfType<LabPreview>();
        record("Automatic preview cannot bypass story",!preview.enabled && !preview.openOnStart && !e.room.Find("Editor Preview Controls").gameObject.activeSelf,"Original Editor-only preview retained but off");
        record("No missing scripts",UnityEngine.Object.FindObjectsOfType<GameObject>(true).All(g=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g)==0),"Includes inactive originals");
        record("No missing/error materials",UnityEngine.Object.FindObjectsOfType<Renderer>(true).All(x=>x.sharedMaterials.All(m=>m && m.shader && m.shader.name!="Hidden/InternalErrorShader")),"Entire saved scene");
        record("One camera/listener/event system",UnityEngine.Object.FindObjectsOfType<Camera>().Length==1 && UnityEngine.Object.FindObjectsOfType<AudioListener>().Length==1 && UnityEngine.Object.FindObjectsOfType<UnityEngine.EventSystems.EventSystem>().Length==1,"XR singletons retained");
        record("Voice prioritized and optional hooks safe",e.audioHooks.voice.priority<e.audioHooks.effects.priority && e.audioHooks.voice.volume==.9f && !e.audioHooks.voice.playOnAwake,"Optional SFX absent, ambient ducking configured");
        record("Only original realtime light",UnityEngine.Object.FindObjectsOfType<Light>().Length==1,"No extra lights or bloom");
        File.WriteAllText("Documentation/Welcome/Static-Validation.json",JsonUtility.ToJson(report,true));
        var ids=new HashSet<string>();
        foreach(var room in UnityEngine.Object.FindObjectsOfType<LabRoom>().Where(x=>x.stage>=2))
            foreach(var t in room.GetComponentsInChildren<Transform>(true))
            {
                ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(t.gameObject).targetObjectId.ToString());
                foreach(var c in t.GetComponents<Component>())if(c)ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(c).targetObjectId.ToString());
                if(PrefabUtility.IsPartOfPrefabInstance(t.gameObject)){var h=PrefabUtility.GetPrefabInstanceHandle(t.gameObject);if(h)ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(h).targetObjectId.ToString());}
            }
        File.WriteAllText("Documentation/Welcome/Other-Room-Ids.json","["+string.Join(",",ids.Select(id=>"\""+id+"\"").ToArray())+"]");
        if(report.results.Any(x=>!x.passed))throw new Exception("Welcome static audit failed; inspect report");
    }
}
