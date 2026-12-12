using UnityEngine;
namespace NeuroForge.Laboratory
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class DataSplitZone : MonoBehaviour
    {
        public DataSplitExperience experience;
        public SplitDestination destination;
        public Transform entrance;
        public Renderer compatibleGlow;
        public bool Contains(Vector3 point)
        {
            var box=GetComponent<BoxCollider>();var local=transform.InverseTransformPoint(point)-box.center;var half=box.size*.5f;
            return Mathf.Abs(local.x)<=half.x && Mathf.Abs(local.y)<=half.y && Mathf.Abs(local.z)<=half.z;
        }
        void Update()
        {
            if(!compatibleGlow)return;
            compatibleGlow.enabled=experience && experience.Ready && !experience.Completed && experience.rows.Exists(r=>r.Held && Contains(r.transform.position) && (destination==SplitDestination.Tray || experience.assignment.Destination(r.record.RecordId)==destination || experience.assignment.Count(destination)<experience.Capacity(destination)));
        }
    }
}
