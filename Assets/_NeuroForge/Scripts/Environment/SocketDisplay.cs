using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
namespace NeuroForge.Laboratory
{
    [RequireComponent(typeof(XRSocketInteractor))]
    public class SocketDisplay : MonoBehaviour
    {
        public TMP_Text display;
        XRSocketInteractor socket;
        void OnEnable(){socket=GetComponent<XRSocketInteractor>();socket.selectEntered.AddListener(Inserted);socket.selectExited.AddListener(Removed);}
        void OnDisable(){socket.selectEntered.RemoveListener(Inserted);socket.selectExited.RemoveListener(Removed);}
        void Inserted(SelectEnterEventArgs args){if(display)display.text="CARTRIDGE READY";}
        void Removed(SelectExitEventArgs args){if(display)display.text="INSERT CARTRIDGE";}
    }
}
