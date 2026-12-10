using UnityEngine.XR.Interaction.Toolkit;
namespace NeuroForge.Laboratory
{
    public class DatasetImportSocket : XRSocketInteractor
    {
        public DataImportExperience experience;
        public override bool CanHover(IXRHoverInteractable interactable)
        {return Correct(interactable.transform.GetComponent<DatasetSheet>()) && base.CanHover(interactable);}
        public override bool CanSelect(IXRSelectInteractable interactable)
        {
            var sheet=interactable.transform.GetComponent<DatasetSheet>();
            if(!Correct(sheet))return false;
            var local=transform.InverseTransformPoint(sheet.transform.position);
            return UnityEngine.Mathf.Abs(local.x)<.18f && UnityEngine.Mathf.Abs(local.z)<.10f
                && UnityEngine.Vector3.Angle(sheet.transform.up,transform.up)<65 && base.CanSelect(interactable);
        }
        bool Correct(DatasetSheet sheet)
        {return experience && experience.CanImport && sheet && sheet==experience.sheet && sheet.dataset==experience.dataset && !sheet.Consumed && experience.SlotVisible();}
    }
}
