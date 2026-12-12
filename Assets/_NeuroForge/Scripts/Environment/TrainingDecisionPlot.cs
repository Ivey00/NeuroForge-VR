using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit.UI;
using TMPro;
using NeuroForge.Laboratory.EDA;

namespace NeuroForge.Laboratory
{
    public sealed class TrainingDecisionPlot : MonoBehaviour
    {
        public ModelTrainingExperience experience;
        public EDAExperience visualStyle;
        public Transform chartOrigin;
        public Vector2 chartSize=new Vector2(.82f,.58f);
        public Sprite rounded;
        public TMP_Text information,equation;
        public float pointSize=.04f,selectionRadius=.08f;
        public Material boundaryMaterial;
        public bool Inspected {get;private set;}
        public int PointCount=>points==null?0:points.Length;
        public double HoursMaximum {get;private set;}
        public double AbsencesMaximum {get;private set;}
        public bool BoundaryVisible=>boundary && boundary.enabled;
        Transform content;EDAStudentPoint[] points;LineRenderer boundary,selection;
        Image pointer;bool inspectionEnabled;int selected=-1;
        public void Clear()
        {
            inspectionEnabled=Inspected=false;selected=-1;points=null;boundary=selection=null;pointer=null;
            if(content){content.gameObject.SetActive(false);Destroy(content.gameObject);content=null;}
            if(information)information.text="Train a model to explore its boundary.";
            if(equation){equation.text="";equation.transform.parent.gameObject.SetActive(false);}
        }
        TMP_Text Text(string name,string value,Vector3 position,Vector2 size,float height=.026f)=>EDAVisual.Text(visualStyle,content,name,value,position,size,height);
        Vector3 Project(double x,double y)=>new Vector3(-chartSize.x/2+(float)(x/HoursMaximum)*chartSize.x,(float)(y/AbsencesMaximum)*chartSize.y,0);
        public void Build(IReadOnlyList<CleanedStudentRow> rows)
        {
            Clear();content=EDAVisual.Empty(chartOrigin,"Actual training scatter and boundary",Vector3.zero);if(equation)equation.transform.parent.gameObject.SetActive(true);
            HoursMaximum=EDAAnalysis.UpperBound(rows.Max(r=>r.StudyHours));AbsencesMaximum=EDAAnalysis.UpperBound(rows.Max(r=>r.Absences));
            var background=new GameObject("White graph background",typeof(RectTransform),typeof(Canvas),typeof(Image));background.transform.SetParent(content,false);background.transform.localPosition=new Vector3(-.09f,.29f,.065f);background.transform.localScale=Vector3.one*.001f;background.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;background.GetComponent<RectTransform>().sizeDelta=new Vector2(1160,940);
            var backing=background.GetComponent<Image>();backing.sprite=rounded;backing.type=Image.Type.Sliced;backing.pixelsPerUnitMultiplier=.3f;backing.color=Color.white;backing.raycastTarget=false;
            EDAVisual.Axes(visualStyle,content,chartSize.x,chartSize.y,(int)AbsencesMaximum,"Study Hours","Absences");content.Find("X axis label").localPosition=new Vector3(0,-.11f,-.06f);content.Find("Y axis label").localPosition=new Vector3(-.55f,.29f,-.06f);
            int step=Math.Max(1,(int)Math.Ceiling(HoursMaximum/6));for(int tick=0;tick<=HoursMaximum;tick+=step)Text("X tick "+tick,tick.ToString(),new Vector3(-chartSize.x/2+(float)(tick/HoursMaximum)*chartSize.x,-.065f,-.06f),new Vector2(.1f,.065f));
            Text("Training legend","<color=#168657>Pass (1)</color>   <color=#C33C4E>Fail (0)</color>",new Vector3(0,chartSize.y+.11f,-.06f),new Vector2(.75f,.09f),.030f);
            points=rows.Select(row=>{var shape=EDAVisual.Shape(content,"Training student "+row.RecordId,PrimitiveType.Sphere,Project(row.StudyHours,row.Absences),Vector3.one*pointSize,row.Result==1?visualStyle.passMaterial:visualStyle.failMaterial);var point=shape.gameObject.AddComponent<EDAStudentPoint>();point.Initialize(row);return point;}).ToArray();
            var line=EDAVisual.Empty(content,"Learned 0.5 probability boundary",Vector3.zero);boundary=line.gameObject.AddComponent<LineRenderer>();boundary.useWorldSpace=false;boundary.startWidth=boundary.endWidth=.007f;boundary.sharedMaterial=boundaryMaterial;boundary.positionCount=2;boundary.enabled=false;
            var highlight=EDAVisual.Empty(content,"Selected actual training record",Vector3.zero);selection=highlight.gameObject.AddComponent<LineRenderer>();selection.useWorldSpace=false;selection.sharedMaterial=visualStyle.selectionMaterial;selection.loop=true;selection.startWidth=selection.endWidth=.005f;selection.positionCount=36;selection.enabled=false;
            for(int i=0;i<36;i++){float angle=i*Mathf.PI*2/36;selection.SetPosition(i,new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*pointSize*.85f);}
            // Match the EDA selection plane exactly to the point plane, avoiding parallax errors.
            var input=new GameObject("Training scatter selection surface",typeof(RectTransform),typeof(Canvas),typeof(Image),typeof(TrackedDeviceGraphicRaycaster),typeof(TrainingPlotPointer));input.transform.SetParent(content,false);input.transform.localPosition=new Vector3(0,chartSize.y/2,0);input.transform.localScale=Vector3.one*.001f;input.GetComponent<RectTransform>().sizeDelta=(chartSize+Vector2.one*.12f)*1000;input.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;pointer=input.GetComponent<Image>();pointer.color=Color.clear;pointer.raycastTarget=false;
            var raycaster=input.GetComponent<TrackedDeviceGraphicRaycaster>();raycaster.checkFor3DOcclusion=true;raycaster.blockingMask=1<<8;input.GetComponent<TrainingPlotPointer>().plot=this;
            foreach(var canvas in content.GetComponentsInChildren<Canvas>())if(canvas.GetComponentInChildren<TMP_Text>()){canvas.overrideSorting=true;canvas.sortingOrder=1;}
            if(information)information.text=rows.Count+" actual training records. Learning…";
        }
        public void Boundary(double a,double b,double c)
        {
            if(!boundary)return;double x0,y0,x1,y1;
            if(equation)equation.text=a.ToString("0.000",System.Globalization.CultureInfo.InvariantCulture)+" × hours + "+b.ToString("0.000",System.Globalization.CultureInfo.InvariantCulture)+" × absences + "+c.ToString("0.000",System.Globalization.CultureInfo.InvariantCulture)+" = 0";
            boundary.enabled=LogisticBoundary.Clip(a,b,c,HoursMaximum,AbsencesMaximum,out x0,out y0,out x1,out y1);
            if(boundary.enabled){boundary.SetPosition(0,Project(x0,y0)+Vector3.back*.01f);boundary.SetPosition(1,Project(x1,y1)+Vector3.back*.01f);}
        }
        public void EnableInspection(){inspectionEnabled=true;if(pointer)pointer.raycastTarget=true;if(information)information.text=BoundaryVisible?"Select a student to inspect the learned boundary.":"Boundary outside this view or undefined. Select a student.";}
        public bool SelectWorld(Vector3 world)
        {
            if(!inspectionEnabled || !experience.Learned || points==null || points.Length==0)return false;
            var local=content.InverseTransformPoint(world);var nearest=points.OrderBy(p=>Vector2.Distance(p.transform.localPosition,local)).First();
            if(Vector2.Distance(nearest.transform.localPosition,local)>selectionRadius)return false;
            var overlaps=points.Where(p=>p.Record.StudyHours==nearest.Record.StudyHours && p.Record.Absences==nearest.Record.Absences).OrderBy(p=>p.Record.RecordId).ToArray();int index=Array.FindIndex(overlaps,p=>p.Record.RecordId==selected);var point=overlaps[(index+1)%overlaps.Length];var row=point.Record;selected=row.RecordId;
            selection.transform.localPosition=point.transform.localPosition+Vector3.back*.03f;selection.enabled=true;Inspected=true;
            if(information)information.text="Student: "+row.RecordId+"\nStudy Hours: "+EDAAnalysis.Number(row.StudyHours)+"\nAbsences: "+EDAAnalysis.Number(row.Absences)+"\nResult: "+(row.Result==1?"Pass (1)":"Fail (0)");
            experience.PointInspected();return true;
        }
    }
}
