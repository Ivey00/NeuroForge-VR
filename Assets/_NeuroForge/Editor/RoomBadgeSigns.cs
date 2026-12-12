using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NeuroForge.Laboratory;

// Explicit Editor authoring only: never rebuilds rooms or changes progression.
public static class RoomBadgeSigns
{
    const string UI="Assets/_NeuroForge/UI/";
    static Texture2D Badge(int stage)
    {
        var path=Directory.GetFiles(UI,"Badge "+stage.ToString("00")+" *.png").Single();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!texture)throw new InvalidOperationException("Badge not imported: "+path);
        return texture;
    }
    static RawImage Create(Transform parent,string name)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Canvas),typeof(RawImage));
        go.transform.SetParent(parent,false);
        go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
        return go.GetComponent<RawImage>();
    }
    static void Configure(RawImage image,Texture2D texture,Vector2 bounds)
    {
        image.texture=texture;
        image.material=AssetDatabase.LoadAssetAtPath<Material>("Assets/_NeuroForge/Materials/Room03/ImportedBadge.mat");
        image.color=Color.white;image.raycastTarget=false;image.uvRect=new Rect(0,0,1,1);
        float width=Mathf.Min(bounds.x,bounds.y*texture.width/texture.height);
        image.rectTransform.sizeDelta=new Vector2(width,width*texture.height/texture.width)*1000;
        image.rectTransform.localScale=Vector3.one*.001f;
        EditorUtility.SetDirty(image);EditorUtility.SetDirty(image.rectTransform);
    }
    public static void Apply(int lastStage=7)
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode first");
        foreach(var room in UnityEngine.Object.FindObjectsOfType<LabRoom>().Where(r=>r.stage<=lastStage))
        {
            int stage=room.stage;var texture=Badge(stage);
            var sign=room.GetComponentsInChildren<RawImage>(true).FirstOrDefault(i=>i.name=="Room badge sign" || (i.texture && i.texture==texture) || i.name=="Data Import supplied badge");
            if(sign)
            {
                var size=Vector2.Scale(sign.rectTransform.sizeDelta,new Vector2(sign.transform.localScale.x,sign.transform.localScale.y));
                Configure(sign,texture,size);
            }
            else
            {
                sign=Create(room.transform,"Room badge sign");
                sign.transform.localPosition=stage==1?new Vector3(-2.5f,2.44f,3.08f):stage==4?new Vector3(-2.1f,2.14f,3.12f):new Vector3(0,2.44f,3.11f);
                Configure(sign,texture,stage==1?new Vector2(1.15f,.48f):stage==4?new Vector2(1.9f,.7f):new Vector2(2.5f,.65f));
            }
            sign.gameObject.SetActive(true);
            var old=room.transform.Find("Room title");if(old)old.gameObject.SetActive(false);
        }
        foreach(var door in UnityEngine.Object.FindObjectsOfType<LabDoor>())
        foreach(var text in door.GetComponentsInChildren<TMP_Text>(true).Where(t=>t.name=="Next room number"))
        {
            int destination;if(text.text.Length<2 || !int.TryParse(text.text.Substring(0,2),out destination) || destination>lastStage)continue;
            var texture=Badge(destination);string name="Destination badge "+destination.ToString("00");
            var sign=door.GetComponentsInChildren<RawImage>(true).FirstOrDefault(i=>i.name==name || (destination==2 && i.name=="Room 02 supplied sign"));
            if(!sign)
            {
                sign=Create(door.transform,name);var position=text.transform.localPosition;
                sign.transform.localPosition=new Vector3(position.x,2.66f,Mathf.Sign(position.z)*.20f);
                sign.transform.localRotation=text.transform.localRotation;
                Configure(sign,texture,new Vector2(1.8f,.28f));
            }
            else
            {
                var size=Vector2.Scale(sign.rectTransform.sizeDelta,new Vector2(sign.transform.localScale.x,sign.transform.localScale.y));
                Configure(sign,texture,size);
            }
            sign.gameObject.SetActive(true);text.gameObject.SetActive(false);
        }
        AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }
}
