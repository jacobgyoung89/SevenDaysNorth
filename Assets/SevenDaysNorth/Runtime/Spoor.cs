using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed class Spoor:MonoBehaviour,IInspectable
    {
        internal Backpack pack;
        public int index {get;internal set;}
        internal static readonly string[] clues={"Deer prints • split narrow toes","Moose trail • broad paired prints","Bear tracks • wide pad and five toes","A barred feather by the lake","Beaver sign • gnawed wood and a cache of sticks"};
        public FieldVerb Verb=>FieldVerb.Inspect;
        public string Prompt=>"Inspect wildlife sign";
        public string Inspect()
        {
            pack.Record(clues[index],8+index);
            return clues[index];
        }
    }
    [System.Serializable] public class Notebook
    {
        public int seen,tackle=3,photographed;
        public System.Collections.Generic.List<WildlifePhoto> subjects=new();
        public System.Collections.Generic.List<string> captions=new();
        public bool Valid()
        {
            subjects??=new System.Collections.Generic.List<WildlifePhoto>();
            if(notes==null || captions==null || pictures==null || pictures.Count!=captions.Count ||
                pictures.Count>120 || notes.Count>120 || tackle<1 || tackle>3) return false;
            foreach(var id in pictures) if(!System.Guid.TryParseExact(id,"N",out _)) return false;
            foreach(var text in notes) if(text==null || text.Length>256) return false;
            return true;
        }
        public System.Collections.Generic.List<string> notes=new();
        public System.Collections.Generic.List<string> pictures=new();
    }
    public sealed partial class Backpack
    {
        static readonly string[] speciesNotes={"White-tailed deer • a pale flash beneath the tail","Red squirrel • a brush tail above the leaf litter",
            "Common loon • low on the water, dark head and pale collar","Moose • high shoulders and a long muzzle","Black bear • rounded ears and a rolling stride"};
        internal void Record(string text,int bit=-1)
        {
            var book=State.book;
            if(bit>=0 && (book.seen&(1<<bit))!=0) return;
            if(bit>=0) book.seen|=1<<bit;
            var p=transform.position;
            if(book.notes.Count>=120) book.notes.RemoveAt(0);
            book.notes.Add($"Day {State.WorldDay}   {State.Clock/60:00}:{State.Clock%60:00}    {(Northwoods.Shore(p.x,p.z)<7?"Loon Lake":"North trail")}   ({p.x:F0}, {p.z:F0})\n{text}");
        }
        void Signs()
        {
            for(int j=0;j<5;j++)
            {
                float z=new[]{-28,10,-15,2,16}[j];
                float x=j==0 || j==2?Northwoods.Trail(z)+.42f:7;
                if(j>0 && j!=2) while(x<19 && Northwoods.Shore(x,z)>(j==1?3:1)) x+=.1f;
                var p=Northwoods.Ground(x,z);
                var a=new Craft();
                for(int i=0;i<(j<3?4:1);i++)
                {
                    float u=p.x+i%2*.16f,v=p.z+i*.22f;
                    var o=Northwoods.Ground(u,v)+up*.013f;
                    if(lake.bed.Raycast(new Ray(o+up,down),out var hit,2)) o=hit.point+up*.009f;
                    if(j<2) for(int s=-1;s<2;s+=2) a.Oval(o+right*s*.024f,new Vector3(.018f,.009f,.052f)*(j==1?1.48f:1),0x523c29,6);
                    if(j==2){
                        a.Oval(o,new Vector3(.069f,.012f,.051f),0x493426,7);
                        for(int k=-2;k<=2;k++) a.Oval(o+right*k*.029f+forward*(.083f-.008f*k*k),new Vector3(.013f,.009f,.021f),0x493426,6);
                    }
                    if(j==3){
                        a.Oval(o,new Vector3(.038f,.011f,.118f),0xe1d5bf,8);
                        a.Rod(o-back*.115f+up*.01f,o+back*.18f,.004f,0x57463a);
                    }
                    if(j==4){
                        a.f.Round(o,.123f,.23f,ForestForms.Paint(0x674732),.077f);
                        a.f.Round(o+up*.23f,.08f,.12f,ForestForms.Paint(0xe7bc7c),.012f);
                        for(int k=0;k<7;k++) a.Rod(o+right*Sin(k)*.3f,o+forward*Cos(k)*.46f+up*k*.018f,.023f,0x826043);
                    }
                }
                var go=owner.Draw("Field sign",a.f,false);
                if(j<3 && Settings.ecology.customEvidence)
                {
                    var kind=j==0?WildKind.Whitetail:j==1?WildKind.Moose:WildKind.Bear;
                    foreach(var spec in Settings.ecology.profiles)
                    {
                        if(spec.kind!=kind || !spec.evidencePrefab) continue;
                        var replacement=Instantiate(spec.evidencePrefab,p,Quaternion.identity,go.transform);
                        foreach(var col in replacement.GetComponentsInChildren<Collider>()) col.enabled=false;
                        go.GetComponent<MeshRenderer>().enabled=false;break;
                    }
                }
                var box=go.AddComponent<BoxCollider>();
                var bounds=go.GetComponent<MeshFilter>().sharedMesh.bounds;
                box.center=bounds.center+up*.07f;
                box.size=new Vector3(Max(.33f,bounds.size.x),bounds.size.y+.16f,Max(.33f,bounds.size.z));
                box.isTrigger=true;
                var mark=go.AddComponent<Spoor>();mark.index=j;mark.pack=this;
            }
        }
        readonly AudioClip[] wildAudio=new AudioClip[8];
        AudioClip Call(int k)
        {
            if(wildAudio[k]) return wildAudio[k];
            float duration=k==2?2.15f:k==5?1.6f:k==6?.55f:.68f;
            var data=new float[(int)(16000*duration)];
            float phase=0,low=0;
            var dice=new System.Random(68+k);
            for(int i=0;i<data.Length;i++)
            {
                float t=i/16000f,u=t/duration;
                low+=.19f*((float)dice.NextDouble()*2-1-low);
                phase+=2*PI/16000*(k==2?520+163*Sin(u*PI):k==1?1730+480*Sin(t*69):315+24*Cos(t*13));
                float pulse=Repeat(t*(k==6?21:k==1?11:4),1);
                float v=k==2 || k==5?Sin(phase)*.21f*(k==5?Pow(Abs(Sin(t*6)),3):1):
                    k==1?Sin(phase)*.21f*Exp(-4*pulse):low*Exp(-(k==6?6:2)*pulse);
                data[i]=v*Sin(PI*u);
            }
            var clip=AudioClip.Create("Field "+k,data.Length,1,16000,false);
            clip.SetData(data,0);return wildAudio[k]=clip;
        }
        void Listen(Resident a,float now,float d)
        {
            var animal=a.rig;
            int id=(int)animal.spec.kind;
            if(animal.dive==0 && d<36 && (State.book.seen&(1<<id))==0 && Vector3.Dot(hiker.eyes.transform.forward,
                (animal.neck.position-hiker.eyes.transform.position).normalized)>.988f && focus.ClearTo(animal.neck.position))
                Record(speciesNotes[id],id);
            AnimalSound(a,now,d);
        }
    }
}
