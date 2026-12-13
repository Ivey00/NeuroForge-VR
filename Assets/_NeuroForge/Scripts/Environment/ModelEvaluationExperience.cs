using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace NeuroForge.Laboratory
{
    public sealed class ModelEvaluationExperience : MonoBehaviour
    {
        public AdventureDatasetState state;
        public EvaluationCards cards;
        public EvaluationMetricControl[] controls;
        public GameObject trophy;
        public Transform room,head;
        public LabDoor returnDoor,predictionDoor;
        public UnityEvent onPredictionUnlocked=new UnityEvent();
        public ModelEvaluationResult Result {get;private set;}
        public EvaluationMetric Selected {get;private set;}
        public int ExploredCount {get;private set;}
        public bool Ready=>Result!=null;
        public int EvaluationRuns {get;private set;}
        TrainedLogisticModel observedModel;IReadOnlyList<CleanedStudentRow> observedTest;
        bool observedComplete;int explored;
        void Start(){Synchronize();}
        void Update()
        {
            if(!state)return;
            if(!ReferenceEquals(observedModel,state.TrainedModel) || !ReferenceEquals(observedTest,state.TestRows) || observedComplete!=state.TrainingComplete)Synchronize();
        }
        public void Synchronize()
        {
            observedModel=state?state.TrainedModel:null;observedTest=state?state.TestRows:null;observedComplete=state && state.TrainingComplete;
            Result=null;explored=ExploredCount=0;Selected=EvaluationMetric.Accuracy;
            if(trophy)trophy.SetActive(false);if(predictionDoor)predictionDoor.SetLocked(true);
            string error=!observedComplete?"Save your trained model in Room 06.":ModelEvaluationResult.Validate(observedModel,observedTest);
            if(error==null)
            {
                try{Result=ModelEvaluationResult.Evaluate(observedModel,observedTest);EvaluationRuns++;if(!state.PublishEvaluation(Result)){Result=null;error="The saved session changed. Try again.";}}
                catch(ArgumentException ex){error=ex.Message;}
            }
            if(Result!=null)cards.Show(Result);else cards.Waiting(error);
            if(controls!=null)foreach(var control in controls)if(control)control.SetAvailable(Ready);
            // A preview/recovery visit must retain a way back to the existing Training room.
            if(!Ready && returnDoor && head && room){var p=room.InverseTransformPoint(head.position);if(Mathf.Abs(p.x)<3.1f && Mathf.Abs(p.z)<3.1f)returnDoor.SetLocked(false);}
        }
        public bool SelectMetric(EvaluationMetric metric)
        {
            if(!Ready || !Enum.IsDefined(typeof(EvaluationMetric),metric))return false;
            if(!state.TrainingComplete || !ReferenceEquals(Result.Model,state.TrainedModel) || !ReferenceEquals(observedTest,state.TestRows)){Synchronize();return false;}
            Selected=metric;explored|=1<<(int)metric;ExploredCount=0;for(int i=0;i<4;i++)if((explored&(1<<i))!=0)ExploredCount++;
            cards.Select(Result,metric,ExploredCount);
            if(explored==15 && state.CompleteEvaluation(Result))
            {if(trophy)trophy.SetActive(true);if(predictionDoor)predictionDoor.SetLocked(false);onPredictionUnlocked.Invoke();}
            if(state.EvaluationComplete)cards.Completed();
            return true;
        }
    }
}
