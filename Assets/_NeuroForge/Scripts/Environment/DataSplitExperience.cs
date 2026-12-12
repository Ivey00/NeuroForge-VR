using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using NeuroForge.XR;

namespace NeuroForge.Laboratory
{
    public sealed class DataSplitExperience : MonoBehaviour
    {
        public AdventureDatasetState state;
        public LabDoor trainingDoor;
        public PlayerSafety safety;
        public Transform head,frame,trainSlots,testSlots;
        public GameObject rowTray;
        public Sprite rounded;
        public Material cubeMaterial;
        public TMP_FontAsset font;
        public Material fontPreset;
        public CleaningRowSettings rowInteraction=new CleaningRowSettings();
        public TMP_Text trainCounter,testCounter,status;
        public DataSplitZone[] zones;
        public float boxRowScale=.45f,boxRowStep=.057f;
        public DataSplitAssignment assignment {get;private set;}
        public bool Ready=>assignment!=null;
        public bool Completed=>state && state.SplitComplete;
        public readonly List<DataSplitRow> rows=new List<DataSplitRow>();
        readonly Dictionary<int,Transform> trainHomes=new Dictionary<int,Transform>(),testHomes=new Dictionary<int,Transform>();
        void Start(){TryInitialize();}
        void Update(){if(!Ready && state && state.EDAComplete)TryInitialize();}
        public int Capacity(SplitDestination destination)=>!Ready?0:destination==SplitDestination.Train?assignment.TrainCapacity:assignment.TestCapacity;
        static Transform Empty(Transform parent,string name,Vector3 position)
        {var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=position;return g.transform;}
        TMP_Text Label(Transform parent,string name,string text,Vector3 position,Vector2 size,float height,Color color)
        {
            var label=CleaningUI.Panel(parent,name,text,position,size,rounded,color,height);label.font=font;label.fontSharedMaterial=fontPreset;label.color=Color.black;return label;
        }
        public bool TryInitialize()
        {
            if(Ready)return true;
            if(!state || !state.EDAComplete || !state.CleaningComplete)return false;
            if(!rowTray || !frame || !safety || !head || !trainSlots || !testSlots){if(status)status.text="Data tray setup needs attention";return false;}
            assignment=new DataSplitAssignment(state.CleanedRows);
            string[] headers={"# / ROW","STUDY HOURS","ABSENCES","RESULT"};float[] x={-.45f,-.17f,.11f,.39f};
            for(int c=0;c<4;c++)Label(frame,headers[c],headers[c],new Vector3(x[c],2.02f,-.18f),new Vector2(.27f,.14f),.026f,new Color(.914f,.867f,1));
            for(int n=0;n<assignment.Source.Count;n++)
            {
                var record=assignment.Source[n];var home=Empty(frame,"Record home "+record.RecordId,new Vector3(0,CleaningExperience.RowTop-n*CleaningExperience.RowStep,0));
                var root=Empty(frame,"Record "+record.RecordId,home.localPosition);root.gameObject.layer=10;
                var visual=Instantiate(rowTray,root);visual.name="Original row tray visual";visual.transform.localScale=Vector3.Scale(visual.transform.localScale,new Vector3(2.15f,1,1.25f));
                // Same tray, cells, index, value faces and handle as Cleaning. Only the whole row is selectable.
                Label(root,"Non-editable row index",record.RecordId.ToString(),new Vector3(-.45f,.06f,-.15f),new Vector2(.22f,.10f),.045f,new Color(1,.961f,.894f));
                Label(root,"Grab row handle","ROW",new Vector3(-.67f,.03f,-.14f),new Vector2(.20f,.10f),.028f,new Color(.655f,.545f,.98f));
                double[] values={record.StudyHours,record.Absences,record.Result};
                for(int c=0;c<3;c++)
                {
                    var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);cube.name="Record "+record.RecordId+" column "+c;cube.layer=10;cube.transform.SetParent(root,false);cube.transform.localPosition=new Vector3(x[c+1],.065f,-.015f);cube.transform.localScale=new Vector3(.235f,.091f,.14f);cube.GetComponent<Renderer>().sharedMaterial=cubeMaterial;
                    var face=Empty(cube.transform,"Readable value face",Vector3.zero);face.localScale=new Vector3(1/.235f,1/.091f,1/.14f);
                    Label(face,"Value",NeuroForge.Laboratory.EDA.EDAAnalysis.Number(values[c]),new Vector3(0,0,-.072f),new Vector2(.23f,.09f),.043f,new Color(1,.961f,.894f));
                }
                var shape=root.gameObject.AddComponent<BoxCollider>();shape.center=new Vector3(-.13f,.04f,0);shape.size=new Vector3(1.33f,.12f,.24f);
                var body=root.gameObject.AddComponent<Rigidbody>();body.mass=.18f;body.isKinematic=true;body.useGravity=false;body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
                var grab=root.gameObject.AddComponent<XRGrabInteractable>();grab.colliders.Clear();grab.colliders.AddRange(root.GetComponentsInChildren<Collider>());grab.interactionLayers=1|(1<<5);grab.throwOnDetach=false;grab.useDynamicAttach=false;grab.trackScale=true;grab.addDefaultGrabTransformers=false;grab.movementType=XRBaseInteractable.MovementType.Kinematic;grab.attachEaseInTime=0;
                grab.attachTransform=Empty(root,"GrabAttachPoint",new Vector3(0,.04f,0));
                var row=root.gameObject.AddComponent<DataSplitRow>();row.experience=this;row.record=record;row.trayHome=row.home=home;rows.Add(row);
                row.rowCarry=root.gameObject.AddComponent<CleaningRowCarry>();row.rowCarry.Configure();grab.AddSingleGrabTransformer(row.rowCarry);
                trainHomes.Add(record.RecordId,Empty(trainSlots,"Record "+record.RecordId,Vector3.zero));testHomes.Add(record.RecordId,Empty(testSlots,"Record "+record.RecordId,Vector3.zero));
            }
            Reflow();return true;
        }
        public bool TryDrop(DataSplitRow row)
        {
            if(!Ready || Completed || !row || row.Held || !rows.Contains(row))return false;
            var candidates=zones.Where(z=>z && z.Contains(row.transform.position)).OrderBy(z=>(z.transform.position-row.transform.position).sqrMagnitude);
            foreach(var zone in candidates)
            {
                if(safety.HeadBlocked || !safety.ClearPath(head.position,zone.entrance.position))continue;
                if(!assignment.Assign(row.record.RecordId,zone.destination)){if(status)status.text="That box is full. Try the other box or the tray.";return false;}
                row.rowCarry.FinishDocking();Reflow();return true;
            }
            if(status)status.text="Row returned safely. Release above a box or the tray.";return false;
        }
        void Reflow()
        {
            foreach(var destination in new[]{SplitDestination.Tray,SplitDestination.Train,SplitDestination.Test})
            {
                var records=assignment.Rows(destination);
                for(int i=0;i<records.Count;i++)
                {
                    var row=rows.Single(r=>r.record.RecordId==records[i].RecordId);Transform anchor;
                    if(destination==SplitDestination.Tray)anchor=row.trayHome;
                    else{anchor=(destination==SplitDestination.Train?trainHomes:testHomes)[row.record.RecordId];anchor.localPosition=Vector3.up*(.13f+i*boxRowStep);}
                    row.home=anchor;row.dockScale=destination==SplitDestination.Tray?1:boxRowScale;
                    if(!row.Held)row.Dock(anchor,row.dockScale);
                }
            }
            if(trainCounter)trainCounter.text="TRAIN SET - 70% target\n"+assignment.Count(SplitDestination.Train)+"/"+assignment.TrainCapacity+" rows";
            if(testCounter)testCounter.text="TEST SET - 30% target\n"+assignment.Count(SplitDestination.Test)+"/"+assignment.TestCapacity+" rows";
            if(status)status.text=assignment.Valid?"All rows placed! Press Split Data.":"Pick a row. Choose Train or Test.";
        }
        public bool CompleteSplit()
        {
            if(!Ready || Completed)return false;
            if(rows.Any(r=>r.Held || r.rowCarry.ManagingPose) || !assignment.Valid){if(status)status.text="Place every row in a box before finishing.";return false;}
            if(!state.PublishSplit(assignment))return false;
            trainingDoor.SetLocked(false);if(status)status.text="Split ready! Model Training is open.";return true;
        }
        public bool ReopenForCorrection()
        {
            if(!Ready)return false;state.ReopenSplitForCorrection();assignment.ReopenForCorrection();
            // Keep the return route open; the user's memberships are retained for editing.
            trainingDoor.SetLocked(false);Reflow();if(status)status.text="Correct your choices, then press Split Data again.";return true;
        }
    }
}
