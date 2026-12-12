using UnityEngine;
using UnityEngine.UI;
namespace NeuroForge.Laboratory
{
    [RequireComponent(typeof(Button))]
    public sealed class DataSplitControl : MonoBehaviour
    {
        public DataSplitExperience experience;
        void OnEnable(){GetComponent<Button>().onClick.AddListener(Pressed);}
        void OnDisable(){GetComponent<Button>().onClick.RemoveListener(Pressed);}
        void Pressed(){if(experience)experience.CompleteSplit();}
        void Update(){GetComponent<Button>().interactable=experience && experience.Ready && !experience.Completed;}
    }
}
