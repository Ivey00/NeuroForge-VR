using System.Collections;
using UnityEngine;
using TMPro;

namespace NeuroForge.Laboratory.EDA
{
    public sealed class EDAStatisticsStation : MonoBehaviour
    {
        public EDAExperience experience;
        public Transform machine;
        public TMP_Text minimum,average,maximum,feature,feedback;
        public float revealDuration=.35f;
        public bool HoursAnalyzed {get;private set;}
        public bool AbsencesAnalyzed {get;private set;}
        public bool Complete=>HoursAnalyzed && AbsencesAnalyzed;
        public EDAFeature? Selected {get;private set;}
        public EDAStatistics? Displayed {get;private set;}
        Coroutine reveal;
        public void ResetDisplay(){minimum.text=average.text=maximum.text="--";feature.text="Choose a feature";feedback.text=experience.Ready?"Analyze both features":"Finish Data Cleaning first";}
        public void SelectFeature(EDAFeature f)
        {
            if(!experience.CanUse(0))return;
            if(Selected==f)return;
            if(reveal!=null){StopCoroutine(reveal);reveal=null;}
            Selected=f;Displayed=null;minimum.text=average.text=maximum.text="--";
            minimum.alpha=average.alpha=maximum.alpha=1;feature.text=EDAAnalysis.FeatureName(f);feedback.text="Press the orange Play button";
        }
        public bool Analyze()
        {
            if(!experience.CanUse(0) || !Selected.HasValue){if(experience.Ready)feedback.text="Choose Study Hours or Absences";return false;}
            if(reveal!=null)StopCoroutine(reveal);
            var f=Selected.Value;var values=EDAAnalysis.Statistics(experience.Rows,f);Displayed=values;
            minimum.text=EDAAnalysis.Number(values.Minimum);average.text=EDAAnalysis.Number(values.Average);maximum.text=EDAAnalysis.Number(values.Maximum);
            reveal=StartCoroutine(Reveal(f));return true;
        }
        IEnumerator Reveal(EDAFeature f)
        {
            for(float t=0;t<revealDuration;t+=Time.unscaledDeltaTime){float a=revealDuration>0?Mathf.Clamp01(t/revealDuration):1;minimum.alpha=average.alpha=maximum.alpha=a;yield return null;}
            minimum.alpha=average.alpha=maximum.alpha=1;reveal=null;
            if(f==EDAFeature.StudyHours)HoursAnalyzed=true;else AbsencesAnalyzed=true;
            feedback.text=Complete?"Both features analyzed!":"1 / 2 features analyzed";experience.CheckProgress();
        }
    }
}
