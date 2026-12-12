using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

namespace NeuroForge.Laboratory
{
    public sealed class TrainingPreparation : MonoBehaviour
    {
        public ModelTrainingExperience experience;
        public Transform frame;
        public TMP_Text[] headers;
        public Image[] headerBackgrounds;
        readonly int[] roles=new int[3];
        readonly List<GameObject> visuals=new List<GameObject>();
        static readonly string[] Names={"Heures d'étude","Absences","Résultat"};
        public bool Correct=>roles[0]==1 && roles[1]==1 && roles[2]==2;
        public int InputCount=>roles.Count(r=>r==1);
        public int DisplayedRowCount=>visuals.Count;
        public void SetRows(IReadOnlyList<CleanedStudentRow> rows)
        {
            foreach(var visual in visuals)if(visual){visual.SetActive(false);Destroy(visual);}visuals.Clear();Array.Clear(roles,0,3);RefreshHeaders();
            if(rows==null)return;
            var split=FindObjectOfType<DataSplitExperience>();
            for(int i=0;i<rows.Count;i++)
            {
                var record=rows[i];var source=split?split.rows.SingleOrDefault(r=>r.record==record):null;
                if(!source)throw new InvalidOperationException("The training tray requires the actual rows from Data Split.");
                var clone=Instantiate(source.gameObject,frame);clone.name="Training record "+record.RecordId;
                // Reuse the exact authored row appearance without dismantling any source record.
                clone.GetComponent<DataSplitRow>().enabled=false;clone.GetComponent<CleaningRowCarry>().enabled=false;clone.GetComponent<XRGrabInteractable>().enabled=false;
                foreach(var collider in clone.GetComponentsInChildren<Collider>())collider.enabled=false;
                var body=clone.GetComponent<Rigidbody>();body.isKinematic=true;body.useGravity=false;body.constraints=RigidbodyConstraints.FreezeAll;
                clone.transform.localPosition=new Vector3(0,CleaningExperience.RowTop-i*CleaningExperience.RowStep,0);clone.transform.localRotation=Quaternion.identity;clone.transform.localScale=Vector3.one;visuals.Add(clone);
            }
        }
        public void Cycle(int column)
        {
            if(!experience.Ready || experience.Busy || column<0 || column>=3)return;
            roles[column]=(roles[column]+1)%3;RefreshHeaders();experience.PreparationChanged();
        }
        void RefreshHeaders()
        {
            for(int i=0;i<3;i++)
            {
                if(headers!=null && i<headers.Length && headers[i]){headers[i].text=Names[i]+"\n"+(roles[i]==0?"—":roles[i]==1?"X (input)":"y (answer)");headers[i].color=roles[i]==0?Color.black:Color.white;}
                if(headerBackgrounds!=null && i<headerBackgrounds.Length && headerBackgrounds[i])headerBackgrounds[i].color=roles[i]==0?new Color(1,.96f,.89f):roles[i]==1?new Color(.08f,.43f,.45f):new Color(.25f,.14f,.40f);
            }
        }
    }
}
