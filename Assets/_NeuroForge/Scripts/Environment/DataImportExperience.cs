using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using NeuroForge.XR;
namespace NeuroForge.Laboratory
{
    public class DataImportExperience : MonoBehaviour
    {
        public StudentDataset dataset;
        public AdventureDatasetState state;
        public WelcomeExperience welcome;
        public DatasetSheet sheet;
        public DatasetImportSocket socket;
        public Transform room,playerHead,insertionEnd,machine;
        public PlayerSafety safety;
        public LabDoor cleaningDoor;
        public TMP_Text instruction;
        public GameObject dataframe,guide,successIndicator,nextGuide;
        public bool showWallDataframe=true;
        public AudioSource effects;
        public AudioClip insertionSound,successSound;
        public bool Processing {get;private set;}
        public bool CanImport => welcome && welcome.WelcomeCompleted && !state.Imported && !Processing;
        Vector3 guideScale;bool pendingImport;
        readonly RaycastHit[] visibilityHits=new RaycastHit[32];
        void Awake(){dataframe.SetActive(false);successIndicator.SetActive(false);nextGuide.SetActive(false);guideScale=guide.transform.localScale;socket.PrepareForSheet();}
        void OnEnable(){socket.selectEntered.AddListener(Inserted);}
        void OnDisable(){socket.selectEntered.RemoveListener(Inserted);}
        void Update()
        {
            // Finish XRI's selection callback before taking over its pose/physics.
            if(pendingImport){pendingImport=false;StartCoroutine(Import());}
            var local=room.InverseTransformPoint(playerHead.position);
            bool entered=welcome.WelcomeCompleted && Mathf.Abs(local.x)<3.15f && Mathf.Abs(local.z)<3.15f;
            guide.SetActive(entered && !state.Imported && !Processing);
            if(guide.activeSelf)guide.transform.localScale=guideScale*(1+Mathf.Sin(Time.unscaledTime*2)*.04f);
        }
        public bool SlotVisible()
        {
            if(safety.HeadBlocked)return false;
            var target=socket.transform.position+socket.transform.up*.12f;var delta=target-playerHead.position;
            int count=Physics.RaycastNonAlloc(playerHead.position,delta.normalized,visibilityHits,delta.magnitude,safety.solidMask,QueryTriggerInteraction.Ignore);
            if(count==visibilityHits.Length)return false;
            for(int i=0;i<count;i++)if(!machine || !visibilityHits[i].transform.IsChildOf(machine))return false;
            return true;
        }
        void Inserted(SelectEnterEventArgs args)
        {
            if(CanImport && args.interactableObject.transform.GetComponent<DatasetSheet>()==sheet)
            {Processing=true;sheet.Consumed=true;pendingImport=true;instruction.text="IMPORTING...";guide.SetActive(false);}
        }
        IEnumerator Import()
        {
            if(insertionSound && effects)effects.PlayOneShot(insertionSound);
            socket.enabled=false;sheet.GetComponent<XRGrabInteractable>().enabled=false;
            var body=sheet.GetComponent<Rigidbody>();body.isKinematic=true;body.useGravity=false;sheet.GetComponent<Collider>().enabled=false;
            sheet.SetWorldScale(socket.ReleaseScale);sheet.transform.SetPositionAndRotation(socket.ReleasePose.position,socket.ReleasePose.rotation);
            var startCenter=sheet.GeometryCenter;var rotation=sheet.transform.rotation;
            float fit=Mathf.Min(1,socket.OpeningWidth*.88f/sheet.WorldSize.x);
            var finalScale=socket.ReleaseScale*fit;float finalHeight=sheet.WorldSize.y*fit;
            var above=socket.transform.position+socket.transform.up*(finalHeight*.5f+.025f);
            var inside=socket.transform.position-socket.transform.up*(finalHeight*.5f+.08f);
            insertionEnd.position=inside;
            for(float elapsed=0;elapsed<.9f;elapsed+=Time.deltaTime)
            {
                float align=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/.3f));float feed=Mathf.SmoothStep(0,1,Mathf.Clamp01((elapsed-.25f)/.65f));
                var worldScale=Vector3.Lerp(socket.ReleaseScale,finalScale,align);var turn=Quaternion.Slerp(rotation,socket.transform.rotation,align);
                var center=Vector3.Lerp(Vector3.Lerp(startCenter,above,align),inside,feed);
                sheet.SetWorldScale(worldScale);sheet.transform.SetPositionAndRotation(center-turn*Vector3.Scale(sheet.PaperCollider.center,worldScale),turn);yield return null;
            }
            sheet.SetWorldScale(finalScale);sheet.transform.SetPositionAndRotation(inside-socket.transform.rotation*Vector3.Scale(sheet.PaperCollider.center,finalScale),socket.transform.rotation);
            sheet.gameObject.SetActive(false);yield return new WaitForSeconds(.45f);
            if(state.Import(dataset)){successIndicator.SetActive(true);dataframe.SetActive(showWallDataframe);nextGuide.SetActive(true);instruction.text="IMPORT SUCCESSFUL!\nYour data is now a DataFrame.";cleaningDoor.SetLocked(false);if(successSound && effects)effects.PlayOneShot(successSound);}
            Processing=false;
        }
    }
}
