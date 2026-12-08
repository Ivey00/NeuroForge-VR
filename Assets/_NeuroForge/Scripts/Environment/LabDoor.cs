using UnityEngine;
using TMPro;
namespace NeuroForge.Laboratory
{
    public class LabDoor : MonoBehaviour
    {
        public GameObject slab;
        public TMP_Text[] indicators;
        public bool startsLocked=true;
        public bool IsLocked => slab.activeSelf;
        void Awake() { SetLocked(startsLocked); }
        public void SetLocked(bool locked)
        {
            if(locked && !slab.activeSelf)
            {
                var box=slab.GetComponent<BoxCollider>();var bounds=new Bounds(box.transform.TransformPoint(box.center),Vector3.zero);
                for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2)bounds.Encapsulate(box.transform.TransformPoint(box.center+Vector3.Scale(box.size,new Vector3(x,y,z)*.5f)));
                var body=FindObjectOfType<CharacterController>();if(body && bounds.Intersects(body.bounds))return;
            }
            slab.SetActive(locked);foreach(var text in indicators)if(text){text.text=locked?"LOCKED":"OPEN";text.color=locked?new Color(.06f,.025f,.005f):new Color(.005f,.06f,.035f);}
        }
    }
}
