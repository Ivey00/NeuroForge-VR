using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using NeuroForge.XR;
using NeuroForge.Laboratory;

public static class Phase02Validation
{
    public static void Blockout(string file="Blockout-Validation.json")
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Geometry checks require Edit Mode");
        var report=new Phase01Validation.Report{mode="Laboratory actual CharacterController.Move checks in Editor"};
        Action<string,bool,string> record=(name,pass,details)=>report.results.Add(new Phase01Validation.Result{check=name,passed=pass,evidence=details});
        var p=UnityEngine.Object.FindObjectOfType<PlayerSafety>();var cc=p.GetComponent<CharacterController>();var position=p.transform.position;var oldCenter=cc.center;var oldHeight=cc.height;
        var doors=UnityEngine.Object.FindObjectsOfType<LabDoor>().OrderBy(d=>d.name).ToArray();
        record("Seven numbered rooms",UnityEngine.Object.FindObjectsOfType<LabRoom>().Length==7,"Room markers");record("Six progression doors",doors.Length==6,"Door components");
        Action<Vector3> place=point=>{cc.enabled=false;p.transform.position=point+Vector3.up*.03f;cc.height=1.7f;cc.center=new Vector3(0,.875f,0);cc.enabled=true;Physics.SyncTransforms();};
        Action<Vector3,int> move=(delta,steps)=>{for(int i=0;i<steps;i++){cc.Move(delta);Physics.SyncTransforms();}};
        try
        {
            for(int i=0;i<6;i++)
            {
                var a=Phase02Builder.Centers[i];var b=Phase02Builder.Centers[i+1];var direction=(b-a).normalized;
                place(a);doors[i].SetLocked(true);move(direction*.06f,110);
                float progress=Vector3.Dot(p.transform.position-a,direction);
                record($"Door {i+1} blocks artificial movement",progress<3.1f && progress>1,"progress="+progress);
                place(a);doors[i].SetLocked(false);move(direction*.06f,110);
                record($"Room {i+1} to {i+2} open circulation",Vector2.Distance(new Vector2(p.transform.position.x,p.transform.position.z),new Vector2(b.x,b.z))<.12f,"arrived="+p.transform.position);
            }
            foreach(var door in doors)door.SetLocked(false);place(Phase02Builder.Centers[0]);
            for(int i=1;i<7;i++){var delta=(Phase02Builder.Centers[i]-Phase02Builder.Centers[i-1])/100;move(delta,100);record("Continuous route reaches room "+(i+1),Vector3.Distance(p.transform.position,Phase02Builder.Centers[i])<.15f,p.transform.position.ToString());}
            place(Vector3.zero);move(Vector3.left*.06f,120);record("Exterior west boundary blocks exit",p.transform.position.x> -3.1f,p.transform.position.ToString());
            place(Vector3.zero);move(Vector3.back*.06f,120);record("Exterior south boundary blocks exit",p.transform.position.z> -3.1f,p.transform.position.ToString());
            record("No missing scripts",UnityEngine.Object.FindObjectsOfType<GameObject>(true).All(g=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g)==0),"Includes inactive objects");
        }
        finally {cc.enabled=false;p.transform.position=position;cc.center=oldCenter;cc.height=oldHeight;cc.enabled=true;foreach(var door in doors)door.SetLocked(door.startsLocked);Physics.SyncTransforms();}
        File.WriteAllText("Documentation/Phase02/"+file,JsonUtility.ToJson(report,true));
        if(report.results.Any(r=>!r.passed))throw new Exception("Laboratory geometry validation failed; inspect "+file);
    }
}
