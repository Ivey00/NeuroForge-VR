using UnityEngine;
namespace NeuroForge.Laboratory
{
    public sealed class TrainingBrainPulse : MonoBehaviour
    {
        public ModelTrainingExperience experience;
        public Light softLight;
        public Renderer[] brainRenderers;
        MaterialPropertyBlock properties;
        void Awake(){properties=new MaterialPropertyBlock();}
        void Update()
        {
            if(properties==null)properties=new MaterialPropertyBlock();
            float energy=experience && experience.Busy?.15f+.05f*Mathf.Sin(Time.unscaledTime*3):experience && experience.Learned?.08f:0;
            if(softLight)softLight.intensity=energy;
            if(brainRenderers!=null)foreach(var renderer in brainRenderers)if(renderer){renderer.GetPropertyBlock(properties);properties.SetColor("_EmissionColor",new Color(.15f,.75f,.65f)*energy);renderer.SetPropertyBlock(properties);}
        }
        void OnDisable(){if(softLight)softLight.intensity=0;if(brainRenderers!=null)foreach(var renderer in brainRenderers)if(renderer)renderer.SetPropertyBlock(null);}
    }
}
