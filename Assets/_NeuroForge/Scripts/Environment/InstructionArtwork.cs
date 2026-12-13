using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
namespace NeuroForge.Laboratory
{
    [DefaultExecutionOrder(490)]
    public sealed class InstructionArtwork : MonoBehaviour
    {
        public TMP_Text source;
        public Canvas artwork;
        public RawImage image;
        public DataImportExperience import;
        void LateUpdate(){Refresh();}
        public void Refresh()
        {
            bool waiting=import && !import.Processing && (!import.state || !import.state.Imported);
            var grab=import && import.sheet?import.sheet.GetComponent<XRGrabInteractable>():null;
            bool held=waiting && grab && grab.isSelected;
            bool show=!import || waiting && !held;
            if(source)source.enabled=false;if(artwork){artwork.enabled=show;artwork.gameObject.SetActive(show);}
            var feedback=source?source.GetComponent<FeedbackPanel>():null;if(feedback){feedback.artworkVisible=show;feedback.instructionOverride=held?"Slide it into the blue slot.":null;}
        }
    }
}
