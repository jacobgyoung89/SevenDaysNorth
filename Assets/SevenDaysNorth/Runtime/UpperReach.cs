using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        void UpperReach()
        {
            var surface=fallsWater=Surface("Tannin");
            surface.SetColor("_Deep",autumn.deep.linear);
            surface.SetColor("_Amber",autumn.amber.linear);
            surface.SetTexture("_Grain",grain);
            var points=new List<Vector3>();
            var field=new List<Color>();
            var flow=new List<Vector2>();
            var indices=new List<int>();
            var wake=new List<Vector2>();
            var rows=new List<Vector3>[235];
            foreach(var rock in foamRocks)
            {
                int at=RoundToInt(rock.y+788);
                for(int j=Max(0,at-3);j<=Min(rows.Length-1,at+5);j++)
                    (rows[j]??=new List<Vector3>()).Add(rock);
            }
            // A common set of columns runs from the approach through the curved crest into the boil.
            const int n=152;
            void Row(float z,float arc,float bend,float crest)
            {
                var c=Survey.Channel(z);
                for(int j=0;j<=n;j++)
                {
                    int k=points.Count;
                    float x=c.x+(c.y+2)*(2f*j/n-1);
                    float offset=1.62f*Sin(x*.137f)+.57f*Cos(x*.54f)+.26f*Sin(x*1.39f);
                    float t=arc*arc;
                    float y=34.03f-16*t+crest*(.12f*Sin(x*1.63f)+.17f*Cos(x*.66f));
                    var v=new Vector3(x,y,z+bend*offset);
                    points.Add(v);
                    float foam=0;
                    var nearby=rows[Clamp(RoundToInt(v.z+788),0,rows.Length-1)];
                    if(nearby!=null)
                    foreach(var rock in nearby)
                    {
                        float dz=v.z-rock.y;
                        float distance=new Vector2(x-rock.x,dz*(dz>0?.44f:1)).magnitude;
                        foam=Max(foam,1-SmoothStep(0,1,InverseLerp(rock.z*.64f,rock.z+.89f,distance)));
                    }
                    wake.Add(new Vector2(foam,0));
                    float depth=Clamp01((y-Ground(v).y)/3);
                    field.Add(new Color(crest,t,depth,Clamp01((z+690)/26)));
                    // Flow distance increases downstream, including the vertical leg.
                    flow.Add(new Vector2(x,z+16*arc));
                    if(j==0 || k<=n)continue;
                    indices.Add(k-n-2);indices.Add(k-1);indices.Add(k);
                    indices.Add(k-n-2);indices.Add(k);indices.Add(k-n-1);
                }
            }
            for(int z=-788;z<-700;z+=2)Row(z,0,InverseLerp(-719,-700,z),InverseLerp(-709,-700,z)*.45f);
            for(int i=0;i<=32;i++)
            {
                float a=i/32f;
                Row(-700+10*a,a,1,Lerp(.45f,1,Clamp01(6*a)));
            }
            for(int z=-689;z<=-556;z++)Row(z,1,1-InverseLerp(-690,-665,z),1-InverseLerp(-690,-683,z));
            var mesh=new Mesh{name="Upper Falls continuous reach"};
            mesh.SetVertices(points);mesh.SetUVs(0,flow);mesh.SetColors(field);mesh.SetTriangles(indices,0);
            mesh.SetUVs(1,wake);
            Draw("Tannin plume",mesh,surface);
            Spray(new Vector3(44,18.46f,-687),96,0);
        }
        void Spray(Vector3 position,float width,float yaw)
        {
            float fraction=width/96;
            var fog=Surface("RiverMist");
            if(width==96)drift=fog;
            for(int i=0;i<2;i++)
            {
                bool spray=i==1;
                var obj=new GameObject(spray?"Spindrift":"Pool mist");
                obj.transform.SetParent(generated.transform,false);
                obj.transform.SetPositionAndRotation(position,Quaternion.Euler(0,yaw,0));
                var ps=obj.AddComponent<ParticleSystem>();
                ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
                var main=ps.main;
                main.maxParticles=spray?440:110;
                main.startSize=spray?new ParticleSystem.MinMaxCurve(.13f,.57f):new ParticleSystem.MinMaxCurve(4,12);
                main.startLifetime=spray?1.22f:3.7f;
                main.startColor=new Color(.98f,.94f,.86f,spray?.65f:.135f);
                main.startSpeed=0;main.gravityModifier=spray?.92f:0;
                main.prewarm=true;
                var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;
                shape.scale=new Vector3(width,.39f,4);
                var drift=ps.velocityOverLifetime;drift.enabled=true;
                drift.x=new ParticleSystem.MinMaxCurve(-1,.2f);
                drift.y=new ParticleSystem.MinMaxCurve(spray?3:.36f,spray?8:1.72f);
                drift.z=new ParticleSystem.MinMaxCurve(.6f,2.6f);
                var emission=ps.emission;emission.rateOverTime=(spray?340:28)*Max(.24f,fraction);
                var fade=ps.colorOverLifetime;fade.enabled=true;
                var g=new Gradient();
                g.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                    new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.25f),new GradientAlphaKey(0,1)});
                fade.color=g;
                ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=fog;
                ps.Play();
            }
        }
    }
}
