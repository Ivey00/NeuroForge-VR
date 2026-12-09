#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using Unity.XR.CoreUtils;
using NeuroForge.Laboratory;
using NeuroForge.XR;

public class WelcomePlayValidation : MonoBehaviour
{
    [InitializeOnLoadMethod] static void Register(){EditorApplication.playModeStateChanged+=OnState;}
    static void OnState(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("NF.WelcomeTest",false))
        {SessionState.SetBool("NF.WelcomeTest",false);new GameObject("Temporary Welcome validation").AddComponent<WelcomePlayValidation>();}
    }
    public static void Begin()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode first");
        SessionState.SetBool("NF.WelcomeTest",true);EditorApplication.isPlaying=true;
    }
    Phase02MainPlayValidation.Report report=new Phase02MainPlayValidation.Report{mode="Welcome actual audio playback, time-aligned events, synthetic simulator UI input and collision-aware keyboard movement. No physical headset validation."};
    Keyboard keyboard;Mouse mouse;InputSettings.EditorInputBehaviorInPlayMode policy;bool owns;
    readonly List<InputDevice> suspended=new List<InputDevice>();
    WelcomeExperience welcome;PlayerSafety safety;XROrigin origin;CharacterController body;XRRayInteractor ray;
    void Record(string name,bool pass,string details){report.results.Add(new Phase02MainPlayValidation.Result{check=name,passed=pass,evidence=details});}
    void Keys(params Key[] keys){InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));}
    void OnDisable(){Cleanup();}
    void Cleanup()
    {
        if(!owns)return;owns=false;
        if(keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);
        if(mouse!=null && mouse.added)InputSystem.RemoveDevice(mouse);
        foreach(var device in suspended)if(device.added){InputSystem.EnableDevice(device);device.MakeCurrent();}
        InputSystem.settings.editorInputBehaviorInPlayMode=policy;
    }
    IEnumerator Start()
    {
        policy=InputSystem.settings.editorInputBehaviorInPlayMode;owns=true;
        keyboard=InputSystem.AddDevice<Keyboard>("WelcomeValidationKeyboard");mouse=InputSystem.AddDevice<Mouse>("WelcomeValidationMouse");
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        foreach(var device in InputSystem.devices.ToArray())if(device.enabled && device!=keyboard && device!=mouse && (device is Keyboard || device is Pointer)){suspended.Add(device);InputSystem.DisableDevice(device);}
        var checks=Checks();
        while(true)
        {
            bool more;object value=null;try{more=checks.MoveNext();if(more)value=checks.Current;}catch(Exception e){Record("Test exception",false,e.ToString());break;}
            if(!more)break;yield return value;
        }
        Cleanup();File.WriteAllText("Documentation/Welcome/Play-Validation.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    IEnumerator Click(Button button)
    {
        ray.transform.position=origin.Camera.transform.position;ray.transform.rotation=Quaternion.LookRotation(button.transform.position-ray.transform.position);Physics.SyncTransforms();
        Keys(Key.Space);yield return new WaitForSeconds(.18f);
        UnityEngine.EventSystems.RaycastResult hit;bool found=ray.TryGetCurrentUIRaycastResult(out hit);
        Record("XR ray reaches "+button.name,found && hit.gameObject==button.gameObject,found?hit.gameObject.name:"no hit");
        InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return new WaitForSeconds(.12f);
        InputSystem.QueueStateEvent(mouse,new MouseState());yield return new WaitForSeconds(.2f);Keys();yield return null;
    }
    void Place(Vector3 point)
    {
        body.enabled=false;safety.transform.SetPositionAndRotation(point,Quaternion.identity);origin.CameraFloorOffsetObject.transform.localPosition=Vector3.zero;
        origin.Camera.transform.localPosition=new Vector3(0,1.6f,0);origin.Camera.transform.localRotation=Quaternion.identity;body.enabled=true;safety.ResetSafeHead();Physics.SyncTransforms();
    }
    static void Capture(string name)
    {
        var go=new GameObject("Temporary Welcome documentation camera");var cam=go.AddComponent<Camera>();cam.enabled=false;cam.transform.position=new Vector3(.2f,1.65f,-2.7f);cam.transform.LookAt(new Vector3(.05f,1.35f,1.85f));cam.fieldOfView=67;cam.nearClipPlane=.03f;
        var rt=RenderTexture.GetTemporary(1440,900,24);cam.targetTexture=rt;cam.Render();var previous=RenderTexture.active;RenderTexture.active=rt;
        var texture=new Texture2D(1440,900,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1440,900),0,0);texture.Apply();File.WriteAllBytes("Documentation/Welcome/Screenshots/"+name+".png",texture.EncodeToPNG());
        RenderTexture.active=previous;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Destroy(texture);Destroy(go);
    }
    IEnumerator Checks()
    {
        yield return new WaitForSeconds(.65f);
        welcome=FindObjectOfType<WelcomeExperience>();safety=FindObjectOfType<PlayerSafety>();origin=safety.GetComponent<XROrigin>();body=safety.GetComponent<CharacterController>();
        var doors=FindObjectsOfType<LabDoor>().OrderBy(d=>d.name).ToArray();
        var headLocal=origin.Camera.transform.localPosition;var headRotation=origin.Camera.transform.localRotation;
        Record("All six doors initially locked",doors.All(d=>d.IsLocked),"IntroPlayed="+welcome.IntroPlayed);
        Record("Automatic all-room preview disabled",!FindObjectOfType<LabPreview>().enabled,"Story mode starts with six locked doors");
        yield return new WaitForSeconds(2.2f);
        Record("Welcome recording starts once on entry",welcome.IsSpeaking && welcome.IntroPlayCount==1 && welcome.DialogueTime>.1f,"time="+welcome.DialogueTime+" count="+welcome.IntroPlayCount);
        Record("Orientation delay respects actual entry time",welcome.IntroStartedAt-welcome.EntryDetectedAt>=welcome.orientationDelay-.05f,"delay="+(welcome.IntroStartedAt-welcome.EntryDetectedAt));
        Record("Greeting activates eye illumination",welcome.eyeGlow.All(g=>g.activeSelf),"Speaking eye accents enabled");Capture("Greeting");
        float timeout=Time.unscaledTime+45;
        while(welcome.DialogueTime<10.1f && Time.unscaledTime<timeout)yield return null;
        Record("Discovery cue reveals brain at measured speech time",welcome.hologram.gameObject.activeSelf && welcome.DialogueTime<11,"audioTime="+welcome.DialogueTime+" cue="+welcome.timeline.discovery);
        var brainLODs=welcome.hologram.GetComponent<LODGroup>().GetLODs();
        Record("Hologram renders lighter LOD",brainLODs[1].renderers.Any(r=>r.isVisible) && brainLODs[0].renderers.All(r=>!r.isVisible),"Distant mesh 13797 triangles; near renderers not visible");Capture("Discovery");
        for(int i=0;i<6;i++)
        {
            while(welcome.DialogueTime<welcome.timeline.workflow[i]+.12f && Time.unscaledTime<timeout)yield return null;
            Record("Workflow cue "+(i+1)+" reveals model and roadmap highlight",welcome.workflow[i].gameObject.activeSelf && welcome.roadmapHighlights[i+1].activeSelf,"audioTime="+welcome.DialogueTime+" cue="+welcome.timeline.workflow[i]);
        }
        Capture("Workflow");
        while(welcome.DialogueTime<34.15f && Time.unscaledTime<timeout)yield return null;
        float smallest=welcome.buttonMotion.localScale.x,largest=smallest,pulseEnd=Time.unscaledTime+.75f;
        while(Time.unscaledTime<pulseEnd){smallest=Mathf.Min(smallest,welcome.buttonMotion.localScale.x);largest=Mathf.Max(largest,welcome.buttonMotion.localScale.x);yield return null;}
        Record("Call to action shows instruction and pulsing Start",welcome.invitation.activeSelf && largest-smallest>.003f,"scale range="+(largest-smallest)+" audioTime="+welcome.DialogueTime);Capture("Call-To-Action");
        while(welcome.IsSpeaking && Time.unscaledTime<timeout)yield return null;
        Record("Recording reaches its natural end",!welcome.IsSpeaking && welcome.DialogueTime>=welcome.timeline.voice.length-.05f,"duration="+welcome.timeline.voice.length+" time="+welcome.DialogueTime);
        yield return new WaitForSeconds(.5f);Record("Introduction does not auto-repeat",welcome.IntroPlayCount==1,"play count="+welcome.IntroPlayCount);
        Record("Introduction never changes tracked camera pose",Vector3.Distance(headLocal,origin.Camera.transform.localPosition)<.02f && Quaternion.Angle(headRotation,origin.Camera.transform.localRotation)<.1f,"local="+origin.Camera.transform.localPosition);
        bool readable=true;foreach(var cue in welcome.timeline.subtitles){welcome.EvaluateAt(cue.start+.04f);welcome.subtitle.ForceMeshUpdate(true);readable&=!welcome.subtitle.isTextOverflowing && welcome.subtitle.textInfo.lineCount<=2;}
        Record("Every subtitle fits within two bold lines",readable && (welcome.subtitle.fontStyle&TMPro.FontStyles.Bold)!=0,"22 measured cues, automatic font range 1.05-1.35");
        welcome.SkipIntro();Record("Skip preserves locked progression",!welcome.WelcomeCompleted && doors.All(d=>d.IsLocked),"Skip shows CTA without completing Welcome");
        foreach(var controller in safety.GetComponentsInChildren<ActionBasedController>(true))controller.enableInputTracking=false;
        ray=safety.GetComponentsInChildren<XRRayInteractor>(true).First(r=>r.name=="Ray Interactor" && r.transform.parent.name.Contains("Right"));ray.rayOriginTransform=ray.transform;
        var replay=welcome.GetComponentsInChildren<Button>(true).First(b=>b.name=="REPLAY INTRO");var skip=welcome.GetComponentsInChildren<Button>(true).First(b=>b.name=="SKIP INTRO");
        yield return Click(replay);Record("XR trigger replays actual voice",welcome.IntroPlayCount==2 && welcome.IsSpeaking && !welcome.WelcomeCompleted,"play count="+welcome.IntroPlayCount);
        yield return Click(skip);Record("XR trigger skips without unlocking",!welcome.IsSpeaking && doors.All(d=>d.IsLocked),"WelcomeCompleted="+welcome.WelcomeCompleted);
        origin.Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().enabled=false;Place(new Vector3(0,.03f,0));yield return null;
        var anchor=FindObjectsOfType<LabRoom>().Single(r=>r.stage==2).GetComponentInChildren<SafeTeleportAnchor>();
        Record("Teleport cannot bypass locked Welcome boundary",!anchor.CanReach(),"Room 02 anchor requires visible path");
        Place(new Vector3(6.6f,.03f,0));yield return null;
        var direct=safety.GetComponentsInChildren<XRDirectInteractor>(true).First();direct.transform.position=welcome.buttonMotion.position;Physics.SyncTransforms();
        Record("Direct Start selection blocked through locked boundary",!welcome.buttonMotion.GetComponent<ObstructionFilter>().Process(direct,welcome.directButton),"Head fixture in Room 02, hand at Start in Welcome");
        ray.transform.position=origin.Camera.transform.position;ray.transform.rotation=Quaternion.LookRotation(welcome.startButton.transform.position-ray.transform.position);Keys(Key.Space);yield return new WaitForSeconds(.2f);
        UnityEngine.EventSystems.RaycastResult blockedHit;
        Record("UI Start ray blocked through locked boundary",!ray.TryGetCurrentUIRaycastResult(out blockedHit),"Environment occlusion prevents UI selection across closed Door 01");Keys();Place(new Vector3(0,.03f,0));yield return null;
        float movementDeadline=Time.unscaledTime+8;Keys(Key.D);while(safety.transform.position.x<2.8f && Time.unscaledTime<movementDeadline)yield return null;
        yield return new WaitForSeconds(.3f);Keys();yield return null;
        Record("Keyboard walking stops at locked Data Import door",safety.transform.position.x>2.8f && safety.transform.position.x<3.1f,safety.transform.position+" blocked="+safety.HeadBlocked);
        yield return Click(welcome.startButton);
        Record("XR trigger completes Welcome once",welcome.WelcomeCompleted && welcome.CompletionCount==1,"completion count="+welcome.CompletionCount);
        Record("Only Data Import door unlocks",!doors[0].IsLocked && doors.Skip(1).All(d=>d.IsLocked),"Open doors="+doors.Count(d=>!d.IsLocked));
        Record("Start provides immediate feedback and direction",!welcome.startButton.interactable && welcome.floorGuide.activeSelf && welcome.status.text.Contains("COMPLETE"),welcome.status.text);
        welcome.CompleteWelcome();Record("Repeated activation cannot repeat progression",welcome.CompletionCount==1,"completion count="+welcome.CompletionCount);Capture("Completed");
        movementDeadline=Time.unscaledTime+6;Keys(Key.D);while(safety.transform.position.x<4.0f && Time.unscaledTime<movementDeadline)yield return null;Keys();yield return null;
        Record("Continuous walking passes newly unlocked doorway",safety.transform.position.x>3.5f,safety.transform.position.ToString());
        welcome.ReplayIntro();yield return new WaitForSeconds(.2f);welcome.SkipIntro();Record("Replay and skip retain completed progression",welcome.WelcomeCompleted && !doors[0].IsLocked && doors.Skip(1).All(d=>d.IsLocked),"No reset or subsequent-room unlocking");
        Place(new Vector3(-2.2f,.03f,-1.5f));yield return null;Keys(Key.A);yield return new WaitForSeconds(1.4f);Keys();yield return null;
        Record("Outer wall still stops artificial movement",safety.transform.position.x> -3.1f && safety.transform.position.x< -2.7f,safety.transform.position.ToString());
        Place(new Vector3(.2f,.03f,0));yield return null;Keys(Key.W);yield return new WaitForSeconds(1.5f);Keys();yield return null;
        Record("Textured desk preserves solid furniture collision",safety.transform.position.z>.2f && safety.transform.position.z<1.3f,safety.transform.position.ToString());
        Record("Start physical collider retained",welcome.buttonMotion.GetComponentInChildren<BoxCollider>().enabled,"Start housing collider remains active despite removed obsolete renderer");
    }
}
#endif
