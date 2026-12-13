using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace NeuroForge.Laboratory
{
    public sealed class TrainingConsoleDisplay : MonoBehaviour
    {
        public TMP_Text readout,feedback,curveCaption;
        public Image progressFill;
        public LineRenderer lossCurve;
        public TrainingLossGraphic lossGraphic;
        public Vector2 curveSize=new Vector2(245,110);
        [Range(1,4)] public float curveStrokePixels=2.5f;
        readonly List<Vector2> measurements=new List<Vector2>();
        void Awake(){ConfigureCurve();}
        public void ConfigureCurve()
        {
            if(!lossCurve)return;
            // LineRenderer widths are world metres, even when its local positions
            // are scaled by the world-space screen Canvas (normally 0.001).
            var t=lossCurve.transform;
            float unit=Mathf.Min(t.TransformVector(Vector3.right).magnitude,t.TransformVector(Vector3.up).magnitude);
            lossCurve.startWidth=lossCurve.endWidth=Mathf.Max(.0001f,unit*curveStrokePixels);
            lossCurve.useWorldSpace=false;lossCurve.alignment=LineAlignment.TransformZ;
            var canvas=lossCurve.GetComponentInParent<Canvas>();if(canvas)lossCurve.sortingOrder=canvas.sortingOrder+1;
            // The old world renderer sits behind the screen's Canvas graphics.
            // Keep its reference for existing tooling, and draw with UI geometry.
            lossCurve.enabled=false;
            if(!lossGraphic)
            {
                var go=new GameObject("Actual BCE UI curve",typeof(RectTransform),typeof(CanvasRenderer),typeof(TrainingLossGraphic));
                go.transform.SetParent(lossCurve.transform.parent,false);var rect=go.GetComponent<RectTransform>();
                rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.pivot=Vector2.zero;
                rect.localPosition=lossCurve.transform.localPosition+Vector3.back*3;
                rect.sizeDelta=curveSize;lossGraphic=go.GetComponent<TrainingLossGraphic>();
                lossGraphic.color=new Color(1,.81f,.19f);lossGraphic.raycastTarget=false;
            }
            lossGraphic.strokePixels=curveStrokePixels;
        }
        static string Number(double v)=>v.ToString("0.0000",CultureInfo.InvariantCulture);
        public void Clear(int count,int max,string message)
        {
            ConfigureCurve();
            if(lossGraphic)lossGraphic.Clear();
            measurements.Clear();if(lossCurve)lossCurve.positionCount=0;if(progressFill)progressFill.fillAmount=0;
            if(readout)readout.text="Train rows: "+count+"\nFeatures: 2\nStatus: "+(count==0?"Waiting":"Ready")+"\nIteration: 0 / "+max+"\nBCE: —\nProgress: 0%";
            if(curveCaption)curveCaption.text="BCE";Message(message);
        }
        public void Message(string value){if(feedback)feedback.text=value;}
        public void UpdateFit(LogisticTraining fit,bool done)
        {
            float fraction=(float)fit.Iteration/fit.Settings.maximumIterations;
            if(progressFill)progressFill.fillAmount=fraction;
            if(readout)readout.text="Train rows: "+fit.Source.Count+"\nFeatures: 2\nStatus: "+(done?"Completed":"Training")+"\nIteration: "+fit.Iteration+" / "+fit.Settings.maximumIterations+"\nBCE: "+Number(fit.DataLoss)+"\nProgress: "+(fraction*100).ToString("0.0",CultureInfo.InvariantCulture)+"%";
            if(curveCaption)curveCaption.text="BCE "+Number(fit.DataLoss);
            if(measurements.Count==0 || measurements[measurements.Count-1].x!=fit.Iteration)measurements.Add(new Vector2(fit.Iteration,(float)fit.DataLoss));
            if(measurements.Count>256)for(int i=measurements.Count-2;i>0;i-=2)measurements.RemoveAt(i);
            if(lossCurve)
            {
                ConfigureCurve();
                lossCurve.positionCount=measurements.Count;float maximum=.000001f;foreach(var point in measurements)maximum=Mathf.Max(maximum,point.y);
                for(int i=0;i<measurements.Count;i++)lossCurve.SetPosition(i,new Vector3(measurements[i].x/fit.Settings.maximumIterations*curveSize.x,measurements[i].y/maximum*curveSize.y,-3));
                if(lossGraphic)lossGraphic.SetMeasurements(measurements,curveSize,fit.Settings.maximumIterations);
            }
        }
    }
}
