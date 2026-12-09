using System;
using UnityEngine;

namespace NeuroForge.Laboratory
{
    [CreateAssetMenu(menuName="NeuroForge/Welcome dialogue timeline")]
    public class WelcomeTimeline : ScriptableObject
    {
        [Serializable] public class Subtitle { public float start,end; [TextArea] public string text; }
        public AudioClip voice;
        public Subtitle[] subtitles;
        public float greeting,discovery,callToAction;
        public float[] workflow=new float[6];
    }
}
