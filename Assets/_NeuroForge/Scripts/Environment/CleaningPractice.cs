using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NeuroForge.Laboratory
{
    public enum CleaningOperation { Missing, Format, Duplicate, Outlier, Return }
    public sealed class CleanedStudentRow
    {
        public int RecordId {get;}
        public double StudyHours {get;}
        public double Absences {get;}
        public int Result {get;}
        public CleanedStudentRow(int id,double hours,double absences,int result){RecordId=id;StudyHours=hours;Absences=absences;Result=result;}
    }
    public sealed class CleaningRecord
    {
        readonly object[] values;
        public int Id {get;}
        public object Value(int column)=>values[column];
        internal void Set(int column,object value){values[column]=value;}
        internal CleaningRecord(int id,object hours,object absences,object result){Id=id;values=new[]{hours,absences,result};}
    }
    // Separate practice copy. Never mutates StudentDataset or the imported reference rows.
    public sealed class CleaningPractice
    {
        readonly List<CleaningRecord> records=new List<CleaningRecord>();
        public IReadOnlyList<CleaningRecord> Records=>records.AsReadOnly();
        public int Stage {get;private set;}
        public int PendingRecord {get;private set;}=-1;
        public int PendingColumn {get;private set;}=-1;
        public string MissingStrategy {get;private set;}="";
        public double? Replacement {get;private set;}
        public bool Complete=>Stage==4 && Valid();
        public int DuplicateExtras=>records.GroupBy(r=>Tuple.Create(r.Value(0),r.Value(1),r.Value(2))).Sum(g=>g.Count()-1);
        public CleaningPractice()
        {
            object[,] input={{1d,8d,0d},{2d,6d,0d},{4d,3d,1d},{6d,1d,1d},{"8,0",0d,1d},{3d,5d,0d},{5d,2d,1d},{2d,7d,0d},{7d,1d,1d},{4d,null,1d},{60d,2d,1d},{2d,6d,0d}};
            for(int i=0;i<12;i++)records.Add(new CleaningRecord(i+1,input[i,0],input[i,1],input[i,2]));
        }
        public CleaningRecord Find(int id)=>records.FirstOrDefault(r=>r.Id==id);
        public static string Display(object value)=>value==null?"None":value is string?"\""+value+"\"":((double)value).ToString("0.##",CultureInfo.InvariantCulture);
        public bool IsDuplicate(int id){var row=Find(id);return row!=null && records.Any(r=>r.Id!=id && Enumerable.Range(0,3).All(c=>Equals(r.Value(c),row.Value(c))));}
        public bool Accepts(CleaningOperation operation,int id,int column)
        {
            var row=Find(id);if(row==null)return false;
            if(operation==CleaningOperation.Return)return PendingRecord==id && PendingColumn==column;
            if((int)operation!=Stage || PendingRecord>=0)return false;
            if(operation==CleaningOperation.Missing)return column==1 && row.Value(1)==null || column==-1 && Enumerable.Range(0,3).Any(c=>row.Value(c)==null);
            if(operation==CleaningOperation.Format)return column==0 && row.Value(0) is string;
            if(operation==CleaningOperation.Duplicate)return column==-1 && IsDuplicate(id);
            return column==-1 && row.Value(0) is double hours && (hours<0 || hours>24);
        }
        public bool Impute(int id,int column,bool median)
        {
            if(!Accepts(CleaningOperation.Missing,id,column) || column!=1)return false;
            var values=records.Select(r=>r.Value(column)).OfType<double>().OrderBy(v=>v).ToArray();if(values.Length==0)return false;
            double replacement=median?(values.Length%2==1?values[values.Length/2]:(values[values.Length/2-1]+values[values.Length/2])/2):values.Average();
            Find(id).Set(column,replacement);Replacement=replacement;MissingStrategy=median?"Median":"Mean";PendingRecord=id;PendingColumn=column;return true;
        }
        public bool ConvertFormat(int id,int column)
        {
            if(!Accepts(CleaningOperation.Format,id,column))return false;
            if(!double.TryParse(((string)Find(id).Value(column)).Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out var number) || double.IsNaN(number) || double.IsInfinity(number))return false;
            Find(id).Set(column,number);PendingRecord=id;PendingColumn=column;return true;
        }
        public bool Return(int id,int column)
        {
            if(!Accepts(CleaningOperation.Return,id,column))return false;
            PendingRecord=PendingColumn=-1;Stage++;return true;
        }
        public bool Drop(CleaningOperation operation,int id)
        {
            if(!Accepts(operation,id,-1))return false;
            records.Remove(Find(id));if(operation==CleaningOperation.Missing)MissingStrategy="Drop row";
            if(operation!=CleaningOperation.Duplicate || DuplicateExtras==0)Stage++;return true;
        }
        public bool Valid()
        {
            foreach(var row in records)
            {
                if(Enumerable.Range(0,3).Any(c=>!(row.Value(c) is double)))return false;
                double h=(double)row.Value(0),a=(double)row.Value(1),t=(double)row.Value(2);
                if(double.IsNaN(h) || double.IsInfinity(h) || h<0 || h>24 || double.IsNaN(a) || double.IsInfinity(a) || a<0 || (t!=0 && t!=1) || IsDuplicate(row.Id))return false;
            }
            return records.Count>0;
        }
        public IReadOnlyList<CleanedStudentRow> Snapshot()
        {
            if(!Complete)throw new InvalidOperationException("Finish and validate cleaning before publishing");
            return records.Select(r=>new CleanedStudentRow(r.Id,(double)r.Value(0),(double)r.Value(1),(int)(double)r.Value(2))).ToList().AsReadOnly();
        }
    }
}
