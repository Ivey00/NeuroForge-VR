#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NeuroForge.Laboratory;
using NeuroForge.Laboratory.EDA;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public static class UnifiedPresentation
{
    const string Folder="Documentation/Presentation";
    static TMP_FontAsset font;static Material preset;static Sprite rounded;
    static Transform Canvas(Transform parent,string name,Vector2 pixels,float scale)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Canvas));go.transform.SetParent(parent,false);go.transform.localScale=Vector3.one*scale;
        var rect=go.GetComponent<RectTransform>();rect.sizeDelta=pixels;var c=go.GetComponent<Canvas>();c.renderMode=RenderMode.WorldSpace;c.overrideSorting=true;c.sortingOrder=3;return go.transform;
    }
    static TMP_Text Text(Transform parent,string name,string value,Vector2 position,Vector2 size,float point=40,Color? color=null)
    {
        var g=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(parent,false);var t=g.GetComponent<TextMeshProUGUI>();t.rectTransform.anchoredPosition=position;t.rectTransform.sizeDelta=size;t.font=font;t.fontSharedMaterial=preset;t.fontSize=point;t.fontStyle=FontStyles.Bold;t.fontWeight=FontWeight.Bold;t.color=color??Color.black;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;t.enableWordWrapping=true;t.text=value;return t;
    }
    static Image Backplate(Transform parent,Color color)
    {
        var g=new GameObject("Rounded feedback background",typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);var rect=g.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
        var i=g.GetComponent<Image>();i.sprite=rounded;i.type=Image.Type.Sliced;i.pixelsPerUnitMultiplier=.3f;i.color=color;i.raycastTarget=false;return i;
    }
    static void ClearOldBackground(TMP_Text t)
    {
        if(t.transform.parent && t.transform.parent.GetComponentsInChildren<TMP_Text>(true).Length==1)
        {var i=t.transform.parent.GetComponent<Image>();if(i){i.enabled=false;EditorUtility.SetDirty(i);}}
    }
    public static FeedbackPanel Style(TMP_Text source,Component owner,FeedbackRole role,int mission=0)
    {
        if(!source)return null;if(source.GetComponent<FeedbackPanel>())return source.GetComponent<FeedbackPanel>();
        if(!font){font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");preset=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat");rounded=UnityEngine.Object.FindObjectOfType<DataSplitExperience>().rounded;}
        bool ui=source is TextMeshProUGUI;float factor=ui?1:1000;float size=ui?Mathf.Max(40,source.fontSize):Mathf.Max(40,source.fontSize*100);
        var dimensions=source.rectTransform.rect.size*factor;ClearOldBackground(source);
        var panel=source.gameObject.AddComponent<FeedbackPanel>();panel.source=source;panel.owner=owner;panel.role=role;panel.mission=mission;panel.fontSize=size;panel.baseHeight=Mathf.Max(70,dimensions.y);
        var canvas=Canvas(source.transform,"Styled instruction and feedback",dimensions,ui?1:.001f);canvas.localPosition=new Vector3(source.rectTransform.rect.center.x,source.rectTransform.rect.center.y,ui?-2:-.002f);
        if(role==FeedbackRole.Training || role==FeedbackRole.Evaluation)
        {canvas.GetComponent<RectTransform>().pivot=new Vector2(.5f,1);canvas.localPosition+=Vector3.up*(source.rectTransform.rect.height*.5f);}
        panel.surface=canvas.GetComponent<Canvas>();panel.background=Backplate(canvas,panel.instructionColor);
        panel.display=Text(canvas,"Bold high-contrast message",source.text,Vector2.zero,dimensions,size);
        var rect=panel.display.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
        source.enabled=false;EditorUtility.SetDirty(source);panel.RenderAt(0);return panel;
    }
    static Texture2D Artwork(string name)
    {
        string path="Assets/_NeuroForge/UI/"+name+".png";var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(!importer)throw new InvalidOperationException("Missing supplied image "+path);
        importer.npotScale=TextureImporterNPOTScale.None;importer.alphaIsTransparency=true;importer.sRGBTexture=true;importer.maxTextureSize=2048;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static void Replace(TMP_Text source,string file,float maxHeightWorld,DataImportExperience import=null)
    {
        if(!source)return;var texture=Artwork(file);bool ui=source is TextMeshProUGUI;float unit=ui?1:1000;
        float physicalUnit=source.transform.TransformVector(Vector3.right).magnitude;
        float maxWidth=source.rectTransform.rect.width*unit;float maxHeight=maxHeightWorld/(physicalUnit/unit);
        float fit=Mathf.Min(maxWidth/texture.width,maxHeight/texture.height);var size=new Vector2(texture.width,texture.height)*fit;
        ClearOldBackground(source);var t=Canvas(source.transform,"Supplied instruction - "+file,size,ui?1:.001f);t.localPosition=new Vector3(source.rectTransform.rect.center.x,source.rectTransform.rect.center.y,ui?-3:-.003f);
        var raw=t.gameObject.AddComponent<RawImage>();raw.texture=texture;raw.color=Color.white;raw.raycastTarget=false;
        var binding=source.gameObject.AddComponent<InstructionArtwork>();binding.source=source;binding.artwork=t.GetComponent<Canvas>();binding.image=raw;binding.import=import;binding.Refresh();EditorUtility.SetDirty(source);
    }
    static void Doors()
    {
        var locked=Artwork("locked");var opened=Artwork("opened");
        Color[] colors={new Color32(141,217,243,255),new Color32(255,229,138,255),new Color32(169,230,180,255),new Color32(255,184,214,255),new Color32(205,180,255,255),new Color32(255,201,163,255)};
        Directory.CreateDirectory("Assets/_NeuroForge/Materials/Doors");AssetDatabase.Refresh();var materials=new Material[colors.Length];
        for(int i=0;i<colors.Length;i++)
        {
            string path="Assets/_NeuroForge/Materials/Doors/CartoonDoor-"+(i+1)+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.SetColor("_BaseColor",colors[i]);AssetDatabase.CreateAsset(mat,path);}materials[i]=mat;
        }
        var white=AssetDatabase.LoadAssetAtPath<Material>("Assets/_NeuroForge/Materials/Architecture/SharedWallColor.mat");int number=0;
        foreach(var door in UnityEngine.Object.FindObjectsOfType<LabDoor>().OrderBy(d=>d.name))
        {
            door.lockedBadge=locked;door.openedBadge=opened;door.badgeWidth=.60f;door.stateBadges=new RawImage[door.indicators.Length];
            for(int i=0;i<door.indicators.Length;i++)
            {
                var old=door.indicators[i];var t=Canvas(door.transform,"Door state artwork "+(i+1),Vector2.one,.001f);t.localPosition=old.transform.localPosition+old.transform.forward*-.025f;t.localRotation=old.transform.localRotation;
                door.stateBadges[i]=t.gameObject.AddComponent<RawImage>();old.enabled=false;EditorUtility.SetDirty(old);
            }
            foreach(var renderer in door.GetComponentsInChildren<MeshRenderer>(true).Where(r=>!r.GetComponent<TMP_Text>()))
            {
                renderer.sharedMaterial=renderer.name=="Vertical door seam"?white:renderer.gameObject==door.slab?materials[number]:materials[(number+1)%materials.Length];EditorUtility.SetDirty(renderer);
            }
            door.RefreshBadges();EditorUtility.SetDirty(door);number++;
        }
    }
    static void HandDisplay(DataImportExperience import,CleaningExperience clean,EDAExperience eda)
    {
        var left=UnityEngine.Object.FindObjectsOfType<ActionBasedController>(true).Single(c=>c.name=="Left Controller");
        var root=new GameObject("Left-hand learning displays");root.transform.SetParent(left.transform,false);var h=root.AddComponent<HandLearningDisplay>();h.state=import.state;h.cleaning=clean;h.hand=left.transform;h.head=import.playerHead;h.safety=import.safety;h.importRoom=import.room;h.cleaningRoom=clean.room;h.edaRoom=eda.room;h.font=font;h.fontPreset=preset;
        var table=Canvas(root.transform,"Compact imported DataFrame",new Vector2(1150,760),.30f/1150);h.dataframe=table.GetComponent<Canvas>();Backplate(table,new Color(165/255f,223/255f,245/255f));
        Text(table,"DataFrame title","YOUR IMPORTED DATAFRAME",new Vector2(0,340),new Vector2(1100,60));
        var rows=new GameObject("Actual imported read-only rows",typeof(RectTransform));rows.transform.SetParent(table,false);h.rowContainer=rows.transform;
        var success=Canvas(root.transform,"Compact cleaning handoff",new Vector2(1000,480),.28f/1000);h.completion=success.GetComponent<Canvas>();Backplate(success,new Color(22/255f,134/255f,84/255f));h.completionText=Text(success,"Actual cleaning completion","",Vector2.zero,new Vector2(950,430),40,Color.white);
        h.dataframe.enabled=false;h.completion.enabled=false;import.showWallDataframe=false;import.dataframe.SetActive(false);clean.showWallSummary=false;if(clean.summary && clean.summary.transform.parent)clean.summary.transform.parent.gameObject.SetActive(false);
        HandFootnotes(h);
        EditorUtility.SetDirty(import);EditorUtility.SetDirty(clean);EditorUtility.SetDirty(h);
    }
    static void HandFootnotes(HandLearningDisplay h)
    {
        font=h.font;preset=h.fontPreset;
        if(!h.dataframe.transform.Find("Index and result legend"))Text(h.dataframe.transform,"Index and result legend","# is display only. 0 = Fail · 1 = Pass",new Vector2(0,-310),new Vector2(1100,50));
        if(!h.dataframe.transform.Find("Existing import Python equivalent"))Text(h.dataframe.transform,"Existing import Python equivalent",StudentDataset.Python,new Vector2(0,-355),new Vector2(1100,50));
    }
    public static void RefineHandDetails(){HandFootnotes(UnityEngine.Object.FindObjectOfType<HandLearningDisplay>(true));EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());}
    [MenuItem("NeuroForge/Presentation/Apply supplied feedback, hand displays and doors once")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play first.");var scene=EditorSceneManager.GetActiveScene();if(scene.path!="Assets/_NeuroForge/Scenes/NeuroForge_Main.unity")throw new InvalidOperationException("Open Main.");
        if(UnityEngine.Object.FindObjectOfType<HandLearningDisplay>(true))throw new InvalidOperationException("Already applied; preserve authored work.");Directory.CreateDirectory(Folder);
        font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");preset=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat");rounded=UnityEngine.Object.FindObjectOfType<DataSplitExperience>().rounded;
        var welcome=UnityEngine.Object.FindObjectOfType<WelcomeExperience>();var import=UnityEngine.Object.FindObjectOfType<DataImportExperience>();var clean=UnityEngine.Object.FindObjectOfType<CleaningExperience>();var eda=UnityEngine.Object.FindObjectOfType<EDAExperience>();var split=UnityEngine.Object.FindObjectOfType<DataSplitExperience>();var training=UnityEngine.Object.FindObjectOfType<ModelTrainingExperience>();var evaluation=UnityEngine.Object.FindObjectOfType<ModelEvaluationExperience>();
        Style(welcome.status,welcome,FeedbackRole.Welcome);Style(import.instruction,import,FeedbackRole.Import);Style(clean.progress,clean,FeedbackRole.CleaningProgress);Style(clean.summary,clean,FeedbackRole.CleaningSummary);
        for(int i=0;i<4;i++){if(clean.instructions!=null && i<clean.instructions.Length)Style(clean.instructions[i],clean,FeedbackRole.CleaningInstruction,i);if(clean.checks!=null && i<clean.checks.Length)Style(clean.checks[i],clean,FeedbackRole.CleaningBadge,i);}
        Style(eda.statistics.feedback,eda.statistics,FeedbackRole.Statistics);Style(eda.statistics.feature,eda.statistics,FeedbackRole.Instruction);Style(eda.distribution.feedback,eda.distribution,FeedbackRole.Distribution);Style(eda.relationships.progress,eda.relationships,FeedbackRole.Relationships);
        Style(split.status,split,FeedbackRole.Split);Style(split.trainCounter,split,FeedbackRole.Instruction);Style(split.testCounter,split,FeedbackRole.Instruction);Style(training.display.feedback,training,FeedbackRole.Training);Style(evaluation.cards.status,evaluation,FeedbackRole.Evaluation);
        var original=UnityEngine.Object.FindObjectsOfType<TMP_Text>(true).Where(t=>t.gameObject.scene==scene && !t.transform.GetComponentInParent<FeedbackPanel>()).ToArray();
        foreach(var t in original.Where(t=>t.gameObject.activeInHierarchy && (t.text.StartsWith("PRACTICE COPY") || t.text=="REPAIR SLOT" || t.text=="SAFE PAD" || t.text=="Bring an external file into a program.")))Style(t,null,FeedbackRole.Instruction);
        Replace(welcome.invitation.GetComponentInChildren<TMP_Text>(true),"point-press-trigger",.28f);
        Replace(import.instruction,"pick-up-excel-sheet",.42f,import);
        foreach(var text in UnityEngine.Object.FindObjectsOfType<TMP_Text>(true).Where(t=>t.gameObject.scene==scene && t.gameObject.activeInHierarchy && !t.GetComponentInParent<FeedbackPanel>()).ToArray())
        {
            if(text.text.StartsWith("OPTIONAL: REMOVE AN INCOMPLETE ROW"))Replace(text,"remove-an-incomplete-row",.32f);
            else if(text.text=="DROP WHOLE ROW HERE")Replace(text,"drop-whole-row-here",.24f);
        }
        Doors();HandDisplay(import,clean,eda);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    }
}
#endif
