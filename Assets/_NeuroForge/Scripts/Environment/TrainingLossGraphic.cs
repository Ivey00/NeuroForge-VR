using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NeuroForge.Laboratory
{
    // A screen graphic, so Canvas sizing and draw order apply to the loss curve
    // just as they do to its labels and progress bar. No world-space ribbons.
    public sealed class TrainingLossGraphic : MaskableGraphic
    {
        readonly List<Vector2> points=new List<Vector2>();
        public float strokePixels=2.5f;
        public int PointCount=>points.Count;
        public void Clear(){points.Clear();SetVerticesDirty();}
        public void SetMeasurements(IList<Vector2> values,Vector2 size,int maximumIterations)
        {
            points.Clear();float maximum=.000001f;foreach(var p in values)maximum=Mathf.Max(maximum,p.y);
            foreach(var p in values)points.Add(new Vector2(p.x/maximumIterations*size.x,p.y/maximum*size.y));
            SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();var quad=new UIVertex[4];var corners=new Vector2[4];
            for(int i=1;i<points.Count;i++)
            {
                var a=points[i-1];var b=points[i];var delta=b-a;if(delta.sqrMagnitude<.000001f)continue;
                var offset=new Vector2(-delta.y,delta.x).normalized*(strokePixels*.5f);
                corners[0]=a-offset;corners[1]=a+offset;corners[2]=b+offset;corners[3]=b-offset;
                for(int j=0;j<4;j++){quad[j]=UIVertex.simpleVert;quad[j].position=corners[j];quad[j].color=color;}
                mesh.AddUIVertexQuad(quad);
            }
        }
    }
}
