using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace SevenDaysNorth.Editor
{
    // Run with -batchmode -force-d3d11 -executeMethod SevenDaysNorth.Editor.WildernessChecks.Run.
    public static class WildernessChecks
    {
        static bool Preview => Environment.GetCommandLineArgs().Contains("-northPreview");
        const string Key="North.PlayCheck";
        public static void Run()
        {
            if(!Application.isBatchMode) return;
            ShaderUtil.allowAsyncCompilation=false;
            EditorSceneManager.OpenScene(Trailhead.WildernessPath);
            var root=Object.FindAnyObjectByType<Trailhead>();
            foreach(Trailhead.Detail quality in Preview ? System.Array.Empty<Trailhead.Detail>() : Enum.GetValues(typeof(Trailhead.Detail)))
            {
                root.quality=quality;
                root.Rebuild();
                var signature=Signature(root);
                root.Rebuild();
                if(signature!=Signature(root)) throw new Exception("Generation changed on second pass");
                Debug.Log("North QA "+quality+" "+signature);
            }
            root.quality=Trailhead.Detail.Low;
            root.Rebuild();
            SessionState.SetBool(Key,true);
            Resume();
            EditorApplication.delayCall+=()=>EditorApplication.isPlaying=true;
        }

        static string Signature(Trailhead root)
        {
            var filters=root.GetComponentsInChildren<MeshFilter>();
            var patches=root.GetComponentsInChildren<WaterBody>();
            if(patches.Length!=1 || patches[0].GetComponent<Collider>() || !patches[0].bed ||
               root.GetComponentsInChildren<MeshCollider>().Length!=1 ||
               root.GetComponentsInChildren<TrailSign>().Length!=1 ||
               root.GetComponentsInChildren<LODGroup>().Length<100 ||
               filters.Any(f=>!f.sharedMesh || f.sharedMesh.vertexCount==0))
                throw new Exception("Invalid wilderness contents");
            return filters.Length+" filters, "+filters.Sum(f=>f.sharedMesh.vertexCount)+" vertices";
        }

        [InitializeOnLoadMethod]
        static void Resume()
        {
            if(!Application.isBatchMode || !SessionState.GetBool(Key,false)) return;
            EditorApplication.update-=Check;
            EditorApplication.update+=Check;
        }


        static void Check()
        {
            if(!EditorApplication.isPlaying || !Application.isPlaying || Time.frameCount<15) return;

            SessionState.SetBool(Key,false);
            EditorApplication.update-=Check;
            try
            {
                ShaderUtil.allowAsyncCompilation=false;
                var camera=Camera.main;
                var player=Object.FindAnyObjectByType<Trailhead>().GetComponentInChildren<Hiker>();
                Debug.Log("North QA "+SystemInfo.graphicsDeviceName+" "+SystemInfo.graphicsDeviceType);
                if (!player) throw new Exception("Missing Hiker");
                Debug.Log($"North QA player={player.transform.position} audio={player.GetComponents<AudioSource>().Length} sky={RenderSettings.skybox} focus={player.GetComponent<Focus>()}");
                if(!Physics.Raycast(player.transform.position+Vector3.up,Vector3.down,1.5f) ||
                    !player.GetComponent<Focus>() ||
                    player.GetComponents<AudioSource>().Length!=5 || !RenderSettings.skybox)
                    throw new Exception("Spawn, audio, sky or focus failed");
                // A batch player may have no keyboard or captured cursor, so exercise the actual capsule.
                player.GetComponent<CharacterController>().Move(Vector3.down*.4f);
                if(!player.Grounded) throw new Exception("Capsule missed the trail");
                Debug.Log("North QA grounded="+player.Grounded+" instanced="+(Object.FindAnyObjectByType<Trailhead>().GetComponentInChildren<TreeBatches>()!=null));
                var marker=player.GetComponentInParent<Trailhead>().GetComponentInChildren<TrailSign>();
                Vector3 direction=marker.transform.position-camera.transform.position;
                if(!Physics.Raycast(camera.transform.position,direction,out var hit,3.5f) ||
                    hit.collider.GetComponent<TrailSign>()!=marker) throw new Exception("Trail sign blocked");
                var kitPlayer=player.GetComponent<Backpack>();
                var equipment=kitPlayer.Hands;
                if(Preview)
                {
                    kitPlayer.Use(Gear.Light);
                    for(int i=0;i<24;i++) kitPlayer.Animate(.033f,0,false);
                    Capture(camera,"Grip");
                    equipment.Present(kitPlayer.State,kitPlayer.Settings,.4f,0,true,false);
                    Capture(camera,"GripClose");

                    if(!equipment.Illuminating || kitPlayer.Action.Busy || !equipment.Raised)
                        throw new Exception("Flashlight grip or switch failed");
                    kitPlayer.Use(Gear.Light);
                    kitPlayer.Animate(.05f,0,true);
                    kitPlayer.CancelAction();
                    if(!kitPlayer.State.beam) throw new Exception("Early switch event");

                    kitPlayer.Equip(Gear.None);
                    kitPlayer.Animate(.35f,0,false);
                    if(equipment.Visible!=Gear.None || equipment.Illuminating)
                        throw new Exception("Stow failed");
                    foreach(var g in new[]{Gear.Compass,Gear.Map,Gear.Journal})
                    {
                        kitPlayer.Equip(g);
                        for(int i=0;i<32;i++) kitPlayer.Animate(.033f,0,false);
                        Capture(camera,"Held"+g);
                        kitPlayer.Animate(.4f,0,true);
                        Capture(camera,"Read"+g);
                    }
                    kitPlayer.Use(Gear.Journal);
                    kitPlayer.Animate(.28f,0,true);
                    Capture(camera,"PageTurn");
                    kitPlayer.Animate(.3f,0,true);
                    if(kitPlayer.State.page!=1 || kitPlayer.Action.Busy) throw new Exception("Journal turn failed");
                    CheckSupplies(kitPlayer,camera);
                    CheckPickup(kitPlayer,camera);
                    Debug.Log("North QA grip, paper and supply checks passed");
                    EditorApplication.Exit(0);
                    return;
                }
                // Compare both states before any repeated camera submissions in Capture.
                player.GetComponentInParent<Trailhead>().GetComponentInChildren<TreeBatches>()?.Submit();
                Benchmark(camera,"stowed");
                kitPlayer.Equip(Gear.Map);
                for(int i=0;i<20;i++) kitPlayer.Animate(.033f,0,false);
                Benchmark(camera,"map");
                kitPlayer.Equip(Gear.None);
                equipment.Present(kitPlayer.State,kitPlayer.Settings,.4f,0,false,false);
                Capture(camera,"Spawn");
                camera.transform.SetPositionAndRotation(new Vector3(7.4f,2.3f,4),Quaternion.Euler(4,77,0));
                Capture(camera,"Lake");
                foreach(string name in new[]{"NorthGrove","NorthLake","NorthSky","NorthFacets","NorthGear","NorthSleeve"})
                {
                    Shader shader=Resources.Load<Shader>(name);
                    if(!shader || !shader.isSupported || ShaderUtil.ShaderHasError(shader))
                        throw new Exception("Shader error "+name);
                }
                CheckWater(player);
                CheckTrip(player,camera);
                Debug.Log("North QA passed");
                EditorApplication.Exit(0);
            }
            catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}
        }

        static void CheckPickup(Backpack pack,Camera camera)
        {
            var root=pack.GetComponentInParent<Trailhead>();
            var target=root.GetComponentsInChildren<FieldStop>().Single(x=>x.food);
            var item=target.GetComponent<Collider>();
            var focus=pack.GetComponent<Focus>();
            Vector3 position=camera.transform.localPosition;
            var rotation=camera.transform.localRotation;
            Vector3 p=item.bounds.center;
            if(camera!=focus.eyes || !camera.isActiveAndEnabled || !focus.enabled ||
                !item.enabled || item.isTrigger || (Physics.DefaultRaycastLayers & (1<<item.gameObject.layer))==0)
                throw new Exception("Inactive pickup, layer or camera");
            // Move the controller with the eyes. A detached test camera misses self-occlusion.
            var feet=pack.transform.position;
            void Approach(float metres)
            {
                pack.transform.position=p+new Vector3(0,-.43f,-metres);
                camera.transform.localPosition=Vector3.up*1.65f;
                camera.transform.LookAt(p);
                Physics.SyncTransforms();
            }
            Approach(2.25f);
            if(focus.CanReach(item)) throw new Exception("Pickup beyond range");
            foreach(float metres in new[]{1.99f,.65f,1.18f})
            {
                Approach(metres);
                if(!focus.CanReach(item)) throw new Exception("Hiker occluded pickup at "+metres);
            }
            Vector3 eye=camera.transform.position;
            Vector3 aim=camera.transform.forward;
            if(focus.Find(eye,aim)!=item || focus.Find(eye,(aim+Vector3.up*.10f).normalized)!=item ||
                focus.Find(eye,Vector3.right)==item || focus.Find(eye-aim*1.5f,aim)==item)
                throw new Exception("Pickup aim or range");
            var blocker=new GameObject("QA obstruction");
            blocker.transform.position=(p+eye)/2;
            var wall=blocker.AddComponent<BoxCollider>();
            Physics.SyncTransforms();
            if(focus.Find(eye,aim)==item) throw new Exception("Pickup through obstruction");
            wall.enabled=false;
            int before=pack.State.counts[(int)Gear.Food];
            float kg=pack.State.Weight(pack.Kit);
            if(!pack.ReachFor(item) || pack.ReachFor(item)) throw new Exception("Duplicate reach");
            for(int i=0;i<50 && pack.Action.Phase<.28f;i++) pack.Animate(.025f,0,false);
            // Stop before the transfer even if another item had to be lowered.
            if(pack.Action.Committed) throw new Exception("Reach committed too early");
            camera.transform.forward=Vector3.right;
            for(int i=0;i<34;i++) pack.Animate(.025f,0,false);
            if(!target.gameObject.activeSelf || pack.State.pickedUp) throw new Exception("Lost sight");
            camera.transform.forward=aim;
            if(!pack.ReachFor(item)) throw new Exception("Pickup retry");
            for(int i=0;i<50 && pack.Action.Phase<.39f;i++) pack.Animate(.025f,0,false);
            Capture(camera,"Reach");
            for(int i=0;i<11;i++) pack.Animate(.025f,0,false);
            Capture(camera,"Grasp");
            for(int i=0;i<40;i++) pack.Animate(.025f,0,false);
            if(target.gameObject.activeSelf || pack.ReachFor(item) || pack.State.counts[(int)Gear.Food]!=before+1 ||
                pack.State.Weight(pack.Kit)<=kg || !pack.State.pickedUp) throw new Exception("Pickup transfer");
            Object.Destroy(blocker);
            pack.transform.position=feet;
            Physics.SyncTransforms();
            camera.transform.SetLocalPositionAndRotation(position,rotation);
            Debug.Log("North QA contextual pickup passed");
        }

        static void CheckSupplies(Backpack pack,Camera camera)
        {
            void Step(int n) { for(int i=0;i<n;i++) pack.Animate(.025f,0,false); }
            void WaitForGrip()
            {
                for(int i=0;i<55 && pack.Action.Phase==0;i++) Step(1);
                if(pack.Action.Phase==0) throw new Exception("No timed grip");
            }
            var state=pack.State;
            var previous=state.held;
            int count=state.counts[(int)Gear.Food];
            state.nutrition=42;
            pack.Use(Gear.Food);
            WaitForGrip();
            Step(12);
            Capture(camera,"Unwrap");
            pack.CancelAction();
            if(state.counts[(int)Gear.Food]!=count || state.nutrition!=42)
                throw new Exception("Early bite");
            pack.Use(Gear.Food);
            WaitForGrip();
            Step(24);
            Capture(camera,"ReadyToEat");
            pack.Use(Gear.Food);
            Step(22);
            pack.CancelAction();
            Step(40);
            if(state.counts[(int)Gear.Food]!=count-1 || state.nutrition!=66 ||
                pack.Hands.Visible!=previous) throw new Exception("Bite transfer");
            state.hydration=61;
            int ml=state.waterMl;
            pack.Use(Gear.Bottle);
            WaitForGrip();
            Step(25);
            Capture(camera,"Uncap");
            if(state.waterMl!=ml) throw new Exception("Early sip");
            Step(20);
            Capture(camera,"Drink");
            Step(42);
            Capture(camera,"Recap");
            if(pack.Action.Busy || state.waterMl!=ml-200 || state.hydration!=74)
                throw new Exception("Sip transfer");
            Debug.Log("North QA supply events passed");
        }

        static void CheckTrip(Hiker hiker,Camera camera)
        {
            void Require(bool ok,string what)
            {
                if(!ok) throw new Exception("Backpack check failed / "+what);
            }
            var pack=hiker.GetComponent<Backpack>();
            var cfg=pack.Settings;
            var kit=pack.Kit;
            var state=pack.Fresh();
            Require(cfg.keys.Valid() && !new Bindings{map=UnityEngine.InputSystem.Key.W}.Valid(),"keys");
            Require(state.Valid(kit,cfg) && kit.items.Length==14,"inventory");
            float weight=state.Weight(kit);
            for(int i=0;i<4;i++){ state.nutrition=30; Require(state.Eat(cfg),"consume"); }
            Require(!state.Eat(cfg) && !state.Add(Gear.Food,-1,kit) && !state.Add(Gear.Food,99,kit),"limits");
            Require(state.Weight(kit)<weight && !state.Equip(Gear.Tent),"load and placeholder");
            state.Equip(Gear.Bottle);
            Require(state.Drink(cfg) && state.waterMl==800 && state.hydration>80 && !state.Collect(cfg),"drink");
            state.waterMl=0;
            Require(state.Collect(cfg) && state.untreated && !state.Drink(cfg),"untreated");
            state.Tick(20,true,true,weight,cfg);
            Require(state.tired && state.stamina==0 && state.energy<90,"sprint");
            state.Tick(10,false,false,weight,cfg);
            Require(!state.tired && state.stamina>0,"rest");
            state.Equip(Gear.Light);
            state.beam=true;
            state.battery=.5f;
            state.Tick(1,false,false,weight,cfg);
            Require(!state.beam && state.battery==0,"battery");
            Require(FieldPaper.Bearing(90,0)==90 && FieldPaper.Bearing(5,15)==350 &&
                FieldPaper.MapPixel(FieldPaper.Lake)==new Vector2(420,372),"navigation");
            state=pack.Fresh();
            Require(pack.Restore(state),"reset");
            pack.TogglePack();
            Require(pack.Blocked && Cursor.lockState==CursorLockMode.None,"input captured by pack");
            pack.TogglePack();
            Require(!pack.Blocked,"pack closed");
            var stops=hiker.GetComponentInParent<Trailhead>().GetComponentsInChildren<FieldStop>();
            Require(stops.Length==2,"stops");
            foreach(var stop in stops)
            {
                var collider=stop.GetComponent<BoxCollider>();
                Vector3 origin=collider.bounds.center+new Vector3(0,.9f,-1.7f);
                Require(Physics.Raycast(origin,collider.bounds.center-origin,out var first,3.5f)
                    && first.collider==collider,"unobstructed stop");
            }
            CheckPickup(pack,camera);
            pack.Use(Gear.Bottle);
            for(int i=0;i<85;i++) pack.Animate(.033f,0,false);
            Require(state.waterMl==800,"bottle use");
            pack.Discover(2);
            pack.Equip(Gear.Journal);
            pack.Use(Gear.Journal);
            for(int i=0;i<44;i++) pack.Animate(.033f,0,false);
            var storage=new TrekSave("Library/NorthSaveTest");
            Require(pack.Save(storage) && pack.Save(storage),"save and replace");
            var saved=storage.Read(kit,cfg);
            Require(saved!=null && saved.page==1 && saved.held==Gear.Journal && saved.pickedUp &&
                saved.counts[(int)Gear.Food]==5 && saved.waterMl==800 && saved.hydration==93 &&
                saved.discoveries==2 && pack.Restore(saved),"restore");
            var collected=stops.Single(s=>s.food);
            Require(!collected.gameObject.activeSelf && !pack.ReachFor(collected.GetComponent<Collider>()),
                "pickup restored twice");
            var checkpoint=new TrekSave("Library/ActionSaveTest");
            pack.State.nutrition=36;
            pack.Use(Gear.Food);
            for(int i=0;i<40 && pack.Action.Phase<.27f;i++) pack.Animate(.033f,0,false);
            Require(pack.Save(checkpoint) && pack.Restore(checkpoint.Read(kit,cfg)) &&
                !pack.Action.Busy && pack.State.counts[(int)Gear.Food]==5 && pack.State.nutrition==36,
                "pre-event save");
            pack.Use(Gear.Food);
            for(int i=0;i<70 && !pack.Action.Committed;i++) pack.Animate(.033f,0,false);
            Require(pack.Save(checkpoint) && pack.Restore(checkpoint.Read(kit,cfg)) && !pack.Action.Busy,
                "post-event save");
            for(int i=0;i<70;i++) pack.Animate(.033f,0,false);
            Require(pack.State.counts[(int)Gear.Food]==4 && pack.State.nutrition==60 &&
                !collected.gameObject.activeSelf,"post-event replay");
            Debug.Log("North QA action save boundaries passed");
            state.version=2;
            Require(!pack.Restore(state),"future save");
            state.version=1;
            state.position=FieldPaper.Lake;
            Require(!pack.Restore(state),"unsafe load");
            state.counts[0]=-1;
            Require(!state.Valid(kit,cfg),"negative inventory");
            var hands=pack.Hands;
            foreach(var item in new[]{Gear.Map,Gear.Compass,Gear.Bottle,Gear.Light,Gear.Journal})
            {
                pack.Equip(item);
                if(item==Gear.Light) pack.Use(item);
                for(int i=0;i<25;i++) pack.Animate(.033f,0,true);
                Require(hands.Visible==item && hands.Raised && hands.Illuminating==(item==Gear.Light),"equip "+item);
                Capture(camera,item.ToString());
                if(item==Gear.Map)
                {
                    cfg.showPosition=true;
                    hands.Present(pack.State,cfg,.05f,0,true,false);
                    Capture(camera,"Locator");
                    cfg.showPosition=false;

                }
                if(item==Gear.Light)
                {
                    var lamp=hands.GetComponentInChildren<Light>();
                    lamp.shadows=LightShadows.Hard;
                    var root=hiker.GetComponentInParent<Trailhead>();
                    root.BeamShadows(true);
                    Capture(camera,"Beam");
                    root.BeamShadows(false);
                    lamp.shadows=LightShadows.None;
                }
            }
            pack.Equip(Gear.None);
            hands.Present(pack.State,cfg,.4f,0,false,false);
            Require(hands.Visible==Gear.None,"stow");
            Require(!ShaderUtil.ShaderHasError(Resources.Load<Shader>("NorthGrove")),"beam shader");
            Require(!ShaderUtil.ShaderHasError(Resources.Load<Shader>("NorthGear")),"equipment shader");
            CheckSupplies(pack,camera);
            Debug.Log("North QA backpack passed");
        }

        // Small comparative render sample. Synchronous readback is not gameplay FPS.
        static void Benchmark(Camera camera,string label)
        {
            var rt=RenderTexture.GetTemporary(1280,720,24);
            var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
            var previous=RenderTexture.active;
            try
            {
                camera.targetTexture=rt;
                var timer=new System.Diagnostics.Stopwatch();
                for(int i=0;i<14;i++)
                {
                    if(i==2) timer.Start();
                    camera.Render();
                    RenderTexture.active=rt;
                    pixel.ReadPixels(new Rect(0,0,1,1),0,0);
                }
                timer.Stop();
                Debug.Log($"North QA {label} render + readback {timer.Elapsed.TotalMilliseconds/12:F2} ms");
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(rt);
                Object.Destroy(pixel);
            }
        }

        static void CheckWater(Hiker player)
        {
            var capsule=player.GetComponent<CharacterController>();
            var patch=player.GetComponentInParent<Trailhead>().GetComponentInChildren<WaterBody>();
            var wade=player.Water;
            Vector3 center=new Vector3(20,0,6);
            if(patch.DepthAt(center)<3.5f || !float.IsFinite(patch.DepthAt(center)))
                throw new Exception("Missing lake basin");
            void Place(Vector3 point)
            {
                capsule.enabled=false;
                capsule.transform.position=point;
                capsule.enabled=true;
                Physics.SyncTransforms();
            }

            foreach(var outward in new[]{Vector3.left,Vector3.right,Vector3.forward,Vector3.back})
            {
                float radius=outward.x==0?17:12;
                Vector3 bank=center+outward*(radius+1.4f);
                if(!patch.bed.Raycast(new Ray(bank+Vector3.up*6,Vector3.down),out var hit,12))
                    throw new Exception("Missing shore");
                Place(hit.point+Vector3.up*.14f);
                capsule.Move(Vector3.down*.45f);
                bool entered=false,slow=false;
                int rescues=wade.Recoveries;
                for(int i=0;i<140;i++)
                {
                    wade.Move(-outward,false,true,-3,i%19==0?.24f:1f/30);
                    if(wade.Depth>wade.Limit+.001f || player.transform.position.y<-.84f)
                        throw new Exception("Crossed wading limit");
                    entered |= wade.Wet && player.transform.position.y<-.15f;
                    slow |= wade.Depth>.4f && wade.Speed(false,true)==wade.Speed(false,false)
                        && wade.Speed(false,false)<2.5f;
                }
                Debug.Log($"North QA bank={outward} depth={wade.Depth:F3} feet={player.transform.position.y:F3} rescues={wade.Recoveries-rescues}");
                if(!entered || !slow || wade.Depth<wade.Limit-.09f || rescues!=wade.Recoveries)
                    throw new Exception("Wading or depth stop failed");
                var pack=player.GetComponent<Backpack>();
                pack.Equip(Gear.Bottle);
                pack.State.waterMl=0;
                pack.State.untreated=false;
                pack.Fill();
                for(int j=0;j<52;j++) pack.Animate(.033f,0,false);
                if(!pack.State.untreated || pack.State.Drink(pack.Settings))
                    throw new Exception("Unsafe lake refill");
                for(int i=0;i<150 && wade.Depth>0;i++)
                    wade.Move(outward,false,false,-3,1f/30);
                if(wade.Wet || wade.Depth!=0 || rescues!=wade.Recoveries)
                    throw new Exception("Could not return to bank");
            }
            Place(center+Vector3.down*4);
            wade.Move(Vector3.zero,false,false,-3,.033f);
            if(wade.Recoveries!=1 || patch.DepthAt(player.transform.position)>0)
                throw new Exception("Failed dry ground recovery");
            Debug.Log("North QA water passed");
        }

        static void Capture(Camera camera,string label)
        {
            var rt=RenderTexture.GetTemporary(864,486,24);
            var before=RenderTexture.active;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=rt;
                Object.FindAnyObjectByType<Trailhead>().GetComponentInChildren<TreeBatches>()?.Submit();
                camera.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                File.WriteAllBytes("Library/North"+label+".png",image.EncodeToPNG());
                if(image.GetPixels32().Count(p=>p.r>235 && p.b>235 && p.g<35)>100)
                    throw new Exception("Possible shader error in "+label);
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=before;
                RenderTexture.ReleaseTemporary(rt);
                Object.Destroy(image);
            }
        }
    }
}
