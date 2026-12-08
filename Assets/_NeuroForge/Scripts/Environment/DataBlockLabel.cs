using UnityEngine;
using TMPro;
namespace NeuroForge.Laboratory
{
    public class DataBlockLabel : MonoBehaviour
    {
        public string value="NaN";
        public TMP_Text label;
        void Awake(){Apply();}
        void OnValidate(){Apply();}
        void Apply(){if(label)label.text=value;}
    }
}
