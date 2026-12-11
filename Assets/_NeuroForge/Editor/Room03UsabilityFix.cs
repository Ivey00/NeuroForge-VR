using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NeuroForge.Laboratory;

public static class Room03UsabilityFix
{
    const string Output="Assets/_NeuroForge/Materials/Room03/Illustrations";
    const string Median="Assets/_NeuroForge/Prefabs/Laboratory/Room03CorrectMedianVisual.prefab";
    static readonly string[] Source={"Gérer les données manquantes — Étape 4.png","Nettoyage des données _ structure corrigée.png","Nettoyage des données _ doublons supprimés.png","Filtrer les valeurs aberrantes.png","Validation et standardisation des données.png"};
    static readonly string[] Names={"Missing","Format","Duplicates","Impossible","Incomplete"};
    static Color Cream=>new Color(1,.961f,.894f);
    static Texture2D Illustration(int index)
    {
        var path=Output+"/"+Names[index]+".png";if(!File.Exists(path))File.Copy("Assets/_NeuroForge/UI/"+Source[index],path);
        AssetDatabase.ImportAsset(path);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=2048;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Trilinear;importer.alphaIsTransparency=true;
        importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings{name="Android",overridden=true,maxTextureSize=2048,format=TextureImporterFormat.ASTC_4x4});importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static RawImage Image(Transform parent,string name,Texture2D texture,Vector3 point,float width,CleaningExperience e)
    {
        float height=width*texture.height/texture.width;
        var background=CleaningUI.Panel(parent,name+" rounded mount","",point+Vector3.forward*.008f,new Vector2(width+.06f,height+.06f),e.rounded,Cream,.03f);
        var go=new GameObject(name,typeof(RectTransform),typeof(Canvas),typeof(RawImage));go.transform.SetParent(parent,false);go.transform.localPosition=point;go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
        var image=go.GetComponent<RawImage>();image.texture=texture;image.raycastTarget=false;image.rectTransform.sizeDelta=new Vector2(width*1000,height*1000);image.rectTransform.localScale=Vector3.one*.001f;return image;
    }
    static void ReplaceMedianVisual(Transform wrapper)
    {
        if(wrapper.Find("Correct supplied median visual"))return;
        var old=wrapper.Cast<Transform>().Single(t=>t.name.Contains("supplied button visual"));
        // Keep the functional root, ButtonInteractionZone, colliders and event objects.
        // Only the old mesh renderers/LODs are retired.
        foreach(var renderer in old.GetComponentsInChildren<Renderer>(true))renderer.enabled=false;
        foreach(var lod in old.GetComponentsInChildren<LODGroup>(true))lod.enabled=false;
        var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Median),wrapper);model.name="Correct supplied median visual";model.transform.localPosition=old.localPosition;model.transform.localRotation=Quaternion.Euler(0,180,0);
    }
    public static void PrepareMedian()
    {
        if(!AssetDatabase.LoadAssetAtPath<GameObject>(Median))
        {
            string source=Directory.GetFiles("Assets/_NeuroForge/Models/Room03Sources/median_button_2","*.fbx",SearchOption.AllDirectories).Single().Replace('\\','/');Phase02Assets.Adapt("Room03CorrectMedianVisual",source,.22f);
        }
        var path="Assets/_NeuroForge/Prefabs/Laboratory/Room03MedianButton.prefab";var prefab=PrefabUtility.LoadPrefabContents(path);ReplaceMedianVisual(prefab.transform);PrefabUtility.SaveAsPrefabAsset(prefab,path);PrefabUtility.UnloadPrefabContents(prefab);
        var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();var ui=e.GetComponentsInChildren<CleaningControl>(true).Single(c=>c.action==1 && c.GetComponent<Button>());ReplaceMedianVisual(ui.transform.parent);
    }
    public static void Apply()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Apply outside Play Mode");var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();
        if(e.explanationImages!=null && e.explanationImages.Length==5 && e.explanationImages.All(i=>i))throw new InvalidOperationException("Illustrations already applied; do not rerun over authored panels");
        Directory.CreateDirectory(Output);AssetDatabase.Refresh();e.explanationImages=new RawImage[5];
        for(int i=0;i<4;i++)
        {
            var station=e.instructions[i].transform.parent.parent;
            e.explanationImages[i]=Image(station,Names[i]+" supplied illustration",Illustration(i),new Vector3(0,2.04f,.615f),2.05f,e);
            var badge=station.GetComponentsInChildren<RawImage>(true).Single(r=>r!=e.explanationImages[i]);float ratio=badge.texture.height/(float)badge.texture.width;badge.rectTransform.sizeDelta=new Vector2(280,280*ratio);badge.rectTransform.localPosition=new Vector3(-.89f,2.72f,.62f);
            var status=e.instructions[i].transform.parent.GetComponent<RectTransform>();status.localPosition=new Vector3(0,1.30f,.59f);status.sizeDelta=new Vector2(2100,190);e.instructions[i].fontSize=44;
            var code=e.codes[i].transform.parent.GetComponent<RectTransform>();code.localPosition=new Vector3(0,1.54f,.585f);code.sizeDelta=new Vector2(1980,i==3?220:180);e.codes[i].fontSize=30;
            if(i==3)e.codes[i].text="This lab: 60 h/day is impossible; unusual is not always wrong.\n"+CleaningExperience.Python[i];
            e.checks[i].transform.parent.localPosition=new Vector3(.65f,2.72f,.60f);
            foreach(var component in station.GetComponentsInChildren<Component>(true))EditorUtility.SetDirty(component);
        }
        var optional=new GameObject("Optional incomplete-row illustration");optional.transform.SetParent(e.transform,false);optional.transform.localPosition=new Vector3(-3.155f,1.95f,2.03f);optional.transform.localRotation=Quaternion.Euler(0,-90,0);
        e.explanationImages[4]=Image(optional.transform,"Incomplete supplied illustration",Illustration(4),Vector3.zero,1.65f,e);
        CleaningUI.Panel(optional.transform,"Correct incomplete-row Python","OPTIONAL: REMOVE AN INCOMPLETE ROW\ndf = df.dropna()",new Vector3(0,-.35f,-.02f),new Vector2(1.58f,.20f),e.rounded,Cream,.032f);
        var obsolete=e.transform.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name=="Optional drop row");if(obsolete)obsolete.gameObject.SetActive(false);
        e.illustratedInstructions=true;PrepareMedian();FitCodeCorrections();
        EditorUtility.SetDirty(e);EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);AssetDatabase.SaveAssets();
    }
    public static void FitCodeCorrections()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Use Edit Mode");var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();
        var panel=e.codes[1].transform.parent.GetComponent<RectTransform>();panel.localPosition=new Vector3(.615f,1.65f,.580f);panel.sizeDelta=new Vector2(860,400);e.codes[1].fontSize=30;e.codes[1].text="CONVERT \"8,0\" TO A NUMBER\n"+CleaningExperience.Python[1];
        panel=e.codes[3].transform.parent.GetComponent<RectTransform>();panel.localPosition=new Vector3(.32f,1.64f,.580f);panel.sizeDelta=new Vector2(1330,300);e.codes[3].fontSize=30;e.codes[3].text="This exercise: 0–24 hours per day.\n"+CleaningExperience.Python[3]+"\nUnusual is not always wrong.";
        foreach(var code in e.codes)
        {
            var canvas=code.transform.parent.GetComponent<Canvas>();canvas.overrideSorting=true;canvas.sortingOrder=10;EditorUtility.SetDirty(canvas);EditorUtility.SetDirty(code);EditorUtility.SetDirty(code.transform.parent);
        }
        var optional=e.GetComponentsInChildren<Canvas>(true).FirstOrDefault(c=>c.name=="Correct incomplete-row Python");if(optional){optional.overrideSorting=true;optional.sortingOrder=10;EditorUtility.SetDirty(optional);}
        EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);AssetDatabase.SaveAssets();
    }
    public static void ValidateSavedFixes()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Use Edit Mode");var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();var report=new Phase01Validation.Report{mode="Saved illustrations, model bindings and Inspector settings; headset readability remains manual"};
        Action<string,bool,string> check=(n,p,d)=>report.results.Add(new Phase01Validation.Result{check=n,passed=p,evidence=d});
        check("Five supplied explanations visible",e.illustratedInstructions && e.explanationImages.Length==5 && e.explanationImages.All(i=>i && i.gameObject.activeInHierarchy),"Four activities and optional incomplete-row removal");
        bool ratios=true,same=true,settings=true,large=true;
        for(int i=0;i<5;i++)
        {
            var image=e.explanationImages[i];var bytes=File.ReadAllBytes("Assets/_NeuroForge/UI/"+Source[i]);int width=(bytes[16]<<24)|(bytes[17]<<16)|(bytes[18]<<8)|bytes[19],height=(bytes[20]<<24)|(bytes[21]<<16)|(bytes[22]<<8)|bytes[23];
            var corners=new Vector3[4];image.rectTransform.GetWorldCorners(corners);float displayedWidth=Vector3.Distance(corners[3],corners[0]),displayedHeight=Vector3.Distance(corners[1],corners[0]);
            ratios&=Mathf.Abs(displayedWidth/displayedHeight-width/(float)height)<.001f;large&=displayedWidth>=1.6f;
            string path=AssetDatabase.GetAssetPath(image.texture);same&=bytes.SequenceEqual(File.ReadAllBytes(path));var importer=(TextureImporter)AssetImporter.GetAtPath(path);settings&=importer.npotScale==TextureImporterNPOTScale.None && importer.mipmapEnabled && importer.maxTextureSize>=2048 && importer.wrapMode==TextureWrapMode.Clamp;
        }
        check("Original image proportions preserved",ratios,"Actual PNG dimensions compared with displayed rects; no crop or UV changes");
        check("Source artwork pixels unchanged",same,"Display derivatives are byte-for-byte copies");
        check("Readable import settings",settings,"NPOT preserved, 2048 limit, mipmaps and clamp; actual headset readability unperformed");
        check("Large illustrations",large,"Actual world-space width: main images 2.05m; optional side image 1.65m");
        check("Compact dynamic feedback retained",e.instructions.All(t=>t.transform.parent.GetComponent<RectTransform>().sizeDelta.y<=200) && e.checks.All(t=>t) && e.progress && e.summary && e.completedIcons!=null && e.completedIcons.Length==4 && e.completedIcons.All(i=>i && i.sprite),"Stateful feedback and existing checkmark sprites; no unsupported font glyph");
        check("Correct Python supersedes incorrect artwork",e.codes[1].text.Contains(CleaningExperience.Python[1]) && e.codes[3].text.Contains(CleaningExperience.Python[3]) && e.codes[3].text.Contains("Unusual is not always wrong"),"Native code overlays cover the art's incorrect code blocks");
        var control=e.GetComponentsInChildren<CleaningControl>(true).Single(c=>c.action==1 && c.GetComponent<Button>());var wrapper=control.transform.parent;var correct=wrapper.Find("Correct supplied median visual");
        check("Correct median model is visible",correct && correct.GetComponentsInChildren<Renderer>(true).Any(r=>r.enabled) && AssetDatabase.GetAssetPath(PrefabUtility.GetCorrespondingObjectFromOriginalSource(correct.gameObject))==Median,"Supplied median_button_2 archive, not a generated replacement");
        check("Median events and collider preserved",wrapper.GetComponentsInChildren<CleaningControl>(true).Length==2 && wrapper.GetComponentsInChildren<CleaningControl>(true).All(c=>c.experience==e) && wrapper.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.XRSimpleInteractable>(true).colliders.All(c=>c && c.enabled),"Existing GUI and physical button objects remain bound");
        check("Tunable carry settings assigned",e.rowInteraction!=null && e.rowInteraction.controllerDistance>=.2f && e.rowInteraction.heldScale>=.35f && e.rowInteraction.returnDuration>0 && e.rowInteraction.recycleDuration>0,"Central Row Interaction Inspector settings");
        check("Forgiving row zones exposed",e.GetComponentsInChildren<CleaningSocket>(true).Where(s=>s.name=="RowInsertionZone").All(s=>s.rowDropHalfExtents.x>=.4f && s.rowDropHalfExtents.y>=.3f),"World-space half extents per bin; original XRI trigger retained");
        File.WriteAllText("Documentation/Room03/Fixes/Static-Fixes.json",JsonUtility.ToJson(report,true));if(report.results.Any(r=>!r.passed))throw new Exception("Saved usability validation failed");
    }
    public static void AddCompletionIcons()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Use Edit Mode");var e=UnityEngine.Object.FindObjectOfType<CleaningExperience>();var sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ThirdParty/XRI/Starter Assets/DemoSceneAssets/Sprites/Checkmark.png");if(!sprite)throw new Exception("Existing XRI checkmark missing");e.completedIcons=new Image[4];
        for(int i=0;i<4;i++)
        {
            var parent=e.checks[i].transform.parent;var child=parent.Find("Completed check icon");if(!child){var go=new GameObject("Completed check icon",typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);child=go.transform;}
            var image=child.GetComponent<Image>();image.sprite=sprite;image.color=new Color(.13f,.43f,.40f);image.raycastTarget=false;image.enabled=false;image.rectTransform.sizeDelta=new Vector2(60,60);image.rectTransform.anchoredPosition=new Vector2(-220,0);e.completedIcons[i]=image;
        }
        EditorUtility.SetDirty(e);EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);AssetDatabase.SaveAssets();
    }
}
