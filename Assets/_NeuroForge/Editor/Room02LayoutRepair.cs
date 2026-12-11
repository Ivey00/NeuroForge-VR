using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NeuroForge.Laboratory;

public static class Room02LayoutRepair
{
    static Bounds LocalBounds(Transform root)
    {
        var bounds=new Bounds();bool first=true;
        foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true))
        {
            if(!filter.sharedMesh)continue;var b=filter.sharedMesh.bounds;
            for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2)
            {
                var p=root.InverseTransformPoint(filter.transform.TransformPoint(b.center+Vector3.Scale(b.extents,new Vector3(x,y,z))));
                if(first){bounds=new Bounds(p,Vector3.zero);first=false;}else bounds.Encapsulate(p);
            }
        }
        return bounds;
    }
    static Transform Child(Transform parent,string name)
    {
        var child=parent.Find(name);if(child)return child;
        var go=new GameObject(name);go.transform.SetParent(parent,false);return go.transform;
    }
    static BoxCollider Collider(Transform parent,string name,Vector3 center,Vector3 size)
    {
        var t=Child(parent,name);t.localPosition=center;t.localRotation=Quaternion.identity;t.localScale=Vector3.one;t.gameObject.layer=8;
        var collider=t.GetComponent<BoxCollider>();if(!collider)collider=t.gameObject.AddComponent<BoxCollider>();collider.center=Vector3.zero;collider.size=size;return collider;
    }
    [MenuItem("NeuroForge/Room 02/Fit anchors to authored paper and machine")]
    public static void Apply()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Repair authored layout outside Play Mode");
        var e=UnityEngine.Object.FindObjectOfType<DataImportExperience>();
        var machine=e.transform.Find("Room02Box");var holder=e.transform.Find("Room02Holder");e.machine=machine;
        e.sheet.RefreshGeometry();e.sheet.home.SetParent(holder,true);e.sheet.home.SetPositionAndRotation(e.sheet.transform.position,e.sheet.transform.rotation);
        EditorUtility.SetDirty(e.sheet);EditorUtility.SetDirty(e.sheet.home);
        var b=LocalBounds(machine);float skin=.025f/machine.lossyScale.y;
        e.socket.transform.SetParent(machine,false);e.socket.transform.localPosition=new Vector3(b.center.x,b.max.y+skin,b.center.z);e.socket.transform.localRotation=Quaternion.identity;e.socket.transform.localScale=Vector3.one;
        e.socket.openingSize=new Vector2(b.size.x*.36f,b.size.z*.12f);
        e.socket.attachTransform=Child(e.socket.transform,"Sheet feed pose");e.socket.PrepareForSheet();
        e.insertionEnd.SetParent(machine,false);e.insertionEnd.position=e.socket.transform.position-machine.up*.3f;e.insertionEnd.rotation=machine.rotation;
        e.guide.transform.SetParent(e.socket.transform,false);e.guide.transform.localPosition=Vector3.zero;e.guide.transform.localRotation=Quaternion.identity;e.guide.transform.localScale=Vector3.one;
        var lines=e.guide.GetComponentsInChildren<MeshRenderer>(true);float w=e.socket.openingSize.x,d=e.socket.openingSize.y;
        for(int i=0;i<lines.Length;i++)
        {
            var t=lines[i].transform;
            t.localRotation=Quaternion.identity;
            if(i<2){t.localPosition=new Vector3((i==0?-1:1)*w*.5f,0,0);t.localScale=new Vector3(.014f,.014f,d);}
            else{t.localPosition=new Vector3(0,0,(i==2?-1:1)*d*.5f);t.localScale=new Vector3(w,.014f,.014f);}
            EditorUtility.SetDirty(t);
        }
        e.successIndicator.transform.SetParent(machine,true);e.successIndicator.transform.localPosition=new Vector3(b.center.x,b.max.y+skin*3,b.center.z);
        // Retire stale world-space proxies. Their replacements now follow the box.
        foreach(Transform t in e.transform)
            if(t.name=="Import box bottom" || t.name=="Import box side" || t.name=="Slot rim collider" || t.name.StartsWith("Stationary holder"))t.gameObject.SetActive(false);
        var frame=Child(machine,"Import collision frame");float thickness=.03f/machine.lossyScale.x;
        Collider(frame,"Bottom",new Vector3(b.center.x,b.min.y+thickness*.5f,b.center.z),new Vector3(b.size.x,thickness,b.size.z));
        for(int sign=-1;sign<=1;sign+=2)
        {
            Collider(frame,"Side X "+sign,new Vector3(b.center.x+sign*(b.extents.x-thickness*.5f),b.center.y,b.center.z),new Vector3(thickness,b.size.y,b.size.z));
            Collider(frame,"Side Z "+sign,new Vector3(b.center.x,b.center.y,b.center.z+sign*(b.extents.z-thickness*.5f)),new Vector3(b.size.x,b.size.y,thickness));
            float side=(b.size.x-w)*.5f,depth=(b.size.z-d)*.5f;
            Collider(frame,"Rim X "+sign,new Vector3(b.center.x+sign*(w*.5f+side*.5f),b.max.y,b.center.z),new Vector3(side,thickness,b.size.z));
            Collider(frame,"Rim Z "+sign,new Vector3(b.center.x,b.max.y,b.center.z+sign*(d*.5f+depth*.5f)),new Vector3(w,thickness,depth));
        }
        var h=LocalBounds(holder);var support=Child(holder,"Stationary support colliders");
        e.sheet.holderColliders=new UnityEngine.Collider[]{
            Collider(support,"Base",new Vector3(h.center.x,h.min.y+h.size.y*.06f,h.center.z),new Vector3(h.size.x,h.size.y*.12f,h.size.z)),
            Collider(support,"Backing",new Vector3(h.center.x,h.min.y+h.size.y*.60f,h.center.z),new Vector3(h.size.x*.8f,h.size.y*.8f,.025f/holder.lossyScale.z))};
        foreach(var t in new[]{e.socket.transform,e.socket.attachTransform,e.insertionEnd,e.guide.transform,e.successIndicator.transform})EditorUtility.SetDirty(t);
        foreach(var c in machine.GetComponentsInChildren<Component>(true))EditorUtility.SetDirty(c);
        foreach(var c in support.GetComponentsInChildren<Component>(true))EditorUtility.SetDirty(c);
        EditorUtility.SetDirty(e);EditorUtility.SetDirty(e.socket);EditorUtility.SetDirty(e.sheet.PaperCollider);
        EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);AssetDatabase.SaveAssets();
    }
}
