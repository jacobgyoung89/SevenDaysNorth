using UnityEngine;
using System.IO;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    public sealed partial class HeldGear
    {
        void Digital(GameObject go)
        {
            var a=new Craft();
            a.Block(zero,new Vector3(.157f,.086f,.051f),0x242727);
            a.Block(up*.037f,new Vector3(.159f,.017f,.055f),0xafa695);
            a.Block(up*.054f,new Vector3(.051f,.021f,.043f),0x302f2b);
            a.Block(right*.067f,new Vector3(.036f,.08f,.069f),0x3e3933);
            a.Block(back*.028f+left*.012f,new Vector3(.098f,.06f,.009f),0x0f1417);
            a.Block(back*.034f+left*.012f,new Vector3(.088f,.051f,.004f),0x455d62);
            a.Rod(forward*.022f,forward*.092f,.039f,0x202226);
            a.Rod(forward*.059f,forward*.064f,.041f,0xbb5a27);
            for(int i=-1;i<=1;i++) a.Oval(new Vector3(.044f,.015f*i,-.029f),one*.005f,0xcaad72,7);
            a.Oval(new Vector3(.064f,.047f,0),one*.009f,0xd17c3a);
            ShowMesh(go,a.f.Finish("Rangefinder"),plain);
        }
        void FrameShot(bool inspect,float dt)
        {
            var cam=models[Gear.Camera].transform;
            zoom=MoveTowards(zoom,inspect?1:0,dt*5);
            cam.SetLocalPositionAndRotation(new Vector3(0,-.113f-(1-lift)*.55f-zoom*.06f,.322f-zoom*.1f),
                Quaternion.Euler(-16,9,0));
            for(int i=-1;i<=1;i+=2) arms.Attach(cam,i<0,TrailArms.Grip.Page,new Vector3(.078f*i,-.012f,-.016f),Quaternion.Euler(4,0,i*16));
        }
    }
    public sealed partial class Backpack
    {
        string draft="";
        int pageOffset,photo;
        string loaded;
        Texture2D printImage;
        internal string Folder=>Path.Combine(Application.persistentDataPath,"NorthPhotos");
        public bool Shutter(string directory=null)
        {
            if(State.held!=Gear.Camera || Action.Busy || Blocked) return false;
            var book=State.book;
            var cam=hiker.eyes;
            int width=Clamp(Settings.photoWidth,480,1920);
            var rt=RenderTexture.GetTemporary(width,width*9/16,24);
            var before=RenderTexture.active;
            var target=cam.targetTexture;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            var gear=cam.GetComponentsInChildren<Renderer>();
            try
            {
                string dir=directory??Folder;
                Directory.CreateDirectory(dir);
                int limit=Clamp(Settings.photoLimit,1,120);
                if(book.pictures.Count>=limit || Directory.GetFiles(dir,"*.jpg").Length>=limit)
                {Say("Album full • archive photos first");return false;}
                foreach(var r in gear) r.forceRenderingOff=true;
                cam.targetTexture=rt;
                owner.GetComponentInChildren<TreeBatches>()?.Submit();
                cam.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                string id=System.Guid.NewGuid().ToString("N");
                File.WriteAllBytes(Path.Combine(dir,id+".jpg"),image.EncodeToJPG(91));
                book.pictures.Add(id);
                Record("Photograph "+book.pictures.Count);
                book.captions.Add(book.notes[book.notes.Count-1]);
                Cue(click);Say("Photo saved   /   N Field journal");
                return true;
            }
            catch(System.Exception ex){Debug.LogWarning(ex.Message);Say("Could not save photo");return false;}
            finally
            {
                foreach(var r in gear) if(r) r.forceRenderingOff=false;
                cam.targetTexture=target; RenderTexture.active=before;
                RenderTexture.ReleaseTemporary(rt); Destroy(image);
            }
        }
        void Album()
        {
            var b=State.book;
            Ink(new Rect(0,0,1000,664),Card);
            Ink(new Rect(0,0,1000,85),Pine);
            Type(new Rect(32,16,500,54),"Field journal",title,Card);
            if(Button(832,21,136,"Close")) Open(Panel.Walk);
            int n=b.notes.Count;
            pageOffset=Clamp(pageOffset,0,Max(0,n-1));
            if(n==0) Type(new Rect(30,106,480,70),"Observe wildlife, inspect prints or write a note.",bodyText,Pine);
            for(int i=0;i<5 && i+pageOffset<n;i++)
                Type(new Rect(30,95+i*78,455,76),b.notes[n-1-i-pageOffset],bodyText,Dark);
            if(pageOffset+5<n && Button(30,498,126,"Older")) pageOffset+=5;
            if(pageOffset>0 && Button(170,498,126,"Newer")) pageOffset-=5;
            draft=GUI.TextField(new Rect(30,582,709,44),draft,84,GUI.skin.textField);
            if(Button(755,582,211,"Record note") && draft.Trim().Length>0)
            {Record(draft.Trim());draft="";pageOffset=0;}
            n=b.pictures.Count;
            if(n==0){Type(new Rect(512,123,430,66),"Camera   /   R to take a photograph",bold,Pine);return;}
            photo=Clamp(photo,0,n-1);
            string id=b.pictures[photo];
            if(loaded!=id)
            {
                loaded=id;
                if(printImage) Destroy(printImage);
                printImage=null;
                try
                {
                    string path=Path.Combine(Folder,id+".jpg");
                    if(File.Exists(path))
                    {
                        var img=new Texture2D(2,2);
                        if(img.LoadImage(File.ReadAllBytes(path))) printImage=img;
                        else Destroy(img);
                    }
                }
                catch(IOException){Say("Photo unavailable");}
            }
            var rect=new Rect(505,120,455,256);
            if(printImage) GUI.DrawTexture(rect,printImage,ScaleMode.ScaleToFit);
            else Type(rect,"Photo unavailable",bold,Copper);
            Type(new Rect(505,383,455,78),b.captions[photo],bodyText,Dark);
            if(Button(505,498,129,"Previous")) photo=(photo+n-1)%n;
            if(Button(819,498,137,"Next")) photo=(photo+1)%n;
            Type(new Rect(678,498,132,42),(photo+1)+" / "+n,bold,Pine);
        }
    }
}
