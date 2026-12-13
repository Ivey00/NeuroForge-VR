using UnityEngine;
using UnityEngine.UI;
namespace NeuroForge.Laboratory
{
    [RequireComponent(typeof(Button))]
    public sealed class EvaluationMetricControl : MonoBehaviour
    {
        public ModelEvaluationExperience experience;
        public EvaluationMetric metric;
        void OnEnable(){GetComponent<Button>().onClick.AddListener(Pressed);}
        void OnDisable(){GetComponent<Button>().onClick.RemoveListener(Pressed);}
        public void Pressed(){if(experience)experience.SelectMetric(metric);}
        public void SetAvailable(bool value){GetComponent<Button>().interactable=value;}
    }
}
