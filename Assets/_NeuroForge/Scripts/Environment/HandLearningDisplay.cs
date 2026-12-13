using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NeuroForge.XR;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

namespace NeuroForge.Laboratory
{
    [DefaultExecutionOrder(510)]
    public sealed class HandLearningDisplay : MonoBehaviour
    {
        public AdventureDatasetState state;
        public CleaningExperience cleaning;
        public Transform hand,head,importRoom,cleaningRoom,edaRoom;
        public PlayerSafety safety;
        public Canvas dataframe,completion;
        public TMP_Text completionText;
        public TMP_FontAsset font;
        public Material fontPreset;
        public Transform rowContainer;
        public Vector3 handOffset=new Vector3(-.16f,.12f,.22f);
        public bool cleaningStarted,edaStarted;
        public IReadOnlyList<StudentDataset.Row> DisplayedRows {get;private set;}
        static HandLearningDisplay current;
        void OnEnable(){current=this;}
        void OnDisable(){if(current==this)current=null;if(dataframe)dataframe.enabled=false;if(completion)completion.enabled=false;}
        public static void Interaction(int room)
        {if(current)current.Dismiss(room);}
        public void Dismiss(int room){if(room==3)cleaningStarted=true;if(room==4)edaStarted=true;}
        TMP_Text Cell(string value,float x,float y,float width)
        {
            var g=new GameObject("Read-only imported value",typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(rowContainer,false);var t=g.GetComponent<TextMeshProUGUI>();t.rectTransform.anchoredPosition=new Vector2(x,y);t.rectTransform.sizeDelta=new Vector2(width,52);t.font=font;t.fontSharedMaterial=fontPreset;t.fontSize=40;t.fontStyle=FontStyles.Bold;t.color=Color.black;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;t.text=value;return t;
        }
        public void Populate()
        {
            if(!state || !state.Imported || ReferenceEquals(DisplayedRows,state.Rows))return;
            foreach(Transform child in rowContainer)Destroy(child.gameObject);DisplayedRows=state.Rows;
            float[] x={-475,-225,100,375};float[] width={90,390,250,250};string[] headers={"#","Heures d'étude","Absences","Résultat"};
            for(int c=0;c<4;c++)Cell(headers[c],x[c],280,width[c]);
            for(int r=0;r<DisplayedRows.Count;r++)
            {
                var row=DisplayedRows[r];string[] values={(r+1).ToString(),row.StudyHours.ToString(CultureInfo.InvariantCulture),row.Absences.ToString(CultureInfo.InvariantCulture),row.Result.ToString(CultureInfo.InvariantCulture)};
                for(int c=0;c<4;c++)Cell(values[c],x[c],220-r*52,width[c]);
            }
        }
        public bool InRoom(Transform room)
        {if(!head || !room)return false;var p=room.InverseTransformPoint(head.position);return Mathf.Abs(p.x)<3.12f && Mathf.Abs(p.z)<3.12f;}
        public void Refresh()
        {
            if(!hand || !head || !state)return;Populate();
            transform.position=hand.TransformPoint(handOffset);var direction=transform.position-head.position;if(direction.sqrMagnitude>.0001f)transform.rotation=Quaternion.LookRotation(direction,head.up);
            bool blocked=safety && (safety.HeadBlocked || !safety.ClearPath(head.position,transform.position));
            bool busyHand=hand.GetComponentsInChildren<XRBaseInteractor>().Any(i=>i.hasSelection);
            bool safe=hand.gameObject.activeInHierarchy && !blocked && !busyHand;
            if(dataframe)dataframe.enabled=safe && state.Imported && !state.CleaningComplete && !cleaningStarted && (InRoom(importRoom) || InRoom(cleaningRoom));
            if(completion)
            {
                completion.enabled=safe && state.CleaningComplete && !edaStarted && !state.EDAComplete && InRoom(edaRoom);
                if(completionText && state.CleaningComplete)completionText.text="DATA CLEANED!\n"+state.CleanedRows.Count+" rows ready to explore.\nChoose a feature to begin.";
            }
        }
        void LateUpdate(){Refresh();}
    }
}
