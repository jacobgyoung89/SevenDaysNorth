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
        Transform core,flame,coals,smoke,sparks;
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
            ring.Drum(-.075f,.39f,.105f,0x352c29);
            var heart=new Craft();
            var rng=new System.Random(306);
            float R()=> (float)rng.NextDouble();
            for(int i=0;i<13;i++)
            {
                var v=Radial(i*2*PI/13);
                var baseRock=v*(.39f+R()*.034f)+up*.046f;
                ring.Oval(baseRock,new Vector3(.092f+.036f*R(),.087f+.063f*R(),.113f+.024f*R()),
                    i%3==0?0x817568:i%2==0?0x594d44:0x655e5a,7);
                var c=v*(.06f+.185f*R());
                embers.Oval(c+up*.021f,new Vector3(.061f,.035f,.046f),i%2==0?0xe7440e:0xff881f,6);
                ring.Oval(v*.26f+up*.041f,new Vector3(.059f,.015f,.044f),0xa9a096,6);
                if(i%3==1)
                {
                    var a=v*.294f+up*.075f; var b=-v*.092f+up*(.146f+.07f*R());
                    timber.Rod(a,b,.048f,0x38261d);
                    timber.Oval(a,new Vector3(.046f,.041f,.046f),0x96593a,8);
                    timber.Rod(Vector3.Lerp(a,b,.35f),b,.049f,0x251f1e);
                    timber.Rod(a+up*.044f,b+up*.044f,.005f,0xbe5118);
                }
                if(i<8)
                {
                    var p=v*.137f;
                    var m=p*.7f+up*(.085f+.06f*R());
                    var q=p*.64f+up*(.174f+R()*.084f)+right*.04f;
                    var tip=q+up*(.051f+.104f*R())+left*.048f;
                    Limb(tongues.f,p,m,.073f,.058f,Paint(0xff8017),7);
                    Limb(tongues.f,m,q,.058f,.025f,Paint(i%2==0?0xff5c12:0xff9b18),7);
                    Limb(tongues.f,q,tip,.026f,0,Paint(0xf65810),7);
                    Limb(heart.f,p*.98f,m+v*.066f,.077f,.046f,Paint(0xffd339),7);
                    Limb(heart.f,m+v*.066f,q+v*.05f,.046f,0,Paint(0xffae14),7);
                }
                flecks.f.Round(v*.162f+up*(.033f*i),.005f,.017f,Paint(0xffc242));
                if(i<8) mist.Oval(up*(.043f*i)+v*.022f,new Vector3(.025f,.061f,.017f),
                    i%2==0?0x98948a:0xaaa59c,6);
            }
            for(int i=0;i<3;i++)
            {
                var d=Radial(i*PI*2/3);
                ring.Rod(d*.185f+up*.024f,d*.185f+up*.319f,.009f,0x312b25);
                ring.Rod(d*.185f+up*.319f,d*.067f+up*.319f,.011f,0x514840);
            }
            var node=MakeSite(Site.Fire,ring,new Vector3(.89f,.44f,.89f)).transform;
            logs=Art("Split wood",timber,node);
            flame=Art("Flame",tongues,node).transform;
            core=Art("Golden heart",heart,node).transform;
            core.localPosition=up*.097f;
            coals=Art("Embers",embers,node).transform;
            smoke=Art("Wood smoke",mist,node).transform;
            sparks=Art("Sparks",flecks,node).transform;
            flame.localPosition=up*.124f;
            coals.localPosition=up*.05f;
            fireTrack=Noise("Cedar crackle",4,.08f,23);
            crackle=Loop(node,fireTrack);
        }

        void FireOptions()
        {
            if(!Camp.lit && Camp.burn>0) Offer(Job.Light,"Strike ferro rod");
            if(Camp.wood>0) Offer(Job.Feed,"Add firewood  ("+Camp.wood+")");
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
            core.gameObject.SetActive(height>0);
            core.localScale=new Vector3(1,height*strength*(.98f+.2f*Sin(t*10)),.92f);
            core.localRotation=Quaternion.Euler(0,-t*43,8*Sin(t*6));
            sparks.gameObject.SetActive(height>.55f && (owner.quality!=Trailhead.Detail.Low || Repeat(t,3.48f)<.58f));
            smoke.gameObject.SetActive(strength>.01f);
            flame.localScale=new Vector3(pulse,height*strength*pulse*(Cook.On(Site.Fire)?.48f:1),1);
            flame.localRotation=Quaternion.Euler(0,t*62,6*Sin(t*6));
            smoke.localPosition=up*(.39f+Repeat(t*.29f,.51f))+right*.053f*Sin(t*3);
            smoke.localScale=one*(.46f+.4f*Sin(t*3.57f));
            sparks.localPosition=up*(.21f+Repeat(t,.58f));
            Fade(crackle,owner.ambience*strength*(.26f+.58f*height));
            Shader.SetGlobalVector("_CampGlow",new Vector4(p.x,p.y+.29f,p.z,strength*pulse*(.36f+height)));
        }
    }
}
