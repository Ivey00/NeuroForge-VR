using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using Unity.XR.CoreUtils;
using NeuroForge.XR;

public static class Phase01Validation
{
    [Serializable] public class Result { public string check; public bool passed; public string evidence; }
    [Serializable] public class Report { public string mode; public List<Result> results = new List<Result>(); }
    [MenuItem("NeuroForge/Phase 01/Validate Geometry")]
    public static void RunGeometry()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Run geometry validation outside Play Mode.");
        var p=UnityEngine.Object.FindObjectOfType<PlayerSafety>();
        var cc=p.GetComponent<CharacterController>(); var initial=p.transform.position; var center=cc.center; var height=cc.height;
        var door=GameObject.Find("Locked Door"); var report=new Report {mode="Editor CharacterController.Move and physics queries; not physical headset tests"};
        Action<string,bool,string> record=(name,pass,evidence)=>report.results.Add(new Result{check=name,passed=pass,evidence=evidence});
        Action<Vector3> place=position=>{cc.enabled=false; p.transform.position=position; cc.height=1.7f; cc.center=new Vector3(0,.875f,0); cc.enabled=true; Physics.SyncTransforms();};
        Action<Vector3,int> walk=(delta,steps)=>{for(int i=0;i<steps;i++){cc.Move(delta);Physics.SyncTransforms();}};
        try
        {
            place(new Vector3(0,.05f,-3)); walk(new Vector3(0,0,.05f),140);
            record("Locked door blocks actual capsule movement",p.transform.position.z<1.65f,"Stopped z="+p.transform.position.z);
            door.SetActive(false); place(new Vector3(0,.05f,-3)); walk(new Vector3(0,0,.05f),140);
            record("Open door allows passage into corridor",p.transform.position.z>3,"Reached z="+p.transform.position.z); door.SetActive(true);
            place(new Vector3(0,.05f,-3)); walk(new Vector3(.05f,0,0),200);
            record("Outer wall prevents artificial exit",p.transform.position.x<5.65f,"Stopped x="+p.transform.position.x);
            place(new Vector3(0,.05f,-3)); walk(new Vector3(-.05f,0,0),200);
            record("West wall prevents artificial exit",p.transform.position.x> -5.65f,"Stopped x="+p.transform.position.x);
            place(new Vector3(0,.05f,-3)); walk(new Vector3(0,0,-.05f),200);
            record("South wall prevents artificial exit",p.transform.position.z> -5.65f,"Stopped z="+p.transform.position.z);
            place(new Vector3(3,.05f,7)); walk(new Vector3(0,0,.05f),200);
            record("North wall prevents artificial exit",p.transform.position.z<9.65f,"Stopped z="+p.transform.position.z);
            place(new Vector3(4,.05f,8)); walk(new Vector3(.04f,0,.04f),200);
            record("Diagonal corner prevents exit",p.transform.position.x<5.65f && p.transform.position.z<9.65f,p.transform.position.ToString());
            place(new Vector3(0,.05f,3)); walk(new Vector3(.04f,0,.01f),100);
            record("Narrow corridor side wall collision",p.transform.position.x<.85f,p.transform.position.ToString());
            place(new Vector3(-3,.05f,-3)); walk(new Vector3(0,0,.03f),100);
            record("Table blocks body movement",p.transform.position.z< -1.8f,"Stopped z="+p.transform.position.z);
            place(new Vector3(3,.05f,-3)); walk(new Vector3(0,-.02f,0),150);
            record("Floor supports capsule",p.transform.position.y>-.05f && p.transform.position.y<.1f,"Feet y="+p.transform.position.y);
            record("Closed doorway blocks line of sight",!p.ClearPath(new Vector3(0,1.6f,0),new Vector3(0,1.6f,4)),"Environment-layer raycast");
            record("Head penetration geometry detected",Physics.CheckSphere(new Vector3(0,1.6f,2),.12f,1<<8),"Sphere inside closed door");
            record("Clear head recovery position",!Physics.CheckSphere(new Vector3(0,1.6f,0),.12f,1<<8),"Sphere outside door");
            record("One camera / listener / event system / manager",UnityEngine.Object.FindObjectsOfType<Camera>().Length==1 && UnityEngine.Object.FindObjectsOfType<AudioListener>().Length==1 && UnityEngine.Object.FindObjectsOfType<UnityEngine.EventSystems.EventSystem>().Length==1 && UnityEngine.Object.FindObjectsOfType<XRInteractionManager>().Length==1,"Active scene component counts");
            record("Three physics grabbables",UnityEngine.Object.FindObjectsOfType<XRGrabInteractable>().Length==3,"XRGrabInteractable count");
            record("Environment-player collision enabled",!Physics.GetIgnoreLayerCollision(8,9),"Physics layer matrix 8/9");
            record("Teleport outside supported environment rejected",!p.DestinationClear(new Vector3(20,0,20)),"No supporting floor outside environment");
        }
        finally {door.SetActive(true); cc.enabled=false; p.transform.position=initial; cc.center=center;cc.height=height;cc.enabled=true;Physics.SyncTransforms();}
        Directory.CreateDirectory("Documentation/Phase01"); File.WriteAllText("Documentation/Phase01/Automated-Geometry.json",JsonUtility.ToJson(report,true));
        foreach(var r in report.results) if(!r.passed) Debug.LogError("Phase01 check failed: "+r.check+" "+r.evidence);
    }
}
