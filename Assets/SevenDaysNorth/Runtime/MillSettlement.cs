using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.TimberKit;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        Transform settlement;
        Material paintSign;
        readonly List<(Transform leaf,Vector3 shut,float travel,bool open)> gates=new();
        readonly List<(Vector3 p,string title,string detail)> exhibits=new();
        readonly List<(Renderer mesh,Vector3 center,float distance)> details=new();
        string prompt,reading;
        float readUntil;
        GameObject Anchor(string label,Vector3 p)
        {
            var go=new GameObject(label);
            go.transform.SetParent(settlement,false);
            go.transform.position=p;
            return go;
        }
        static BoxCollider Solid(GameObject go,Vector3 p,float w,float h,float d)
        {
            var c=go.AddComponent<BoxCollider>();
            c.center=p;c.size=P(w,h,d);return c;
        }
        GameObject Section(string label,TimberKit kit,Vector3 p,float range=0)
        {
            var go=Draw(label,kit.Finish(label),wood,false,settlement);
            go.transform.position=p;
            if(range>0)
            {
                var renderer=go.GetComponent<MeshRenderer>();
                details.Add((renderer,renderer.bounds.center,range));
            }
            return go;
        }
        void Letter(Vector3 p,string words,float yaw=0,float size=.25f)
        {
            var go=Anchor(words,p);
            go.transform.rotation=Quaternion.Euler(0,yaw,0);
            var text=go.AddComponent<TextMesh>();
            text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;
            text.fontSize=48;text.characterSize=size*.31f;
            text.color=ForestForms.Paint(0xefd9a8);text.text=words;
            var face=go.GetComponent<Renderer>();
            paintSign.mainTexture=text.font.material.mainTexture;
            face.sharedMaterial=paintSign;
            details.Add((face,p,42));
        }
        void Guide(float x,float z,string words,float yaw)
        {
            var p=SoilAt(x,z);
            var k=new TimberKit();
            k.Box(up*.8f,.15f,2,.16f,Dark);
            k.Box(up*1.58f,3.3f,.68f,.14f,Oak);
            k.Box(up*1.58f+back*.08f,3.15f,.56f,.03f,0x304b41);
            var go=Section("Wayfinding",k,p,72);
            go.transform.rotation=Quaternion.Euler(0,yaw,0);
            Letter(p+up*1.58f-go.transform.forward*.11f,words,yaw,.21f);
        }
        void BuildSettlement()
        {
            settlement=new GameObject("East bank works").transform;
            settlement.SetParent(generated.transform,false);
            gates.Clear();exhibits.Clear();details.Clear();prompt=reading=null;
            paintSign=Surface("MillLetter");
            Crossing(false);Crossing(true);
            for(int i=0;i<Halls.Length;i++)RaiseHall(Halls[i],i);
            Railway();Wharf();MillSounds();
            Guide(-106,-607,"FOREST  <     >  RIVER",36);
            Guide(32,-509,"LAUNCH  ^     >  MILL",13);
            Guide(216,-283,"LAUNCH  <     >  RAIL",166);
            Guide(317,-410,"MILL  <     >  OFFICE",12);
            Guide(327,-350,"BUNKS  >     ^  MESS",0);
            Guide(164,-509,"TRUSS  <     >  CAMP",48);
        }
        void UpdateDetails(Vector3 p)
        {
            float scale=environment==Foliage.Low?.72f:environment==Foliage.High?1.32f:1;
            foreach(var d in details)
            {
                float distance=d.distance*scale;
                bool visible=(d.center-p).sqrMagnitude<distance*distance;
                if(d.mesh.enabled!=visible)d.mesh.enabled=visible;
            }
        }
        void SettlementUpdate()
        {
            var p=Walker.transform.position;
            prompt=null;
            if(Time.time>readUntil)reading=null;
            bool use=!showMap && Cursor.lockState==CursorLockMode.Locked && Keyboard.current!=null && Keyboard.current.eKey.wasPressedThisFrame;
            Vector3 eye=lens.transform.position;
            bool Aim(Vector3 target)
            {
                var v=target-eye;
                return v.sqrMagnitude<8 && Dot(v.normalized,lens.transform.forward)>.91f;
            }
            for(int i=0;i<gates.Count;i++)
            {
                var g=gates[i];
                if(!showMap && Aim(g.leaf.position+up*1.36f))
                {
                    prompt=g.open?"E   Slide shut":"E   Slide open";
                    if(use && (Abs(p.z-g.shut.z)>.66f || !g.open))
                    {g.open=!g.open;gates[i]=g;use=false;}
                }
                if(!g.open && Abs(p.z-g.shut.z)<.6f && Abs(p.x-g.shut.x)<g.travel*.5f+.4f)
                {g.open=true;gates[i]=g;}
                var goal=g.shut+right*(g.open?g.travel:0);
                if(g.leaf.position!=goal)g.leaf.position=MoveTowards(g.leaf.position,goal,Time.deltaTime*2.1f);
            }
            foreach(var e in exhibits)
                if(Aim(e.p) && !Physics.Linecast(eye,e.p))
                {
                    prompt="E   "+e.title;
                    if(use){reading=e.detail;readUntil=Time.time+5;}
                    break;
                }
        }
        void MillPrompt()
        {
            string msg=reading??prompt;
            if(string.IsNullOrEmpty(msg))return;
            var r=new Rect(0,Screen.height*.74f,Screen.width,56);
            Box(r,new Color(.06f,.1f,.085f,.77f));
            Text(r,msg,15,Color.white,TextAnchor.MiddleCenter);
        }
        void MillSounds()
        {
            // Shared mono loops of filtered air and water. Sources attenuate through the yards.
            AudioClip Make(bool river)
            {
                const int rate=16000;
                var samples=new float[rate*11];
                var noise=new System.Random(river?616:419);
                float low=0,mid=0;
                for(int i=0;i<samples.Length;i++)
                {
                    float t=i/(float)rate,n=(float)noise.NextDouble()*2-1;
                    low+=(n-low)*.03f;mid+=(n-mid)*.28f;
                    float air=low*(.56f+.24f*Sin(1.2f*t)+.12f*Sin(3*t));
                    float creak=Sin(740*t+5*Sin(23*t))*Exp(-Pow((t-7.4f)*5,2))*.055f;
                    samples[i]=(river?mid*.28f+air:air+creak)*Clamp01(Min(t,11-t)*4);
                }
                var clip=AudioClip.Create(river?"River wash":"Air through eaves",samples.Length,1,rate,false);
                clip.SetData(samples,0);owned.Add(clip);return clip;
            }
            var wash=Make(true);var air=Make(false);
            void Source(Vector3 p,AudioClip clip,float range)
            {
                var s=Anchor(clip.name,p).AddComponent<AudioSource>();
                s.loop=true;s.spatialBlend=1;s.rolloffMode=AudioRolloffMode.Linear;
                s.minDistance=4;s.maxDistance=range;s.clip=clip;s.volume=.27f;s.pitch=.94f+Repeat(p.x*.13f,.13f);s.Play();
            }
            Source(P(106,19,-512),wash,61);Source(P(295,19,-280),wash,70);Source(P(246,19,-400),wash,27);
            Source(Halls[0].Door+forward*12+up*4,air,25);
            Source(Halls[1].Door+forward*6+up*2,air,15);
        }
    }
}
