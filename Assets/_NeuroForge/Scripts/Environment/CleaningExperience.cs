using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using NeuroForge.XR;
namespace NeuroForge.Laboratory
{
    public class CleaningExperience : MonoBehaviour
    {
        public AdventureDatasetState state;
        public LabDoor edaDoor;
        public PlayerSafety safety;
        public Transform room,head,frame,formatOutput;
        public GameObject rowTray;
        public Sprite rounded;
        public Material cubeMaterial,activeMaterial,quietMaterial;
        public CleaningRowSettings rowInteraction=new CleaningRowSettings();
        public TMP_Text[] instructions,codes,checks;
        public Renderer[] stationLights;
        public TMP_Text progress,summary;
        public bool illustratedInstructions;
        public RawImage[] explanationImages;
        public Image[] completedIcons;
        public CleaningPractice Practice {get;private set;}
        public const float RowTop=1.85f,RowStep=.12f;
        public bool Ready=>state && state.Imported && Practice!=null;
        public bool Busy {get;private set;}
        public readonly List<CleaningPiece> Pieces=new List<CleaningPiece>();
        readonly Dictionary<int,Transform> rowHomes=new Dictionary<int,Transform>();
        readonly Queue<KeyValuePair<CleaningSocket,CleaningPiece>> pending=new Queue<KeyValuePair<CleaningSocket,CleaningPiece>>();
        CleaningPiece stationCube;CleaningSocket stationSocket;int shownStage=-2;
        static readonly Color Cream=new Color(1,.961f,.894f),Mint=new Color(.835f,.949f,.89f),Coral=new Color(.937f,.588f,.486f);
        public static readonly string[] Python={"df[\"Absences\"] = df[\"Absences\"].fillna(df[\"Absences\"].mean())","value = float(value.replace(\",\", \".\"))","df = df.drop_duplicates()","df = df[df[\"Heures d'étude\"].between(0, 24)]"};
        void Awake(){Practice=new CleaningPractice();BuildFrame();state.onImported.AddListener(Refresh);Refresh();}
        void OnDestroy(){if(state)state.onImported.RemoveListener(Refresh);}
        static Transform Empty(Transform parent,string name,Vector3 position)
        {var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=position;return g.transform;}
        CleaningPiece MakePiece(GameObject go,int id,int column,Transform home,CleaningPiece row,Collider shape)
        {
            go.layer=10;var body=go.AddComponent<Rigidbody>();body.mass=column<0?.18f:.035f;body.drag=2;body.angularDrag=5;body.isKinematic=true;body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
            var grab=go.AddComponent<XRGrabInteractable>();grab.colliders.Clear();grab.colliders.Add(shape);grab.useDynamicAttach=true;grab.throwOnDetach=false;grab.trackScale=false;grab.movementType=XRBaseInteractable.MovementType.VelocityTracking;grab.interactionLayers=1|(1<<5);
            if(column>=0)go.AddComponent<ObstructionFilter>().safety=safety;
            var piece=go.AddComponent<CleaningPiece>();piece.experience=this;piece.recordId=id;piece.column=column;piece.home=home;piece.row=row;Pieces.Add(piece);return piece;
        }
        public static CleaningSocket MakeSocket(Transform parent,string name,Vector3 local,CleaningExperience e,CleaningOperation operation,float radius=.17f)
        {
            var t=Empty(parent,name,local);t.gameObject.layer=2;var trigger=t.gameObject.AddComponent<SphereCollider>();trigger.radius=radius;trigger.isTrigger=true;
            var s=t.gameObject.AddComponent<CleaningSocket>();s.experience=e;s.operation=operation;s.interactionLayers=1<<5;s.showInteractableHoverMeshes=false;s.snapPoint=Empty(t,"InputSnapPoint",Vector3.zero);s.attachTransform=s.snapPoint;return s;
        }
        void BuildFrame()
        {
            string[] headers={"# / ROW","STUDY HOURS","ABSENCES","RESULT"};float[] x={-.45f,-.17f,.11f,.39f};
            for(int c=0;c<4;c++)CleaningUI.Panel(frame,headers[c],headers[c],new Vector3(x[c],2.02f,-.18f),new Vector2(.27f,.14f),rounded,Mint,.026f);
            for(int n=0;n<Practice.Records.Count;n++)
            {
                int id=Practice.Records[n].Id;var home=Empty(frame,"Record home "+id,new Vector3(0,RowTop-n*RowStep,0));rowHomes.Add(id,home);
                var go=Empty(frame,"Record "+id,home.localPosition).gameObject;var visual=Instantiate(rowTray,go.transform);visual.name="Original row tray visual";visual.transform.localScale=Vector3.Scale(visual.transform.localScale,new Vector3(2.15f,1,1.25f));
                var shape=go.AddComponent<BoxCollider>();shape.center=new Vector3(-.67f,.035f,0);shape.size=new Vector3(.20f,.12f,.24f);
                var row=MakePiece(go,id,-1,home,null,shape);
                var attach=Empty(go.transform,"GrabAttachPoint",new Vector3(0,.04f,0));row.Grab.attachTransform=attach;row.Grab.useDynamicAttach=false;row.Grab.trackScale=true;row.Grab.addDefaultGrabTransformers=false;row.Grab.movementType=XRBaseInteractable.MovementType.Kinematic;row.Grab.attachEaseInTime=0;
                row.rowCarry=go.AddComponent<CleaningRowCarry>();row.rowCarry.Configure();row.Grab.AddSingleGrabTransformer(row.rowCarry);
                row.label=CleaningUI.Panel(go.transform,"Non-editable row index",id.ToString(),new Vector3(-.45f,.06f,-.15f),new Vector2(.22f,.10f),rounded,Cream,.045f);
                CleaningUI.Panel(go.transform,"Grab row handle","ROW",new Vector3(-.67f,.03f,-.14f),new Vector2(.20f,.10f),rounded,Coral,.028f);
                for(int c=0;c<3;c++)
                {
                    var cell=Empty(go.transform,"Cell home "+c,new Vector3(x[c+1],.065f,-.015f));var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);cube.name="Record "+id+" column "+c;cube.transform.SetParent(frame,false);cube.transform.SetPositionAndRotation(cell.position,cell.rotation);cube.transform.localScale=new Vector3(.235f,.091f,.14f);cube.GetComponent<Renderer>().sharedMaterial=cubeMaterial;
                    var piece=MakePiece(cube,id,c,cell,row,cube.GetComponent<Collider>());
                    // Put the label on a unit-scale child so cube dimensions do not distort typography.
                    var face=Empty(cube.transform,"Readable value face",Vector3.zero);face.localScale=new Vector3(1/.235f,1/.091f,1/.14f);
                    piece.label=CleaningUI.Panel(face,"Value",CleaningPractice.Display(Practice.Find(id).Value(c)),new Vector3(0,0,-.072f),new Vector2(.23f,.09f),rounded,Cream,.043f);
                    Physics.IgnoreCollision(shape,cube.GetComponent<Collider>(),true);
                    var socket=MakeSocket(cell,"Original cell return socket",Vector3.zero,this,CleaningOperation.Return,.105f);socket.recordId=id;socket.column=c;
                }
            }
        }
        public bool Visible(CleaningSocket socket)
        {
            if(safety.HeadBlocked)return false;var delta=socket.transform.position-head.position;
            foreach(var hit in Physics.RaycastAll(head.position,delta.normalized,delta.magnitude,safety.solidMask,QueryTriggerInteraction.Ignore))
                if(!hit.transform.IsChildOf(socket.transform.parent) && !hit.transform.IsChildOf(frame))return false;
            return true;
        }
        public void Enqueue(CleaningSocket socket,CleaningPiece piece){pending.Enqueue(new KeyValuePair<CleaningSocket,CleaningPiece>(socket,piece));}
        public bool TryRecycleReleasedRow(CleaningPiece row)
        {
            if(!Ready || Busy || !row || row.Consumed || row.Held || row.column>=0)return false;
            var socket=GetComponentsInChildren<CleaningSocket>().Where(s=>s.name=="RowInsertionZone" && s.Accept(row)).OrderBy(s=>(s.snapPoint.position-row.transform.position).sqrMagnitude).FirstOrDefault();
            if(!socket)return false;StartCoroutine(Recycle(row,socket));return true;
        }
        void LateUpdate()
        {
            while(pending.Count>0)
            {
                var item=pending.Dequeue();var socket=item.Key;var piece=item.Value;if(!piece || piece.Consumed)continue;
                if(socket.IsSelecting(piece.Grab))socket.interactionManager.SelectExit((IXRSelectInteractor)socket,(IXRSelectInteractable)piece.Grab);
                if(socket.output){piece.Snap(socket.snapPoint,false,.62f);Refresh();}
                else if(socket.operation==CleaningOperation.Return){piece.Snap(piece.home,true);Returned(piece);}
                else if(piece.column<0){if(!Busy && Practice.Accepts(socket.operation,piece.recordId,-1))StartCoroutine(Recycle(piece,socket));}
                else{piece.Snap(socket.snapPoint,false,.62f);stationCube=piece;stationSocket=socket;Refresh();}
            }
            if(shownStage!=(Ready?Practice.Stage:-1))Refresh();
        }
        public void Returned(CleaningPiece piece)
        {if(!Ready)return;if(piece.column>=0 && piece.AtHome && Practice.Return(piece.recordId,piece.column)){stationCube=null;stationSocket=null;Refresh();}}
        public bool CanOperate(int action)=>Ready && !Busy && stationCube && stationCube.Docked && !stationCube.Held && stationSocket && Practice.PendingRecord<0 && Practice.Stage==(action==2?1:0);
        public bool Apply(int action)
        {
            if(!Ready || Busy || !stationCube || !stationCube.Docked || stationCube.Held || !stationSocket)return false;
            bool ok=action==2?Practice.ConvertFormat(stationCube.recordId,stationCube.column):Practice.Impute(stationCube.recordId,stationCube.column,action==1);
            if(!ok)return false;stationCube.label.text=CleaningPractice.Display(Practice.Find(stationCube.recordId).Value(stationCube.column));
            if(action==2)stationCube.Snap(formatOutput,false,.62f);
            else codes[0].text=action==1?"df[\"Absences\"] = df[\"Absences\"].fillna(df[\"Absences\"].median())":Python[0];
            Refresh();return true;
        }
        IEnumerator Recycle(CleaningPiece row,CleaningSocket socket)
        {
            if(row.rowCarry)row.rowCarry.BeginConsume();
            Busy=true;var family=Pieces.Where(p=>p.recordId==row.recordId).ToArray();foreach(var p in family){p.Consumed=true;p.Grab.enabled=false;p.GetComponent<Rigidbody>().isKinematic=true;foreach(var c in p.GetComponentsInChildren<Collider>())c.enabled=false;}
            var start=row.transform.position;var startRotation=row.transform.rotation;var scale=row.transform.localScale;
            // Values stay visible on their tray while the whole record fits into the bin.
            foreach(var p in family.Where(p=>p.column>=0))p.transform.SetParent(row.transform,true);
            float duration=rowInteraction.recycleDuration;
            for(float t=0;t<duration;t+=Time.deltaTime){float f=Mathf.SmoothStep(0,1,t/duration);row.transform.position=Vector3.Lerp(start,socket.snapPoint.position-socket.transform.up*.14f,f);row.transform.rotation=Quaternion.Slerp(startRotation,socket.snapPoint.rotation,f);row.transform.localScale=Vector3.Lerp(scale,scale*.30f,f);yield return null;}
            bool deleted=Practice.Drop(socket.operation,row.recordId);if(!deleted)throw new InvalidOperationException("Validated row recycle lost its operation guard");
            row.gameObject.SetActive(false);rowHomes[row.recordId].gameObject.SetActive(false);
            for(int n=0;n<Practice.Records.Count;n++)rowHomes[Practice.Records[n].Id].localPosition=new Vector3(0,RowTop-n*RowStep,0);
            Busy=false;Refresh();
        }
        public void Refresh()
        {
            if(Practice==null || instructions==null || instructions.Length!=4)return;
            int stage=Ready?Practice.Stage:-1;shownStage=stage;
            progress.text=stage<0?"Complete DATA IMPORT first.":stage==4?"CLEANING COMPLETE — EDA is ready!":"STEP "+(stage+1)+" / 4 — follow the yellow station";
            for(int i=0;i<4;i++)
            {
                checks[i].text=stage>i?"<color=#216D65>DONE</color>":stage==i?"YOUR TURN":"NEXT";
                if(completedIcons!=null && i<completedIcons.Length && completedIcons[i])completedIcons[i].enabled=stage>i;
                // Decorative bulbs may be removed during authored layout edits.
                if(stationLights!=null && i<stationLights.Length && stationLights[i])stationLights[i].sharedMaterial=stage==i?activeMaterial:quietMaterial;
                var background=checks[i].transform.parent.GetComponent<Image>();if(background)background.color=stage==i?new Color(1,.84f,.35f):stage>i?Mint:Cream;
            }
            foreach(var control in GetComponentsInChildren<CleaningControl>(true)){var button=control.GetComponent<Button>();if(button)button.interactable=CanOperate(control.action);}
            instructions[0].text=stage>0?"Missing values fixed!":Practice.PendingRecord>=0?"Return the corrected cube to its original cell.":stationCube && stationCube.Docked?"Press MEAN or MEDIAN.":"Grab the None cube. Place it in the repair slot.\nOr recycle its whole incomplete row.";
            instructions[1].text=stage>1?"Numbers ready!":Practice.Stage==1 && Practice.PendingRecord>=0?"Collect the corrected cube from OUTPUT.\nReturn it to its original cell.":Practice.Stage==1 && stationCube && stationCube.Docked?"Press COMMA → DOT.":Practice.Stage==1 && Pieces.Any(p=>p.recordId==5 && p.column==0 && p.Held)?"Place the cube in the INPUT slot.":"Grab the \"8,0\" cube.\nPlace it in the INPUT slot.";
            instructions[2].text=stage>2?"One copy of each record kept!":"Find matching records. Recycle ONE row\nfrom EACH matching pair using ROW.\n"+Practice.DuplicateExtras+" extra record(s) left.";
            instructions[3].text=stage>3?"Invalid hours removed!":"60 hours in one day is impossible!\nRecycle that whole row.\nAn unusual value is not always an error.";
            if(illustratedInstructions)
            {
                instructions[0].text=stage>0?"DONE — missing values fixed!":Practice.PendingRecord>=0?"Return the corrected cube to its cell.":stationCube && stationCube.Docked?"Choose MEAN or MEDIAN.":"Bring None to REPAIR — or recycle its ROW.";
                instructions[1].text=stage>1?"DONE — numeric format fixed!":Practice.Stage==1 && Practice.PendingRecord>=0?"Collect OUTPUT and return it to its cell.":Practice.Stage==1 && stationCube && stationCube.Docked?"Press COMMA → DOT.":"Bring \"8,0\" to INPUT.";
                instructions[2].text=stage>2?"DONE — one copy of each record kept!":Practice.DuplicateExtras+" extra record(s) — recycle a matching ROW.";
                instructions[3].text=stage>3?"DONE — impossible hours removed!":"Recycle the ROW with 60 hours in one day.";
            }
            foreach(var p in Pieces.Where(p=>p.column>=0 && p.gameObject.activeInHierarchy))
            {
                bool relevant=stage==0?Practice.Find(p.recordId)?.Value(p.column)==null:stage==1?Practice.Find(p.recordId)?.Value(p.column) is string:stage==2?Practice.IsDuplicate(p.recordId):stage==3?p.recordId==11:false;
                var image=p.label.transform.parent.GetComponent<Image>();image.color=relevant?new Color(1,.84f,.35f):Cream;
            }
            if(stage==4 && Practice.Complete)
            {
                if(!state.CleaningComplete)state.PublishCleaned(Practice);
                if(state.CleaningComplete)edaDoor.SetLocked(false);
                summary.transform.parent.gameObject.SetActive(true);summary.text="GREAT CLEANING!\n"+Practice.Records.Count+" rows ready for EDA\nMissing values: "+Practice.MissingStrategy+(Practice.Replacement.HasValue?" ("+Practice.Replacement.Value.ToString("0.##",System.Globalization.CultureInfo.InvariantCulture)+")":"")+"\nFormat fixed · duplicates removed · invalid hours removed\nYour choices travel with your data!";
            }
        }
    }
}
