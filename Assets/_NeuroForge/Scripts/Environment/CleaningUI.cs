using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace NeuroForge.Laboratory
{
    public static class CleaningUI
    {
        public static TMP_Text Panel(Transform parent,string name,string value,Vector3 position,Vector2 size,Sprite rounded,Color background,float font=.045f)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Canvas),typeof(Image));go.transform.SetParent(parent,false);go.transform.localPosition=position;
            go.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;var rect=go.GetComponent<RectTransform>();rect.sizeDelta=size*1000;rect.localScale=Vector3.one*.001f;
            var image=go.GetComponent<Image>();image.sprite=rounded;image.type=Image.Type.Sliced;image.pixelsPerUnitMultiplier=.3f;image.color=background;image.raycastTarget=false;
            var label=new GameObject("Padded bold label",typeof(RectTransform),typeof(TextMeshProUGUI));label.transform.SetParent(go.transform,false);
            var text=label.GetComponent<TextMeshProUGUI>();text.rectTransform.anchorMin=Vector2.zero;text.rectTransform.anchorMax=Vector2.one;text.rectTransform.offsetMin=new Vector2(14,10);text.rectTransform.offsetMax=new Vector2(-14,-10);
            text.font=TMP_Settings.defaultFontAsset;text.text=value;text.fontSize=font*1000;text.fontStyle=FontStyles.Bold;text.fontWeight=FontWeight.Bold;text.color=new Color(64/255f,36/255f,102/255f);text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;text.enableWordWrapping=true;text.overflowMode=TextOverflowModes.Truncate;return text;
        }
    }
}
