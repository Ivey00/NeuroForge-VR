using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;
using TMPro;

namespace NeuroForge.Laboratory.EDA
{
    public sealed class EDARelationshipStation : MonoBehaviour
    {
        public EDAExperience experience;
        public Transform machine,plotOrigin;
        public Vector2 plotSize=new Vector2(.82f,.58f);
        public float sphereDiameter=.042f,hitRadius=.08f,pointDelay=.065f;
        public Vector3 xAxisLabelPosition=new Vector3(0,-.19f,-.055f);
        public Vector3 yAxisLabelPosition=new Vector3(-.61f,.29f,-.055f);
        public TMP_Text information,progress;
        public bool Started {get;private set;}
        public bool PlotReady {get;private set;}
        public bool Complete=>PlotReady && inspected.Count>=EDAAnalysis.RequiredInspections(experience.Rows.Count);
        public int InspectedCount=>inspected.Count;
        public int SelectedId {get;private set;}=-1;
        public EDAStudentPoint[] Points {get;private set;}
        public double HoursMaximum {get;private set;}
        public double AbsencesMaximum {get;private set;}
        readonly HashSet<int> inspected=new HashSet<int>();
        LineRenderer highlight;
        Image pointer;
        void Awake(){EDAVisual.GraphBackground(plotOrigin,false);}
        public void ResetDisplay(){information.text="Student: --\nStudy Hours: --\nAbsences: --\nResult: --";progress.text="Press Start, then select three students";}
        public Vector3 Project(CleanedStudentRow row)=>new Vector3(-plotSize.x/2+(float)(row.StudyHours/HoursMaximum)*plotSize.x,(float)(row.Absences/AbsencesMaximum)*plotSize.y,0);
        public bool Show()
        {
            if(!experience.CanUse(2))return false;if(Started)return true;
            EDAVisual.GraphBackground(plotOrigin,true);
            Started=true;HoursMaximum=EDAAnalysis.UpperBound(experience.Rows.Max(r=>r.StudyHours));AbsencesMaximum=EDAAnalysis.UpperBound(experience.Rows.Max(r=>r.Absences));
            EDAVisual.Axes(experience,plotOrigin,plotSize.x,plotSize.y,(int)AbsencesMaximum,"Study Hours","Absences");
            plotOrigin.Find("X axis label").localPosition=xAxisLabelPosition;plotOrigin.Find("Y axis label").localPosition=yAxisLabelPosition;
            int step=Math.Max(1,(int)Math.Ceiling(HoursMaximum/6));
            for(int i=0;i<=HoursMaximum;i+=step)EDAVisual.Text(experience,plotOrigin,"X tick "+i,i.ToString(),new Vector3(-plotSize.x/2+(float)(i/HoursMaximum)*plotSize.x,-.07f,-.06f),new Vector2(.09f,.07f),.025f);
            EDAVisual.Text(experience,plotOrigin,"Result legend","<color=#168657>Pass (1)</color>   <color=#C33C4E>Fail (0)</color>",new Vector3(0,plotSize.y+.11f,-.06f),new Vector2(.75f,.09f),.030f);
            Points=experience.Rows.Select(row=>{var t=EDAVisual.Shape(plotOrigin,"Student "+row.RecordId,PrimitiveType.Sphere,Project(row),Vector3.one*sphereDiameter,row.Result==1?experience.passMaterial:experience.failMaterial);var point=t.gameObject.AddComponent<EDAStudentPoint>();point.Initialize(row);t.gameObject.SetActive(false);return point;}).ToArray();
            var ring=EDAVisual.Empty(plotOrigin,"Selected student highlight",Vector3.zero);highlight=ring.gameObject.AddComponent<LineRenderer>();highlight.useWorldSpace=false;highlight.loop=true;highlight.positionCount=36;highlight.startWidth=highlight.endWidth=.005f;highlight.sharedMaterial=experience.selectionMaterial;
            for(int i=0;i<36;i++){float a=i*Mathf.PI*2/36;highlight.SetPosition(i,new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*sphereDiameter*.8f);}highlight.enabled=false;
            BuildPointer();StartCoroutine(Reveal());return true;
        }
        void BuildPointer()
        {
            var go=new GameObject("Scatter selection surface",typeof(RectTransform),typeof(Canvas),typeof(Image),typeof(TrackedDeviceGraphicRaycaster),typeof(EDAScatterPointer));go.transform.SetParent(plotOrigin,false);go.transform.localPosition=new Vector3(0,plotSize.y/2,0);go.transform.localScale=Vector3.one*.001f;
            go.GetComponent<RectTransform>().sizeDelta=(plotSize+Vector2.one*.12f)*1000;go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
            pointer=go.GetComponent<Image>();pointer.color=Color.clear;pointer.raycastTarget=false;
            var raycaster=go.GetComponent<TrackedDeviceGraphicRaycaster>();raycaster.checkFor3DOcclusion=true;raycaster.blockingMask=1<<8;go.GetComponent<EDAScatterPointer>().station=this;
        }
        IEnumerator Reveal()
        {
            foreach(var point in Points){point.gameObject.SetActive(true);yield return new WaitForSecondsRealtime(pointDelay);}
            PlotReady=true;pointer.raycastTarget=true;progress.text="Select "+Math.Min(3,Points.Length)+" different students";
        }
        public bool SelectNearest(Vector3 local)
        {
            if(!PlotReady || !experience.CanUse(2))return false;
            var nearest=Points.OrderBy(p=>new Vector2(p.transform.localPosition.x-local.x,p.transform.localPosition.y-local.y).sqrMagnitude).First();
            if(Vector2.Distance(new Vector2(nearest.transform.localPosition.x,nearest.transform.localPosition.y),new Vector2(local.x,local.y))>hitRadius)return false;
            var same=Points.Where(p=>p.Record.StudyHours==nearest.Record.StudyHours && p.Record.Absences==nearest.Record.Absences).OrderBy(p=>p.Record.RecordId).ToArray();
            int index=Array.FindIndex(same,p=>p.Record.RecordId==SelectedId);return SelectRecord(same[(index+1)%same.Length].Record.RecordId);
        }
        public bool SelectRecord(int id)
        {
            if(!PlotReady || !experience.CanUse(2))return false;var point=Points.FirstOrDefault(p=>p.Record.RecordId==id);if(!point)return false;
            var row=point.Record;SelectedId=id;inspected.Add(id);highlight.transform.localPosition=point.transform.localPosition+Vector3.back*.03f;highlight.enabled=true;
            var overlaps=Points.Where(p=>p.Record.StudyHours==row.StudyHours && p.Record.Absences==row.Absences).OrderBy(p=>p.Record.RecordId).ToArray();
            information.text="Student: "+id+"\nStudy Hours: "+EDAAnalysis.Number(row.StudyHours)+"\nAbsences: "+EDAAnalysis.Number(row.Absences)+"\nResult: "+(row.Result==1?"Pass":"Fail")+(overlaps.Length>1?"  ["+(Array.IndexOf(overlaps,point)+1)+"/"+overlaps.Length+"]":"");
            progress.text=Complete?"Three students investigated!":inspected.Count+" / "+Math.Min(3,Points.Length)+" students inspected";experience.CheckProgress();return true;
        }
    }
}
