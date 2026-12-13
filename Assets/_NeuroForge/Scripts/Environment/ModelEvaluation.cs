using System;
using System.Collections.Generic;
using System.Linq;

namespace NeuroForge.Laboratory
{
    public enum EvaluationMetric { Accuracy,Precision,Recall,F1 }
    public sealed class EvaluationCounts
    {
        public int TP {get;private set;} public int TN {get;private set;}
        public int FP {get;private set;} public int FN {get;private set;}
        public int Total=>TP+TN+FP+FN;
        public int Support(int label)=>label==1?TP+FN:TN+FP;
        static double? Divide(int a,int b)=>b==0?(double?)null:(double)a/b;
        public double? Metric(EvaluationMetric metric,int positive=1)
        {
            int tp=positive==1?TP:TN,fp=positive==1?FP:FN,fn=positive==1?FN:FP;
            switch(metric)
            {
                case EvaluationMetric.Accuracy:return Divide(TP+TN,Total);
                case EvaluationMetric.Precision:return Divide(tp,tp+fp);
                case EvaluationMetric.Recall:return Divide(tp,tp+fn);
                case EvaluationMetric.F1:return Divide(2*tp,2*tp+fp+fn);
                default:throw new ArgumentOutOfRangeException(nameof(metric));
            }
        }
        // Classification report follows sklearn zero_division=0, for each class.
        public double ReportMetric(EvaluationMetric metric,int label)=>Metric(metric,label)??0;
        public static EvaluationCounts FromLabels(IReadOnlyList<int> actual,IReadOnlyList<int> predicted)
        {
            if(actual==null || predicted==null || actual.Count!=predicted.Count)throw new ArgumentException("Matching actual and predicted labels are required.");
            var c=new EvaluationCounts();for(int i=0;i<actual.Count;i++)
            {
                int a=actual[i],p=predicted[i];if(a<0 || a>1 || p<0 || p>1)throw new ArgumentException("Labels must be Fail (0) or Pass (1).");
                if(a==1){if(p==1)c.TP++;else c.FN++;}else{if(p==1)c.FP++;else c.TN++;}
            }
            return c;
        }
    }
    public sealed class EvaluatedStudent
    {
        public CleanedStudentRow Record {get;}
        public int Actual=>Record.Result;
        public double PassProbability {get;}
        public int Predicted {get;}
        public EvaluatedStudent(CleanedStudentRow record,double probability,double threshold)
        {Record=record;PassProbability=probability;Predicted=probability>=threshold?1:0;}
    }
    public sealed class ModelEvaluationResult
    {
        public TrainedLogisticModel Model {get;}
        public string TestSignature {get;}
        public IReadOnlyList<EvaluatedStudent> Predictions {get;}
        public EvaluationCounts Counts {get;}
        ModelEvaluationResult(TrainedLogisticModel model,IReadOnlyList<CleanedStudentRow> rows)
        {
            Model=model;TestSignature=LogisticTraining.Signature(rows);
            Predictions=Array.AsReadOnly(rows.Select(r=>new EvaluatedStudent(r,model.Probability(r.StudyHours,r.Absences),model.Threshold)).ToArray());
            if(Predictions.Any(p=>!LogisticTraining.Finite(p.PassProbability)))throw new ArgumentException("Model returned an invalid probability.");
            Counts=EvaluationCounts.FromLabels(Predictions.Select(p=>p.Actual).ToArray(),Predictions.Select(p=>p.Predicted).ToArray());
        }
        public static string Validate(TrainedLogisticModel model,IReadOnlyList<CleanedStudentRow> rows)
        {
            if(model==null)return "Save your trained model in Room 06.";
            if(rows==null || rows.Count==0)return "Your Test Set is missing. Return to Data Split.";
            if(!model.FeatureOrder.SequenceEqual(new[]{"StudyHours","Absences"}) || model.Scale1<=0 || model.Scale2<=0)return "The saved model has incompatible input settings.";
            if(rows.Any(r=>r==null || !LogisticTraining.Finite(r.StudyHours) || !LogisticTraining.Finite(r.Absences) || r.Result<0 || r.Result>1))return "The Test Set contains invalid values.";
            if(rows.Select(r=>r.RecordId).Distinct().Count()!=rows.Count)return "The Test Set contains repeated record IDs.";
            if(rows.Any(r=>model.TrainingRecordIds.Contains(r.RecordId)))return "Train and Test records must stay separate.";
            return null;
        }
        public static ModelEvaluationResult Evaluate(TrainedLogisticModel model,IReadOnlyList<CleanedStudentRow> rows)
        {var error=Validate(model,rows);if(error!=null)throw new ArgumentException(error);return new ModelEvaluationResult(model,rows);}
    }
}
