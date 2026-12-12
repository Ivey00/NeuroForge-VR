using UnityEngine;
using TMPro;

namespace NeuroForge.Laboratory.EDA
{
    public static class EDAVisual
    {
        public static void GraphBackground(Transform origin,bool visible)
        {
            if(!origin)return;
            var background=origin.Find("White graph background");
            if(background)background.gameObject.SetActive(visible);
        }
        public static Transform Empty(Transform parent,string name,Vector3 local)
        {var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=local;return g.transform;}
        public static TMP_Text Text(EDAExperience e,Transform parent,string name,string value,Vector3 position,Vector2 size,float height=.028f,bool light=false)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Canvas));go.transform.SetParent(parent,false);go.transform.localPosition=position;
            go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
            // Separate world canvases sort by their centres, which can hide a rotated
            // axis title behind its backing. Keep graph lettering above its own panel.
            if((e.distribution && parent==e.distribution.chartOrigin) || (e.relationships && parent==e.relationships.plotOrigin))
            {var canvas=go.GetComponent<Canvas>();canvas.overrideSorting=true;canvas.sortingOrder=1;}
            var rect=go.GetComponent<RectTransform>();rect.sizeDelta=size*1000;rect.localScale=Vector3.one*.001f;
            var label=new GameObject("Drop Shadow text",typeof(RectTransform),typeof(TextMeshProUGUI));label.transform.SetParent(go.transform,false);
            var text=label.GetComponent<TextMeshProUGUI>();text.rectTransform.anchorMin=Vector2.zero;text.rectTransform.anchorMax=Vector2.one;text.rectTransform.offsetMin=text.rectTransform.offsetMax=Vector2.zero;
            text.font=e.font;text.fontSharedMaterial=e.fontPreset;text.fontStyle=FontStyles.Bold;text.fontWeight=FontWeight.Bold;text.fontSize=height*1000;text.text=value;text.color=light?Color.white:Color.black;text.alignment=TextAlignmentOptions.Center;text.enableWordWrapping=true;text.overflowMode=TextOverflowModes.Truncate;text.raycastTarget=false;
            return text;
        }
        public static Transform Shape(Transform parent,string name,PrimitiveType kind,Vector3 position,Vector3 scale,Material material)
        {
            var go=GameObject.CreatePrimitive(kind);go.name=name;go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localScale=scale;
            var collider=go.GetComponent<Collider>();collider.enabled=false;Object.Destroy(collider);
            var renderer=go.GetComponent<Renderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;return go.transform;
        }
        public static void Axes(EDAExperience e,Transform root,float width,float height,int maximum,string xLabel,string yLabel)
        {
            Shape(root,"X axis",PrimitiveType.Cube,new Vector3(0,-.01f,0),new Vector3(width+.03f,.009f,.009f),e.axisMaterial);
            Shape(root,"Y axis",PrimitiveType.Cube,new Vector3(-width/2,height/2,0),new Vector3(.009f,height,.009f),e.axisMaterial);
            int step=Mathf.Max(1,Mathf.CeilToInt(maximum/6f));
            for(int tick=0;tick<=maximum;tick+=step)Text(e,root,"Y tick "+tick,tick.ToString(),new Vector3(-width/2-.065f,height*tick/maximum,-.06f),new Vector2(.11f,.065f),.025f);
            Text(e,root,"X axis label",xLabel,new Vector3(0,-.19f,-.055f),new Vector2(width+.15f,.07f),.026f);
            var label=Text(e,root,"Y axis label",yLabel,new Vector3(-width/2-.20f,height/2,-.055f),new Vector2(height+.18f,.07f),.024f);
            label.transform.parent.localRotation=Quaternion.Euler(0,0,90);
        }
    }
}
