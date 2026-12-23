using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    public enum WaterKind { Calm, Gentle, Fast, Rapids, Turbulent, Eddy, Shallow, Falls }

    [Serializable] public struct RiverStation
    {
        public WaterKind kind;
        public float z,offset,elevation;
        [Range(6,20)] public float width;
        [Range(.2f,4)] public float depth;
        [Range(-3,5)] public float speed;
        [Range(-75,75)] public float bearing;
        [Range(0,1)] public float turbulence,wave,foam,volume;

        public RiverStation(float along,float bend,WaterKind type,float flow,float energy,float height=0,float span=12)
        {
            z=along;offset=bend;kind=type;speed=flow;wave=foam=energy;
            volume=.13f+.72f*energy;turbulence=energy*.65f;
            width=span;depth=1.85f;elevation=height;bearing=0;
        }
    }

    [Serializable] public class RiverProfile
    {
        public float originX=120;
        public float lip=12,drop=3.6f,takeOut=5,putIn=22;
        public float launch=-32,checkpoint=-21,finish=34;
        public bool gizmos=true,debug;
        [Range(0,1)] public float cameraMotion=.4f;
        public bool reduceMotion;
        [Range(0,1.5f)] public float effects=1;
        public AudioClip current,rapids,waterfall,impact;
        public RiverStation[] path={
            new(-39,0,WaterKind.Calm,0,.02f),new(-30,0,WaterKind.Calm,.08f,.04f),
            new(-24,1,WaterKind.Gentle,.84f,.16f),new(-19,1.4f,WaterKind.Fast,1.8f,.38f),
            new(-14,.4f,WaterKind.Rapids,3.1f,.96f,-.22f,10),
            new(-8,-1,WaterKind.Turbulent,2.6f,.87f,-.55f,10),
            new(-3,-.6f,WaterKind.Rapids,2.2f,.72f,-.75f),
            new(2,0,WaterKind.Eddy,-.17f,.14f,-.8f),
            new(6,0,WaterKind.Shallow,.05f,.05f,-.8f),
            new(12,0,WaterKind.Falls,1.5f,.64f,-.8f),
            new(16,0,WaterKind.Turbulent,.64f,.6f,-.8f),
            new(22,0,WaterKind.Calm,.15f,.08f,-.8f),
            new(29,1,WaterKind.Gentle,1,.25f,-.8f),
            new(34,0,WaterKind.Calm,.07f,.05f,-.8f),new(41,0,WaterKind.Calm,0,.02f,-.8f)
        };
        public bool Valid()
        {
            if(path==null || path.Length<2 || path[0].z>launch-2 || path[^1].z<finish+2 ||
                drop<.4f || drop>6 || takeOut>lip-5 || putIn<lip+6 || originX<100)return false;
            for(int i=0;i<path.Length;i++)
                if(path[i].width<6 || i>0 && path[i].z<=path[i-1].z)return false;
            return true;
        }
        // Cubic Hermite lateral curve, with a monotone downstream coordinate.
        public RiverStation At(float z)
        {
            int i=0;
            while(i<path.Length-2 && z>path[i+1].z)i++;
            var a=path[i];var b=path[i+1];
            var prev=path[Max(0,i-1)];var next=path[Min(path.Length-1,i+2)];
            float t=InverseLerp(a.z,b.z,z),u=SmoothStep(0,1,t),dz=b.z-a.z;
            float m=(b.offset-prev.offset)*dz/(b.z-prev.z);
            float n=(next.offset-a.offset)*dz/(next.z-a.z);
            float curve=Lerp(a.offset,b.offset,u)+t*(1-t)*((1-t)*m-t*n);
            float slope=(6*t*(1-t)*(b.offset-a.offset)+(1-4*t+3*t*t)*m+(3*t*t-2*t)*n)/dz;
            return new RiverStation(z,originX+curve,u<.5f?a.kind:b.kind,Lerp(a.speed,b.speed,u),Lerp(a.wave,b.wave,u),
                Lerp(a.elevation,b.elevation,u)-(z>=lip?drop:0),Lerp(a.width,b.width,u)){
                depth=Lerp(a.depth,b.depth,u),volume=Lerp(a.volume,b.volume,u),foam=Lerp(a.foam,b.foam,u),
                bearing=Atan(slope)*Rad2Deg+Lerp(a.bearing,b.bearing,u),turbulence=Lerp(a.turbulence,b.turbulence,u)};
        }
        public Vector3 Point(float z,float across=0)
        {
            var s=At(z);
            return new Vector3(s.offset+across,s.elevation,z);
        }
        public Vector3 Moor(float z)=>Point(z,1.43f-At(z).width*.5f);
        public Vector3 Bank(float z)=>Point(z,-At(z).width*.5f-.07f);
        public float Height(float x,float z)
        {
            var s=At(z);
            float land=Abs(x-s.offset)-s.width*.5f;
            float smoothBank=s.elevation+(z>=lip?drop:0)-drop*SmoothStep(0,1,InverseLerp(takeOut+1,putIn-1,z));
            float shore=Lerp(s.elevation,smoothBank,SmoothStep(0,1,land*.7f));
            return shore+(land<0?-Min(s.depth,-land*.34f):Min(.36f,land*.25f)+Max(0,land-4)*.53f);
        }
        public Vector3 Flow(Vector3 p,float time)
        {
            var s=At(p.z);
            float bank=Clamp01((s.width*.5f-Abs(p.x-s.offset))*.65f);
            float eddy=Sin(time*2.2f+p.z*1.7f)+.5f*Sin(time*3.9f-p.x);
            return Quaternion.Euler(0,s.bearing,0)*new Vector3(eddy*s.turbulence,0,s.speed)*bank;
        }
        public float Wave(Vector3 p,float time)
        {
            var s=At(p.z);
            return s.wave*(.068f*Sin(p.z*3.4f-time*4.6f+p.x*1.3f)+.026f*Sin(p.x*5-time*3));
        }
        public void Draw()
        {
            if(!gizmos || !Valid())return;
            for(int i=0;i<path.Length-1;i++)
            {
                float z=path[i].z;
                var s=At(z);
                Gizmos.color=Color.cyan;
                Gizmos.DrawLine(Point(z),Point(z)+Flow(Point(z),0));
                Gizmos.DrawLine(Point(z),Point(z)+Vector3.down*s.depth);
                for(int side=-1;side<=1;side+=2)
                    Gizmos.DrawLine(Point(z,side*s.width*.5f),Point(path[i+1].z,side*path[i+1].width*.5f));
            }
            Gizmos.color=Color.yellow;
            Gizmos.DrawLine(Bank(takeOut),Bank(putIn));
        }
    }
}
