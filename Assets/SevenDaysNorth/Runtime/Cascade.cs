using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public enum FallStyle { Amber, Narrow, Cascade, Terraces }
    public sealed class Cascade:MonoBehaviour
    {
        public FallStyle style;
        [Min(1)] public float width=12,height=3.6f;
        [Min(.2f)] public float speed=1.4f;
        public Color tint=new(.75f,.42f,.16f);
        [Range(0,2)] public float flare=.4f;
        public bool impassable=true;
        public float hazard=2.1f,range=48;
        public AudioClip roar;
        [Range(0,1)] public float volume=.34f;
        [Range(0,2)] public float spray=1;
        public bool gizmos;
        Material curtain,fog;
        Mesh sheet;
        ParticleSystem mist;
        AudioSource sound;

        public bool Blocks(Vector3 p)
        {
            var q=transform.InverseTransformPoint(p);
            return impassable && Abs(q.z)<hazard && Abs(q.x)<width*.5f+1;
        }
        void OnDrawGizmosSelected()
        {
            if(!gizmos)return;
            Gizmos.color=Color.red;
            Gizmos.DrawWireCube(transform.position+down*(height*.5f),new Vector3(width+2,height,hazard*2));
        }
        void Start()=>Build();
        internal void Build()
        {
            if(sheet)return;
            var shape=new Facets();
            var uv=new System.Collections.Generic.List<Vector2>();
            float depth=style==FallStyle.Terraces?2.7f:style==FallStyle.Cascade?1.9f:.82f;
            Vector3 Point(float x,float u)
            {
                float level=style==FallStyle.Terraces?u-.047f*Sin(u*6*PI):u;
                float w=style==FallStyle.Narrow?.6f:1;
                return new Vector3(x*(w+u*flare*.14f),-height*level,
                    depth*Sqrt(u)+.105f*Sin(x*3.4f)*u+.045f*Cos(x*7));
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c,float foam)
            {
                shape.Triangle(a,b,c,new Color(foam,0,1,1));
                uv.Add(new(a.x,-a.y));uv.Add(new(b.x,-b.y));uv.Add(new(c.x,-c.y));
            }
            int slices=Clamp(CeilToInt(width*5),8,120);
            for(int j=0;j<24;j++)
            for(int i=0;i<slices;i++)
            {
                float x=width*(i/(float)slices-.5f),y=x+width/slices,u=j/24f,v=(j+1)/24f;
                float foam=Max(SmoothStep(0,1,(u-.72f)*4),.13f+.13f*Sin(x*6));
                var a=Point(x,u);var b=Point(y,u);var c=Point(x,v);var d=Point(y,v);
                Tri(a,b,c,foam);Tri(c,b,d,foam);
            }
            sheet=shape.Finish("Falling water");sheet.SetUVs(0,uv);
            gameObject.AddComponent<MeshFilter>().sharedMesh=sheet;
            curtain=new Material(Resources.Load<Shader>("NorthRiver"));
            curtain.SetFloat("_Fall",1);curtain.SetFloat("_Speed",speed);
            curtain.SetColor("_Tint",tint);
            gameObject.AddComponent<MeshRenderer>().sharedMaterial=curtain;
            if(impassable)
            {
                var wall=gameObject.AddComponent<BoxCollider>();
                wall.size=new Vector3(width+.1f,height+1,hazard*2);
                wall.center=down*height*.5f;
            }
            if(roar)
            {
                sound=gameObject.AddComponent<AudioSource>();
                sound.clip=roar;sound.loop=true;sound.spatialBlend=1;sound.minDistance=5;
                sound.rolloffMode=AudioRolloffMode.Linear;sound.maxDistance=range;
                sound.volume=volume;sound.pitch=.71f;sound.Play();
            }
            var pool=new GameObject("Pool spray");
            pool.transform.SetParent(transform,false);
            pool.transform.localPosition=new Vector3(0,-height+.06f,depth);
            mist=pool.AddComponent<ParticleSystem>();
            mist.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=mist.main;main.maxParticles=96;main.startSpeed=0;
            main.startLifetime=new ParticleSystem.MinMaxCurve(.45f,1.38f);
            main.startSize=new ParticleSystem.MinMaxCurve(.045f,.42f);
            main.startColor=new Color(.88f,.96f,.92f,.38f);
            var shapeModule=mist.shape;shapeModule.shapeType=ParticleSystemShapeType.Box;
            shapeModule.scale=new Vector3(width,.18f,1.2f);
            var drift=mist.velocityOverLifetime;drift.enabled=true;
            drift.x=new ParticleSystem.MinMaxCurve(-.35f,.35f);
            drift.y=new ParticleSystem.MinMaxCurve(.4f,2.2f);
            drift.z=new ParticleSystem.MinMaxCurve(.16f,.95f);
            main.gravityModifier=.18f;
            var emission=mist.emission;emission.rateOverTime=48*spray;
            fog=new Material(Resources.Load<Shader>("RiverMist"));
            mist.GetComponent<ParticleSystemRenderer>().sharedMaterial=fog;
            mist.Play();
        }
        void Update()
        {
            if(!mist || !Camera.main)return;
            bool near=(Camera.main.transform.position-transform.position).sqrMagnitude<range*range;
            if(near && !mist.isPlaying)mist.Play();
            if(!near && mist.isPlaying)mist.Stop();
        }
        void OnDestroy()
        {
            if(fog)Destroy(fog);
            if(sheet)Destroy(sheet);
            if(curtain)Destroy(curtain);
        }
    }
}
