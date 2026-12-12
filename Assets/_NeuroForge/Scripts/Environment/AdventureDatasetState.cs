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
        public IReadOnlyList<CleanedStudentRow> TrainRows {get;private set;}
        public IReadOnlyList<CleanedStudentRow> TestRows {get;private set;}
        public bool SplitComplete=>TrainRows!=null && TestRows!=null;
        public TrainedLogisticModel TrainedModel {get;private set;}
        public bool TrainingComplete {get;private set;}
        public void InvalidateTraining(){TrainedModel=null;TrainingComplete=false;}
        public bool PublishTrainedModel(TrainedLogisticModel model)
        {
            if(!SplitComplete || model==null || model.TrainingSignature!=LogisticTraining.Signature(TrainRows))return false;
            TrainedModel=model;TrainingComplete=false;return true;
        }
        public bool CompleteTraining(){if(TrainedModel==null || TrainingComplete)return false;TrainingComplete=true;return true;}
        public void ReopenSplitForCorrection(){InvalidateTraining();TrainRows=null;TestRows=null;}
        public bool PublishSplit(DataSplitAssignment split)
        {
            if(!EDAComplete || SplitComplete || split==null || !ReferenceEquals(split.Source,CleanedRows) || !split.Valid || split.Finalized)return false;
            var train=split.Rows(SplitDestination.Train);var test=split.Rows(SplitDestination.Test);
            if(!split.FinalizeAssignment())return false;
            TrainRows=train;TestRows=test;return true;
        }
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
