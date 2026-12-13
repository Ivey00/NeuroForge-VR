using UnityEngine;
using UnityEngine.UI;

namespace NeuroForge.Laboratory.EDA
{
    [RequireComponent(typeof(Button))]
    public sealed class EDAButton : MonoBehaviour
    {
        public EDAExperience experience;
        [Tooltip("0 hours, 1 absences, 2 analyze; 3/4/5 distributions; 6 scatter Start")]
        public int action;
        int lastFrame=-1;
        public int Station=>action<3?0:action<6?1:2;
        void OnEnable(){GetComponent<Button>().onClick.AddListener(Press);UpdateAvailability();}
        void OnDisable(){GetComponent<Button>().onClick.RemoveListener(Press);}
        public void UpdateAvailability(){GetComponent<Button>().interactable=experience && experience.CanUse(Station);}
        public void Press()
        {
            if(!experience || !experience.CanUse(Station) || lastFrame==Time.frameCount)return;
            lastFrame=Time.frameCount;
            HandLearningDisplay.Interaction(4);
            if(action<2)experience.statistics.SelectFeature((EDAFeature)action);
            else if(action==2)experience.statistics.Analyze();
            else if(action<6)experience.distribution.Show((EDAView)(action-3));
            else experience.relationships.Show();
        }
    }
}
