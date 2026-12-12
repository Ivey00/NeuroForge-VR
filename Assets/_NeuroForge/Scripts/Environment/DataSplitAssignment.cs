using System;
using System.Collections.Generic;
using System.Linq;

namespace NeuroForge.Laboratory
{
    public enum SplitDestination { Tray, Train, Test }
    // Manual membership only. Never shuffles, rounds values or invents records.
    public sealed class DataSplitAssignment
    {
        public IReadOnlyList<CleanedStudentRow> Source {get;}
        public int TestCapacity {get;}
        public int TrainCapacity=>Source.Count-TestCapacity;
        public bool Finalized {get;private set;}
        readonly Dictionary<int,SplitDestination> membership=new Dictionary<int,SplitDestination>();
        public DataSplitAssignment(IReadOnlyList<CleanedStudentRow> source)
        {
            if(source==null || source.Count<2 || source.Any(r=>r==null) || source.Select(r=>r.RecordId).Distinct().Count()!=source.Count)throw new ArgumentException("A cleaned dataset with unique record IDs is required.");
            Source=source;TestCapacity=(int)Math.Ceiling(source.Count*.30d);
            foreach(var row in source)membership.Add(row.RecordId,SplitDestination.Tray);
        }
        public SplitDestination Destination(int id)=>membership[id];
        public IReadOnlyList<CleanedStudentRow> Rows(SplitDestination destination)=>Array.AsReadOnly(Source.Where(r=>membership[r.RecordId]==destination).ToArray());
        public int Count(SplitDestination destination)=>membership.Values.Count(d=>d==destination);
        public bool Assign(int id,SplitDestination destination)
        {
            if(Finalized || !membership.ContainsKey(id) || !Enum.IsDefined(typeof(SplitDestination),destination))return false;
            if(membership[id]==destination)return true;
            int capacity=destination==SplitDestination.Train?TrainCapacity:TestCapacity;
            if(destination!=SplitDestination.Tray && Count(destination)>=capacity)return false;
            membership[id]=destination;return true;
        }
        public bool Valid=>Count(SplitDestination.Tray)==0 && Count(SplitDestination.Train)==TrainCapacity && Count(SplitDestination.Test)==TestCapacity && membership.Count==Source.Count;
        public bool FinalizeAssignment(){if(Finalized || !Valid)return false;Finalized=true;return true;}
        public void ReopenForCorrection(){Finalized=false;}
    }
}
