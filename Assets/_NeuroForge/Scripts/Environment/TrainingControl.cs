using UnityEngine;
using UnityEngine.UI;
namespace NeuroForge.Laboratory
{
    public enum TrainingAction { Train, Reset, Save }
    [RequireComponent(typeof(Button))]
    public sealed class TrainingControl : MonoBehaviour
    {
        public ModelTrainingExperience experience;
        public int column=-1;
        public TrainingAction action;
        void OnEnable(){GetComponent<Button>().onClick.AddListener(Pressed);}
        void OnDisable(){GetComponent<Button>().onClick.RemoveListener(Pressed);}
        void Pressed(){if(!experience)return;if(column>=0)experience.preparation.Cycle(column);else if(action==TrainingAction.Train)experience.Train();else if(action==TrainingAction.Reset)experience.ResetTraining();else experience.Save();}
        void Update()
        {
            if(!experience)return;
            GetComponent<Button>().interactable=column>=0?experience.Ready && !experience.Busy:action==TrainingAction.Reset?experience.Ready || experience.Busy:action==TrainingAction.Train?experience.CanTrain:experience.CanSave;
        }
    }
}
