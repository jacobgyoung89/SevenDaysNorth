using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    // A fixed pool of short broken rings and spray. No emitters per stroke.
    internal sealed class Wake
    {
        readonly Transform[] parts=new Transform[16];
        readonly float[] life=new float[16];
        readonly Vector3[] origins=new Vector3[16];
        readonly AudioSource blade,flow,hull;
        readonly ForestSound sounds;
        readonly Paddling cfg;
        readonly Trailhead owner;
        int ring,drop;
        float next;
        public Wake(Trailhead root,Transform boat,Paddling settings,ForestSound forest)
        {
            owner=root;cfg=settings;sounds=forest;
            AudioSource Source(AudioClip clip)
            {
                var a=boat.gameObject.AddComponent<AudioSource>();
                a.playOnAwake=false;a.volume=0;
                if(clip){a.clip=clip;a.loop=true;a.Play();}
                return a;
            }
            blade=Source(null);flow=Source(cfg.flow);hull=Source(cfg.hull);
            var trace=new Craft();
            for(int j=0;j<19;j++)if(j%5!=0)
                trace.Rod(ForestForms.Radial(j*.33f),ForestForms.Radial((j+1)*.33f),.018f,0x98c2b6);
            var bead=new Craft();
            bead.Oval(zero,new Vector3(.011f,.019f,.012f),0xcfe3d6,5);
            for(int i=0;i<parts.Length;i++)
            {
                parts[i]=root.Draw("Lake spray",i<8?trace.f:bead.f,false).transform;
                parts[i].gameObject.SetActive(false);
            }
        }
        public void Clear()
        {
            for(int i=0;i<parts.Length;i++){life[i]=0;parts[i].gameObject.SetActive(false);}
            flow.volume=hull.volume=0;
        }
        void Emit(Vector3 p,bool spray)
        {
            if(cfg.effects<=0)return;
            int i=spray?8+drop++%8:ring++%8;
            origins[i]=p;
            life[i]=1;
            parts[i].position=p;
            parts[i].gameObject.SetActive(true);
        }
        public void Dip(Vector3 p,bool hard)
        {
            Emit(p,false);
            for(int i=0;i<4;i++)Emit(p+ForestForms.Radial(i*1.6f)*.06f,true);
            var clip=cfg.stroke?cfg.stroke:sounds.Spray;
            blade.pitch=.86f+.12f*Sin(Time.time*4.7f);
            blade.volume=cfg.volume*owner.ambience;
            if(clip)blade.PlayOneShot(clip,hard?.79f:.58f);
        }
        public void Drip(Vector3 p)
        {
            Emit(p,true);
            if(cfg.drip)blade.PlayOneShot(cfg.drip,.26f);
        }
        public void Tick(BoatState b,float dt,Transform boat)
        {
            float speed=b.velocity.magnitude;
            if(!flow.clip && sounds.Lapping)
            {
                flow.clip=sounds.Lapping;flow.loop=true;flow.pitch=1.34f;flow.Play();
            }
            hull.volume=cfg.volume*owner.ambience*(b.aboard?.18f:0);
            flow.volume=cfg.volume*owner.ambience*.38f*Clamp01(speed/3);
            if(speed>.35f && Time.time>next)
            {
                next=Time.time+.21f;
                for(int i=-1;i<=1;i+=2)Emit(b.point-boat.forward*1.32f+boat.right*(i*.37f),false);
            }
            for(int i=0;i<parts.Length;i++)
            {
                if(life[i]<=0)continue;
                var part=parts[i];
                life[i]-=dt*(i<8?1.35f:3.7f);
                if(life[i]<=0){part.gameObject.SetActive(false);continue;}
                float t=1-life[i];
                part.position=origins[i]+(i<8?up*.009f:up*(.14f*Sin(PI*t))+ForestForms.Radial(i*2)*t*.15f);
                part.localScale=one*cfg.effects*(i<8?.12f+.54f*t:1);
            }
        }
    }
}
