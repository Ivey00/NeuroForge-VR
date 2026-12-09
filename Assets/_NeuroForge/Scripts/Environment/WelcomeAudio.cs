using UnityEngine;

namespace NeuroForge.Laboratory
{
    public class WelcomeAudio : MonoBehaviour
    {
        public AudioSource voice,effects,ambientSource;
        public AudioClip activation,hologram,button,completion,unlock,ambient;
        [Range(0,1)] public float ambientVolume=.12f;
        void Start()
        {
            if(ambientSource && ambient){ambientSource.clip=ambient;ambientSource.loop=true;ambientSource.Play();}
        }
        void Update()
        {
            if(ambientSource)ambientSource.volume=Mathf.MoveTowards(ambientSource.volume,
                ambientVolume*(voice && voice.isPlaying?.2f:1),Time.unscaledDeltaTime);
        }
        public void Play(AudioClip clip){if(effects && clip)effects.PlayOneShot(clip,.5f);}
    }
}
