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
        [Tooltip("Extra world metres left/right, above, and front/back. Does not enlarge solid colliders.")]
        public Vector3 dropPadding=new Vector3(.25f,.40f,.25f);
        public bool Contains(Vector3 point)
        {
            var box=GetComponent<BoxCollider>();
            return RowDropVolume.Contains(transform,transform.TransformPoint(box.center),RowDropVolume.WorldHalfExtents(box),dropPadding,point);
        }
        void Update()
        {
            if(!compatibleGlow)return;
            compatibleGlow.enabled=experience && experience.Ready && !experience.Completed && experience.rows.Exists(r=>r.Held && Contains(r.transform.position) && (destination==SplitDestination.Tray || experience.assignment.Destination(r.record.RecordId)==destination || experience.assignment.Count(destination)<experience.Capacity(destination)));
        }
    }
}
