using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Editor authoring/measurement only. No runtime renderer, XR or gameplay override.
public static class WallColorAccuracy
{
    public const string MaterialPath="Assets/_NeuroForge/Materials/Architecture/SharedWallColor.mat";
    public const string Documentation="Documentation/Rendering/WhiteWalls/";
    static readonly string[] Names={"Solid wall","Door side wall","Door lintel","Warm wall skin","Door-side warm skin","Above doorway warm skin","Mint interior skin","Mint door-side skin","Mint door crown skin"};
    static readonly string[] Colors={"#FFFFFF","#B5D8C8","#F5B8CC","#FFD54F","#4285F4"};
    public static Renderer[] Walls()=>UnityEngine.Object.FindObjectsOfType<Renderer>(true).Where(r=>r.gameObject.scene==UnityEngine.SceneManagement.SceneManager.GetActiveScene() && Names.Contains(r.name)).ToArray();
    static void Save(object value,string file){File.WriteAllText(Documentation+file,Newtonsoft.Json.JsonConvert.SerializeObject(value,Newtonsoft.Json.Formatting.Indented));}
    public static void Snapshot()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Snapshot outside Play Mode");
        Directory.CreateDirectory(Documentation);var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var walls=Walls();
        Save(walls.Select(r=>new{id=GlobalObjectId.GetGlobalObjectIdSlow(r).targetObjectId.ToString(),path=PathOf(r.transform),materials=r.sharedMaterials.Select(m=>AssetDatabase.GetAssetPath(m)).ToArray()}).ToArray(),"Wall-Assignments-Before.json");
        Save(UnityEngine.Object.FindObjectsOfType<Renderer>(true).Where(r=>r.gameObject.scene==scene && !walls.Contains(r)).Select(r=>new{id=GlobalObjectId.GetGlobalObjectIdSlow(r).ToString(),path=PathOf(r.transform),materials=r.sharedMaterials.Select(m=>AssetDatabase.GetAssetPath(m)).ToArray()}).ToArray(),"Nonwall-Assignments-Before.json");
        var ids=new List<string>();foreach(var go in UnityEngine.Object.FindObjectsOfType<GameObject>(true).Where(g=>g.scene==scene)){ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(go).targetObjectId.ToString());foreach(var c in go.GetComponents<Component>())if(c && !walls.Contains(c as Renderer))ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(c).targetObjectId.ToString());var handle=PrefabUtility.GetPrefabInstanceHandle(go);if(handle)ids.Add(GlobalObjectId.GetGlobalObjectIdSlow(handle).targetObjectId.ToString());}
        Save(ids.Distinct().ToArray(),"Protected-Ids.json");
    }
    static string PathOf(Transform t)=>string.Join("/",t.GetComponentsInParent<Transform>(true).Reverse().Select(p=>p.name).ToArray());
    [MenuItem("NeuroForge/Rendering/Apply shared white walls")]
    public static void Apply()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Apply outside Play Mode");
        Directory.CreateDirectory(Path.GetDirectoryName(MaterialPath));AssetDatabase.Refresh();var shader=Shader.Find("Universal Render Pipeline/Unlit");if(!shader)throw new Exception("Installed URP Unlit shader not found");
        var wall=AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);if(!wall){wall=new Material(shader);AssetDatabase.CreateAsset(wall,MaterialPath);}wall.shader=shader;wall.SetColor("_BaseColor",Color.white);wall.SetTexture("_BaseMap",null);wall.SetFloat("_Surface",0);wall.renderQueue=(int)RenderQueue.Geometry;EditorUtility.SetDirty(wall);
        var walls=Walls();if(walls.Length==0)throw new Exception("No architectural wall faces found");foreach(var renderer in walls){renderer.sharedMaterials=Enumerable.Repeat(wall,renderer.sharedMaterials.Length).ToArray();EditorUtility.SetDirty(renderer);}
        // Neutralize the ambient hue at the SAME luminance; never compensate by
        // increasing the directional/ambient intensity or changing object albedos.
        var original=RenderSettings.ambientLight;float luminance=.2126f*original.r+.7152f*original.g+.0722f*original.b;
        RenderSettings.ambientLight=new Color(luminance,luminance,luminance,original.a);
        Save(new{walls=walls.Length,material=MaterialPath,shader=shader.name,color="#FFFFFF",ambientBefore=original.ToString("F5"),ambientAfter=RenderSettings.ambientLight.ToString("F5"),luminance=luminance,directionalIntensityUnchanged=true},"Applied.json");
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());AssetDatabase.SaveAssets();
    }
    [Serializable] public class Measurement
    {
        public string view,hex;public int[] expected,wall,image;public int wallError,imageError,wallImageError;public bool passed;
    }
    static int[] Bytes(Color32 c)=>new[]{(int)c.r,(int)c.g,(int)c.b};
    static int Error(int[] a,int[] b)=>Enumerable.Range(0,3).Max(i=>Math.Abs(a[i]-b[i]));
    static Color32 Pixel(Texture2D image,Camera camera,Vector3 center)
    {
        var p=camera.WorldToViewportPoint(center);if(p.z<=0 || p.x<.02f || p.x>.98f || p.y<.02f || p.y>.98f)throw new Exception("Reference patch outside camera: "+p);
        return image.GetPixel(Mathf.Clamp(Mathf.RoundToInt(p.x*image.width),1,image.width-2),Mathf.Clamp(Mathf.RoundToInt(p.y*image.height),1,image.height-2));
    }
    public static Measurement[] Measure(bool before=false,bool gameOnly=false)
    {
        Directory.CreateDirectory(Documentation);var wall=before?new Material(Walls().SelectMany(r=>r.sharedMaterials).First(m=>m.shader.name=="Universal Render Pipeline/Lit" && m.GetColor("_BaseColor")==Color.white)):AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if(!wall)throw new Exception("Shared wall material missing");Color saved=wall.GetColor("_BaseColor");
        var room=UnityEngine.Object.FindObjectsOfType<NeuroForge.Laboratory.LabRoom>().Single(r=>r.stage==3).transform;
        var holder=new GameObject("TEMP color reference — removed after measurement");
        var patch=GameObject.CreatePrimitive(PrimitiveType.Cube);patch.name="Measured wall material";patch.transform.SetParent(holder.transform);patch.transform.position=room.TransformPoint(new Vector3(-.32f,1.7f,3.13f));patch.transform.localScale=new Vector3(.50f,.65f,.015f);UnityEngine.Object.DestroyImmediate(patch.GetComponent<Collider>());patch.GetComponent<Renderer>().sharedMaterial=wall;patch.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        var panel=new GameObject("sRGB educational image reference",typeof(RectTransform),typeof(Canvas),typeof(RawImage));panel.transform.SetParent(holder.transform);panel.transform.position=room.TransformPoint(new Vector3(.32f,1.7f,3.12f));panel.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;var graphic=panel.GetComponent<RawImage>();graphic.color=Color.white;graphic.raycastTarget=false;graphic.rectTransform.sizeDelta=new Vector2(500,650);graphic.rectTransform.localScale=Vector3.one*.001f;
        var texture=new Texture2D(8,8,TextureFormat.RGBA32,false,false);texture.filterMode=FilterMode.Point;graphic.texture=texture;
        var measurements=new List<Measurement>();var cameras=new List<Camera>{Camera.main};if(!gameOnly && SceneView.lastActiveSceneView)cameras.Add(SceneView.lastActiveSceneView.camera);
        try
        {
            foreach(var camera in cameras)
            {
                var position=camera.transform.localPosition;var rotation=camera.transform.localRotation;var target=camera.targetTexture;var stereo=camera.stereoTargetEye;bool ortho=camera.orthographic;
                var rt=new RenderTexture(1000,650,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);rt.antiAliasing=4;rt.Create();var previous=RenderTexture.active;
                try
                {
                    camera.transform.SetPositionAndRotation(room.TransformPoint(new Vector3(0,1.7f,1.5f)),room.rotation);camera.orthographic=false;camera.stereoTargetEye=StereoTargetEyeMask.None;camera.targetTexture=rt;
                    foreach(string hex in Colors)
                    {
                        Color c;ColorUtility.TryParseHtmlString(hex,out c);wall.SetColor("_BaseColor",c);texture.SetPixels(Enumerable.Repeat(c,64).ToArray());texture.Apply();Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;
                        var frame=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false,false);frame.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);frame.Apply();
                        var expected=Bytes((Color32)c);var a=Bytes(Pixel(frame,camera,patch.transform.position));var b=Bytes(Pixel(frame,camera,panel.transform.position));
                        var m=new Measurement{view=camera==Camera.main?"Game/XR camera":"Scene View camera",hex=hex,expected=expected,wall=a,image=b,wallError=Error(expected,a),imageError=Error(expected,b),wallImageError=Error(a,b)};m.passed=m.wallError<=2 && m.imageError<=2 && m.wallImageError<=2;measurements.Add(m);
                        string mode=before?"Before":EditorApplication.isPlaying?"Play":"Editor";File.WriteAllBytes(Documentation+mode+"-"+(camera==Camera.main?"Game":"Scene")+"-"+hex.Substring(1)+".png",frame.EncodeToPNG());UnityEngine.Object.DestroyImmediate(frame);
                    }
                    if(!before)
                    {
                        var artwork=MeasureArtwork(camera,wall,graphic,patch.transform.position,rt);if(artwork!=null)measurements.Add(artwork);
                        graphic.texture=texture;graphic.uvRect=new Rect(0,0,1,1);
                    }
                }
                finally{camera.targetTexture=target;camera.stereoTargetEye=stereo;camera.orthographic=ortho;camera.transform.localPosition=position;camera.transform.localRotation=rotation;RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);}
            }
        }
        finally{wall.SetColor("_BaseColor",saved);UnityEngine.Object.DestroyImmediate(holder);UnityEngine.Object.DestroyImmediate(texture);if(before)UnityEngine.Object.DestroyImmediate(wall);}
        Save(measurements,before?"Pixels-Before.json":EditorApplication.isPlaying?"Pixels-Play.json":"Pixels-Editor.json");
        if(!before && measurements.Any(m=>!m.passed))throw new Exception("Color measurements exceed 2/255 tolerance; see pixel report");return measurements.ToArray();
    }
    static Measurement MeasureArtwork(Camera camera,Material wall,RawImage graphic,Vector3 wallCenter,RenderTexture target)
    {
        var experience=UnityEngine.Object.FindObjectOfType<NeuroForge.Laboratory.CleaningExperience>();var source=experience.explanationImages[0].texture as Texture2D;
        var readable=new Texture2D(2,2,TextureFormat.RGBA32,false,false);readable.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(source)));var pixels=readable.GetPixels32();int index=-1;
        for(int y=2;y<readable.height-2 && index<0;y++)for(int x=2;x<readable.width-2 && index<0;x++)
        {
            var p=pixels[y*readable.width+x];if(p.r!=255 || p.g!=255 || p.b!=255 || p.a!=255)continue;bool white=true;
            for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var q=pixels[(y+dy)*readable.width+x+dx];white&=q.r>=253 && q.g>=253 && q.b>=253 && q.a==255;}
            if(white)index=y*readable.width+x;
        }
        if(index<0){UnityEngine.Object.DestroyImmediate(readable);Save(new{literalWhiteFound=false,note="Supplied artwork contains no flat pure-white patch; retain its original colors"},"Artwork-White-Note.json");return null;}
        graphic.texture=source;graphic.uvRect=new Rect(((index%readable.width)+.5f)/readable.width,((index/readable.width)+.5f)/readable.height,0,0);wall.SetColor("_BaseColor",Color.white);Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;
        var frame=new Texture2D(target.width,target.height,TextureFormat.RGB24,false,false);frame.ReadPixels(new Rect(0,0,target.width,target.height),0,0);frame.Apply();var a=Bytes(Pixel(frame,camera,wallCenter));var b=Bytes(Pixel(frame,camera,graphic.transform.position));var expected=new[]{255,255,255};
        var m=new Measurement{view=camera==Camera.main?"Game/XR camera":"Scene View camera",hex="Actual supplied artwork white",expected=expected,wall=a,image=b,wallError=Error(expected,a),imageError=Error(expected,b),wallImageError=Error(a,b)};m.passed=m.wallError<=2 && m.imageError<=4 && m.wallImageError<=4;
        string mode=EditorApplication.isPlaying?"Play":"Editor";Save(new{asset=AssetDatabase.GetAssetPath(source),pixelX=index%readable.width,pixelY=index/readable.width,measurement=m},"Artwork-"+mode+"-"+(camera==Camera.main?"Game":"Scene")+".json");
        UnityEngine.Object.DestroyImmediate(frame);UnityEngine.Object.DestroyImmediate(readable);return m;
    }
    public static void ValidateSaved()
    {
        if(EditorApplication.isPlaying)throw new Exception("Validate saved scene outside Play Mode");var wall=AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);var report=new Phase01Validation.Report{mode="Saved wall material, UI color path and preserved lit assets"};Action<string,bool,string> check=(n,p,d)=>report.results.Add(new Phase01Validation.Result{check=n,passed=p,evidence=d});
        var walls=Walls();check("All architectural walls share one white material",walls.Length==48 && walls.All(r=>r.sharedMaterials.All(m=>m==wall)) && wall.GetColor("_BaseColor")==Color.white,"48 wall faces/skins/lintels; decorative trims and columns excluded");
        check("Installed opaque URP Unlit",wall.shader.name=="Universal Render Pipeline/Unlit" && wall.GetTexture("_BaseMap")==null && wall.GetFloat("_Surface")==0,"Predictable Base Map color, no light tint or shading");
        var before=Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText(Documentation+"Nonwall-Assignments-Before.json"));var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var all=UnityEngine.Object.FindObjectsOfType<Renderer>(true).Where(r=>r.gameObject.scene==scene).ToDictionary(r=>GlobalObjectId.GetGlobalObjectIdSlow(r).ToString(),r=>r);bool same=true;
        foreach(var item in before){string id=(string)item["id"];var renderer=all[id];same&=renderer.sharedMaterials.Select(m=>AssetDatabase.GetAssetPath(m)).SequenceEqual(item["materials"].Select(m=>(string)m));}
        check("Non-wall material assignments unchanged",same,"Floors, ceilings, furniture, machines, doors, props and decorative trims");
        check("Neutral ambient hue",Mathf.Abs(RenderSettings.ambientLight.r-RenderSettings.ambientLight.g)<.00001f && Mathf.Abs(RenderSettings.ambientLight.g-RenderSettings.ambientLight.b)<.00001f,"Original luminance retained; no intensity boost");
        check("No new grading, AO or fog",UnityEngine.Object.FindObjectsOfType<Volume>(true).Length==0 && !RenderSettings.fog,"No new post-processing or lighting features");
        check("Linear color space retained",PlayerSettings.colorSpace==ColorSpace.Linear,"Correct linear-light rendering; no Gamma workaround");
        var experience=UnityEngine.Object.FindObjectOfType<NeuroForge.Laboratory.CleaningExperience>();bool imagePath=true;
        foreach(var image in experience.explanationImages){var importer=AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(image.texture)) as TextureImporter;imagePath&=image.color==Color.white && image.material.shader.name=="UI/Default" && importer && importer.sRGBTexture && importer.npotScale==TextureImporterNPOTScale.None && importer.mipmapEnabled;}
        check("Educational images keep sRGB, white tint and UI Unlit",imagePath,"Original pixels/proportions preserved, lit independently of room lights");
        var machinery=experience.GetComponentsInChildren<Renderer>(true).Where(r=>r.GetComponent<MeshFilter>() && !walls.Contains(r) && !r.GetComponent<TMPro.TMP_Text>()).ToArray();
        check("Furniture keeps URP Lit shading",machinery.Length>0 && machinery.SelectMany(r=>r.sharedMaterials).All(m=>m && m.shader.name=="Universal Render Pipeline/Lit"),machinery.Length+" mesh renderers in the furnished cleaning room retain Lit shading");
        Save(report,"Static-Validation.json");if(report.results.Any(r=>!r.passed))throw new Exception("Saved wall validation failed");
    }
    public static void CaptureRooms()
    {
        var camera=Camera.main;var position=camera.transform.localPosition;var rotation=camera.transform.localRotation;var target=camera.targetTexture;var stereo=camera.stereoTargetEye;var previous=RenderTexture.active;
        var rt=new RenderTexture(1200,800,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);rt.antiAliasing=4;rt.Create();
        try
        {
            camera.targetTexture=rt;camera.stereoTargetEye=StereoTargetEyeMask.None;
            foreach(var room in UnityEngine.Object.FindObjectsOfType<NeuroForge.Laboratory.LabRoom>().OrderBy(r=>r.stage))
            {
                Vector3 view=room.stage==3?new Vector3(-1.7f,1.65f,.8f):new Vector3(0,1.65f,-1.7f);
                Vector3 aim=room.stage==3?new Vector3(-1.7f,1.6f,2.45f):new Vector3(0,1.5f,1.8f);
                camera.transform.position=room.transform.TransformPoint(view);camera.transform.LookAt(room.transform.TransformPoint(aim));Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;
                var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false,false);image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();File.WriteAllBytes(Documentation+"Room-"+room.stage.ToString("00")+"-After.png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
            }
        }
        finally{camera.targetTexture=target;camera.stereoTargetEye=stereo;camera.transform.localPosition=position;camera.transform.localRotation=rotation;RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);}
    }
}
