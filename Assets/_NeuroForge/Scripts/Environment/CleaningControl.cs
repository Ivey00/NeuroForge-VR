using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
namespace NeuroForge.Laboratory
{
    public class CleaningControl : MonoBehaviour,IXRSelectFilter
    {
        public CleaningExperience experience;
        public int action; // 0 mean, 1 median, 2 format
        public bool canProcess=>isActiveAndEnabled;
        public bool Process(IXRSelectInteractor interactor,IXRSelectInteractable interactable)=>experience && experience.CanOperate(action);
        void OnEnable(){var button=GetComponent<Button>();if(button)button.onClick.AddListener(Press);var touch=GetComponent<XRSimpleInteractable>();if(touch){touch.selectEntered.AddListener(Selected);touch.selectFilters.Add(this);}}
        void OnDisable(){var button=GetComponent<Button>();if(button)button.onClick.RemoveListener(Press);var touch=GetComponent<XRSimpleInteractable>();if(touch){touch.selectEntered.RemoveListener(Selected);touch.selectFilters.Remove(this);}}
        void Selected(SelectEnterEventArgs args){Press();}
        public void Press(){if(experience && experience.CanOperate(action))HandLearningDisplay.Interaction(3);experience.Apply(action);}
    }
}
