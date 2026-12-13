using UnityEngine;
namespace NeuroForge.Laboratory
{
    public sealed class TrainingBrainPulse : MonoBehaviour
    {
        public ModelTrainingExperience experience;
        public Light softLight;
        public Renderer[] brainRenderers;
        [Tooltip("Gentle motion of the brain mesh only; the jar and its supports remain stationary.")]
        public float breathScale=.045f,bobMetres=.012f,tiltDegrees=6;
        MaterialPropertyBlock properties;
        MaterialPropertyBlock[] originalProperties;
        Transform animatedBrain;
        Vector3 basePosition,baseScale,meshCenter,parentCenter;
        Quaternion baseRotation;
        float blend,clock;
        bool initialized;
        void Awake(){Initialize();}
        void Initialize()
        {
            if(initialized)return;
            properties=new MaterialPropertyBlock();
            if(brainRenderers==null || brainRenderers.Length==0)return;
            originalProperties=new MaterialPropertyBlock[brainRenderers.Length];
            for(int i=0;i<brainRenderers.Length;i++)
            {
                originalProperties[i]=new MaterialPropertyBlock();
                if(brainRenderers[i])brainRenderers[i].GetPropertyBlock(originalProperties[i]);
            }
            var renderer=System.Array.Find(brainRenderers,r=>r);
            if(!renderer)return;
            animatedBrain=renderer.transform;basePosition=animatedBrain.localPosition;baseRotation=animatedBrain.localRotation;baseScale=animatedBrain.localScale;
            var mesh=renderer.GetComponent<MeshFilter>();meshCenter=mesh && mesh.sharedMesh?mesh.sharedMesh.bounds.center:Vector3.zero;
            parentCenter=basePosition+baseRotation*Vector3.Scale(baseScale,meshCenter);initialized=true;
        }
        void Update()
        {
            Initialize();if(!initialized)return;
            blend=Mathf.MoveTowards(blend,experience && experience.Busy?1:0,Time.unscaledDeltaTime*3);
            clock+=Time.unscaledDeltaTime*2.5f;Render(blend,clock,experience && experience.Learned);
        }
        void Render(float amount,float phase,bool learned)
        {
            if(!initialized)return;
            float wave=Mathf.Sin(phase),sway=Mathf.Sin(phase*.65f);
            var rotation=baseRotation*Quaternion.Euler(0,tiltDegrees*amount*sway,tiltDegrees*.45f*amount*wave);
            var scale=baseScale*(1+breathScale*amount*wave);
            var bob=transform.up*(bobMetres*amount*wave);
            if(animatedBrain.parent)bob=animatedBrain.parent.InverseTransformVector(bob);
            animatedBrain.localRotation=rotation;animatedBrain.localScale=scale;
            // Keep the off-centre imported pivot from swinging the brain outside its jar.
            animatedBrain.localPosition=parentCenter-rotation*Vector3.Scale(scale,meshCenter)+bob;
            float energy=amount*(.8f+.2f*wave)+(learned?.12f:0);
            if(softLight)softLight.intensity=amount*(.45f+.12f*wave)+(learned?.15f:0);
            foreach(var renderer in brainRenderers)if(renderer)
            {renderer.GetPropertyBlock(properties);properties.SetColor("_EmissionColor",new Color(.42f,.18f,.8f)*energy);renderer.SetPropertyBlock(properties);}
        }
        void OnDisable()
        {
            blend=clock=0;if(softLight)softLight.intensity=0;if(!initialized)return;
            if(animatedBrain){animatedBrain.localPosition=basePosition;animatedBrain.localRotation=baseRotation;animatedBrain.localScale=baseScale;}
            for(int i=0;i<brainRenderers.Length;i++)if(brainRenderers[i])brainRenderers[i].SetPropertyBlock(originalProperties[i]);
        }
    }
}
