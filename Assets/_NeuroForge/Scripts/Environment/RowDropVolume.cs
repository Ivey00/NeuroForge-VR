using UnityEngine;

namespace NeuroForge.Laboratory
{
    // Logical drop acceptance, independent of solid machine/furniture colliders.
    // Padding is in metres: both horizontal sides, plus the top only.
    public static class RowDropVolume
    {
        public static bool Contains(Transform basis,Vector3 center,Vector3 halfExtents,Vector3 padding,Vector3 point)
        {
            var delta=point-center;
            float x=Vector3.Dot(delta,basis.right),y=Vector3.Dot(delta,basis.up),z=Vector3.Dot(delta,basis.forward);
            return Mathf.Abs(x)<=halfExtents.x+Mathf.Max(0,padding.x)
                && y>=-halfExtents.y && y<=halfExtents.y+Mathf.Max(0,padding.y)
                && Mathf.Abs(z)<=halfExtents.z+Mathf.Max(0,padding.z);
        }

        public static Vector3 WorldHalfExtents(BoxCollider box)
        {
            var t=box.transform;
            return new Vector3(t.TransformVector(Vector3.right*box.size.x).magnitude,
                t.TransformVector(Vector3.up*box.size.y).magnitude,
                t.TransformVector(Vector3.forward*box.size.z).magnitude)*.5f;
        }
    }
}
