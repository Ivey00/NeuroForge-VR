using System.Globalization;
using TMPro;
using UnityEngine;
namespace NeuroForge.Laboratory
{
    public sealed class EvaluationCards : MonoBehaviour
    {
        public TMP_Text metricTitle,metricValue,metricExplanation,metricCalculation;
        public TMP_Text[] matrixCounts,reportCells;
        public TMP_Text accuracySummary,reportNote,status;
        static readonly string[] Names={"Accuracy","Precision","Recall","F1-score"};
        static readonly string[] Explanations={"Proportion of all predictions that are correct.","Proportion of predicted Pass students who actually passed.","Proportion of actual Pass students correctly identified.","Harmonic mean of Precision and Recall."};
        static string Percentage(double? value)=>value.HasValue?(value.Value*100).ToString("0.0",CultureInfo.InvariantCulture)+"%":"N/A";
        public void Waiting(string reason)
        {
            metricTitle.text="Selected metric";metricValue.text="—";metricExplanation.text=reason;metricCalculation.text="";
            foreach(var text in matrixCounts)text.text="—";foreach(var text in reportCells)text.text="—";
            accuracySummary.text="";reportNote.text="Waiting for your saved model + Test Set.";status.text=reason;
        }
        public void Show(ModelEvaluationResult result)
        {
            var c=result.Counts;int[] values={c.TN,c.FP,c.FN,c.TP};for(int i=0;i<4;i++)matrixCounts[i].text=values[i].ToString();
            for(int label=0;label<2;label++)
            {
                int start=label*4;reportCells[start].text=Percentage(c.ReportMetric(EvaluationMetric.Precision,label));
                reportCells[start+1].text=Percentage(c.ReportMetric(EvaluationMetric.Recall,label));reportCells[start+2].text=Percentage(c.ReportMetric(EvaluationMetric.F1,label));reportCells[start+3].text=c.Support(label).ToString();
            }
            accuracySummary.text="Accuracy: "+Percentage(c.Metric(EvaluationMetric.Accuracy))+" · Test rows: "+c.Total;
            reportNote.text="Undefined report ratios use 0% (zero_division=0).";
            Select(result,EvaluationMetric.Accuracy,0);
        }
        public void Select(ModelEvaluationResult result,EvaluationMetric metric,int explored)
        {
            var c=result.Counts;var value=c.Metric(metric);metricTitle.text=Names[(int)metric];metricValue.text=Percentage(value);metricExplanation.text=Explanations[(int)metric];
            int numerator,denominator;
            switch(metric)
            {
                case EvaluationMetric.Accuracy:numerator=c.TP+c.TN;denominator=c.Total;break;
                case EvaluationMetric.Precision:numerator=c.TP;denominator=c.TP+c.FP;break;
                case EvaluationMetric.Recall:numerator=c.TP;denominator=c.TP+c.FN;break;
                default:numerator=2*c.TP;denominator=2*c.TP+c.FP+c.FN;break;
            }
            metricCalculation.text=value.HasValue?numerator+" / "+denominator+" = "+Percentage(value):metric==EvaluationMetric.Precision?"No students were predicted Pass.":metric==EvaluationMetric.Recall?"No actual Pass students in this Test Set.":"No actual or predicted Pass students.";
            status.text=Names[(int)metric]+" · Test rows: "+c.Total+" · "+explored+"/4";
        }
        public void Completed(){status.text="All four explored! Trophy unlocked.";}
    }
}
