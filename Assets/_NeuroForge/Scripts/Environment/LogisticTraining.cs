using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NeuroForge.Laboratory
{
    [Serializable] public sealed class LogisticTrainingSettings
    {
        public double learningRate=.15;
        public int maximumIterations=500;
        public double l2=.01;
        public double tolerance=1e-8;
        public int patience=12;
        public LogisticTrainingSettings Copy()=>new LogisticTrainingSettings{learningRate=learningRate,maximumIterations=maximumIterations,l2=l2,tolerance=tolerance,patience=patience};
        public void Validate()
        {
            if(!LogisticTraining.Finite(learningRate) || learningRate<=0 || learningRate>10 || maximumIterations<1 || maximumIterations>100000 || !LogisticTraining.Finite(l2) || l2<0 || !LogisticTraining.Finite(tolerance) || tolerance<0 || patience<1)throw new ArgumentException("Invalid training settings.");
        }
    }
    public sealed class TrainedLogisticModel
    {
        public double NormalizedWeight1 {get;}
        public double NormalizedWeight2 {get;}
        public double NormalizedBias {get;}
        public double Mean1 {get;}
        public double Mean2 {get;}
        public double Scale1 {get;}
        public double Scale2 {get;}
        public double Weight1=>NormalizedWeight1/Scale1;
        public double Weight2=>NormalizedWeight2/Scale2;
        public double Bias=>NormalizedBias-Weight1*Mean1-Weight2*Mean2;
        public double Threshold=>.5;
        public IReadOnlyList<string> FeatureOrder {get;}=Array.AsReadOnly(new[]{"StudyHours","Absences"});
        public IReadOnlyList<int> TrainingRecordIds {get;}
        public string TrainingSignature {get;}
        public int Iterations {get;}
        public double FinalLoss {get;}
        public double BinaryCrossEntropy {get;}
        public string StopReason {get;}
        public bool IsTrained=>true;
        public double LearningRate {get;}
        public double L2 {get;}
        public int MaximumIterations {get;}
        public double Tolerance {get;}
        public int Patience {get;}
        internal TrainedLogisticModel(LogisticTraining fit)
        {
            NormalizedWeight1=fit.Weight1;NormalizedWeight2=fit.Weight2;NormalizedBias=fit.Bias;
            Mean1=fit.Mean1;Mean2=fit.Mean2;Scale1=fit.Scale1;Scale2=fit.Scale2;
            TrainingRecordIds=Array.AsReadOnly(fit.Source.Select(r=>r.RecordId).ToArray());TrainingSignature=LogisticTraining.Signature(fit.Source);
            Iterations=fit.Iteration;FinalLoss=fit.Loss;BinaryCrossEntropy=fit.DataLoss;StopReason=fit.StopReason;
            var settings=fit.Settings;LearningRate=settings.learningRate;L2=settings.l2;MaximumIterations=settings.maximumIterations;Tolerance=settings.tolerance;Patience=settings.patience;
        }
        public double Probability(double studyHours,double absences)
        {
            if(!LogisticTraining.Finite(studyHours) || !LogisticTraining.Finite(absences))throw new ArgumentException("Features must be finite numbers.");
            double z=NormalizedWeight1*((studyHours-Mean1)/Scale1)+NormalizedWeight2*((absences-Mean2)/Scale2)+NormalizedBias;
            if(double.IsNaN(z))throw new ArgumentException("Feature magnitude is outside the supported numeric range.");
            return LogisticTraining.Sigmoid(z);
        }
        public int Classify(double studyHours,double absences)=>Probability(studyHours,absences)>=Threshold?1:0;
    }
    // Standardized binary logistic regression; only the supplied training snapshot is read.
    public sealed class LogisticTraining
    {
        public IReadOnlyList<CleanedStudentRow> Source {get;}
        readonly LogisticTrainingSettings configuration;
        public LogisticTrainingSettings Settings=>configuration.Copy();
        readonly double[] x1,x2,y;
        public double Weight1 {get;private set;}
        public double Weight2 {get;private set;}
        public double Bias {get;private set;}
        public double Mean1 {get;}
        public double Mean2 {get;}
        public double Scale1 {get;}
        public double Scale2 {get;}
        public int Iteration {get;private set;}
        public double Loss {get;private set;}
        public double DataLoss {get;private set;}
        public bool Completed {get;private set;}
        public string StopReason {get;private set;}="Running";
        public double OriginalWeight1=>Weight1/Scale1;
        public double OriginalWeight2=>Weight2/Scale2;
        public double OriginalBias=>Bias-OriginalWeight1*Mean1-OriginalWeight2*Mean2;
        int stableSteps;
        public static bool Finite(double value)=>!double.IsNaN(value) && !double.IsInfinity(value);
        public static double Sigmoid(double z){if(z>=0){double e=Math.Exp(-z);return 1/(1+e);}double v=Math.Exp(z);return v/(1+v);}
        public static double BinaryLoss(double z,double target)=>Math.Max(z,0)-target*z+Math.Log(1+Math.Exp(-Math.Abs(z)));
        public static string Signature(IReadOnlyList<CleanedStudentRow> rows)=>rows==null?"":string.Join(";",rows.Select(r=>r.RecordId+":"+r.StudyHours.ToString("R",CultureInfo.InvariantCulture)+":"+r.Absences.ToString("R",CultureInfo.InvariantCulture)+":"+r.Result));
        public static string Validate(IReadOnlyList<CleanedStudentRow> rows)
        {
            if(rows==null || rows.Count==0)return "Complete Data Split first.";
            if(rows.Any(r=>r==null || !Finite(r.StudyHours) || !Finite(r.Absences) || (r.Result!=0 && r.Result!=1)))return "Training rows need finite features and 0/1 answers.";
            if(rows.Select(r=>r.RecordId).Distinct().Count()!=rows.Count)return "Training record IDs must be unique.";
            if(!rows.Any(r=>r.Result==0) || !rows.Any(r=>r.Result==1))return "Both Pass and Fail are needed. Correct Data Split.";
            return null;
        }
        static void Moments(double[] values,out double mean,out double scale)
        {
            mean=0;double sum=0;int n=0;
            foreach(double value in values){n++;double delta=value-mean;mean+=delta/n;sum+=delta*(value-mean);}
            scale=Math.Sqrt(Math.Max(0,sum/values.Length));if(scale<1e-12)scale=1;
            if(!Finite(mean) || !Finite(scale))throw new ArgumentException("Training features exceed the numeric range.");
        }
        public LogisticTraining(IReadOnlyList<CleanedStudentRow> source,LogisticTrainingSettings settings)
        {
            string error=Validate(source);if(error!=null)throw new ArgumentException(error);
            if(settings==null)throw new ArgumentNullException(nameof(settings));settings.Validate();configuration=settings.Copy();Source=source;
            x1=source.Select(r=>r.StudyHours).ToArray();x2=source.Select(r=>r.Absences).ToArray();y=source.Select(r=>(double)r.Result).ToArray();
            double mean,scale;Moments(x1,out mean,out scale);Mean1=mean;Scale1=scale;Moments(x2,out mean,out scale);Mean2=mean;Scale2=scale;
            for(int i=0;i<source.Count;i++){x1[i]=(x1[i]-Mean1)/Scale1;x2[i]=(x2[i]-Mean2)/Scale2;if(!Finite(x1[i]) || !Finite(x2[i]))throw new ArgumentException("Cannot normalize training features safely.");}
            Measure();
        }
        void Measure()
        {
            double sum=0;for(int i=0;i<y.Length;i++){double z=Weight1*x1[i]+Weight2*x2[i]+Bias;if(!Finite(z))throw new ArithmeticException("Training diverged. Reset and lower the learning rate.");sum+=BinaryLoss(z,y[i]);}
            DataLoss=sum/y.Length;Loss=DataLoss+.5*configuration.l2*(Weight1*Weight1+Weight2*Weight2);
            if(!Finite(Loss))throw new ArithmeticException("Training loss is not finite. Reset the model.");
        }
        public void Step()
        {
            if(Completed)return;double g1=0,g2=0,gb=0;
            for(int i=0;i<y.Length;i++){double error=Sigmoid(Weight1*x1[i]+Weight2*x2[i]+Bias)-y[i];g1+=error*x1[i];g2+=error*x2[i];gb+=error;}
            Weight1-=configuration.learningRate*(g1/y.Length+configuration.l2*Weight1);Weight2-=configuration.learningRate*(g2/y.Length+configuration.l2*Weight2);Bias-=configuration.learningRate*gb/y.Length;
            double previous=Loss;Measure();Iteration++;
            stableSteps=Math.Abs(previous-Loss)<=configuration.tolerance*Math.Max(1,Math.Abs(previous))?stableSteps+1:0;
            if(stableSteps>=configuration.patience){Completed=true;StopReason="Converged early";}
            else if(Iteration>=configuration.maximumIterations){Completed=true;StopReason="Maximum iterations";}
        }
        public TrainedLogisticModel Snapshot(){if(!Completed || Iteration==0)throw new InvalidOperationException("Finish real training first.");return new TrainedLogisticModel(this);}
    }
    public static class LogisticBoundary
    {
        // Clip ax+by+c=0 to [0,width] x [0,height], including vertical and corner cases.
        public static bool Clip(double a,double b,double c,double width,double height,out double x0,out double y0,out double x1,out double y1)
        {
            x0=y0=x1=y1=0;if(!LogisticTraining.Finite(a) || !LogisticTraining.Finite(b) || !LogisticTraining.Finite(c) || !LogisticTraining.Finite(width) || !LogisticTraining.Finite(height) || width<=0 || height<=0)return false;
            double scale=Math.Max(Math.Abs(a),Math.Abs(b));if(scale<1e-14)return false;a/=scale;b/=scale;c/=scale;
            var points=new List<double[]>();Action<double,double> add=(x,y)=>{if(LogisticTraining.Finite(x) && LogisticTraining.Finite(y) && x>=-1e-9 && x<=width+1e-9 && y>=-1e-9 && y<=height+1e-9 && !points.Any(p=>Math.Abs(p[0]-x)+Math.Abs(p[1]-y)<1e-9))points.Add(new[]{Math.Max(0,Math.Min(width,x)),Math.Max(0,Math.Min(height,y))});};
            if(Math.Abs(b)>1e-12){add(0,-c/b);add(width,-(a*width+c)/b);}if(Math.Abs(a)>1e-12){add(-c/a,0);add(-(b*height+c)/a,height);}
            if(points.Count<2)return false;double distance=-1;for(int i=0;i<points.Count;i++)for(int j=i+1;j<points.Count;j++){double d=Math.Pow(points[i][0]-points[j][0],2)+Math.Pow(points[i][1]-points[j][1],2);if(d>distance){distance=d;x0=points[i][0];y0=points[i][1];x1=points[j][0];y1=points[j][1];}}
            return distance>1e-18;
        }
    }
}
