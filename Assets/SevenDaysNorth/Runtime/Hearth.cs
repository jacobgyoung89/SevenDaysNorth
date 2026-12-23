using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        readonly CampPoint[] sticks=new CampPoint[30];
        GameObject logs;
        Transform flame,coals,smoke,sparks;
        AudioSource crackle;
        AudioClip fireTrack;
        AudioClip Noise(string label,float seconds,float filter,float pops,float tone=0)
        {
            var rng=new System.Random(708);
            int rate=22050;
            var data=new float[(int)(rate*seconds)];
            float v=0,pop=0,phase=0;
            for(int i=0;i<data.Length;i++)
            {
                float t=(float)i/rate;
                float n=2*(float)rng.NextDouble()-1;
                v+=filter*(n-v);
                if(rng.NextDouble()<pops/rate) pop=.74f;
                pop*=.955f;
                phase+=tone*2*PI/rate;
                data[i]=(v*.68f+pop*n+.38f*Sin(phase)*Exp(-10*t))*Clamp01(Min(t,seconds-t)*32);
            }
            var clip=AudioClip.Create(label,data.Length,1,rate,false);
            clip.SetData(data,0);
            return clip;
        }
        AudioSource Loop(Transform parent,AudioClip clip)
        {
            var s=parent.gameObject.AddComponent<AudioSource>();
            s.playOnAwake=false; s.loop=true; s.clip=clip;
            s.spatialBlend=1; s.minDistance=1.1f; s.maxDistance=12; s.volume=0;
            return s;
        }
        static void Fade(AudioSource s,float volume)
        {
            if(!s.gameObject.activeInHierarchy) return;
            s.volume=MoveTowards(s.volume,volume,Time.deltaTime*2);
            if(s.volume>0 && !s.isPlaying) s.Play();
            if(s.volume<=0 && s.isPlaying) s.Stop();
        }
        void Windfall()
        {
            for(int i=0;i<sticks.Length;i++)
            {
                float z=-34+i*2.55f;
                float x=Northwoods.Trail(z)+(i%2==0?1:-1)*(1.04f+.28f*(i%4));
                if(i>=24) { z=-6+(i-24)*4; x=6; }
                for(int j=0;j<12;j++)
                {
                    var p=Northwoods.Ground(x-j*.55f,z);
                    if(Northwoods.Shore(p.x,p.z)<.8f ||
                       !lake.bed.Raycast(new Ray(p+up*6,down),out var hit,14) ||
                       Physics.CheckSphere(hit.point+up*.32f,.24f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) continue;
                    var art=new Craft();
                    art.Rod(new Vector3(-.29f,.045f,0),new Vector3(.28f,.073f,0),.039f,0x744428);
                    art.Rod(new Vector3(.02f,.062f,0),new Vector3(.24f,.14f,.11f),.021f,0x9c704a);
                    art.Rod(new Vector3(-.2f,.05f,-.08f),new Vector3(.23f,.05f,-.06f),.028f,0xac8963);
                    art.Rod(new Vector3(.27f,.073f,0),new Vector3(.286f,.074f,0),.041f,0xd7b072);
                    var node=MakeSite(Site.Branch,art,new Vector3(.57f,.17f,.23f),i);
                    node.transform.SetPositionAndRotation(hit.point,Quaternion.Euler(0,i*137,0));
                    sticks[i]=node;
                    break;
                }
            }
        }

        void BuildHearth()
        {
            Windfall();
            var ring=new Craft();
            var timber=new Craft();
            var embers=new Craft();
            var tongues=new Craft();
            var mist=new Craft();
            var flecks=new Craft();
            ring.Drum(0,.4f,.035f,0x30261e);
            for(int i=0;i<12;i++)
            {
                var r=Radial(i*PI/6);
                ring.f.Round(r*.402f-up*.09f,.124f,.21f+i%3*.02f,
                    Paint(i%2==0?0x72675e:0x585150),.082f,6);
                embers.f.Round(r*.117f,.078f,.082f,Paint(0xf25a16),.042f);
                if(i%3==0) timber.Rod(-r*.27f+up*(.08f+i*.012f),r*.25f+up*.12f,.049f,0x5c3924);
                tongues.f.Round(r*.092f,.071f,.19f+i%5*.055f,Paint(i%2==0?0xffab24:0xff6324),0,5);
                flecks.f.Round(r*.13f+up*(.043f*i),.007f,.023f,Paint(0xffc242));
                if(i<5) mist.f.Round(r*.035f+up*.08f*i,.023f,.08f,Paint(0x918779),.012f,5);
            }
            var node=MakeSite(Site.Fire,ring,new Vector3(.89f,.44f,.89f)).transform;
            logs=Art("Split wood",timber,node);
            flame=Art("Flame",tongues,node).transform;
            coals=Art("Embers",embers,node).transform;
            smoke=Art("Wood smoke",mist,node).transform;
            sparks=Art("Sparks",flecks,node).transform;
            flame.localPosition=up*.124f;
            coals.localPosition=up*.05f;
            fireTrack=Noise("Cedar crackle",4,.067f,17);
            crackle=Loop(node,fireTrack);
        }

        void FireOptions()
        {
            if(!Camp.lit && Camp.burn>0) Offer(Job.Light,"Strike ferro rod");
            if(Camp.wood>0) Offer(Job.Feed,"Add wood  ("+Camp.wood+")");
            else if(!Camp.lit && Camp.burn==0) Offer(Job.Status,"Gather fallen wood first");
            CookOptions(Site.Fire);
        }
        public void UpdateHearth(float minutes)
        {
            if(!Camp.Out(Site.Fire))
            {
                Shader.SetGlobalVector("_CampGlow",Vector4.zero);
                return;
            }
            var p=Camp.At(Site.Fire);
            if(Camp.lit && (transform.position-p).sqrMagnitude>144)
            {
                Camp.lit=false;
                Say("Leaving camp. Fire extinguished.");
            }
            if(Camp.lit)
            {
                Camp.burn=Max(0,Camp.burn-minutes);
                if(Camp.burn<=0) Camp.lit=false;
            }
            float t=Time.time;
            float height=Camp.lit?Clamp01(Camp.burn/5):0;
            Camp.glow=MoveTowards(Camp.glow,Camp.lit?1:0,Time.deltaTime*1.55f);
            float strength=Camp.glow;
            float pulse=.92f+.08f*Sin(t*17)+.055f*Sin(t*9);
            logs.SetActive(Camp.burn>0);
            flame.gameObject.SetActive(height>0);
            coals.gameObject.SetActive(strength>0);
            sparks.gameObject.SetActive(height>.55f && owner.quality!=Trailhead.Detail.Low);
            smoke.gameObject.SetActive(strength>.01f);
            flame.localScale=new Vector3(pulse,height*strength*pulse,1);
            flame.localRotation=Quaternion.Euler(0,t*62,6*Sin(t*6));
            smoke.localPosition=up*(.39f+Repeat(t*.29f,.51f))+right*.053f*Sin(t*3);
            smoke.localScale=one*(.46f+.4f*Sin(t*3.57f));
            sparks.localPosition=up*(.21f+Repeat(t,.58f));
            Fade(crackle,owner.ambience*strength*(.26f+.58f*height));
            Shader.SetGlobalVector("_CampGlow",new Vector4(p.x,p.y+.29f,p.z,strength*pulse*(.36f+height)));
        }
    }
}
