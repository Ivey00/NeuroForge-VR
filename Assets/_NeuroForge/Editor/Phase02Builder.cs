using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;
using TMPro;
using NeuroForge.XR;
using NeuroForge.Laboratory;

public static partial class Phase02Builder
{
    public const float Cell=6.6f;
    public static readonly Vector3[] Centers={new Vector3(0,0,0),new Vector3(Cell,0,0),new Vector3(2*Cell,0,0),new Vector3(3*Cell,0,0),new Vector3(3*Cell,0,Cell),new Vector3(2*Cell,0,Cell),new Vector3(Cell,0,Cell)};
    public static readonly string[] Titles={"WELCOME","DATA IMPORT","DATA CLEANING","EDA LAB","DATA SPLIT","MODEL TRAINING","EVALUATION"};
    static Material white,mint,violet,orange,yellow,sky,ink;
    static readonly Color Ink=new Color(.012f,.045f,.05f);
    static Material[] accents;
    static PlayerSafety safety;
    static Transform architecture;
    public static Material Material(string name,string hex)
    {
        var path="Assets/_NeuroForge/Materials/Laboratory/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}ColorUtility.TryParseHtmlString(hex,out var color);m.color=color;m.SetFloat("_Smoothness",.15f);return m;
    }
    static void Palette()
    {white=Material("WarmWhite","#F5F3ED");mint=Material("Mint","#48C9B0");violet=Material("Violet","#A78BFA");orange=Material("Orange","#FFB45C");yellow=Material("Yellow","#F8D866");sky=Material("Sky","#86C9F4");ink=Material("Ink","#183D43");accents=new[]{mint,sky,orange,violet,mint,yellow,sky};}
    public static GameObject Shape(Transform parent,string name,PrimitiveType type,Vector3 position,Vector3 size,Material material,bool solid=false)
    {
        var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=position;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=material;g.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        var old=g.GetComponent<Collider>();UnityEngine.Object.DestroyImmediate(old);
        if(solid){g.layer=8;if(type==PrimitiveType.Cube)g.AddComponent<BoxCollider>();else if(type==PrimitiveType.Cylinder){var collider=g.AddComponent<CapsuleCollider>();collider.radius=.5f;collider.height=2;}else if(type==PrimitiveType.Sphere)g.AddComponent<SphereCollider>();else g.AddComponent<BoxCollider>();}
        return g;
    }
    public static TextMeshPro Text(Transform parent,string name,string value,Vector3 position,Vector2 size,float fontSize=2.2f,Quaternion? rotation=null)
    {
        var g=new GameObject(name,typeof(TextMeshPro));g.transform.SetParent(parent,false);g.transform.localPosition=position;g.transform.localRotation=rotation??Quaternion.identity;
        var text=g.GetComponent<TextMeshPro>();text.font=TMP_Settings.defaultFontAsset;text.text=value;text.fontSize=fontSize;text.fontStyle=FontStyles.Bold;text.fontWeight=FontWeight.Bold;text.color=Ink;text.alignment=TextAlignmentOptions.Center;text.rectTransform.sizeDelta=size;text.enableWordWrapping=true;text.overflowMode=TextOverflowModes.Overflow;return text;
    }
    static GameObject Empty(Transform parent,string name,Vector3 local)
    {var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=local;return g;}
    [MenuItem("NeuroForge/Phase 02/1 Build circulation blockout")]
    public static void BuildBlockout()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before building the laboratory.");
        Palette();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("NeuroForge Laboratory");architecture=Empty(root.transform,"Architecture",Vector3.zero).transform;
        var rooms=Empty(root.transform,"Seven Rooms",Vector3.zero).transform;
        for(int i=0;i<7;i++)
        {
            var room=Empty(rooms,$"Room {i+1:00} - {Titles[i]}",Centers[i]);var marker=room.AddComponent<LabRoom>();marker.stage=i+1;marker.title=Titles[i];marker.circulationPoint=Centers[i];
            Shape(room.transform,"Floor",PrimitiveType.Cube,new Vector3(0,-.12f,0),new Vector3(Cell,.24f,Cell),white,true);
            // A rim and rounded corner columns make each space legible without huge panels.
            foreach(var x in new[]{-3.15f,3.15f})foreach(var z in new[]{-3.15f,3.15f})Shape(room.transform,"Rounded corner column",PrimitiveType.Capsule,new Vector3(x,1.35f,z),new Vector3(.16f,1.35f,.16f),accents[i]);
            bool sideTitle=i==0 || i==3;
            Text(room.transform,"Room title",sideTitle?$"{i+1:00}\n{Titles[i]}":$"{i+1:00}  {Titles[i]}",new Vector3(sideTitle?-2.1f:0,sideTitle?2.14f:2.4f,3.16f),new Vector2(sideTitle?1.9f:5.4f,sideTitle?.85f:.55f),sideTitle?2.5f:3.2f);
            Shape(room.transform,"Color identity rail",PrimitiveType.Cube,new Vector3(sideTitle?-2.1f:0,2.68f,3.13f),new Vector3(sideTitle?1.9f:5.7f,.09f,.06f),accents[i]);
            Text(room.transform,"Floor room number",(i+1).ToString("00"),new Vector3(-2.1f,.015f,-1.5f),new Vector2(.85f,.6f),4f,Quaternion.Euler(90,0,0));
            marker.futureMissionLocation=Empty(room.transform,"Future Mission Location",new Vector3(0,1.05f,1.25f)).transform;
            if(i<6)FloorArrows(room.transform,(Centers[i+1]-Centers[i]).normalized,accents[i]);
        }
        var doors=new List<LabDoor>();
        for(int i=0;i<7;i++)foreach(var direction in new[]{Vector3.right,Vector3.left,Vector3.forward,Vector3.back})
        {
            int neighbor=Array.FindIndex(Centers,p=>Vector3.Distance(p,Centers[i]+direction*Cell)<.1f);if(neighbor>=0 && i>neighbor)continue;
            var edge=Empty(architecture,"Boundary "+(i+1)+" "+direction,Centers[i]+direction*(Cell*.5f));edge.transform.rotation=Quaternion.LookRotation(direction);
            bool connection=neighbor>=0 && Mathf.Abs(i-neighbor)==1;
            if(!connection)Shape(edge.transform,"Solid wall",PrimitiveType.Cube,new Vector3(0,1.4f,0),new Vector3(Cell,2.8f,.18f),white,true);
            else
            {
                float piece=(Cell-2.05f)/2;
                foreach(var sign in new[]{-1,1})Shape(edge.transform,"Door side wall",PrimitiveType.Cube,new Vector3(sign*(1.025f+piece*.5f),1.4f,0),new Vector3(piece,2.8f,.18f),white,true);
                Shape(edge.transform,"Door lintel",PrimitiveType.Cube,new Vector3(0,2.55f,0),new Vector3(2.05f,.5f,.18f),white,true);
                var doorRoot=Empty(edge.transform,$"Door {doors.Count+1:00} - {i+1:00} to {neighbor+1:00}",Vector3.zero);
                var slab=Shape(doorRoot.transform,"Locked slab",PrimitiveType.Cube,new Vector3(0,1.13f,0),new Vector3(2.02f,2.26f,.16f),accents[neighbor],true);
                Shape(slab.transform,"Vertical door seam",PrimitiveType.Cube,new Vector3(0,0,-.52f),new Vector3(.012f,.86f,.02f),white);
                foreach(var x in new[]{-1.12f,1.12f})Shape(doorRoot.transform,"Rounded door post",PrimitiveType.Capsule,new Vector3(x,1.16f,0),new Vector3(.18f,1.16f,.26f),mint);
                Shape(doorRoot.transform,"Door frame crown",PrimitiveType.Cube,new Vector3(0,2.36f,0),new Vector3(2.45f,.16f,.28f),mint);
                var states=new List<TMP_Text>();
                foreach(var side in new[]{-1,1})
                {
                    var rotation=side<0?Quaternion.identity:Quaternion.Euler(0,180,0);
                    int destination=side<0?neighbor:i;
                    Text(doorRoot.transform,"Next room number",$"{destination+1:00}  {Titles[destination]}",new Vector3(0,2.63f,side*.14f),new Vector2(2.65f,.4f),2.0f,rotation);
                    states.Add(Text(doorRoot.transform,"Door state","LOCKED",new Vector3(0,2.36f,side*.17f),new Vector2(1.7f,.23f),1.4f,rotation));
                }
                var door=doorRoot.AddComponent<LabDoor>();door.slab=slab;door.indicators=states.ToArray();doors.Add(door);
                PrefabUtility.SaveAsPrefabAsset(doorRoot,"Assets/_NeuroForge/Prefabs/Laboratory/Door_"+(doors.Count)+".prefab");
            }
            Shape(edge.transform,"Low wall trim",PrimitiveType.Cube,new Vector3(0,.12f,0),new Vector3(Cell,.12f,.23f),accents[i]);
            // Trim must not cross a doorway.
            if(connection)UnityEngine.Object.DestroyImmediate(edge.transform.Find("Low wall trim").gameObject);
            Shape(edge.transform,"Ceiling edge",PrimitiveType.Cube,new Vector3(0,2.86f,0),new Vector3(Cell,.12f,.28f),white);
        }
        var setup=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_NeuroForge/Prefabs/NeuroForge_XROrigin.prefab"));setup.name="Validated XR Player";
        safety=setup.GetComponentInChildren<PlayerSafety>();safety.transform.position=new Vector3(0,.03f,-1.5f);
        var sim=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThirdParty/XRI/XR Device Simulator/XR Device Simulator.prefab"));sim.name="Desktop Simulator - Editor Only";sim.tag="EditorOnly";sim.GetComponent<UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator>().deviceSimulatorUI=null;
        var preview=Empty(root.transform,"EDITOR PREVIEW - F8 open or lock all rooms",Vector3.zero);preview.tag="EditorOnly";preview.AddComponent<LabPreview>().doors=doors.ToArray();
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.73f,.78f,.76f);RenderSettings.fog=false;
        var sun=new GameObject("Soft laboratory daylight").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.1f;sun.shadows=LightShadows.None;sun.transform.rotation=Quaternion.Euler(55,-25,0);
        EditorSceneManager.SaveScene(scene,"Assets/_NeuroForge/Scenes/NeuroForge_Main.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/_NeuroForge/Scenes/NeuroForge_Main.unity",true)};AssetDatabase.SaveAssets();
    }
    static void FloorArrows(Transform room,Vector3 direction,Material material)
    {
        var root=Empty(room,"Follow this route",Vector3.zero);root.transform.rotation=Quaternion.LookRotation(direction);
        for(int i=0;i<3;i++)
        {
            float z=1.25f+i*.55f;Shape(root.transform,"Arrow stem",PrimitiveType.Cube,new Vector3(0,.012f,z),new Vector3(.08f,.012f,.3f),material);
            var head=new GameObject("Arrow head",typeof(MeshFilter),typeof(MeshRenderer));head.transform.SetParent(root.transform,false);head.transform.localPosition=new Vector3(0,.02f,z+.15f);var mesh=new Mesh();mesh.vertices=new[]{new Vector3(-.2f,0,0),new Vector3(0,0,.26f),new Vector3(.2f,0,0)};mesh.triangles=new[]{0,1,2};mesh.RecalculateNormals();
            string path="Assets/_NeuroForge/Settings/LabArrow.asset";var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(!existing){AssetDatabase.CreateAsset(mesh,path);existing=mesh;}else UnityEngine.Object.DestroyImmediate(mesh);head.GetComponent<MeshFilter>().sharedMesh=existing;head.GetComponent<Renderer>().sharedMaterial=material;
        }
    }
    public static void Capture(string name,Vector3 position,Vector3 lookAt,int width=1440,int height=900)
    {
        var cameraObject=new GameObject("Temporary documentation camera");var camera=cameraObject.AddComponent<Camera>();camera.enabled=false;camera.transform.position=position;camera.transform.LookAt(lookAt);camera.fieldOfView=67;camera.nearClipPlane=.03f;camera.farClipPlane=80;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.86f,.92f,.92f);
        var target=RenderTexture.GetTemporary(width,height,24);camera.targetTexture=target;camera.Render();var previous=RenderTexture.active;RenderTexture.active=target;var texture=new Texture2D(width,height,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,width,height),0,0);texture.Apply();File.WriteAllBytes("Documentation/Phase02/Screenshots/"+name+".png",texture.EncodeToPNG());RenderTexture.active=previous;camera.targetTexture=null;RenderTexture.ReleaseTemporary(target);UnityEngine.Object.DestroyImmediate(texture);UnityEngine.Object.DestroyImmediate(cameraObject);
    }
    [MenuItem("NeuroForge/Phase 02/Explore Main in Play Mode")]
    public static void Preview()
    {
        if(EditorApplication.isPlaying){UnityEngine.Object.FindObjectOfType<LabPreview>()?.Toggle();return;}
        EditorSceneManager.SaveOpenScenes();EditorSceneManager.OpenScene("Assets/_NeuroForge/Scenes/NeuroForge_Main.unity");EditorApplication.isPlaying=true;
    }
}
