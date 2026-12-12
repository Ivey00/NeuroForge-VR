using UnityEngine;
using UnityEngine.EventSystems;
namespace NeuroForge.Laboratory
{
    public sealed class TrainingPlotPointer : MonoBehaviour,IPointerClickHandler
    {
        public TrainingDecisionPlot plot;
        public void OnPointerClick(PointerEventData data){if(plot)plot.SelectWorld(data.pointerCurrentRaycast.worldPosition);}
    }
}
