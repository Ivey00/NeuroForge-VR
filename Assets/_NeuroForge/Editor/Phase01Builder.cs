using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;
using Unity.XR.CoreUtils;
using TMPro;
using NeuroForge.XR;

public static class Phase01Builder
{
    const string Vendor = "Assets/ThirdParty/XRI/Starter Assets/";
    [MenuItem("NeuroForge/Phase 01/Build Quest Test APK")]
    public static void BuildTestApk()
    {
        if (EditorApplication.isPlaying || BuildPipeline.isBuildingPlayer)
            throw new System.InvalidOperationException("Stop Play Mode and wait for any existing build before building.");
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new System.InvalidOperationException("Switch the active target to Android first.");
        EditorSceneManager.SaveOpenScenes(); AssetDatabase.SaveAssets();
        System.IO.Directory.CreateDirectory("Builds/Android");
        var production=EditorBuildSettings.scenes;
        try
        {
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{"Assets/_NeuroForge/Scenes/NeuroForge_XRTest.unity"},
                locationPathName="Builds/Android/NeuroForge-Phase01-XRTest-DesktopFinal.apk",
                target=BuildTarget.Android, options=BuildOptions.Development | BuildOptions.DetailedBuildReport });
            System.IO.File.WriteAllText("Documentation/Phase01/Build-Result.txt",report.summary.result+"; errors="+report.summary.totalErrors+"; warnings="+report.summary.totalWarnings);
        }
        finally { EditorBuildSettings.scenes=production; AssetDatabase.SaveAssets(); }
    }
    static Material cream, mint, orange, purple, turquoise;
    static PlayerSafety safety;
    static Material Mat(string name, Color color)
    {
        var path = "Assets/_NeuroForge/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
        m.color = color; return m;
    }
    static GameObject Box(string name, Vector3 position, Vector3 scale, Material material, bool solid = true)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = name;
        g.transform.position = position; g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = material; g.layer = solid ? 8 : 0;
        return g;
    }
    static InputActionProperty Action(InputActionAsset asset, string name) => new InputActionProperty(InputActionReference.Create(asset.FindAction(name, true)));
    [MenuItem("NeuroForge/Phase 01/Rebuild XR Test Scene")]
    public static void BuildScene()
    {
        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        tags.FindProperty("layers").GetArrayElementAtIndex(8).stringValue = "Environment";
        tags.FindProperty("layers").GetArrayElementAtIndex(9).stringValue = "Player";
        tags.FindProperty("layers").GetArrayElementAtIndex(10).stringValue = "Grabbable";
        tags.ApplyModifiedPropertiesWithoutUndo();
        Physics.IgnoreLayerCollision(8,9,false); Physics.IgnoreLayerCollision(8,10,false);
        Physics.IgnoreLayerCollision(9,10,true); // Held props cannot push the player capsule.
        cream=Mat("Cream",new Color(.96f,.93f,.83f)); mint=Mat("Mint",new Color(.56f,.86f,.71f));
        orange=Mat("Orange",new Color(1f,.49f,.18f)); purple=Mat("PastelPurple",new Color(.73f,.6f,.88f)); turquoise=Mat("Turquoise",new Color(.12f,.7f,.72f));
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        RenderSettings.ambientLight=new Color(.7f,.75f,.72f);
        var light=new GameObject("Sun").AddComponent<Light>(); light.type=LightType.Directional; light.intensity=1.1f; light.shadows=LightShadows.None; light.transform.rotation=Quaternion.Euler(50,-30,0);
        Box("Floor",new Vector3(0,-.15f,2),new Vector3(12,.3f,16),cream);
        Box("West wall",new Vector3(-6,1.5f,2),new Vector3(.3f,3,16),mint);
        Box("East wall",new Vector3(6,1.5f,2),new Vector3(.3f,3,16),mint);
        Box("South wall",new Vector3(0,1.5f,-6),new Vector3(12,3,.3f),mint);
        Box("North wall",new Vector3(0,1.5f,10),new Vector3(12,3,.3f),mint);
        Box("Partition west",new Vector3(-3.6f,1.5f,2),new Vector3(4.8f,3,.25f),purple);
        Box("Partition east",new Vector3(3.6f,1.5f,2),new Vector3(4.8f,3,.25f),purple);
        var door=Box("Locked Door",new Vector3(0,1.5f,2),new Vector3(2.4f,3,.25f),orange);
        Box("Corridor left",new Vector3(-1.2f,1.5f,4),new Vector3(.25f,3,4),mint);
        Box("Corridor right",new Vector3(1.2f,1.5f,3.5f),new Vector3(.25f,3,3),mint);
        Box("Corner obstacle",new Vector3(2.8f,.7f,5.5f),new Vector3(2,1.4f,1),purple);
        Box("Table top",new Vector3(-3,1,-1),new Vector3(2,.16f,1.2f),turquoise);
        foreach(var x in new[]{-3.8f,-2.2f}) foreach(var z in new[]{-1.4f,-.6f}) Box("Table leg",new Vector3(x,.5f,z),new Vector3(.12f,1,.12f),turquoise);
        var setup=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Vendor+"Prefabs/XR Interaction Setup.prefab"));
        setup.name="NeuroForge XR Player";
        var origin=setup.GetComponentInChildren<XROrigin>(); origin.transform.position=new Vector3(0,.05f,-3.5f);
        var camera=origin.Camera; camera.nearClipPlane=.05f; camera.farClipPlane=60;
        var cc=origin.GetComponent<CharacterController>(); cc.radius=.28f; cc.height=1.7f; cc.center=Vector3.up*.88f; cc.skinWidth=.025f; cc.stepOffset=.2f; cc.slopeLimit=45; cc.minMoveDistance=0;
        origin.gameObject.layer=9;
        safety=origin.gameObject.AddComponent<PlayerSafety>();
        // Sample switching logic is replaced by a single explicit continuous-move/teleport policy.
        foreach(var manager in setup.GetComponentsInChildren<ActionBasedControllerManager>(true)) Object.DestroyImmediate(manager);
        var modality=setup.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Inputs.XRInputModalityManager>(); if(modality)Object.DestroyImmediate(modality);
        foreach(var c in setup.GetComponentsInChildren<ActionBasedContinuousTurnProvider>(true)) c.enabled=false;
        foreach(var c in setup.GetComponentsInChildren<GrabMoveProvider>(true)) c.enabled=false;
        foreach(var c in setup.GetComponentsInChildren<TwoHandedGrabMoveProvider>(true)) c.enabled=false;
        foreach(var c in setup.GetComponentsInChildren<ClimbProvider>(true)) c.enabled=false;
        foreach(var t in setup.GetComponentsInChildren<Transform>(true)) if(t.name=="Gaze Interactor" || t.name=="Climb Teleport" || t.name=="Poke Interactor")t.gameObject.SetActive(false);
        var asset=AssetDatabase.LoadAssetAtPath<InputActionAsset>(Vendor+"XRI Default Input Actions.inputactions");
        var move=setup.GetComponentInChildren<DynamicMoveProvider>(true); move.enabled=true; move.moveSpeed=1.5f; move.enableFly=false; move.enableStrafe=true; move.forwardSource=camera.transform;
        move.leftHandMoveAction=Action(asset,"XRI LeftHand Locomotion/Move");
        move.rightHandMoveAction=new InputActionProperty(new InputAction("Unused Right Move",InputActionType.Value,"<XRController>{RightHand}/{Primary2DAxis}",processors:"scaleVector2(x=0,y=0)",expectedControlType:"Vector2"));
        move.leftHandMovementDirection=DynamicMoveProvider.MovementDirection.HeadRelative;
        var turn=setup.GetComponentInChildren<ActionBasedSnapTurnProvider>(true); turn.enabled=true; turn.turnAmount=30; turn.debounceTime=.3f; turn.enableTurnAround=false;
        turn.leftHandSnapTurnAction=new InputActionProperty(new InputAction("Unused Left Turn",InputActionType.Value,"<XRController>{LeftHand}/{Primary2DAxis}",processors:"scaleVector2(x=0,y=0)",expectedControlType:"Vector2"));
        turn.rightHandSnapTurnAction=Action(asset,"XRI RightHand Locomotion/Snap Turn");
        var driver=origin.GetComponent<CharacterControllerDriver>(); driver.locomotionProvider=move; driver.minHeight=.9f; driver.maxHeight=2.2f;
        foreach(var direct in setup.GetComponentsInChildren<XRDirectInteractor>(true))direct.physicsLayerMask=1<<10;
        GameObject normal=null, tele=null;
        foreach(var ray in setup.GetComponentsInChildren<XRRayInteractor>(true))
        {
            ray.raycastMask=(1<<8)|(1<<10)|(1<<0); ray.maxRaycastDistance=5; ray.hitClosestOnly=true;
            bool teleport=ray.gameObject.name=="Teleport Interactor";
            ray.interactionLayers=teleport ? 1<<1 : 1;
            ray.enableUIInteraction=!teleport;
            bool right=ray.transform.parent.name.Contains("Right");
            ray.gameObject.SetActive(!teleport);
            if(right && !teleport)normal=ray.gameObject;
            if(right && teleport)
            {
                tele=ray.gameObject;
                var control=ray.GetComponent<ActionBasedController>();
                var select=new InputAction("Teleport confirm",InputActionType.Button,"<XRController>{RightHand}/triggerPressed"); select.AddBinding("<Mouse>/leftButton");
                control.selectAction=new InputActionProperty(select); control.selectActionValue=new InputActionProperty(select);
                ray.lineType=XRRayInteractor.LineType.StraightLine;
            }
        }
        var mode=origin.gameObject.AddComponent<TeleportMode>(); mode.normalRay=normal; mode.teleportRay=tele; mode.safety=safety; mode.move=move; mode.turn=turn;
        // XR-compatible camera-space fade. It does not write tracked transforms.
        var fadeObject=new GameObject("Head safety fade",typeof(RectTransform),typeof(Canvas),typeof(CanvasGroup));
        fadeObject.transform.SetParent(camera.transform,false); var fadeCanvas=fadeObject.GetComponent<Canvas>(); fadeCanvas.renderMode=RenderMode.ScreenSpaceCamera; fadeCanvas.worldCamera=camera; fadeCanvas.planeDistance=.06f; fadeCanvas.sortingOrder=1000;
        var image=new GameObject("Black",typeof(RectTransform),typeof(Image)); image.transform.SetParent(fadeObject.transform,false); var rect=image.GetComponent<RectTransform>(); rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero; image.GetComponent<Image>().color=Color.black; image.GetComponent<Image>().raycastTarget=false;
        safety.fade=fadeObject.GetComponent<CanvasGroup>(); safety.fade.alpha=0; safety.fade.blocksRaycasts=false;
        for(int i=0;i<3;i++)
        {
            var g=Box("Grab object "+(i+1),new Vector3(-3.6f+i*.6f,1.3f,-1),Vector3.one*.22f,i==0?orange:i==1?purple:mint,false); g.layer=10;
            var rb=g.AddComponent<Rigidbody>(); rb.mass=.25f; rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            var grab=g.AddComponent<XRGrabInteractable>(); grab.movementType=XRBaseInteractable.MovementType.VelocityTracking; grab.throwOnDetach=true;
            g.AddComponent<ObstructionFilter>().safety=safety;
        }
        var socketObject=new GameObject("Turquoise socket"); socketObject.transform.position=new Vector3(-1.7f,1.3f,-1);
        var trigger=socketObject.AddComponent<SphereCollider>(); trigger.radius=.22f; trigger.isTrigger=true;
        socketObject.AddComponent<XRSocketInteractor>();
        Box("Socket stand",new Vector3(-1.7f,.55f,-1),new Vector3(.35f,1.1f,.35f),turquoise);
        int index=0; foreach(var point in new[]{new Vector3(2,0,-3),new Vector3(-2,0,.2f),new Vector3(0,0,7.5f)})
        {
            var g=Box("Teleport anchor "+(++index),point+Vector3.up*.015f,new Vector3(.75f,.03f,.75f),turquoise,false);
            var anchor=g.AddComponent<SafeTeleportAnchor>(); anchor.safety=safety; anchor.interactionLayers=1<<1;
            var target=new GameObject("Landing").transform; target.SetParent(g.transform); target.position=point+Vector3.up*.03f; target.rotation=Quaternion.identity; anchor.teleportAnchorTransform=target;
            g.AddComponent<ObstructionFilter>().safety=safety;
        }
        CreateUI(door);
        // Simulator exists only in Editor; build callback removes it from Android scene data.
        var sim=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThirdParty/XRI/XR Device Simulator/XR Device Simulator.prefab"));
        sim.name="Desktop XR Device Simulator"; sim.tag="EditorOnly";
        sim.GetComponent<UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator>().deviceSimulatorUI=null;
        PrefabUtility.SaveAsPrefabAsset(setup,"Assets/_NeuroForge/Prefabs/NeuroForge_XROrigin.prefab");
        EditorSceneManager.SaveScene(scene,"Assets/_NeuroForge/Scenes/NeuroForge_XRTest.unity");
        // Production scene configuration stays unchanged; test build supplies an explicit scene list.
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/_NeuroForge/Scenes/NeuroForge_Main.unity",true)};
        AssetDatabase.SaveAssets();
    }
    static void CreateUI(GameObject door)
    {
        var panel=new GameObject("Instructions and door control",typeof(RectTransform),typeof(Canvas),typeof(TrackedDeviceGraphicRaycaster));
        var canvas=panel.GetComponent<Canvas>(); canvas.renderMode=RenderMode.WorldSpace;
        var rt=panel.GetComponent<RectTransform>(); rt.sizeDelta=new Vector2(1000,720); rt.localScale=Vector3.one*.002f; rt.position=new Vector3(2.7f,1.65f,1.7f);
        var caster=panel.GetComponent<TrackedDeviceGraphicRaycaster>(); caster.checkFor3DOcclusion=true; caster.blockingMask=1<<8;
        var bg=new GameObject("Cream panel",typeof(RectTransform),typeof(Image)); bg.transform.SetParent(panel.transform,false); var bgr=bg.GetComponent<RectTransform>(); bgr.sizeDelta=rt.sizeDelta; bg.GetComponent<Image>().color=new Color(.97f,.95f,.86f);
        var title=Text(panel.transform,"Instructions",new Vector2(0,100),new Vector2(920,440),32);
        title.text="NEUROFORGE | XR TEST\nWASD / ZQSD: walk   Q/E (A/E): turn\nRight mouse: look   Shift/Space: hands\nR: rotate/move hand   G: grip\nClick: trigger   T + click: teleport\nPlace a cube in the turquoise socket.\nSelect the door button below.\nQuest: sticks move/turn; grip grabs\nTrigger selects; B + trigger teleports";
        var buttonObject=new GameObject("Door button",typeof(RectTransform),typeof(Image),typeof(Button)); buttonObject.transform.SetParent(panel.transform,false); var br=buttonObject.GetComponent<RectTransform>(); br.anchoredPosition=new Vector2(0,-240); br.sizeDelta=new Vector2(860,150); buttonObject.GetComponent<Image>().color=new Color(.4f,.8f,.66f);
        var label=Text(buttonObject.transform,"Door status",Vector2.zero,new Vector2(800,140),48); label.text="DOOR LOCKED\nSelect to unlock";
        var control=panel.AddComponent<TestDoor>(); control.door=door; control.status=label; control.safety=safety;
        UnityEditor.Events.UnityEventTools.AddPersistentListener(buttonObject.GetComponent<Button>().onClick,control.Toggle);
    }
    static TextMeshProUGUI Text(Transform parent,string name,Vector2 position,Vector2 size,float fontSize)
    {
        var g=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)); g.transform.SetParent(parent,false);
        var rt=g.GetComponent<RectTransform>(); rt.anchoredPosition=position; rt.sizeDelta=size;
        var text=g.GetComponent<TextMeshProUGUI>(); text.fontSize=fontSize; text.color=new Color(.12f,.2f,.18f); text.alignment=TextAlignmentOptions.Center; text.raycastTarget=false; return text;
    }
}
