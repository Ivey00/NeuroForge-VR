using UnityEngine;
using TMPro;
namespace NeuroForge.Laboratory
{
    public class LabPreview : MonoBehaviour
    {
        public LabDoor[] doors;
        public TMP_Text status;
        public bool openOnStart=true;
        public bool IsOpen {get;private set;}
        void Start()
        {
#if UNITY_EDITOR
            SetOpen(openOnStart);
#endif
        }
        void Update()
        {
#if UNITY_EDITOR
            if(UnityEngine.InputSystem.Keyboard.current!=null && UnityEngine.InputSystem.Keyboard.current.f8Key.wasPressedThisFrame)Toggle();
#endif
        }
        public void Toggle()
        {
#if UNITY_EDITOR
            SetOpen(!IsOpen);
#endif
        }
        public void SetOpen(bool open)
        {
#if UNITY_EDITOR
            IsOpen=open;foreach(var door in doors)door.SetLocked(!open);if(status)status.text=open?"EXPLORE ALL ROOMS\nF8: test locked doors":"DOORS LOCKED\nF8: explore all rooms";
#endif
        }
    }
}
