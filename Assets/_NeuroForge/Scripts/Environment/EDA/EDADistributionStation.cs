using System.Collections;
using System.Linq;
using UnityEngine;
using TMPro;

namespace NeuroForge.Laboratory.EDA
{
    public sealed class EDADistributionStation : MonoBehaviour
    {
        public EDAExperience experience;
        public Transform machine,chartOrigin;
        public Vector2 chartSize=new Vector2(.74f,.40f);
        public float animationDuration=.6f;
        public Vector3 intervalLabelOffset=new Vector3(0,-.055f,-.26f);
        public Vector3 axisLabelPosition=new Vector3(0,-.13f,-.28f);
        public Vector3 countLabelPosition=new Vector3(-.57f,.20f,-.06f);
        public TMP_Text feedback;
        public Transform[] Bars {get;private set;}
        public TMP_Text[] FrequencyLabels {get;private set;}
        public TMP_Text[] IntervalLabels {get;private set;}
        public int[] Frequencies {get;private set;}
        public EDAView? CurrentView {get;private set;}
        public bool Complete=>seen==7;
        public int CountMaximum {get;private set;}
        public bool Animating=>animation!=null;
        int seen;
        Coroutine animation;
        TMP_Text xLabel;
        void Awake(){EDAVisual.GraphBackground(chartOrigin,false);}
        void BuildOnce()
        {
            if(Bars!=null)return;
            CountMaximum=EDAAnalysis.CommonMaximum(experience.Rows);
            EDAVisual.Axes(experience,chartOrigin,chartSize.x,chartSize.y,CountMaximum,"","Number of Students");
            xLabel=chartOrigin.Find("X axis label").GetComponentInChildren<TMP_Text>();
            xLabel.transform.parent.localPosition=axisLabelPosition;
            chartOrigin.Find("Y axis label").localPosition=countLabelPosition;
            Bars=new Transform[4];FrequencyLabels=new TMP_Text[4];IntervalLabels=new TMP_Text[4];
            for(int i=0;i<4;i++)
            {
                Bars[i]=EDAVisual.Shape(chartOrigin,"Frequency bar "+i,PrimitiveType.Cube,Vector3.zero,Vector3.one,experience.histogramMaterial);
                FrequencyLabels[i]=EDAVisual.Text(experience,chartOrigin,"Frequency "+i,"",Vector3.zero,new Vector2(.15f,.07f),.030f);
                IntervalLabels[i]=EDAVisual.Text(experience,chartOrigin,"Bin or category "+i,"",Vector3.zero,new Vector2(.23f,.12f),.027f);
            }
        }
        public void ResetDisplay(){if(feedback)feedback.text="Explore all three views";}
        public bool Show(EDAView view)
        {
            if(!experience.CanUse(1))return false;
            EDAVisual.GraphBackground(chartOrigin,true);
            BuildOnce();if(animation!=null){StopCoroutine(animation);animation=null;}
            CurrentView=view;Frequencies=EDAAnalysis.Counts(experience.Rows,view);var labels=EDAAnalysis.Labels(view);
            xLabel.text=view==EDAView.Results?"Result categories":EDAAnalysis.FeatureName((EDAFeature)view);
            for(int i=0;i<4;i++)
            {
                bool active=i<Frequencies.Length;Bars[i].gameObject.SetActive(active);FrequencyLabels[i].transform.parent.gameObject.SetActive(active);IntervalLabels[i].transform.parent.gameObject.SetActive(active);if(!active)continue;
                float span=chartSize.x/Frequencies.Length;float x=-chartSize.x/2+span*(i+.5f);float width=view==EDAView.Results?span*.58f:span;
                Bars[i].GetComponent<Renderer>().sharedMaterial=view==EDAView.Results?(i==0?experience.passMaterial:experience.failMaterial):(view==EDAView.Absences && experience.absencesHistogramMaterial?experience.absencesHistogramMaterial:experience.histogramMaterial);
                Bars[i].GetComponent<Renderer>().enabled=Frequencies[i]>0;
                Bars[i].localPosition=new Vector3(x,0,0);Bars[i].localScale=new Vector3(width,0,.09f);
                FrequencyLabels[i].text=Frequencies[i].ToString();FrequencyLabels[i].alpha=0;
                IntervalLabels[i].text=labels[i];IntervalLabels[i].transform.parent.localPosition=new Vector3(x,0,0)+intervalLabelOffset;
            }
            animation=StartCoroutine(Grow(view));return true;
        }
        IEnumerator Grow(EDAView view)
        {
            float t=0;
            do
            {
                float f=animationDuration>0?Mathf.SmoothStep(0,1,Mathf.Clamp01(t/animationDuration)):1;
                for(int i=0;i<Frequencies.Length;i++)
                {
                    float h=chartSize.y*Frequencies[i]/CountMaximum;var scale=Bars[i].localScale;scale.y=h*f;Bars[i].localScale=scale;
                    var p=Bars[i].localPosition;p.y=h*f/2;Bars[i].localPosition=p;
                    FrequencyLabels[i].transform.parent.localPosition=new Vector3(p.x,h*f+.05f,-.065f);FrequencyLabels[i].alpha=f;
                }
                t+=Time.unscaledDeltaTime;yield return null;
            }while(t<=animationDuration);
            for(int i=0;i<Frequencies.Length;i++){float h=chartSize.y*Frequencies[i]/CountMaximum;var s=Bars[i].localScale;s.y=h;Bars[i].localScale=s;var p=Bars[i].localPosition;p.y=h/2;Bars[i].localPosition=p;FrequencyLabels[i].alpha=1;FrequencyLabels[i].transform.parent.localPosition=new Vector3(p.x,h+.05f,-.065f);}
            animation=null;seen|=1<<(int)view;feedback.text=BitCount(seen)+" / 3 explored";experience.CheckProgress();
        }
        static int BitCount(int v)=>Enumerable.Range(0,3).Count(i=>(v&(1<<i))!=0);
    }
}
