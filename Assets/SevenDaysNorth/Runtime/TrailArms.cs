using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    // Loft sections in millimetres. The two radii describe the width and thickness
    // of a cross-section perpendicular to the local bone tangent.
    internal sealed class GarmentMesh
    {
        internal readonly struct Section
        {
            public readonly Vector3 p;
            public readonly float w,h;
            public Section(float x,float y,float z,float w,float h)
            {
                p=new Vector3(x,y,z);
                this.w=w;
                this.h=h;
            }
        }

        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Vector3> normals=new List<Vector3>();
        readonly List<int> indices=new List<int>();
        readonly List<Color32> colors=new List<Color32>();

        public void Loft(int rgb,Vector3 width,int sides,params Section[] path)
        {
            int first=vertices.Count;
            Color paint=ForestForms.Paint(rgb);
            if(QualitySettings.activeColorSpace==ColorSpace.Linear) paint=paint.linear;
            for(int i=0;i<path.Length;i++)
            {
                var s=path[i];
                var next=path[Min(path.Length-1,i+1)];
                var prev=path[Max(0,i-1)];
                var axis=(next.p-prev.p).normalized;
                Vector3 x=ProjectOnPlane(width,axis).normalized;
                var y=Cross(axis,x);
                float length=Max(1,Distance(next.p,prev.p));
                for(int j=0;j<sides;j++)
                {
                    float a=j*2*PI/sides, u=Cos(a),v=Sin(a);
                    vertices.Add((s.p+x*(u*s.w)+y*(v*s.h))*.001f);
                    float slope=(u*u*(next.w-prev.w)+v*v*(next.h-prev.h))/length;
                    normals.Add(((x*(u/s.w)+y*(v/s.h)).normalized-axis*slope).normalized);
                    colors.Add(paint);
                    if(i==0) continue;
                    int k=first+i*sides+j,l=first+i*sides+(j+1)%sides;
                    indices.Add(k-sides);indices.Add(l-sides);indices.Add(k);
                    indices.Add(k);indices.Add(l-sides);indices.Add(l);
                }
            }
            int end=vertices.Count-sides;
            for(int i=1;i<sides-1;i++)
            {
                indices.Add(first);indices.Add(first+i+1);indices.Add(first+i);
                indices.Add(end);indices.Add(end+i);indices.Add(end+i+1);
            }
        }

        public Mesh Finish(string name)
        {
            var mesh=new Mesh{name=name,hideFlags=HideFlags.DontSave};
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices,0);
            return mesh;
        }
    }

    internal sealed class TrailArms
    {
        internal enum Grip { Torch, Page, Compass, Flask, Paddle }
        const int Skin=0xc8845e,Tip=0xd18b67,Nail=0xeab195;
        static GarmentMesh.Section S(float x,float y,float z,float w,float h) =>
            new GarmentMesh.Section(x,y,z,w,h);

        static Mesh Sleeve()
        {
            var shape=new GarmentMesh();
            // Sleeve runs from the wrist down local Z, with bunched folds and a knit cuff.
            shape.Loft(0x59643c,right,18,S(0,0,28,39,36),S(0,0,37,48,42),
                S(-3,2,49,54,46),S(-2,1,59,49,43),S(1,-3,74,57,50),S(2,-1,89,52,46),
                S(-3,2,116,62,55),S(0,0,143,58,51),S(2,-3,179,64,58),S(0,0,239,70,63),
                S(-5,0,277,74,70),S(2,4,310,68,62),S(0,0,413,73,66));
            shape.Loft(0x343f2d,right,20,S(0,0,-2,32,28),S(0,0,6,37,32),S(0,0,29,42,37),S(0,0,35,43,40));
            shape.Loft(0x778053,right,20,S(0,0,24,42,37),S(0,0,27,44,39),S(0,0,35,46,40));
            shape.Loft(0x3c482f,right,16,S(0,0,33,45,40),S(0,0,37,49,43),S(0,0,39,48,42));
            shape.Loft(0x919064,right,8,S(0,40,34,2,2),S(0,48,49,2,2),
                S(0,45,61,2,2),S(0,48,79,2,2),S(0,55,116,2,2),S(0,59,210,2,2));
            return shape.Finish("Fern canvas and ribbed cuff");
        }

        static Mesh PowerGrip()
        {
            var hand=new GarmentMesh();
            hand.Loft(Skin,up,18,S(92,-29,-19,25,20),S(65,-20,-16,29,23),
                S(49,-12,-10,35,21),S(38,-4,1,42,18),S(32,0,14,42,15),
                S(28,1,23,38,11),S(24,2,27,31,6));
            for(int i=0;i<4;i++)
            {
                float y=31-i*20;
                float r=i==3?8.6f:i==0?9.7f:10.2f;
                float reach=i==3?15:i==1?27:22;
                hand.Loft(Nail,up,10,S(-35.5f,y,23-reach,r*.32f,.5f),
                    S(-36.2f,y,20-reach,r*.50f,.8f),S(-34.8f,y,15-reach,r*.46f,.8f),
                    S(-32.4f,y,13-reach,r*.33f,.6f));
                hand.Loft(Tip,up,12,S(32,y-3,8,r,r),S(28,y,19,r+1,r+1),
                    S(21,y,27,r,r),S(10,y,31,r*.94f,r*.9f),S(-3,y,31,r,r*.96f),
                    S(-14,y,28,r*.91f,r*.85f),S(-23,y,20,r*.91f,r*.9f),
                    S(-27,y,12,r*.84f,r*.83f),S(-29,y,19-reach,r*.81f,r*.73f),
                    S(-28,y,14-reach,r*.61f,r*.6f),S(-27,y,12-reach,2,2));
            }
            // Thenar pad, opposed thumb and separate nail.
            hand.Loft(Skin,up,14,S(58,0,-21,17,12),S(44,9,-23,21,15),
                S(29,15,-26,18,14),S(18,23,-28,14,11),S(9,27,-28,10,9));
            hand.Loft(Tip,up,14,S(30,17,-26,14,11),S(18,23,-30,13,11),
                S(5,30,-32,11,10),S(-7,36,-31,11,10),S(-18,39,-28,10,9),
                S(-24,40,-26,8,7),S(-28,40,-24,4,4),S(-29,40,-24,1,1));
            hand.Loft(Nail,up,10,S(-9,36,-40.8f,4,.6f),S(-12,37,-40,7,1.1f),
                S(-20,39,-36.6f,6,.9f),S(-23,40,-34.8f,4,.7f));
            return hand.Finish("Power grip");
        }

        // The paper edge passes between four curled fingers and the pad of the thumb.
        static Mesh Pinch(bool compass)
        {
            var hand=new GarmentMesh();
            hand.Loft(Skin,new Vector3(.5f,1,0),18,S(72,-63,-23,23,18),S(55,-46,-16,27,22),
                S(37,-28,-7,36,19),S(25,-13,6,40,18),S(12,-6,17,40,13),S(4,-3,20,34,10));
            for(int i=0;i<4;i++)
            {
                float y=24-i*18, reach=i==3?38:i==0?57:65;
                float r=i==3?7.6f:9;
                float spread=(1-i)*4;
                if(compass && i>=2) { reach-=12; spread=5; y+=5; }
                hand.Loft(Tip,up,12,S(19,y-7,18,r+1,r),S(7,y,20,r+1,r),
                    S(-13,y+2,19,r,r),S(-28,y+spread,15,r*.92f,r*.8f),
                    S(-reach*.79f,y+spread,11,r*.89f,r*.83f),
                    S(-reach+3,y+spread,9,r*.79f,r*.72f),S(-reach,y+spread,9,2,2));
            }
            hand.Loft(Skin,up,14,S(51,-24,-13,19,17),S(35,-12,-17,23,16),
                S(24,0,-17,18,14),S(12,10,-16,12,11));
            float reachThumb=compass?6:26;
            hand.Loft(Tip,up,16,S(33,-7,-18,15,13),S(21,4,-18,13,12),
                S(8,13,-16,11,10),S(1,18,-14,11,10),S(-reachThumb+2,25,-10,10,9),
                S(-reachThumb-4,26,-9,7,7),S(-reachThumb-7,26,-9,2,2));
            hand.Loft(Nail,up,12,S(-reachThumb+14,20,-21.5f,4,.5f),
                S(-reachThumb+10,22,-21,6.7f,1.2f),S(-reachThumb,25,-19,6,1),
                S(-reachThumb-2,25,-18.5f,4,.6f));
            return hand.Finish(compass?"Cradle":"Page pinch");
        }

        sealed class Arm
        {
            public Transform palm,sleeve;
            public MeshFilter pose;
            public bool used;
        }
        readonly Arm[] arms=new Arm[2];
        readonly Dictionary<Grip,Mesh> poses=new Dictionary<Grip,Mesh>();
        readonly List<Object> owned;
        readonly Material material;
        readonly Transform camera;
        public TrailArms(Transform camera,List<Object> owned)
        {
            this.owned=owned;
            this.camera=camera;
            material=new Material(Resources.Load<Shader>("NorthSleeve"));
            owned.Add(material);
            var sleeve=Sleeve();
            owned.Add(sleeve);
            poses[Grip.Torch]=PowerGrip();
            // Close the cylindrical grip around the thinner 18 mm paddle handle.
            var paddle=PowerGrip();
            paddle.name="Paddle grasp";
            var fingers=paddle.vertices;
            for(int j=0;j<fingers.Length;j++)
            {
                var p=fingers[j];
                var radial=new Vector3(p.x,0,p.z);
                float radius=radial.magnitude;
                if(radius<.048f)
                {
                    float fit=Max(.0182f,radius-.005f*(1-SmoothStep(0,1,InverseLerp(.03f,.048f,radius))));
                    fingers[j]+=radial.normalized*(fit-radius);
                }
            }
            paddle.vertices=fingers;
            paddle.RecalculateNormals();paddle.RecalculateBounds();
            poses[Grip.Paddle]=paddle;
            var flask=PowerGrip();
            var points=flask.vertices;
            for(int i=0;i<points.Length;i++)
            {
                Vector3 p=points[i];
                points[i]+=new Vector3(p.x,0,p.z).normalized*.010f;
            }
            flask.vertices=points;
            flask.RecalculateBounds();
            poses[Grip.Flask]=flask;
            poses[Grip.Page]=Pinch(false);
            poses[Grip.Compass]=Pinch(true);
            foreach(var mesh in poses.Values) owned.Add(mesh);
            for(int i=0;i<2;i++)
            {
                string label=i==0?"Right":"Left";
                var palm=Part(label+" hand",null);
                arms[i]=new Arm {palm=palm.transform,pose=palm,sleeve=Part(label+" jacket",sleeve).transform};
            }
            Hide();
        }

        MeshFilter Part(string label,Mesh mesh)
        {
            var go=new GameObject(label){hideFlags=HideFlags.DontSave};
            go.transform.SetParent(camera,false);
            var filter=go.AddComponent<MeshFilter>();
            filter.sharedMesh=mesh;
            var r=go.AddComponent<MeshRenderer>();
            r.sharedMaterial=material;
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;
            return filter;
        }

        public void BeginFrame()
        {
            arms[0].used=arms[1].used=false;
        }

        public void EndFrame()
        {
            foreach(var arm in arms)
            {
                if(arm.palm.gameObject.activeSelf==arm.used) continue;
                arm.palm.gameObject.SetActive(arm.used);
                arm.sleeve.gameObject.SetActive(arm.used);
            }
        }

        public void Hide()
        {
            foreach(var arm in arms)
            {
                arm.palm.gameObject.SetActive(false);
                arm.sleeve.gameObject.SetActive(false);
            }
        }

        // Sockets are in metres relative to the prop pivot regardless of mesh scale.
        public void Attach(Transform prop,bool left,Grip grip,Vector3 offset,Quaternion twist)
        {
            Pose(left,grip,prop.localPosition+prop.localRotation*offset,prop.localRotation*twist);
        }

        public void Pose(bool left,Grip grip,Vector3 point,Quaternion rotation)
        {
            float sign=left?-1:1;
            var arm=arms[left?1:0];
            arm.used=true;
            if(arm.pose.sharedMesh!=poses[grip]) arm.pose.sharedMesh=poses[grip];
            arm.palm.localScale=new Vector3(sign,1,1);
            arm.palm.SetLocalPositionAndRotation(point,rotation);
            Vector3 wrist=point+rotation*(grip==Grip.Paddle?
                new Vector3(sign*.071f,-.021f,-.016f):grip==Grip.Flask?
                new Vector3(sign*.074f,-.020f,-.016f):grip==Grip.Torch?
                new Vector3(sign*.065f,-.020f,-.016f):new Vector3(sign*.055f,-.046f,-.016f));
            var elbow=new Vector3(sign*.27f,-.33f,.12f)+
                new Vector3(wrist.x*.22f,wrist.y*.24f,Max(0,wrist.z-.34f)*.42f);
            arm.sleeve.localScale=new Vector3(1,1,Max(1,(elbow-wrist).magnitude/.39f));
            arm.sleeve.SetLocalPositionAndRotation(wrist,Quaternion.LookRotation(elbow-wrist,up));
        }
    }
}
