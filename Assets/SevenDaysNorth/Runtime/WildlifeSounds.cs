using UnityEngine;
using static SevenDaysNorth.BehaviourMode;
namespace SevenDaysNorth
{
    [System.Serializable] public class WildlifeSounds
    {
        public AudioClip call,walk,run,splash,feed,alert,startle;
        [Range(0,1)] public float volume=.7f;
    }
    public sealed partial class Backpack
    {
        void VoiceAt(Resident a,AudioClip clip,float volume)
        {
            if(!clip || a.source && a.source.isPlaying) return;
            if(!a.source)
            {
                a.source=a.rig.root.gameObject.AddComponent<AudioSource>();
                a.source.spatialBlend=1;a.source.minDistance=5;a.source.maxDistance=55;a.source.dopplerLevel=0;
            }
            a.source.volume=owner.ambience*a.rig.spec.sounds.volume;
            a.source.pitch=Random.Range(.91f,1.08f);
            a.source.PlayOneShot(clip,volume);
        }
        void AnimalSound(Resident a,float now,float d)
        {
            var s=a.rig.spec;var audio=s.sounds;var mode=a.rig.mode;
            var previous=a.lastSoundMode;
            a.lastSoundMode=mode;
            if(d>42) return;
            if(previous!=mode && (mode==Diving || previous==Diving))
                VoiceAt(a,audio.splash?audio.splash:soundscape?soundscape.Spray:null,.52f);
            if(a.rig.dive>0) return;
            if(mode!=previous && (mode==Alert || mode==Fleeing || mode==Retreating))
                VoiceAt(a,mode==Alert?audio.alert:audio.startle,.86f);
            if(now>=a.nextCall)
            {
                bool twilight=State.Clock>=300 && State.Clock<480 || State.Clock>=1080 && State.Clock<1260;
                a.nextCall=now+Random.Range(.78f,1.62f)*s.callSeconds*(s.aquatic && twilight?.53f:1);
                var call=audio.call;
                if(!call && (s.kind==WildKind.Loon || s.kind==WildKind.Squirrel)) call=Call((int)s.kind);
                VoiceAt(a,call,1);
            }
            if(d>18 || now<a.soundAt) return;
            if(a.speed>.1f)
            {
                bool fast=a.speed>s.speed*1.25f;
                bool wet=s.aquatic || lake.DepthAt(a.rig.root.position)>.03f;
                var step=wet?audio.splash:fast?audio.run:audio.walk;
                if(!step && soundscape) step=soundscape.Footfall(wet);
                VoiceAt(a,step,s.kind==WildKind.Squirrel?.095f:fast?.48f:.27f);
                a.soundAt=now+Random.Range(.85f,1.25f)*(s.aquatic?3.8f:fast?.32f:.63f);
            }
            else if(mode==Foraging || mode==Drinking)
            {
                VoiceAt(a,mode==Drinking?audio.splash:audio.feed,.45f);
                a.soundAt=now+Random.Range(2.2f,5.3f);
            }
        }
    }
}
