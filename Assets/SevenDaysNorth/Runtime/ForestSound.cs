using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ForestSound : MonoBehaviour
    {
        enum Voice { Wind, Leaves, Lake, Thrush, Loon, Soil, Duff, Gravel, Wade, Splash, Cricket }
        [Range(0,1)] public float volume=.65f;
        const int Rate=22050;
        readonly System.Random random=new System.Random(372);
        readonly Dictionary<Voice,AudioClip> clips=new Dictionary<Voice,AudioClip>();
        AudioSource wind,leaves,lake,steps,calls;
        CharacterController body;
        Vector3 last;
        public float night;
        float travel,nextBird=4,nextLoon=25;
        Hiker player;
        Wading water;
        bool wasWet;
        int recoveries;
        float Rand() => (float)random.NextDouble();

        AudioSource Channel(Voice voice,bool loop)
        {
            var s=gameObject.AddComponent<AudioSource>();
            s.playOnAwake=false;
            s.loop=loop;
            s.volume=0;
            if(loop){s.clip=clips[voice];s.Play();}
            return s;
        }

        internal AudioClip Lapping=>clips.TryGetValue(Voice.Lake,out var wave)?wave:null;
        internal AudioClip Spray=>clips.TryGetValue(Voice.Splash,out var c)?c:null;
        internal AudioClip Footfall(bool wet)=>clips.TryGetValue(wet?Voice.Wade:Voice.Duff,out var c)?c:null;
        void Start()
        {
            last=transform.position;
            body=GetComponent<CharacterController>();
            player=GetComponent<Hiker>();
            foreach(Voice v in System.Enum.GetValues(typeof(Voice))) clips[v]=Synthesize(v);
            wind=Channel(Voice.Wind,true);
            leaves=Channel(Voice.Leaves,true);
            lake=Channel(Voice.Lake,true);
            calls=Channel(Voice.Thrush,false);
            steps=Channel(Voice.Soil,false);
        }

        AudioClip Synthesize(Voice v)
        {
            bool loop=(int)v<3;
            float duration=loop?7:v==Voice.Thrush?1.28f:v==Voice.Loon?2.8f:v==Voice.Splash?.53f:.34f;
            var data=new float[(int)(duration*Rate)];
            float low=0,mid=0,lastNoise=0,phase=0;
            for(int i=0;i<data.Length;i++)
            {
                float t=i/(float)Rate,n=Rand()*2-1;
                low+=.032f*(n-low);
                mid+=.26f*(n-mid);
                float high=n-lastNoise;
                lastNoise=n;
                float x;
                switch(v)
                {
                    case Voice.Wind: x=low*1.32f; break;
                    case Voice.Leaves: x=(mid-low)*(.36f+.18f*Sin(13*t)+.13f*Sin(19*t));break;
                    case Voice.Lake: x=(mid*.44f+low)*(.6f+.27f*Sin(5*t)+.13f*Sin(9*t));break;
                    case Voice.Cricket:
                        x=.12f*Sin(2*PI*3020*t)*Pow(Max(0,Sin(t*91)),3)*Sin(PI*t/duration);
                        break;
                    case Voice.Thrush:
                        float beat=Repeat(t,.32f);
                        phase+=2*PI*(1510+260*Sin(beat*19)+210*Floor(t/.32f))/Rate;
                        x=Sin(phase)*Pow(Max(0,Sin(beat*16)),2)*.27f;
                        break;
                    case Voice.Loon:
                        phase+=2*PI*(476+205*SmoothStep(0,1,(t-.42f)*3)+6*Sin(t*13))/Rate;
                        x=(Sin(phase)+.11f*Sin(2*phase))*.24f*Sin(PI*t/duration);
                        break;
                    case Voice.Splash:
                        // A low impact, a brief spray, then a softer returning wash.
                        float spray=Exp(-17*t)*Sin(45*t);
                        float wash=Exp(-7*t)*Sin(14*t);
                        x=low*1.7f*Exp(-10*t)+high*.19f*spray+mid*1.34f*wash;
                        break;
                    default:
                        float grit=v==Voice.Duff?.24f:v==Voice.Gravel?.32f:.075f;
                        float crunch=v==Voice.Gravel?high:mid;
                        x=.54f*Sin(2*PI*(112*t-123*t*t))*Exp(-29*t)+
                            (low+grit*crunch*(1+.68f*Sin(161*t)))*Exp(-13*t);
                        if(v==Voice.Wade) x+=mid*.75f*Sin(11*t)*Exp(-5*t);
                        break;
                }
                float fade=Min(1,Min(t,duration-t)*(loop?9:130));
                data[i]=Clamp(x*fade,-.94f,.94f);
            }
            var clip=AudioClip.Create(v.ToString(),data.Length,1,Rate,false);
            clip.SetData(data,0);
            return clip;
        }

        void Update()
        {
            Vector3 p=transform.position;
            float shore=Northwoods.Shore(p.x,p.z),t=Time.timeSinceLevelLoad;
            wind.volume=volume*(.29f+.086f*Sin(t*.54f));
            leaves.volume=(1-.65f*night)*volume*(.12f+.091f*Sin(t*1.23f));
            lake.volume=volume*.42f*Clamp01(1-Max(0,shore)/13);
            lake.panStereo=.64f*Vector3.Dot(transform.right,(new Vector3(20,p.y,6)-p).normalized);
            if(t>nextLoon || (t>nextBird && !calls.isPlaying))
            {
                bool loon=t>nextLoon;
                if(loon) nextLoon=t+48+Rand()*54;
                else nextBird=t+7+Rand()*16;
                calls.panStereo=Rand()*1.6f-.8f;
                calls.pitch=.88f+Rand()*.22f;
                bool evening=night>.5f;
                calls.volume=volume*(loon?.19f+.09f*night:evening?.21f*night:.23f*(1-night));
                calls.PlayOneShot(clips[loon?Voice.Loon:evening?Voice.Cricket:Voice.Thrush]);
            }
            water=player?.Water;
            if(!body.enabled){last=p;travel=0;return;}
            bool wet=water!=null && water.Wet;
            if(water!=null && recoveries!=water.Recoveries)
            {
                recoveries=water.Recoveries;
                wasWet=false;
                travel=0;
                last=p;
            }
            if(wet!=wasWet)
            {
                steps.pitch=wet?.93f:1.13f;
                steps.volume=volume*(wet?.69f:.43f);
                steps.PlayOneShot(clips[Voice.Splash]);
                wasWet=wet;
                travel=0;
                last=p;
            }
            if(body.isGrounded) travel+=Vector3.ProjectOnPlane(p-last,Vector3.up).magnitude;
            last=p;
            if(travel<(body.height<1.5f?.63f:wet?.73f:body.velocity.magnitude>4?1.35f:.96f)) return;
            travel=0;
            Voice surface=wet?Voice.Wade:shore<.91f?Voice.Gravel:
                Abs(p.x-Northwoods.Trail(p.z))<Northwoods.Width(p.z)?Voice.Soil:Voice.Duff;
            steps.pitch=.86f+Rand()*.26f;
            steps.volume=volume*(body.height<1.5f?.22f:.48f);
            if(wet)
            {
                float depth=Clamp01(water.Depth/water.Limit);
                steps.pitch*=Lerp(1.1f,.77f,depth);
                steps.volume*=1+.35f*depth;
                steps.PlayOneShot(clips[Voice.Splash],.25f+.59f*depth);
            }
            steps.PlayOneShot(clips[surface]);
        }

        void OnDestroy()
        {
            foreach(var clip in clips.Values) if(clip) Destroy(clip);
        }
    }
}
