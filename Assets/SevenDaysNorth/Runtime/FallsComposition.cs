using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Vector3;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        readonly List<Vector3> foamRocks=new();
        void DressFalls()
        {
            // The gap between the maple and the pale stems belongs to the plunge pool.
            void Accent(float x,float z,int species,float size,float yaw)
            {
                var p=SoilAt(x,z);
                if(mask[Pixel(p)].r>0)return;
                Place(trees[species],p,yaw,new Vector3(size*.88f,size,size));
                Stamp(p,size*1.6f,false);
                Stamp(p+new Vector3(-2,0,2)*size,4*size,false,.69f);
            }
            Accent(-46,-654,12,1.26f,24);
            Accent(-45,-652,14,.83f,81);
            Accent(-37,-683,1,.67f,32);
            Accent(-99,-678,13,1.12f,71);
            Accent(-97,-679,14,.87f,143);
            Accent(-87,-665,0,.43f,64);

            // Remains of a crib made from squared sleepers. Never a walkable deck.
            var f=new Facets();
            var r=new ForestForms(818);
            var origin=SoilAt(-81,-664);
            Stamp(origin,2.65f,false);
            var rust=Paint(0x633925);
            void Plank(Vector3 a,Vector3 b,float width)
            {
                var d=(b-a).normalized;
                var across=Cross(d,up).normalized;
                var c=autumn.timber*r.R(.79f,1.14f);
                // Chamfered arrises and long split grain on the exposed face.
                Vector3 Ring(float x,float y)=>across*x*width+up*y*.09f;
                var rim=new[]{Ring(-.5f,-.8f),Ring(-.46f,-1),Ring(.46f,-1),Ring(.5f,-.8f),
                    Ring(.5f,.8f),Ring(.43f,1),Ring(-.43f,1),Ring(-.5f,.8f)};
                for(int j=0;j<8;j++)
                {
                    var u=rim[j];var v=rim[(j+1)%8];
                    var tint=c*(j%2==0?1.13f:1);
                    f.Triangle(a+u,b+u,b+v,tint);f.Triangle(a+u,b+v,a+v,tint);
                    f.Triangle(a,a+u,a+v,c*.79f);f.Triangle(b,b+v,b+u,c*.84f);
                }
                for(int j=0;j<6;j++)
                {
                    var p=a+Ring(r.R(-.39f,.39f),1.025f);
                    f.Triangle(p,p+across*.012f,p+(b-a)*r.R(.12f,.91f),c*r.R(.55f,.94f));
                }
                foreach(var p in new[]{a+d*.16f,b-d*.16f})
                    f.Round(p+up*.09f,.028f,.014f,rust,.023f,6);
            }
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
            {
                var p=origin+right*i*1.28f+forward*j*.74f;
                var foot=Ground(p);
                Beam(f,foot+down*.39f,p+up*(i==j?1.36f:1.03f),.26f,.26f,0x594338);
                Beam(f,p+up*.87f,p+up*.95f,.285f,.285f,0x6e412d);
                Place(layer[2],foot,31*i,one*.89f);
                Place(stones[0],foot,13*j,new Vector3(.51f,.34f,.39f));
                Stamp(foot,.91f,false);
            }
            for(int h=0;h<3;h++)
            for(int side=-1;side<=1;side+=2)
            {
                var p=origin+up*(.21f+h*.39f);
                var a=p+forward*side*.74f;
                if(h!=2 || side!= -1)Plank(a-right*1.54f,a+right*1.56f,.23f);
                var b=p+right*side*1.28f+up*.19f;
                if(h<2 || side==1)Plank(b-forward*.99f,b+forward*1.02f,.24f);
            }
            for(int i=-3;i<=3;i++)
            {
                if(i==-1 || i==2)continue;
                var p=origin+right*(i*.32f)+up*1.16f;
                Plank(p-forward*r.R(.79f,1.23f),p+forward*(i==1?.14f:1.03f),.3f);
            }
            var broken=origin+left*.69f-forward*.89f;
            Plank(Ground(broken-forward*.94f)+up*.13f,broken+up*1.18f,.28f);
            wood=Surface("NorthGrove");
            wood.SetTexture("_Brush",grain);
            wood.SetFloat("_Rigid",1);
            wood.enableInstancing=true;
            wood.EnableKeyword("NORTH_CANOPY");
            Draw("Old logging crib",f.Finish("Split cedar and iron"),wood);
        }
    }
}
