using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NeuroForge.Laboratory.EDA
{
    public enum EDAFeature { StudyHours, Absences }
    public enum EDAView { StudyHours, Absences, Results }
    public struct EDAStatistics
    {
        public double Minimum,Average,Maximum;
        public EDAStatistics(double min,double mean,double max){Minimum=min;Average=mean;Maximum=max;}
    }
    public static class EDAAnalysis
    {
        public static readonly double[] HoursEdges={1,3,5,7,9};
        public static readonly double[] AbsenceEdges={0,3,6,9};
        public static string Number(double n)=>n.ToString("0.##",CultureInfo.InvariantCulture);
        public static string FeatureName(EDAFeature f)=>f==EDAFeature.StudyHours?"Study Hours":"Absences";
        public static double Value(CleanedStudentRow row,EDAFeature feature)=>feature==EDAFeature.StudyHours?row.StudyHours:row.Absences;
        public static bool Valid(IReadOnlyList<CleanedStudentRow> rows)
        {
            return rows!=null && rows.Count>0 && rows.All(r=>r!=null && !double.IsNaN(r.StudyHours) && !double.IsInfinity(r.StudyHours) && r.StudyHours>=0 && r.StudyHours<=24 && !double.IsNaN(r.Absences) && !double.IsInfinity(r.Absences) && r.Absences>=0 && (r.Result==0 || r.Result==1)) && rows.Select(r=>r.RecordId).Distinct().Count()==rows.Count;
        }
        public static EDAStatistics Statistics(IReadOnlyList<CleanedStudentRow> rows,EDAFeature f)
        {
            if(!Valid(rows))throw new ArgumentException("A valid cleaned snapshot is required");
            var values=rows.Select(r=>Value(r,f)).ToArray();return new EDAStatistics(values.Min(),values.Average(),values.Max());
        }
        public static int[] Histogram(IReadOnlyList<CleanedStudentRow> rows,EDAFeature f,double[] edges)
        {
            if(!Valid(rows) || edges==null || edges.Length<2 || edges.Zip(edges.Skip(1),(a,b)=>b>a).Any(b=>!b))throw new ArgumentException("Invalid rows or bin boundaries");
            var counts=new int[edges.Length-1];
            foreach(var row in rows)
            {
                double value=Value(row,f);int bin=-1;
                for(int i=0;i<counts.Length;i++)if(value>=edges[i] && value<edges[i+1]){bin=i;break;}
                if(bin<0)throw new ArgumentOutOfRangeException("rows","The approved histogram boundaries do not cover "+FeatureName(f)+" = "+Number(value));
                counts[bin]++;
            }
            return counts;
        }
        public static int[] Counts(IReadOnlyList<CleanedStudentRow> rows,EDAView view)
        {
            if(!Valid(rows))throw new ArgumentException("A valid cleaned snapshot is required");
            if(view==EDAView.Results)return new[]{rows.Count(r=>r.Result==1),rows.Count(r=>r.Result==0)};
            return Histogram(rows,view==EDAView.StudyHours?EDAFeature.StudyHours:EDAFeature.Absences,view==EDAView.StudyHours?HoursEdges:AbsenceEdges);
        }
        public static string[] Labels(EDAView view)
        {
            if(view==EDAView.Results)return new[]{"Pass (1)","Fail (0)"};
            var edges=view==EDAView.StudyHours?HoursEdges:AbsenceEdges;
            return Enumerable.Range(0,edges.Length-1).Select(i=>Number(edges[i])+"–<"+Number(edges[i+1])).ToArray();
        }
        public static int CommonMaximum(IReadOnlyList<CleanedStudentRow> rows)=>Math.Max(1,Enum.GetValues(typeof(EDAView)).Cast<EDAView>().Max(v=>Counts(rows,v).Max()));
        public static double UpperBound(double maximum)=>maximum>0?Math.Ceiling(maximum):1;
        public static int RequiredInspections(int count)=>Math.Min(3,count);
    }
}
