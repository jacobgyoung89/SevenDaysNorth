using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Profiling;
using Unity.Profiling;
using static UnityEngine.Vector3;

namespace SevenDaysNorth.Editor
{
    // Run only in an isolated graphics-enabled batch project. Never save the scene.
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static partial class FallsReview
    {
        const string Key="North.FallsReview";
        static int shot,frame,last,rendered;
        static bool walking;
        static void CountFrame(UnityEngine.Rendering.ScriptableRenderContext context,Camera camera)
        {
            if(camera==Camera.main)rendered++;
        }
        static void WalkSample()
        {
            var camera=valley.Walker.GetComponent<Hiker>().eyes;
            var body=valley.Walker;
            if(frame==0)
            {
                if(!walking)
                {
                    walking=true;
                    UnityEngine.Rendering.RenderPipelineManager.endCameraRendering+=CountFrame;
                }
                int width=shot==Views.Length?960:1280;
                camera.targetTexture=null;
                target.Release();
                UnityEngine.Object.Destroy(target);
                target=new RenderTexture(width,width*9/16,24);
                camera.targetTexture=target;
                valley.enabled=true;
                valley.lightStudy=ValleyBlockout.Study.Midday;
                valley.Visit(3);
                body.GetComponent<Hiker>().enabled=true;
                camera.enabled=true;
                body.transform.rotation=Quaternion.LookRotation(new Vector3(-20,0,9));
                rendered=0;
            }
            body.Move(body.transform.forward*.037f+down*.065f);
            if(++frame==16)
            {
                rendered=0;
                start=EditorApplication.timeSinceStartup;
            }
            if(frame<112)return;
            double elapsed=EditorApplication.timeSinceStartup-start;
            Debug.Log($"MILL WALK {target.width} rendered {rendered} in {elapsed:F3}s, {rendered/elapsed:F1} FPS, draws {UnityStats.drawCalls}, recoveries {valley.Recoveries}, finish {body.transform.position}");
            frame=0;
            if(++shot<Views.Length+2)return;
            UnityEngine.Rendering.RenderPipelineManager.endCameraRendering-=CountFrame;
            Finish();
        }
        static void Finish()
        {
            SessionState.SetBool("North.MillStudy",false);
            SessionState.SetBool(Key,false);
            EditorApplication.update-=Step;
            draws.Dispose();
            EditorApplication.Exit(0);
        }
        static double start;
        static Action<Vector3> submit;
        static ProfilerRecorder draws=default;
        static RenderTexture target;
        static ValleyBlockout valley;
        static readonly string[] Names={"Overlook","Trail","Bank","Crib","Vista","Morning","Golden","Sunset","Cloud","Night","Low","High"};
        static bool Mill=>SessionState.GetBool("North.MillStudy",false);
        static (string name,Vector3 eye,Vector3 aim)[] Views=new (string,Vector3,Vector3)[]{
            ("Falls",new Vector3(-54f,0f,-659f),new Vector3(44f,27.51f,-698f)),
            ("South",new Vector3(40f,0f,-512f),new Vector3(105f,23f,-512f)),
            ("River",new Vector3(105f,23.75f,-512f),new Vector3(147f,18f,-470f)),
            ("Approach",new Vector3(281f,0f,-434f),new Vector3(300f,27f,-399f)),
            ("Mill",new Vector3(313f,0f,-418f),new Vector3(300f,27f,-399f)),
            ("Aisle",new Vector3(300f,25.65f,-400f),new Vector3(299f,26.7f,-390f)),
            ("Saw",new Vector3(301f,25.76f,-394f),new Vector3(297.7f,25.6f,-391f)),
            ("Steam",new Vector3(305f,26.32f,-392f),new Vector3(306.5f,26.36f,-387f)),
            ("Drive",new Vector3(300.6f,25.58f,-398f),new Vector3(305f,26.14f,-394f)),
            ("Yard",new Vector3(361f,0f,-380f),new Vector3(369f,27f,-393f)),
            ("Wharf",new Vector3(242f,21f,-402f),new Vector3(266f,22f,-394f)),
            ("Bunks",new Vector3(340f,26.1f,-354f),new Vector3(337f,25.9f,-347f)),
            ("Mess",new Vector3(350f,25.16f,-331f),new Vector3(347f,24.36f,-326f)),
            ("Office",new Vector3(340.25f,27.15f,-406f),new Vector3(338.5f,26.64f,-402f)),
            ("Forge",new Vector3(340f,26.67f,-381f),new Vector3(337f,26.28f,-374f)),
            ("Trestle",new Vector3(358f,23.71f,-280f),new Vector3(295f,22.2f,-280f)),
            ("West",new Vector3(85f,0f,-451f),new Vector3(97f,24f,-416f)),
            ("Barracks",new Vector3(339f,0f,-365f),new Vector3(340f,26.4f,-354f)),
            ("Kitchen",new Vector3(355f,0f,-342f),new Vector3(350f,25.5f,-331f)),
            ("Cabin",new Vector3(330f,0f,-417f),new Vector3(340f,27f,-408f)),
            ("Smithy",new Vector3(328f,0f,-395f),new Vector3(340f,26.6f,-382f)),
            ("Ties",new Vector3(312f,20.1f,-295f),new Vector3(290f,22f,-280f)),
            ("Truss",new Vector3(88f,20.1f,-532f),new Vector3(109f,23f,-512f)),
            ("DuskMill",new Vector3(313f,0f,-418f),new Vector3(300f,27f,-399f)),
            ("DuskYard",new Vector3(361f,0f,-380f),new Vector3(369f,27f,-393f)),
            ("DuskSaw",new Vector3(301f,25.76f,-394f),new Vector3(297.7f,25.6f,-391f)),
            ("DuskTruss",new Vector3(88f,20.1f,-532f),new Vector3(109f,23f,-512f)),
            ("DuskTrestle",new Vector3(358f,23.71f,-280f),new Vector3(295f,22.2f,-280f))
        };
        public static void Settlement()
        {
            if(!Application.isBatchMode)return;
            SessionState.SetBool("North.MillStudy",true);
            Run();
        }
        public static void Run()
        {
            if(!Application.isBatchMode)return;
            EditorSceneManager.OpenScene(ValleyBlockout.ScenePath);
            SessionState.SetBool(Key,true);
            Resume();
            EditorApplication.delayCall+=()=>EditorApplication.isPlaying=true;
        }
        [InitializeOnLoadMethod]
        static void Resume()
        {
            if(!SessionState.GetBool(Key,false))return;
            EditorApplication.update-=Step;
            EditorApplication.update+=Step;
        }
        static void Pose(Camera cam)
        {
            var w=valley.Walker;
            w.GetComponent<Hiker>().enabled=false;
            w.enabled=false;
            if(Mill)
            {
                var view=Views[shot];
                var foot=valley.Ground(view.eye);
                var eye=view.eye.y==0?foot+up*1.74f:view.eye;
                w.transform.position=eye-up*1.65f;
                cam.transform.localPosition=up*1.65f;
                cam.transform.LookAt(view.aim);
                valley.environment=ValleyBlockout.Foliage.Medium;
                var study=typeof(ValleyBlockout).GetField("lightStudy");
                if(study!=null)study.SetValue(valley,Enum.ToObject(study.FieldType,view.name.StartsWith("Dusk")?2:0));
                return;
            }
            var p=shot switch {
                1=>new Vector3(-106,0,-676.57f),
                2=>new Vector3(-31,0,-676),
                3=>new Vector3(-86,0,-669.8f),
                4=>new Vector3(-26,0,-674),
                _=>new Vector3(-54,0,-659)};
            w.transform.position=valley.Ground(p)+up*.09f;
            cam.transform.localPosition=up*(shot==4?9:1.65f);
            var aim=shot switch {
                1=>valley.Ground(new Vector3(-92,0,-672))+up,
                2=>new Vector3(23,18,-676),
                3=>valley.Ground(new Vector3(-81,0,-664))+up*.8f,
                4=>new Vector3(46,23,-692),
                _=>cam.transform.position+new Vector3(98,0,-39)};
            cam.transform.LookAt(aim);
            valley.environment=shot==10?ValleyBlockout.Foliage.Low:shot==11?ValleyBlockout.Foliage.High:ValleyBlockout.Foliage.Medium;
            var key=typeof(ValleyBlockout).GetField("lightStudy");
            if(key!=null)key.SetValue(valley,Enum.ToObject(key.FieldType,shot>=5 && shot<=9?shot-4:0));
        }
        static void Step()
        {
            if(!Application.isPlaying || Time.frameCount<12 || Time.frameCount==last)return;
            last=Time.frameCount;
            try
            {
                if(Mill && shot>=Views.Length){WalkSample();return;}
                var cam=target?valley.Walker.GetComponent<Hiker>().eyes:Camera.main;
                if(!target)
                {
                    ShaderUtil.allowAsyncCompilation=false;
                    valley=UnityEngine.Object.FindAnyObjectByType<ValleyBlockout>();
                    // Editor updates run outside LateUpdate. Submit exactly once for this manual camera.
                    valley.enabled=false;
                    var method=typeof(ValleyBlockout).GetMethod("BasinLight",
                        System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
                    submit=(Action<Vector3>)method.CreateDelegate(typeof(Action<Vector3>),valley);
                    draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
                    target=new RenderTexture(960,540,24);
                    cam.targetTexture=target;
                    cam.aspect=960f/540;
                    cam.enabled=false;
                    Directory.CreateDirectory(Mill?"MillFrames":"Frames");
                }
                if(frame==0)Pose(cam);
                submit(valley.Walker.transform.position);
                cam.Render();
                frame++;
                if(frame==16)start=EditorApplication.timeSinceStartup;
                if(frame<64)return;
                double ms=(EditorApplication.timeSinceStartup-start)*1000/48;
                var name=Mill?Views[shot].name:Names[shot];
                Debug.Log($"FALLS {name} {1000/ms:F1} FPS {ms:F2} ms draws {Math.Max(UnityStats.drawCalls,draws.Valid?draws.LastValue:0)} MiB {Profiler.GetTotalAllocatedMemoryLong()/1048576} instances {valley.VisibleInstances} at {cam.transform.position}");
                var old=RenderTexture.active;
                RenderTexture.active=target;
                var tex=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
                tex.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                File.WriteAllBytes((Mill?"MillFrames/":"Frames/")+name+".png",tex.EncodeToPNG());
                UnityEngine.Object.Destroy(tex);
                RenderTexture.active=old;
                frame=0;
                if(++shot==(Mill?Views.Length:typeof(ValleyBlockout).GetField("lightStudy")==null?5:Names.Length))
                {
                    if(!Mill)Finish();
                }
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
    }
}
