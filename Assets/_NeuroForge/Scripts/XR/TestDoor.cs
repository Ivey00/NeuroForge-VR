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
            var capsule = safety.GetComponent<CharacterController>();
            var doorway = new Bounds(door.transform.position, door.transform.lossyScale + Vector3.one * .1f);
            if (!door.activeSelf && doorway.Intersects(capsule.bounds)) return;
            door.SetActive(!door.activeSelf);
            status.text = door.activeSelf ? "DOOR LOCKED\nSelect to unlock" : "DOOR OPEN\nSelect to lock";
        }
    }
}
