using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

namespace NeuroForge.Laboratory
{
    // Welcome only: no dataset or later educational mission logic.
    public class WelcomeExperience : MonoBehaviour
    {
        public WelcomeTimeline timeline;
        public WelcomeAudio audioHooks;
        public Transform playerHead,room,novaMotion,buttonMotion,hologram;
        public Transform[] workflow;
        public GameObject[] roadmapHighlights,eyeGlow;
        public GameObject subtitlesPanel,invitation,floorGuide;
        public TMP_Text subtitle,status;
        public Button startButton;
        public XRSimpleInteractable directButton;
        public LabDoor importDoor;
        public float orientationDelay=2;
        public UnityEvent onWelcomeCompleted=new UnityEvent();
        public bool WelcomeCompleted {get;private set;}
        public bool IntroPlayed {get;private set;}
        public bool IsSpeaking => audioHooks.voice && audioHooks.voice.isPlaying;
        public int CompletionCount {get;private set;}
        public int IntroPlayCount {get;private set;}
        public float DialogueTime {get;private set;}
        public float EntryDetectedAt {get;private set;}=-1;
        public float IntroStartedAt {get;private set;}
        bool entered,playing,heardAudio,greeted,revealed;
        Vector3 novaBase,buttonScale,brainScale,brainPosition;
        Vector3[] iconScales;
        Quaternion novaRotation;

        void Awake()
        {
            novaBase=novaMotion.localPosition;novaRotation=novaMotion.localRotation;
            buttonScale=buttonMotion.localScale;brainScale=hologram.localScale;brainPosition=hologram.localPosition;
            iconScales=new Vector3[workflow.Length];for(int i=0;i<workflow.Length;i++)iconScales[i]=workflow[i].localScale;
            floorGuide.SetActive(false);EvaluateAt(-1);subtitlesPanel.SetActive(false);
        }
        void Update()
        {
            if(!entered)
            {
                var local=room.InverseTransformPoint(playerHead.position);
                if(Mathf.Abs(local.x)<3.15f && Mathf.Abs(local.z)<3.15f)
                {if(EntryDetectedAt<0)EntryDetectedAt=Time.unscaledTime;if(Time.unscaledTime-EntryDetectedAt>=orientationDelay){entered=true;ReplayIntro();}}
                else EntryDetectedAt=-1;
            }
            if(playing)
            {
                if(audioHooks.voice.isPlaying){heardAudio=true;EvaluateAt(audioHooks.voice.time);}
                else if(heardAudio){playing=false;EvaluateAt(timeline.voice.length);}
            }
            AnimateGuide();
        }
        public void ReplayIntro()
        {
            entered=true;IntroPlayed=true;IntroPlayCount++;IntroStartedAt=Time.unscaledTime;greeted=false;revealed=false;heardAudio=false;
            audioHooks.voice.Stop();EvaluateAt(-1);audioHooks.voice.clip=timeline.voice;
            audioHooks.voice.time=0;audioHooks.voice.Play();playing=true;
            // Completion and its unlocked door are deliberately independent of replay.
        }
        public void SkipIntro()
        {
            entered=true;IntroPlayed=true;playing=false;audioHooks.voice.Stop();EvaluateAt(timeline.voice.length);
            if(!WelcomeCompleted){subtitlesPanel.SetActive(true);subtitle.text="Ready? Select Start Adventure.";}
        }
        public void CompleteWelcome()
        {
            if(WelcomeCompleted)return;
            WelcomeCompleted=true;CompletionCount++;entered=true;playing=false;
            audioHooks.voice.Stop();subtitlesPanel.SetActive(false);invitation.SetActive(false);
            importDoor.SetLocked(false);floorGuide.SetActive(true);startButton.interactable=false;
            if(directButton)directButton.enabled=false;
            status.text="WELCOME COMPLETE\nDATA IMPORT IS OPEN";
            audioHooks.Play(audioHooks.button);audioHooks.Play(audioHooks.completion);audioHooks.Play(audioHooks.unlock);
            onWelcomeCompleted.Invoke();
        }
        public void OnDirectStart(SelectEnterEventArgs args){CompleteWelcome();}
        // Absolute audio time supports seeking, replay and deterministic validation.
        public void EvaluateAt(float seconds)
        {
            DialogueTime=seconds;
            bool greeting=seconds>=timeline.greeting;
            if(greeting && !greeted){greeted=true;audioHooks.Play(audioHooks.activation);}
            bool showBrain=seconds>=timeline.discovery;
            bool wasShown=hologram.gameObject.activeSelf;
            hologram.gameObject.SetActive(showBrain);
            if(showBrain && !wasShown){var lod=hologram.GetComponent<LODGroup>();if(lod)lod.ForceLOD(1);}
            if(showBrain){hologram.localScale=brainScale*Mathf.SmoothStep(.01f,1,Mathf.Clamp01((seconds-timeline.discovery)/.6f));if(!revealed){revealed=true;audioHooks.Play(audioHooks.hologram);}}
            int stage=greeting?0:-1;
            for(int i=0;i<workflow.Length;i++)
            {
                bool show=seconds>=timeline.workflow[i];workflow[i].gameObject.SetActive(show);
                if(show){stage=i+1;workflow[i].localScale=iconScales[i]*Mathf.SmoothStep(.01f,1,Mathf.Clamp01((seconds-timeline.workflow[i])/.35f));}
            }
            for(int i=0;i<roadmapHighlights.Length;i++)roadmapHighlights[i].SetActive(i==stage);
            invitation.SetActive(seconds>=timeline.callToAction && !WelcomeCompleted);
            string line="";foreach(var cue in timeline.subtitles)if(seconds>=cue.start && seconds<cue.end){line=cue.text;break;}
            subtitle.text=line;subtitlesPanel.SetActive(line.Length>0);
        }
        void AnimateGuide()
        {
            float time=Time.unscaledTime;
            bool greeting=DialogueTime>=timeline.greeting && DialogueTime<timeline.greeting+2;
            var target=DialogueTime>=timeline.callToAction && !WelcomeCompleted?buttonMotion.position:playerHead.position;
            var direction=target-novaMotion.position;
            float yaw=Mathf.Clamp(Mathf.Atan2(-direction.x,-direction.z)*Mathf.Rad2Deg,-40,40);
            float nod=greeting?Mathf.Sin((DialogueTime-timeline.greeting)*5)*5:0;
            novaMotion.localPosition=novaBase+Vector3.up*(Mathf.Sin(time*1.5f)*.016f+(greeting?Mathf.Abs(Mathf.Sin(DialogueTime*4))*.025f:0));
            novaMotion.localRotation=Quaternion.Slerp(novaMotion.localRotation,novaRotation*Quaternion.Euler(nod,yaw,IsSpeaking?Mathf.Sin(time*3)*1.5f:0),Time.unscaledDeltaTime*2.5f);
            foreach(var eye in eyeGlow)eye.SetActive(IsSpeaking || greeting);
            buttonMotion.localScale=buttonScale*(DialogueTime>=timeline.callToAction && !WelcomeCompleted?1+Mathf.Sin(time*2.4f)*.025f:1);
            if(hologram.gameObject.activeSelf){hologram.Rotate(Vector3.up,Time.unscaledDeltaTime*12,Space.Self);hologram.localPosition=brainPosition+Vector3.up*(Mathf.Sin(time*1.8f)*.015f);}
            if(subtitlesPanel.activeSelf)
            {
                var toPlayer=playerHead.position-subtitlesPanel.transform.position;toPlayer.y=0;
                if(toPlayer.sqrMagnitude>.01f)subtitlesPanel.transform.rotation=Quaternion.LookRotation(-toPlayer,Vector3.up);
            }
        }
        void OnDisable(){if(audioHooks && audioHooks.voice)audioHooks.voice.Stop();}
    }
}
