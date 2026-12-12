using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
namespace NeuroForge.Laboratory
{
    public class AdventureDatasetState : MonoBehaviour
    {
        public bool Imported {get;private set;}
        public StudentDataset Dataset {get;private set;}
        public IReadOnlyList<StudentDataset.Row> Rows {get;private set;}
        public int ImportCount {get;private set;}
        public IReadOnlyList<CleanedStudentRow> CleanedRows {get;private set;}
        public bool CleaningComplete=>CleanedRows!=null;
        public bool EDAComplete {get;private set;}
        public bool CompleteEDA()
        {
            if(!CleaningComplete || EDAComplete)return false;
            EDAComplete=true;return true;
        }
        public bool PublishCleaned(CleaningPractice practice)
        {
            if(!Imported || CleaningComplete || practice==null || !practice.Complete)return false;
            CleanedRows=practice.Snapshot();return true;
        }
        public UnityEvent onImported=new UnityEvent();
        public bool Import(StudentDataset dataset)
        {
            if(Imported || !dataset)return false;
            var rows=dataset.Read();Dataset=dataset;Rows=rows;Imported=true;ImportCount++;onImported.Invoke();return true;
        }
    }
}
