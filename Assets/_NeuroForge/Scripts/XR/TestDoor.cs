using UnityEngine;
using TMPro;
namespace NeuroForge.XR
{
    public class TestDoor : MonoBehaviour
    {
        public GameObject door;
        public TMP_Text status;
        public PlayerSafety safety;
        public void Toggle()
        {
            // Do not close the solid door on a player standing in the opening.
            if (!door.activeSelf && Vector3.Distance(safety.transform.position, door.transform.position - Vector3.up * 1.5f) < 1.2f) return;
            door.SetActive(!door.activeSelf);
            status.text = door.activeSelf ? "DOOR LOCKED\nSelect to unlock" : "DOOR OPEN\nSelect to lock";
        }
    }
}
