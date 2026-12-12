using UnityEngine;
using UnityEngine.EventSystems;

namespace NeuroForge.Laboratory.EDA
{
    // A chart-aligned transparent XR UI surface, with nearest true-coordinate selection.
    public sealed class EDAScatterPointer : MonoBehaviour,IPointerClickHandler
    {
        public EDARelationshipStation station;
        public void OnPointerClick(PointerEventData data)
        {if(station)station.SelectNearest(station.plotOrigin.InverseTransformPoint(data.pointerCurrentRaycast.worldPosition));}
    }
}
