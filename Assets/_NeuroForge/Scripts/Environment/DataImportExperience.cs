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
        public Transform room,playerHead,insertionEnd;
        public PlayerSafety safety;
        public LabDoor cleaningDoor;
        public TMP_Text instruction;
        public GameObject dataframe,guide,successIndicator,nextGuide;
        public AudioSource effects;
        public AudioClip insertionSound,successSound;
        public bool Processing {get;private set;}
        public bool CanImport => welcome && welcome.WelcomeCompleted && !state.Imported && !Processing;
        Vector3 guideScale;
        void Awake(){dataframe.SetActive(false);successIndicator.SetActive(false);nextGuide.SetActive(false);guideScale=guide.transform.localScale;}
        void OnEnable(){socket.selectEntered.AddListener(Inserted);}
        void OnDisable(){socket.selectEntered.RemoveListener(Inserted);}
        void Update()
        {
            var local=room.InverseTransformPoint(playerHead.position);
            bool entered=welcome.WelcomeCompleted && Mathf.Abs(local.x)<3.15f && Mathf.Abs(local.z)<3.15f;
            guide.SetActive(entered && !state.Imported && !Processing);
            if(guide.activeSelf)guide.transform.localScale=guideScale*(1+Mathf.Sin(Time.unscaledTime*2)*.04f);
        }
        public bool SlotVisible(){return !safety.HeadBlocked && safety.ClearPath(playerHead.position,socket.transform.position);}
        void Inserted(SelectEnterEventArgs args)
        {
            if(CanImport && args.interactableObject.transform.GetComponent<DatasetSheet>()==sheet)StartCoroutine(Import());
        }
        IEnumerator Import()
        {
            Processing=true;sheet.Consumed=true;instruction.text="IMPORTING...";guide.SetActive(false);
            if(insertionSound && effects)effects.PlayOneShot(insertionSound);
            yield return null;socket.enabled=false;sheet.GetComponent<XRGrabInteractable>().enabled=false;
            var body=sheet.GetComponent<Rigidbody>();body.isKinematic=true;body.useGravity=false;sheet.GetComponent<Collider>().enabled=false;
            var start=sheet.transform.position;var rotation=sheet.transform.rotation;
            for(float elapsed=0;elapsed<.65f;elapsed+=Time.deltaTime){float t=Mathf.SmoothStep(0,1,elapsed/.65f);sheet.transform.SetPositionAndRotation(Vector3.Lerp(start,insertionEnd.position,t),Quaternion.Slerp(rotation,insertionEnd.rotation,t));yield return null;}
            sheet.gameObject.SetActive(false);yield return new WaitForSeconds(.45f);
            if(state.Import(dataset)){successIndicator.SetActive(true);dataframe.SetActive(true);nextGuide.SetActive(true);instruction.text="IMPORT SUCCESSFUL!\nYour data is now a DataFrame.";cleaningDoor.SetLocked(false);if(successSound && effects)effects.PlayOneShot(successSound);}
            Processing=false;
        }
    }
}
