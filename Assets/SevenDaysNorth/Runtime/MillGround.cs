using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        // Origins at the centre of each south-facing threshold. Keep a four metre apron.
        readonly struct Hall
        {
            public readonly string name;
            public readonly float x,z,w,d,h,y;
            public Hall(string label,float x,float z,float width,float length,float height,float elevation)
            {name=label;this.x=x;this.z=z;w=width;d=length;h=height;y=elevation;}
            public Vector3 Door=>new(x,y+.48f,z);
            public float Margin(float px,float pz)=>Max(Abs(px-x)-w*.5f,Abs(pz-z-d*.5f)-d*.5f);
        }
        readonly Hall[] Halls={
            new("Sawmill",300,-402,21,24,6,23.5f),
            new("Bunkhouse",340,-355,13,14,3.6f,24),
            new("Cookhouse",350,-332,14,13,3.9f,23),
            new("Foreman",340,-408,10,9,3.4f,25),
            new("Forge",340,-382,14,12,4.3f,24.5f),
            new("Oil shed",383,-387,7,7,3,25),
            new("Tool lean-to",383,-363,7,6,3,25)
        };
        static bool IsMillPath(ValleySurvey.Path path)=>path.name is "West river trail" or "Mill passage" or "Mill apron" or "Office lane" or "Forge lane" or "Bunk lane";
        static bool MillDeck(Vector3 p)=>Abs(p.z+512)<2.2f && p.x>=52 && p.x<=160 ||
            Abs(p.z+280)<2.8f && p.x>=232 && p.x<=358;
        static float MillLight(Vector3 p)
        {
            float zone=Max(Abs(p.x-328)-118,Abs(p.z+352)-89);
            float crossing=Max(Abs(p.x-108)-73,Abs(p.z+512)-28);
            return SmoothStep(1,0,Min(zone,crossing)/38);
        }
        static bool MillYard(Vector3 p)=>p.x>280 && p.x<392 && p.z> -421 && p.z< -308;
        bool MillClear(Vector3 p)
        {
            if(Abs(p.z+512)<4 && p.x>47 && p.x<165 || Abs(p.z+280)<5 && p.x>227 && p.x<365)return true;
            if(p.x<225 || p.x>402 || p.z< -437 || p.z> -262)return false;
            if(p.x>358 && p.x<389 && p.z< -292 || p.x>344 && p.x<380 && p.z>=-306)return true;
            if(p.x<296 && Abs(p.z+396)<8 || p.x>309 && p.x<359 && Abs(p.z+392)<7)return true;
            foreach(var h in Halls)if(h.Margin(p.x,p.z)<2.8f)return true;
            return false;
        }
        static float RailY(float z)=>22+3*SmoothStep(0,1,(-z-304)/72);
        float GradeMill(float x,float z,float y,float bank)
        {
            if(bank<=2)return y;
            float Pad(float d,float height,float fade)=>Lerp(height,y,SmoothStep(0,1,d/fade));
            if(z< -470)
                return Pad(Max(Abs(z+512)-5,Abs(Abs(x-106)-54)-5),21.91f,12);
            if(z> -304)
            {
                float abut=Max(Abs(z+280)-5,Abs(Abs(x-295)-63)-6);
                y=Pad(abut,21.91f,10);
            }
            if(x<222)return y;
            if(z>=-425 && z< -270)
            {
                float track=z< -304?Abs(x-374):Abs(Radius(x,z,358,-304,16,25.41f)-1)*19;
                y=Pad(Max(Abs(x-361)-5,Abs(z+393)-12),24.86f,10);
                if(z<=-304 || x>=350)y=Pad(track-6,RailY(z)-.09f,10);
            }
            foreach(var h in Halls)
                y=Pad(h.Margin(x,z)-3,h.y,10);
            if(z>=-426 && z<=-305 && x>=364)
                y=Pad(Max(Abs(x-372)-5,Abs(z+365)-59),RailY(z)-.03f,4);
            return y;
        }
#if UNITY_EDITOR
        // Test-only water patch over the actual valley bed, using the production motion solver.
        public void CheckBridgePassage(Vector3 center)
        {
            if(!Application.isBatchMode)throw new System.InvalidOperationException();
            if(!Physics.Raycast(center+up*.1f,down,out var hit,8) || !(hit.collider is MeshCollider))
                throw new System.Exception("Missing valley bed "+center);
            var go=Anchor("Temporary passage probe",center);
            var patch=go.AddComponent<WaterBody>();
            var footprint=new Mesh{bounds=new Bounds(zero,new Vector3(26,1,44))};
            go.GetComponent<MeshFilter>().sharedMesh=footprint;
            patch.bed=hit.collider;
            var flow=go.AddComponent<WaterCurrent>();
            flow.size=new Vector3(22,4,42);flow.turbulence=0;flow.speed=.65f;
            try
            {
                var boat=new Watercraft(patch,new Paddling(),new WildlifeMap(),null,Walker,new[]{flow});
                foreach(int sign in new[]{1,-1})
                {
                    boat.Reset();
                    var b=new BoatState{point=center-forward*sign*9,heading=sign>0?0:180,aboard=true,placed=true};
                    if(boat.Current(b.point).z<.6f)throw new System.Exception("Current missing");
                    for(int j=0;j<600 && sign*(b.point.z-center.z)<9;j++)
                    {
                        boat.Step(b,1f/50,1,.82f,0,false);
                        if(boat.blocked || boat.grounded)throw new System.Exception("Hull blocked "+b.point);
                    }
                    if(sign*(b.point.z-center.z)<9)throw new System.Exception("Incomplete passage "+b.point);
                    Debug.Log("Valley QA Watercraft "+center+" direction "+sign+" finish "+b.point);
                }
            }
            finally
            {
                go.SetActive(false);Destroy(go);Destroy(footprint);
            }
        }
#endif
        void PaintSettlement()
        {
            // Paint after the original seeded pass so a new spur cannot reshuffle distant forests.
            for(int z=-450;z< -186;z++)
            for(int x=-640;x< -207;x++)
            {
                int at=Pixel(new Vector3(x,0,z));
                mask[at].a=mask[at+1].a=mask[at+Size].a=mask[at+Size+1].a=0;
            }
            foreach(var path in Survey.paths)
            {
                if(!IsMillPath(path))continue;
                for(int i=1;i<path.points.Length;i++)
                {
                    var a=path.points[i-1].Flat;var b=path.points[i].Flat;
                    int n=CeilToInt(Distance(a,b)*3);
                    for(int j=0;j<=n;j++)
                    {
                        var p=Vector3.Lerp(a,b,j/(float)n);
                        if(!MillDeck(p))Stamp(p,1.68f+.17f*Sin(j*.17f),true);
                    }
                }
            }
            for(int z=-424;z<=-304;z++)Road(new Vector3(374,0,z),3.6f);
            foreach(var h in Halls)
            {
                for(int j=0;j<=6;j++)Stamp(h.Door+back*j,1.65f,true);
                for(float x=-h.w*.5f;x<=h.w*.5f;x+=2)
                for(float z=0;z<=h.d;z+=2)Stamp(h.Door+right*x+forward*z,3.2f,false,.91f);
            }
            foreach(var group in stands)
            for(int z=Cell(-620);z<=Cell(-206);z++)
            for(int x=Cell(-115);x<=Cell(401);x++)
            {
                var list=group.cells[x+z*Grid];
                if(list==null)continue;
                Planted-=list.RemoveAll(m=>{
                    Vector3 p=m.GetColumn(3);
                    if(p.x< -115 || p.z> -208)return false;
                    if(MillClear(p))return true;
                    if(group.far && MillYard(p))
                        foreach(var h in Halls)if(h.Margin(p.x,p.z)<5.8f)return true;
                    if(p.z< -585 || p.x< -60)return false;
                    return mask[Pixel(p)].r>12 || group.far && ObscuresTrail(p);
                });
            }
            var random=new ForestForms(428);
            for(int i=0;i<380;i++)
            {
                var p=SoilAt(random.R(-536,-432),random.R(-492,-388));
                if(!Inside(p,-485,-440,52) || mask[Pixel(p)].r>0 || ObscuresTrail(p))continue;
                Place(trees[i%6],p,random.R(0,360),one*random.R(.69f,1.38f));
                Stamp(p,3,false,.85f);
            }
            foreach(var h in Halls)
            for(int i=0;i<42;i++)
            {
                var p=Ground(h.Door+right*(i%2==0?1:-1)*(h.w*.5f+random.R(.25f,2.1f))+forward*random.R(0,h.d));
                if(mask[Pixel(p)].r>0)continue;
                Place(i%17==0?trees[2]:layer[i%3],p,i*73,one*(i%17==0?.26f:random.R(.45f,1.12f)));
            }
        }
    }
}
