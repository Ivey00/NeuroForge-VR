using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NeuroForge.Laboratory
{
    public sealed class ModelTrainingExperience : MonoBehaviour
    {
        public AdventureDatasetState state;
        public LabDoor evaluationDoor;
        public TrainingPreparation preparation;
        public TrainingConsoleDisplay display;
        public TrainingDecisionPlot plot;
        public Transform console,brainChamber;
        public LogisticTrainingSettings settings=new LogisticTrainingSettings();
        [Range(1,20)] public int iterationsPerFrame=2;
        [Range(.1f,4)] public float workBudgetMilliseconds=1;
        public bool hasSaveControl=true;
        public bool Ready=>source!=null && state && state.SplitComplete;
        public bool Busy {get;private set;}
        public bool Learned=>model!=null;
        public bool CanTrain=>Ready && !Busy && preparation.Correct && LogisticTraining.Validate(source)==null;
        public bool CanSave=>Learned && !Busy && plot.Inspected && !published;
        public string Blocker {get;private set;}
        public LogisticTraining Fit {get;private set;}
        IReadOnlyList<CleanedStudentRow> source;
        TrainedLogisticModel model;
        Coroutine routine;bool published;
        void Start(){Synchronize();}
        void Update(){if(state && !ReferenceEquals(source,state.TrainRows))Synchronize();}
        void Synchronize()
        {
            StopCurrent();source=state && state.SplitComplete?state.TrainRows:null;preparation.SetRows(source);
            Blocker=LogisticTraining.Validate(source);display.Clear(source==null?0:source.Count,settings.maximumIterations,Blocker??"Select X inputs and the y answer in the tray.");
        }
        void StopCurrent()
        {
            if(routine!=null){StopCoroutine(routine);routine=null;}Busy=false;Fit=null;model=null;published=false;
            if(state)state.InvalidateTraining();if(plot)plot.Clear();if(evaluationDoor)evaluationDoor.SetLocked(true);
        }
        public void PreparationChanged()
        {
            StopCurrent();Blocker=LogisticTraining.Validate(source);
            display.Clear(source==null?0:source.Count,settings.maximumIterations,Blocker??(preparation.Correct?"Ready! Press TRAIN.":"X: hours + absences. y: result. Click a header to change its role."));
        }
        public bool Train()
        {
            if(!CanTrain)return false;StopCurrent();
            try{Fit=new LogisticTraining(source,settings);}catch(Exception ex){Blocker=ex.Message;display.Message(Blocker);return false;}
            Busy=true;plot.Build(source);display.UpdateFit(Fit,false);display.Message("Learning from your Train Set…");routine=StartCoroutine(Optimize());return true;
        }
        IEnumerator Optimize()
        {
            while(!Fit.Completed)
            {
                if(!state.SplitComplete || !ReferenceEquals(source,state.TrainRows)){Synchronize();yield break;}
                var watch=System.Diagnostics.Stopwatch.StartNew();string error=null;
                for(int i=0;i<Math.Max(1,iterationsPerFrame) && !Fit.Completed;i++)
                {
                    try{Fit.Step();}catch(Exception ex){error=ex.Message;break;}
                    if(watch.Elapsed.TotalMilliseconds>=workBudgetMilliseconds)break;
                }
                if(error!=null){Busy=false;routine=null;model=null;state.InvalidateTraining();plot.Clear();display.Message(error);yield break;}
                display.UpdateFit(Fit,false);plot.Boundary(Fit.OriginalWeight1,Fit.OriginalWeight2,Fit.OriginalBias);yield return null;
            }
            Busy=false;routine=null;model=Fit.Snapshot();plot.EnableInspection();display.UpdateFit(Fit,true);
            display.Message(Fit.StopReason+". Select a student on the plot."+ (hasSaveControl?" Then SAVE MODEL.":""));
            if(!hasSaveControl){published=state.PublishTrainedModel(model);CheckCompletion();}
        }
        public void PointInspected(){if(!Learned || Busy)return;display.Message(hasSaveControl && !published?"Good! Press SAVE MODEL.":"Model ready.");CheckCompletion();}
        public bool Save()
        {
            if(!CanSave)return false;published=state.PublishTrainedModel(model);CheckCompletion();return published;
        }
        void CheckCompletion()
        {
            if(!Learned || !published || !plot.Inspected || Busy || state.TrainingComplete)return;
            if(state.CompleteTraining()){evaluationDoor.SetLocked(false);display.Message("Model saved! Model Evaluation is open.");}
        }
        public void ResetTraining()
        {
            bool invalid=Ready && LogisticTraining.Validate(source)!=null;StopCurrent();
            if(invalid)
            {
                var split=FindObjectOfType<DataSplitExperience>();if(split && split.ReopenForCorrection()){source=null;preparation.SetRows(null);display.Clear(0,settings.maximumIterations,"Return to Data Split, correct the choices, then confirm again.");return;}
            }
            Blocker=LogisticTraining.Validate(source);display.Clear(source==null?0:source.Count,settings.maximumIterations,Blocker??(preparation.Correct?"Reset. Press TRAIN when ready.":"Select X inputs and the y answer in the tray."));
        }
        void OnDisable(){if(Busy)StopCurrent();}
    }
}
