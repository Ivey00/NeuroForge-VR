using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace NeuroForge.Laboratory.EDA
{
    public sealed class EDAExperience : MonoBehaviour
    {
        public AdventureDatasetState state;
        public LabDoor splitDoor;
        public Transform room;
        public EDAStatisticsStation statistics;
        public EDADistributionStation distribution;
        public EDARelationshipStation relationships;
        public TMP_FontAsset font;
        public Material fontPreset,axisMaterial,histogramMaterial,absencesHistogramMaterial,passMaterial,failMaterial,selectionMaterial;
        public IReadOnlyList<CleanedStudentRow> Rows {get;private set;}
        public int Stage {get;private set;}
        public bool Ready=>Rows!=null;
        public bool Complete=>Stage==3;
        public string Blocker {get;private set;}
        bool attempted;
        void Start(){TryInitialize();UpdateControls();}
        void Update(){if(!Ready && !attempted && state && state.CleaningComplete)TryInitialize();}
        public bool TryInitialize()
        {
            if(Ready)return true;
            if(!state || !state.CleaningComplete)return false;
            attempted=true;
            if(!EDAAnalysis.Valid(state.CleanedRows)){Blocker="A valid cleaned dataset is required.";ShowBlocker();return false;}
            try{EDAAnalysis.CommonMaximum(state.CleanedRows);}
            catch(ArgumentException ex){Blocker=ex.Message;ShowBlocker();return false;}
            Rows=state.CleanedRows;Stage=0;statistics.ResetDisplay();distribution.ResetDisplay();relationships.ResetDisplay();UpdateControls();return true;
        }
        void ShowBlocker(){if(statistics && statistics.feedback)statistics.feedback.text="Data check needed";Debug.LogError("[EDA] "+Blocker,this);UpdateControls();}
        public bool CanUse(int station)=>Ready && station<=Stage;
        public void CheckProgress()
        {
            if(!Ready)return;
            if(Stage==0 && statistics.Complete)Stage=1;
            if(Stage==1 && distribution.Complete)Stage=2;
            if(Stage==2 && relationships.Complete)
            {
                Stage=3;state.CompleteEDA();splitDoor.SetLocked(false);
                if(relationships.progress)relationships.progress.text="EDA complete — Data Split is open!";
            }
            UpdateControls();
        }
        public void UpdateControls()
        {
            foreach(var control in GetComponentsInChildren<EDAButton>(true))control.UpdateAvailability();
        }
    }
}
