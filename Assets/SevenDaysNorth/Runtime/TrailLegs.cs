using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using S=SevenDaysNorth.GarmentMesh.Section;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        readonly Transform[,] lowerBody=new Transform[2,3];

        void FitTrousers()
        {
            // Cross sections are millimetres along the thigh and calf. Closed ends
            // overlap at the hinge, so the inside of a knee is never exposed.
            var thigh=new GarmentMesh();
            thigh.Loft(0x56533e,right,16,new S(0,0,-70,77,93),new S(0,0,30,106,112),
                new S(0,0,134,99,107),new S(0,3,219,90,94),new S(0,0,283,81,86),
                new S(0,3,301,86,91),new S(0,0,316,78,81),new S(0,1,345,83,86),
                new S(0,0,365,76,76),new S(0,0,418,78,80),new S(0,0,458,65,67),new S(0,0,486,28,32));
            var shin=new GarmentMesh();
            shin.Loft(0x504d39,right,16,new S(0,0,-58,44,54),new S(0,0,-12,73,78),
                new S(0,0,34,73,76),new S(0,0,60,77,81),new S(0,0,80,68,69),
                new S(0,-5,142,72,80),new S(0,-4,207,66,74),new S(0,0,275,60,62),
                new S(0,2,301,64,68),new S(0,0,313,58,59),new S(0,1,332,70,70),
                new S(0,0,343,60,61),new S(0,0,367,56,55),new S(0,0,395,50,52));
            shin.Loft(0x383a2d,right,16,new S(0,0,343,64,66),new S(0,0,361,64,63));
            var foot=new GarmentMesh();
            void Band(int rgb,float y,float height,float width)
            {
                foot.Loft(rgb,right,16,new S(0,y,-89,37,height*.66f),new S(0,y,-69,57,height),
                    new S(0,y,-5,57,height),new S(0,y+3,45,52,height*.86f),new S(0,y,130,width,height),
                    new S(0,y+4,190,width*.96f,height),new S(0,y+10,222,52,height),new S(0,y+17,236,26,height*.66f));
            }
            Band(0x222322,16,16,69); Band(0x9a7148,31,10,69);
            foot.Loft(0x804d2c,right,16,new S(0,64,-83,44,30),new S(0,79,-52,56,54),
                new S(0,84,5,56,60),new S(0,78,59,57,55),new S(0,68,112,64,39),
                new S(0,63,169,67,35),new S(0,65,209,58,30),new S(0,62,226,33,17));
            foot.Loft(0x402e24,right,16,new S(0,57,157,66,27),new S(0,63,171,69,36),
                new S(0,65,207,63,32),new S(0,63,228,49,22),new S(0,63,236,24,10));
            foot.Loft(0x674029,right,16,new S(0,55,-13,56,68),new S(0,134,-6,65,73),new S(0,184,-6,62,69));
            foot.Loft(0x302b24,right,16,new S(0,164,-6,66,73),new S(0,188,-6,69,76),new S(0,197,-6,61,70));
            foot.Loft(0x4b3022,right,10,new S(0,160,54,31,13),new S(0,122,89,33,13),new S(0,101,157,30,8));
            for(int j=0;j<5;j++)
            for(int sign=-1;sign<=1;sign+=2)
            {
                float z=64+j*18,y=164-13*j;
                foot.Loft(0xb8a47c,up,8,new S(sign*32,y,z,6,6),new S(sign*32,y+4,z+6,6,6));
                foot.Loft(0xe6a854,up,6,new S(sign*32,y+5,z,3,3),new S(0,y-1,z+9,3,3),new S(-sign*32,y-9,z+18,3,3));
            }
            var mats=points[0].GetComponent<MeshRenderer>().sharedMaterial;
            var meshes=new[]{owner.Own(thigh.Finish("Twill")),owner.Own(shin.Finish("Gaiter")),owner.Own(foot.Finish("Trail boot"))};
            boots=owner.Child("Lower body").transform;
            for(int i=0;i<2;i++) for(int j=0;j<3;j++)
            {
                var go=owner.Child(meshes[j].name);
                go.transform.SetParent(boots,false);
                go.AddComponent<MeshFilter>().sharedMesh=meshes[j];
                go.AddComponent<MeshRenderer>().sharedMaterial=mats;
                lowerBody[i,j]=go.transform;
            }
        }

        void PoseLegs()
        {
            bool show=Afloat && !ChangingSeat && !Framing || !Afloat && !Carrying && !Camp.inside && !hiker.Water.Wet && (seatBlend>0 || hiker.Pitch>49 && body.velocity.sqrMagnitude<.05f && body.height>1.7f);
            boots.gameObject.SetActive(show);
            if(!show) return;
            float blend=Afloat?1:SmoothStep(0,1,seatBlend);
            var origin=Vector3.Lerp(transform.position,Camp.seat,blend);
            var yaw=Afloat?Kayak.deck.rotation:transform.rotation;
            for(int i=0;i<2;i++)
            {
                float sign=i*2-1;
                var hip=origin+yaw*new Vector3(.111f*sign,Mathf.Lerp(.93f,.135f,blend),-.075f);
                var sole=origin+yaw*new Vector3(sign*(.118f+.075f*blend),0,.015f+blend*(i==0?.697f:.621f));
                if(Afloat)
                {
                    hip=Kayak.deck.TransformPoint(Kayak.seat+right*(.108f*sign));
                    sole=Kayak.deck.TransformPoint(new Vector3(sign*.102f,.075f,.46f));
                }
                else if(lake.bed.Raycast(new Ray(sole+up*2,down),out var hit,4)) sole.y=hit.point.y+.008f;
                var ankle=sole+up*.105f;
                var v=ankle-hip;
                var bend=ProjectOnPlane(yaw*forward+up,v).normalized;
                var knee=(ankle+hip)*.5f+bend*Sqrt(Max(.0004f,.423f*.423f-v.sqrMagnitude*.25f));
                void Bone(int index,Vector3 a,Vector3 b)
                {
                    var bone=lowerBody[i,index];
                    bone.SetPositionAndRotation(a,Quaternion.LookRotation(b-a,Cross(b-a,yaw*right)));
                    bone.localScale=new Vector3(1,1,Distance(a,b)/.42f);
                }
                Bone(0,hip,knee); Bone(1,knee,ankle);
                var rot=yaw*Quaternion.Euler(-blend*(i==0?55:42),sign*(9+blend*8),-sign*blend*8);
                lowerBody[i,2].SetPositionAndRotation(ankle-rot*up*.105f,rot);
            }
        }
    }
}
