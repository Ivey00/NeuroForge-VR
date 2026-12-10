using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using NeuroForge.XR;
using NeuroForge.Laboratory;

public static class Room02Builder
{
    public const string Output="Assets/_NeuroForge/Materials/Room02";
    static Material yellow,blue,cream,green,ink;
    static Transform root;
    static GameObject Empty(Transform parent,string name,Vector3 position)
    {var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=position;return go;}
    static Material Paint(string name,string hex)
    {
        var path=Output+"/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Unlit"));AssetDatabase.CreateAsset(material,path);}
        ColorUtility.TryParseHtmlString(hex,out var c);material.SetColor("_BaseColor",c);EditorUtility.SetDirty(material);return material;
    }
    static GameObject Shape(Transform parent,string name,Vector3 point,Vector3 size,Material material,bool solid=false)
    {return Phase02Builder.Shape(parent,name,PrimitiveType.Cube,point,size,material,solid);}
    static TMP_Text Text(Transform parent,string name,string value,Vector3 point,Vector2 size,float font)
    {return Phase02Builder.Text(parent,name,value,point,size,font);}
    static GameObject Model(string name,Vector3 point,float scale=1,bool solid=false)
    {
        var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Phase02Assets.Output+"/"+name+".prefab"),root);go.transform.localPosition=point;go.transform.localScale*=scale;
        if(solid){var bounds=Phase02Assets.Bounds(go);var collider=go.AddComponent<BoxCollider>();collider.center=go.transform.InverseTransformPoint(bounds.center);collider.size=Vector3.Scale(bounds.size,new Vector3(1/go.transform.lossyScale.x,1/go.transform.lossyScale.y,1/go.transform.lossyScale.z));go.layer=8;}
        return go;
    }
    static Texture2D Texture()
    {
        var path=Output+"/DatasetSheet.png";File.Copy("Assets/_NeuroForge/UI/sheet-data-paper.png",path,true);AssetDatabase.ImportAsset(path);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=4096;importer.alphaIsTransparency=true;importer.wrapMode=TextureWrapMode.Clamp;importer.mipmapEnabled=true;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static void Graphic(Transform parent,string name,Texture2D texture,Vector3 point,float width)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Canvas),typeof(RawImage));go.transform.SetParent(parent,false);go.transform.localPosition=point;go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
        var rect=go.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(width*1000,width*1000*texture.height/texture.width);rect.localScale=Vector3.one*.001f;var image=go.GetComponent<RawImage>();image.texture=texture;image.raycastTarget=false;
    }
    static void Dataframe(DataImportExperience experience)
    {
        var panel=Empty(root,"Imported DataFrame",new Vector3(-3.16f,1.65f,2.0f));panel.transform.localRotation=Quaternion.Euler(0,-90,0);
        Shape(panel.transform,"Cream panel",Vector3.zero,new Vector3(1.8f,1.75f,.025f),cream);
        Text(panel.transform,"DataFrame heading","DATAFRAME",new Vector3(0,.75f,-.025f),new Vector2(1.65f,.18f),1.1f);
        string[] header={"#","Heures\nd'étude","Absences","Résultat"};float[] x={-.72f,-.32f,.2f,.69f};float[] w={.18f,.52f,.48f,.42f};
        for(int c=0;c<4;c++)Text(panel.transform,"Header "+c,header[c],new Vector3(x[c],.54f,-.025f),new Vector2(w[c],.25f),.72f);
        var rows=experience.dataset.Read();for(int r=0;r<rows.Count;r++)
        {
            var row=rows[r];int[] values={r+1,row.StudyHours,row.Absences,row.Result};
            for(int c=0;c<4;c++)Text(panel.transform,"Cell "+r+" "+c,values[c].ToString(),new Vector3(x[c],.36f-r*.078f,-.025f),new Vector2(w[c],.078f),.68f);
        }
        Text(panel.transform,"Dataset summary","10 rows · 3 columns · 2 features · 1 target",new Vector3(0,-.48f,-.025f),new Vector2(1.68f,.13f),.55f);
        Text(panel.transform,"Index explanation","# is display only. 0 = Fail · 1 = Pass",new Vector3(0,-.63f,-.025f),new Vector2(1.68f,.12f),.55f);
        Text(panel.transform,"Python instruction",StudentDataset.Python,new Vector3(0,-.78f,-.025f),new Vector2(1.75f,.15f),.55f);
        experience.dataframe=panel;panel.SetActive(false);
    }
    public static void Build()
    {
        if(EditorApplication.isPlaying || UnityEngine.Object.FindObjectOfType<DataImportExperience>())throw new InvalidOperationException("Open saved Main outside Play; do not rebuild authored Room 02");
        Directory.CreateDirectory(Output);AssetDatabase.Refresh();yellow=Paint("LightYellow","#FFF0AD");blue=Paint("Cerulean","#159BC4");cream=Paint("Cream","#FFF8DB");green=Paint("Success","#42C88B");ink=Paint("Ink","#183D43");
        var room=UnityEngine.Object.FindObjectsOfType<LabRoom>().Single(r=>r.stage==2);
        room.transform.Find("Station").gameObject.SetActive(false);room.transform.Find("Room title").gameObject.SetActive(false);room.transform.Find("Color identity rail").gameObject.SetActive(false);
        root=Empty(room.transform,"Data Import Experience",Vector3.zero).transform;
        room.transform.Find("Floor").GetComponent<Renderer>().sharedMaterial=cream;room.transform.Find("Ceiling").GetComponent<Renderer>().sharedMaterial=cream;
        foreach(Transform child in room.transform)if(child.name=="Rounded corner column")child.GetComponent<Renderer>().sharedMaterial=blue;
        // Interior skins preserve the opposite faces of shared walls in other rooms.
        foreach(var z in new[]{-3.195f,3.195f})Shape(root,"Warm wall skin",new Vector3(0,1.4f,z),new Vector3(6.35f,2.8f,.012f),yellow);
        foreach(var x in new[]{-3.195f,3.195f})
        {
            foreach(var z in new[]{-2.18f,2.18f})Shape(root,"Door-side warm skin",new Vector3(x,1.4f,z),new Vector3(.012f,2.8f,2.03f),yellow);
            Shape(root,"Above doorway warm skin",new Vector3(x,2.6f,0),new Vector3(.012f,.4f,2.35f),yellow);
        }
        foreach(var z in new[]{-3.16f,3.16f})Shape(root,"Cerulean wall border",new Vector3(0,.15f,z),new Vector3(6.25f,.12f,.025f),blue);
        var table=Model("Room02Table",new Vector3(0,0,1.8f),.88f,true);var top=Phase02Assets.Bounds(table).max.y;
        var holder=Model("Room02Holder",new Vector3(-.7f,top+.015f,1.8f),.58f/.68f);
        var box=Model("Room02Box",new Vector3(.6f,top+.015f,1.8f));var bounds=Phase02Assets.Bounds(box);var boxTop=room.transform.InverseTransformPoint(bounds.max).y;
        Shape(root,"Import box bottom",new Vector3(.6f,top+.04f,1.8f),new Vector3(.93f,.08f,.86f),cream,true);
        foreach(var dx in new[]{-.46f,.46f})Shape(root,"Import box side",new Vector3(.6f+dx,top+.35f,1.8f),new Vector3(.03f,.68f,.86f),cream,true).GetComponent<Renderer>().enabled=false;
        foreach(var dz in new[]{-.42f,.42f})Shape(root,"Import box side",new Vector3(.6f,top+.35f,1.8f+dz),new Vector3(.93f,.68f,.03f),cream,true).GetComponent<Renderer>().enabled=false;
        foreach(var dx in new[]{-.32f,.32f})Shape(root,"Slot rim collider",new Vector3(.6f+dx,boxTop,1.8f),new Vector3(.29f,.035f,.86f),blue,true).GetComponent<Renderer>().enabled=false;
        foreach(var dz in new[]{-.24f,.24f})Shape(root,"Slot rim collider",new Vector3(.6f,boxTop,1.8f+dz),new Vector3(.35f,.035f,.38f),blue,true).GetComponent<Renderer>().enabled=false;
        var experience=root.gameObject.AddComponent<DataImportExperience>();experience.state=root.gameObject.AddComponent<AdventureDatasetState>();experience.room=room.transform;
        experience.welcome=UnityEngine.Object.FindObjectOfType<WelcomeExperience>();experience.playerHead=Camera.main.transform;experience.safety=UnityEngine.Object.FindObjectOfType<PlayerSafety>();
        experience.effects=root.gameObject.AddComponent<AudioSource>();experience.effects.playOnAwake=false;experience.effects.volume=.35f;
        var dataset=AssetDatabase.LoadAssetAtPath<StudentDataset>("Assets/_NeuroForge/Data/StudentResults.asset");if(!dataset){dataset=ScriptableObject.CreateInstance<StudentDataset>();AssetDatabase.CreateAsset(dataset,"Assets/_NeuroForge/Data/StudentResults.asset");}dataset.Configure(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_NeuroForge/Data/student_results.csv"));EditorUtility.SetDirty(dataset);experience.dataset=dataset;
        var sheetTexture=Texture();
        var paper=Empty(root,"Student dataset sheet",new Vector3(-.7f,top+.30f,1.55f));paper.layer=10;float height=.26f*sheetTexture.height/sheetTexture.width;
        var home=Empty(root,"Sheet home",paper.transform.localPosition);home.transform.localRotation=Quaternion.Euler(12,0,0);
        // Fit the supplied flat sheet to the actual front surface of the imported stand.
        var filter=holder.GetComponentsInChildren<MeshFilter>().First();var meshCollider=filter.gameObject.AddComponent<MeshCollider>();meshCollider.sharedMesh=filter.sharedMesh;Physics.SyncTransforms();RaycastHit hit;
        if(meshCollider.Raycast(new Ray(room.transform.TransformPoint(new Vector3(-.7f,top+.30f,0)),room.transform.forward),out hit,4))
        {
            home.transform.position=hit.point+hit.normal*.014f;home.transform.rotation=Quaternion.LookRotation(-hit.normal,room.transform.up);
            var support=Shape(root,"Stationary holder backing collider",room.transform.InverseTransformPoint(hit.point-hit.normal*.02f),new Vector3(.46f,.40f,.02f),cream,true);support.transform.rotation=home.transform.rotation;support.GetComponent<Renderer>().enabled=false;
        }
        Shape(root,"Stationary holder base collider",new Vector3(-.7f,top+.04f,1.8f),new Vector3(.55f,.06f,.25f),cream,true).GetComponent<Renderer>().enabled=false;
        UnityEngine.Object.DestroyImmediate(meshCollider);paper.transform.SetPositionAndRotation(home.transform.position,home.transform.rotation);
        var backing=Shape(paper.transform,"Thin paper backing",Vector3.zero,new Vector3(.26f,height,.009f),cream);backing.layer=10;
        var collider=paper.AddComponent<BoxCollider>();collider.size=new Vector3(.26f,height,.012f);var body=paper.AddComponent<Rigidbody>();body.mass=.05f;body.drag=1;body.angularDrag=4;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
        var grab=paper.AddComponent<XRGrabInteractable>();grab.movementType=XRBaseInteractable.MovementType.VelocityTracking;grab.useDynamicAttach=true;grab.throwOnDetach=false;grab.interactionLayers=1|(1<<4);
        paper.AddComponent<ObstructionFilter>().safety=experience.safety;experience.sheet=paper.AddComponent<DatasetSheet>();experience.sheet.dataset=dataset;experience.sheet.home=home.transform;experience.sheet.room=room.transform;
        Graphic(paper.transform,"Official dataset image",sheetTexture,new Vector3(0,0,-.006f),.26f);
        var socket=Empty(root,"Dataset insertion slot",new Vector3(.6f,boxTop+height*.5f,1.8f));var trigger=socket.AddComponent<SphereCollider>();trigger.radius=.18f;trigger.isTrigger=true;
        experience.socket=socket.AddComponent<DatasetImportSocket>();experience.socket.experience=experience;experience.socket.interactionLayers=1<<4;experience.socket.attachTransform=socket.transform;
        experience.insertionEnd=Empty(root,"Insertion end",new Vector3(.6f,boxTop-.16f,1.8f)).transform;
        experience.guide=Empty(root,"Slot guidance outline",socket.transform.localPosition);
        foreach(var x in new[]{-.15f,.15f})Shape(experience.guide.transform,"Outline",new Vector3(x,0,0),new Vector3(.008f,height+.025f,.008f),green);
        foreach(var y in new[]{-height*.5f,height*.5f})Shape(experience.guide.transform,"Outline",new Vector3(0,y,0),new Vector3(.30f,.008f,.008f),green);
        var badge=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_NeuroForge/Materials/Welcome/ImportSign.png");Graphic(root,"Data Import supplied badge",badge,new Vector3(0,2.55f,3.13f),1.8f);
        Text(root,"Import meaning","Bring an external file into a program.",new Vector3(0,2.04f,3.1f),new Vector2(4.0f,.25f),1.7f);
        experience.instruction=Text(root,"Objective","Pick up the Excel sheet.\nSlide it into the blue slot.",new Vector3(-1.25f,1.65f,3.05f),new Vector2(2.8f,.36f),1.2f);
        Text(root,"Machine function","read_excel()",new Vector3(.6f,top+.4f,1.345f),new Vector2(.7f,.15f),.85f);
        experience.successIndicator=Shape(root,"Green import success",new Vector3(.6f,boxTop+.06f,1.8f),new Vector3(.12f,.06f,.12f),green);experience.successIndicator.SetActive(false);
        experience.cleaningDoor=UnityEngine.Object.FindObjectsOfType<LabDoor>().OrderBy(d=>d.name).ElementAt(1);experience.nextGuide=room.transform.Find("Follow this route").gameObject;experience.nextGuide.SetActive(false);
        Dataframe(experience);
        // Adapt only selected existing furniture; original pack assets remain unchanged.
        var kay=Directory.GetFiles("Assets/_NeuroForge/Models/KayKit_Furniture_Bits_1.0_FREE","shelf_B_large_decorated.fbx",SearchOption.AllDirectories).First(p=>p.Contains("fbx (unity)"));
        Phase02Assets.Adapt("Room02Bookshelf",kay,1.65f);var shelf=Model("Room02Bookshelf",new Vector3(2.9f,1.1f,2.2f),1,true);shelf.transform.localRotation=Quaternion.Euler(0,-90,0);
        var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(Path.GetDirectoryName(kay)+"/furniturebits_texture.png");foreach(var renderer in shelf.GetComponentsInChildren<Renderer>(true))foreach(var material in renderer.sharedMaterials){if(atlas)material.SetTexture("_BaseMap",atlas);material.color=Color.white;EditorUtility.SetDirty(material);}
        Phase02Assets.Adapt("Room02CozyPlant","Assets/Mnostva_Art/Prefabs/Plant_1.prefab",.95f);Model("Room02CozyPlant",new Vector3(2.35f,0,2.65f),1,true);
        var oldPlant=room.GetComponentsInChildren<Transform>().FirstOrDefault(t=>t.parent==room.transform && (t.name=="PlantTall" || t.name=="PlantSmall"));if(oldPlant)oldPlant.gameObject.SetActive(false);
        foreach(var c in root.GetComponentsInChildren<Component>(true))EditorUtility.SetDirty(c);EditorSceneManager.MarkSceneDirty(room.gameObject.scene);EditorSceneManager.SaveScene(room.gameObject.scene);AssetDatabase.SaveAssets();
    }
    public static void Capture(string name)
    {
        Phase02Builder.Capture("R02-"+name,new Vector3(6.6f,1.65f,-2.5f),new Vector3(6.6f,1.4f,1.8f));
        File.Move("Documentation/Phase02/Screenshots/R02-"+name+".png","Documentation/Room02/Screenshots/"+name+".png");
    }
}
