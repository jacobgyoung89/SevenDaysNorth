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
        internal float eyeBlend;
        void FrameShot()
        {
            var cam=models[Gear.Camera].transform;
            cam.gameObject.SetActive(eyeBlend<.87f);
            if(eyeBlend>=.87f) return;
            float t=SmoothStep(0,1,eyeBlend/.87f);
            cam.SetLocalPositionAndRotation(new Vector3(0,-.14f*(1-t)-(1-lift)*.55f,.322f-.25f*t),
                Quaternion.Euler(-16*(1-t),9*(1-t),0));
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
            var book=State.book??=new Notebook();
            book.pictures??=new System.Collections.Generic.List<string>();
            book.captions??=new System.Collections.Generic.List<string>();
            book.subjects??=new System.Collections.Generic.List<WildlifePhoto>();
            book.notes??=new System.Collections.Generic.List<string>();
            var cam=hiker.eyes;
            int width=Clamp(Settings.photoWidth,480,1920);
            float aspect=cam.aspect;
            int height=RoundToInt(width/aspect);
            if(height>2160){height=2160;width=RoundToInt(height*aspect);}
            var rt=RenderTexture.GetTemporary(width,Max(1,height),24);
            var before=RenderTexture.active;
            var target=cam.targetTexture;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            var gear=cam.GetComponentsInChildren<Renderer>();
            var prior=System.Array.ConvertAll(gear,r=>r.forceRenderingOff);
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
                var subject=Subject(cam,rt,image,id);
                File.WriteAllBytes(Path.Combine(dir,id+".jpg"),image.EncodeToJPG(91));
                book.pictures.Add(id);
                if(subject!=null)
                {
                    book.subjects.Add(subject);
                    book.photographed|=1<<(int)subject.species;
                    book.seen|=1<<(int)subject.species;
                }
                Record("Photograph "+book.pictures.Count+(subject==null?"":"   /   "+subject.species+"   "+subject.distance.ToString("F1")+" m"));
                book.captions.Add(book.notes[book.notes.Count-1]);
                if(subject!=null) Report("PhotoWildlife",subject.species.ToString());
                PhotographLandmarks(cam);
                flash=Time.unscaledTime+.16f;
                Cue(click);Say("Photo saved   /   N Field journal");
                return true;
            }
            catch(System.Exception ex) when(ex is IOException || ex is System.UnauthorizedAccessException)
            {
                Debug.LogWarning(ex.ToString());
                Say("Could not save photo");return false;
            }
            finally
            {
                for(int i=0;i<gear.Length;i++) if(gear[i]) gear[i].forceRenderingOff=prior[i];
                cam.targetTexture=target; RenderTexture.active=before;
                RenderTexture.ReleaseTemporary(rt); Destroy(image);
            }
        }
        void Album()
        {
            var b=State.book;
            // Share the notebook tabs and existing photo index.
            int n=b.notes.Count;
            pageOffset=Clamp(pageOffset,0,Max(0,n-1));
            if(n==0) Type(new Rect(30,106,480,70),"Observe wildlife, inspect prints or write a note.",bodyText,Pine);
            for(int i=0;i<5 && i+pageOffset<n;i++)
                Type(new Rect(30,95+i*78,455,76),b.notes[n-1-i-pageOffset],bodyText,Dark);
            if(pageOffset+5<n && Button(30,498,126,"Older")) pageOffset+=5;
            if(pageOffset>0 && Button(170,498,126,"Newer")) pageOffset-=5;
            GUI.SetNextControlName("fieldNote");
            draft=GUI.TextField(new Rect(30,582,709,44),draft,84,GUI.skin.textField);
            if(Button(755,582,211,"Record note") && draft.Trim().Length>0)
            {Record(draft.Trim());draft="";pageOffset=0;}
            n=b.pictures.Count;
            if(n==0){Type(new Rect(512,123,430,66),"P  Camera   /   Right click to aim   /   Left click to shoot",bold,Pine);return;}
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
