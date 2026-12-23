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
            foreach(Trailhead.Detail quality in Preview || Environment.GetCommandLineArgs().Contains("-northCamp") ? System.Array.Empty<Trailhead.Detail>() : Enum.GetValues(typeof(Trailhead.Detail)))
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
                CheckFoundation(player.GetComponent<Backpack>());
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
                bool riverOnly=Environment.GetCommandLineArgs().Contains("-northRiver");
                if(!riverOnly) CheckKayak(kitPlayer,camera);
                CheckRiver(kitPlayer,camera);
                if(riverOnly){EditorApplication.Exit(0);return;}
                if(Environment.GetCommandLineArgs().Contains("-northBoat")){EditorApplication.Exit(0);return;}
                if(Environment.GetCommandLineArgs().Contains("-northCamp"))
                {
                    CheckCamp(kitPlayer,camera);
                    EditorApplication.Exit(0);
                    return;
                }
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
                var clock=kitPlayer.Fresh();
                clock.Tick(300,false,false,0,kitPlayer.Settings);
                if(clock.Clock!=540 || clock.WorldDay!=1) throw new Exception("World clock");
                clock.minutes=960;
                if(clock.WorldDay!=2 || clock.Clock!=0) throw new Exception("Midnight");
                if(!kitPlayer.Restore(clock)) throw new Exception("Restore time");
                kitPlayer.SendMessage("SkyTime");
                kitPlayer.Equip(Gear.Watch);
                for(int i=0;i<26;i++) kitPlayer.Animate(.04f,0,false);
                if(!equipment.Raised || equipment.Visible!=Gear.Watch || Shader.GetGlobalFloat("_NorthNight")<.95f)
                    throw new Exception("Night watch");
                Capture(camera,"Watch");
                Debug.Log("North QA clock passed");
                CheckCamp(kitPlayer,camera);
                Debug.Log("North QA passed");
                EditorApplication.Exit(0);
            }
            catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}
        }

        static void CheckFoundation(Backpack b)
        {
            void Expect(bool ok,string label)
            {
                if(!ok)throw new Exception("Campaign "+label);
            }
            var plan=JsonUtility.FromJson<Itinerary>(Resources.Load<TextAsset>("Journey").text);
            plan.Validate();
            var day=plan.Day(1);
            var state=new Journey();
            Expect(b.DevChapter.day==1 && b.State.journey.Current(b.DevChapter)?.id=="arrival" &&
                b.State.journey.Ready(b.DevChapter,b.DevChapter.Objective("begin")),"opening");
            float duration=plan.titleSeconds;
            Expect(day.dayLabel=="DAY ONE" && day.title=="The Beginning" && day.location=="Tahquamenon Falls" &&
                plan.gameTitle=="SEVEN DAYS NORTH" && plan.region=="Upper Peninsula, Michigan" &&
                duration>0 && b.ShowingTitle,"day title initialization");
            Expect(Backpack.TitleOpacity(0,duration)==0 && Backpack.TitleOpacity(duration*.5f,duration)==1 &&
                Backpack.TitleOpacity(duration,duration)==0 && Backpack.TitleOpacity(.2f,duration)>0 &&
                Backpack.TitleOpacity(.2f,duration)<1,"day title fade");
            Debug.Log("North QA title state and fade passed. Batch GUI repaint observed = "+b.TitleDrawn);
            Expect(!state.Credit(day,"DiscoverLandmark","bend",null),"out of order");
            Expect(!plan.Advance(state),"locked chapter");
            state.finished.Add(1);state.unlocked=2;
            Expect(plan.Next(state)?.day==2 && !plan.Advance(state) && state.chapter==1,"preview boundary");
            // Only mutate this isolated fixture, never the loaded campaign.
            plan.Day(2).playable=true;
            Expect(plan.Advance(state) && state.chapter==2 && !plan.Advance(state),"single future handoff");
            var sample=new Chapter{day=1,next=2,missions=new[]{
                new Mission{id="pass",title="Pass",goals=new[]{"cross"}}},
                goals=new[]{
                    new Goal{id="left",@event="Move",target="left",count=1,needs=Array.Empty<string>(),optional=true},
                    new Goal{id="right",@event="Move",target="right",count=1,needs=Array.Empty<string>(),optional=true},
                    new Goal{id="award",@event="CompleteMission",target="pass",optional=true,count=2,needs=Array.Empty<string>()},
                    new Goal{id="cross",@event="Move",count=1,needs=Array.Empty<string>(),
                        anyOf=new[]{"left","right"},requiresFlag="ready",setFlag="across"}
                }};
            foreach(var side in new[]{"left","right"})
            {
                var test=new Journey();
                Expect(!test.Ready(sample,sample.Objective("cross")),"alternative locked");
                test.Credit(sample,"Move",side,null);
                Expect(!test.Ready(sample,sample.Objective("cross")),"conditional flag");
                Expect(test.SetFlag("ready") && !test.SetFlag("ready"),"idempotent flag");
                test.Credit(sample,"Move","finish",null);
                test.Credit(sample,"Move",side=="left"?"right":"left",null);
                Expect(test.Count("award")==1 && test.HasFlag("across") && test.finished.Count==1 &&
                    !test.Credit(sample,"Move","finish",null),"alternative and duplicate");
            }
            Debug.Log("North QA title, mission ordering, alternatives, flags and future handoff passed");
        }

        static void CheckRiver(Backpack b,Camera cam)
        {
            void Test(bool pass,string name){if(!pass)throw new Exception("River "+name+" / "+b.Hint);}
            var root=b.GetComponentInParent<Trailhead>();
            var r=root.river;
            var kit=b.GetComponent<Focus>();
            var slot=new TrekSave("Library/RiverQA");
            void RoundTrip()
            {
                Test(b.Save(slot),"save "+b.transform.position);
                Test(b.Restore(slot.Read(b.Kit,b.Settings)),"restore");
                Physics.SyncTransforms();
                Test(root.GetComponentsInChildren<TouringKayak>().Length==1,"unique hull");
            }
            void Look()
            {
                Physics.SyncTransforms();
                cam.transform.LookAt(b.Kayak.transform.position+Vector3.up*.16f);
                Test(kit.CanReach(b.Kayak.GetComponent<Collider>()),"focus "+cam.transform.position+" to "+b.State.boat.point);
            }
            Test(b.Restore(b.Fresh()),"start");
            Test(b.VisitRiver(),"travel");
            Look();Capture(cam,"RiverLaunch");
            Test(b.BoardKayak(),"boarding");
            b.TestStroke(0,0);
            Capture(cam,"RiverPool");
            void Float(float z,float offset=0,float yaw=0)
            {
                var data=JsonUtility.FromJson<TrekState>(JsonUtility.ToJson(b.State));
                data.position=data.boat.point=r.Point(z,offset);
                data.yaw=data.boat.heading=yaw;
                data.boat.velocity=Vector3.zero;data.boat.turn=0;
                data.pitch=12;
                Test(b.Restore(data),"place "+data.position);
                b.TestStroke(0,0);
            }
            // Use the same E request and timed transfer as play, including reboarding.
            void BankExit(float yaw,float offset,float speed)
            {
                Float(r.launch,offset,yaw);
                var craft=b.State.boat;
                craft.look=Mathf.DeltaAngle(yaw,-90);
                craft.velocity=Vector3.forward*speed;
                cam.transform.LookAt(r.Bank(r.launch)+Vector3.left*.22f);
                Test(b.Landing(out var feet) && b.LandKayak(),"bank aim "+yaw+" "+b.LandingStatus);
                Test(b.Afloat && b.ChangingSeat && !b.LandKayak(),"single pending exit");
                b.FinishTransfer();
                Test(!b.Afloat && !b.ChangingSeat && Vector3.Distance(feet,b.transform.position)<.05f &&
                    craft.velocity==Vector3.zero && b.GetComponent<CharacterController>().enabled,"assisted exit "+yaw);
                Look();
                Test(b.BoardKayak(),"reboard "+yaw);
                b.FinishTransfer();
                Test(root.GetComponentsInChildren<TouringKayak>().Length==1,"one kayak after reboard");
            }
            Float(-24,-4.5f);
            for(int i=0;i<24;i++)b.TestStroke(0,0);
            var drift=b.State.boat;
            Test(drift.velocity.z>.05f,"bank current");
            cam.transform.LookAt(r.Bank(drift.point.z)+Vector3.right*.16f);
            Test(b.Landing(out var dry) && dry.y>=r.At(dry.z).elevation && b.LandKayak(),"edge search in current "+b.LandingStatus);
            b.FinishTransfer();
            Test(!b.Afloat,"drift exit");
            Look();Test(b.BoardKayak(),"drift reboard");
            b.FinishTransfer();
            BankExit(0,-4.5f,1.35f);
            BankExit(180,-4.5f,.65f);
            BankExit(90,-3.25f,.35f);
            Test(b.VisitRiver() && b.VisitRiver(),"restart after bank exits");
            Look();Test(b.BoardKayak(),"start after bank exits");
            b.TestStroke(0,0);
            for(int i=0;i<720 && b.State.boat.point.z<1.2f;i++)
            {
                var craft=b.State.boat;
                float offset=r.At(craft.point.z+3).offset-craft.point.x;
                float aim=Mathf.Clamp(Mathf.Atan2(offset,3.6f)*Mathf.Rad2Deg,-44,44);
                float correction=Mathf.DeltaAngle(craft.heading,aim)-craft.turn*.19f;
                b.TestStroke(1,Mathf.Clamp(correction*.067f,-1,1),false);
                if(i==45)RoundTrip();
            }
            Test(b.State.boat.riverStage==2,"continuous paddle "+b.State.boat.point);
            Debug.Log("North QA continuous launch through rapids to "+b.State.boat.point);
            Test(b.VisitRiver() && b.VisitRiver(),"return and restart practice");
            Look();Test(b.BoardKayak(),"board for hazard checks");
            Float(r.checkpoint);
            Test(b.State.boat.riverStage==1,"upper checkpoint");
            Test(b.RecoverRiver() && !b.Afloat,"upper recovery");Look();
            Test(b.BoardKayak(),"reboard");
            void Against(float yaw,int direction)
            {
                Float(-10,0,yaw);
                for(int i=0;i<85;i++)b.TestStroke(direction,0);
                float advance=-10-b.State.boat.point.z;
                Debug.Log($"North QA upstream {direction}: {advance:F2}m final {-b.State.boat.velocity.z:F2}m/s");
                Test(advance>2.05f,"upstream progress");
            }
            Against(180,1);Against(0,-1);
            Float(-12);
            for(int i=0;i<42;i++)b.TestStroke(0,1,true);
            Test(b.State.boat.heading>65 && b.State.boat.heading<150,"low speed pivot");
            // Pin the bow against a round mid-channel boulder with real current.
            var pin=new GameObject("Temporary centre rock").AddComponent<SphereCollider>();
            pin.radius=.72f;
            pin.transform.position=r.Point(-13);
            Physics.SyncTransforms();
            Float(-15.78f,r.At(-13).offset-r.At(-15.78f).offset);
            for(int i=0;i<175;i++)
            {
                b.TestStroke(1,0);
                var local=b.Kayak.transform.InverseTransformPoint(pin.transform.position);
                local.z-=Mathf.Clamp(local.z,-1.62f,1.62f);
                Test((local-Vector3.up*.25f).magnitude>=1.105f,"current penetration");
            }
            Test(b.State.boat.point.z>-14,"pin recovery "+b.State.boat.point);
            Debug.Log("North QA current-driven rock recovery "+b.State.boat.point);
            pin.gameObject.SetActive(false);Object.Destroy(pin);
            Physics.SyncTransforms();
            Float(-14);
            for(int i=0;i<35;i++)b.TestStroke(0,0);
            Test(b.State.boat.point.z>-13.3f,"unpowered drift");
            Float(-16);
            Capture(cam,"RiverRapids");
            for(int i=0;i<50;i++)b.TestStroke(1,0,true);
            Test(b.State.boat.point.z>-13,"rapids acceleration");
            RoundTrip();
            Float(-5);
            for(int i=0;i<170;i++)b.TestStroke(1,0,true);
            Test(b.State.boat.riverStage==2 && b.State.boat.point.z<r.lip-2,"falls boundary");
            Debug.Log("North QA river hazard stop "+b.State.boat.point);
            Test(b.RecoverRiver(),"eddy reset");
            Look();Test(b.BoardKayak(),"eddy board");
            b.TestStroke(0,0);
            Test(!b.LandKayak(),"open river exit");
            cam.transform.LookAt(r.Bank(r.takeOut)+Vector3.left*.16f);
            Test(b.LandKayak(),"eddy landing");
            b.FinishTransfer();Look();
            Test(b.BeginCarry() && !b.EndCarry(),"carry begins");
            for(int i=0;i<160;i++)b.WalkPortage(1,.05f);
            b.Animate(.1f,0,false);
            Capture(cam,"Portage");
            RoundTrip();
            Test(b.Carrying && b.State.boat.carry>.4f,"carry restore "+b.State.boat.carry);
            for(int i=0;i<190;i++)b.WalkPortage(1,.05f);
            Test(b.EndCarry(),"relaunch "+b.State.boat.carry);
            RoundTrip();Look();
            Test(b.BoardKayak(),"lower board");
            Float(r.putIn,0,180);
            Capture(cam,"Waterfall");
            b.Equip(Gear.Camera);
            Test(b.Shutter("Library/RiverPhoto"+Guid.NewGuid().ToString("N")),"falls photo");
            b.Equip(Gear.None);
            Float(r.finish,-4.55f);
            cam.transform.LookAt(r.Bank(r.finish)+Vector3.left*.16f);
            Test(b.LandKayak(),"final landing "+b.LandingStatus);
            b.FinishTransfer();
            Test(b.State.boat.riverStage==4,"final landing stage");
            RoundTrip();
            Test(b.VisitRiver() && !b.OnRiver,"return");
            foreach(string name in new[]{"NorthRiver","RiverMist"})
            {
                var shader=Resources.Load<Shader>(name);
                Test(shader && shader.isSupported && !ShaderUtil.ShaderHasError(shader),name);
            }
            Test(b.Restore(b.Fresh()),"reset");
            Debug.Log("North QA river checkpoints, hazard, portage, restore, relaunch and return passed");
        }

        static void CheckKayak(Backpack b,Camera camera)
        {
            void Test(bool value,string name){if(!value)throw new Exception("Kayak "+name);}
            var boat=b.Kayak;
            var state=b.State.boat;
            var water=b.GetComponentInParent<Trailhead>().GetComponentInChildren<WaterBody>();
            var body=b.GetComponent<CharacterController>();
            var focus=b.GetComponent<Focus>();
            var hull=boat.GetComponent<Collider>();
            var slot=new TrekSave("Library/KayakQA");
            var launch=state.point;
            Test(!b.BoardKayak(),"distant entry");
            var walk=b.Fresh();
            var side=boat.transform.TransformPoint(new Vector3(-1.32f,0,-.32f));
            Test(water.bed.Raycast(new Ray(side+Vector3.up*5,Vector3.down),out var floor,10),"bank");
            walk.position=floor.point;
            Debug.Log("North QA kayak launch "+launch+" / entry "+floor.point);
            Test(b.Restore(walk),"walk to launch");
            Physics.SyncTransforms();
            camera.transform.LookAt(boat.transform.position+Vector3.up*.14f);
            Capture(camera,"KayakLaunch");
            Test(focus.CanReach(hull) && focus.ShowDot,"cockpit focus");
            b.TogglePack(); Test(!focus.ShowDot,"inventory dot"); b.TogglePack();
            Test(b.TestDotModes(),"pause, journal, finder and walk dot");
            var aim=camera.transform.rotation;
            camera.transform.rotation=Quaternion.LookRotation(Vector3.back);
            Test(!b.BoardKayak(),"off-target boarding");
            camera.transform.rotation=aim;
            var block=new GameObject("Test barrier").AddComponent<BoxCollider>();
            block.transform.position=(boat.transform.position+camera.transform.position)*.5f;
            Physics.SyncTransforms();
            Test(!b.BoardKayak(),"blocked entry");
            block.gameObject.SetActive(false);
            Object.Destroy(block.gameObject);
            Physics.SyncTransforms();
            Test(b.BoardKayak() && !body.enabled,"board");
            state=b.State.boat;
            void Row(int frames,float power,float turn=0,bool hard=false)
            {
                for(int i=0;i<frames;i++)b.TestStroke(power,turn,hard);
            }
            Row(1,0);Capture(camera,"KayakSeat");
            Test(focus.ShowDot && !b.Landing(out _) && !b.LandKayak(),"water aim at launch");
            camera.transform.rotation=Quaternion.Euler(-45,0,0);
            Test(!b.Landing(out _),"sky aim");
            camera.transform.LookAt(state.point+Vector3.down);
            Test(!b.Landing(out _),"submerged bed");
            void AimBank()
            {
                var p=b.State.boat.point;
                for(int j=-3;j<=3;j++)
                for(float x=p.x-.9f;x>=p.x-3.18f;x-=.1f)
                {
                    if(!water.bed.Raycast(new Ray(new Vector3(x,5,p.z+j*.32f),Vector3.down),out var dry,10) ||
                        dry.point.y<.035f)continue;
                    camera.transform.LookAt(dry.point);
                    if(b.Landing(out var feet) && feet.y>0)return;
                }
                throw new Exception("No valid dry bank from "+p);
            }
            AimBank();
            Test(b.Landing(out _),"dry bank aim");
            Test(b.Landing(out var exit) && b.LandKayak(),"start cancellable landing");
            var barrier=new GameObject("Temporary exit blocker").AddComponent<BoxCollider>();
            barrier.transform.position=exit+Vector3.up*.85f;
            Physics.SyncTransforms();
            b.FinishTransfer();
            Test(b.Afloat && !body.enabled && !hull.enabled,"cancel occupied exit");
            camera.transform.LookAt(barrier.transform.position);
            Test(!b.Landing(out _) && !b.LandKayak(),"solid first hit");
            barrier.gameObject.SetActive(false);
            Object.Destroy(barrier.gameObject);
            Physics.SyncTransforms();
            Row(1,0);
            Row(10,1);Capture(camera,"KayakStroke");
            Row(22,1);Capture(camera,"KayakOther");
            Row(55,1,0,true);
            Test(Vector3.Distance(launch,state.point)>3 && state.velocity.magnitude<=3.61f,"propulsion");
            float speed=state.velocity.magnitude;
            Row(10,0);
            Test(state.velocity.magnitude>0 && state.velocity.magnitude<speed,"coast");
            Test(b.Save(slot),"afloat write");
            var saved=slot.Read(b.Kit,b.Settings);
            Test(saved!=null && b.Restore(saved) && b.Afloat && !body.enabled,"afloat restore");
            state=b.State.boat;
            var bad=slot.Read(b.Kit,b.Settings);
            bad.position=bad.boat.point=Vector3.zero;
            Test(!b.Restore(bad) && !body.enabled,"reject dry load");
            b.Equip(Gear.Rod);
            Test(b.State.held==Gear.None,"no fishing");
            b.Equip(Gear.Camera);Row(24,0);
            Test(b.Shutter("Library/KayakPhotos"+Guid.NewGuid().ToString("N")),"drifting photo");
            b.Equip(Gear.None);Row(20,0);
            float heading=state.heading;
            Row(25,1,1);
            Test(Mathf.DeltaAngle(heading,state.heading)>5,"steer");
            Row(60,-1);
            Test(Vector3.Dot(state.velocity,boat.transform.forward)<0,"reverse");
            void FloatAt(Vector3 p,float yaw)
            {
                var test=slot.Read(b.Kit,b.Settings);
                test.position=test.boat.point=p;
                test.boat.heading=yaw;
                test.boat.velocity=Vector3.zero;
                Test(b.Restore(test),"float at "+p);
                state=b.State.boat;
            }
            FloatAt(new Vector3(20,0,6),0);
            Row(100,0);
            Test(state.point.z>6.4f && !b.LandKayak(),"current / deep exit");
            FloatAt(new Vector3(20,0,6),180);
            Row(55,1);
            Test(state.point.z<5.5f,"paddle upstream");
            FloatAt(new Vector3(15,0,2),0);
            Row(70,1);
            float cruise=state.velocity.z;
            Row(55,-1);Capture(camera,"ReverseGrip");
            float reverse=-state.velocity.z;
            Test(cruise>2.45f && cruise<3.55f && reverse>1.45f && reverse<2.1f,"cruise / reverse");
            Debug.Log($"North QA calm cruise {cruise:F2} reverse {reverse:F2}");
            var gate=new GameObject("Narrow slot");
            for(int sign=-1;sign<=1;sign+=2)
            {
                var stoneGate=gate.AddComponent<SphereCollider>();
                stoneGate.center=new Vector3(16+sign*1.54f,0,5);
                stoneGate.radius=.8f;
            }
            Physics.SyncTransforms();
            FloatAt(new Vector3(16,0,1),0);
            Row(90,1);
            Test(state.point.z>7,"passing through 1.48m slot "+state.point);
            gate.SetActive(false);Object.Destroy(gate);Physics.SyncTransforms();
            FloatAt(new Vector3(22.64f,0,10.85f),0);
            Row(1,0);
            Test(boat.Obstructed,"right blade beside rock");
            var shaft=boat.RightGrip.parent;
            var stone=new Vector3(24,0,11);
            for(int frame=0;frame<17;frame++)
            {
                Row(1,0,1);
                var local=shaft.InverseTransformPoint(stone);
                local.x-=Mathf.Clamp(local.x,-1.19f,1.19f);
                Test(local.magnitude>.88f,"paddle clearance");
            }
            Capture(camera,"TurnGrip");
            FloatAt(new Vector3(24,0,5),0);
            float RockDistance()
            {
                var offset=boat.transform.InverseTransformPoint(new Vector3(24,.25f,11));
                offset.z-=Mathf.Clamp(offset.z,-1.62f,1.62f);
                return new Vector2(offset.x,offset.z).magnitude;
            }
            float closest=100;
            for(int i=0;i<135;i++)
            {
                Row(1,1,0,true);
                closest=Mathf.Min(closest,RockDistance());
                Test(closest>1.19f,"penetration");
            }
            Test(closest<1.31f && state.point.z>8.5f,"direct rock deflection "+state.point);
            FloatAt(new Vector3(23.16f,0,6),0);
            for(int j=0;j<100;j++)
            {
                Row(1,1);
                Test(RockDistance()>1.19f,"glancing penetration");
            }
            Test(state.point.z>11,"glancing slide "+state.point);
            FloatAt(new Vector3(24,0,8.1f),0);
            Row(16,1);
            Row(26,-1);
            Test(state.point.z<7.72f,"reverse off rock");
            FloatAt(new Vector3(24,0,8.1f),0);
            var contact=state.point;
            Test(b.TestPushOff(),"push off");
            Row(24,0);
            Test(Vector3.Distance(contact,state.point)>.3f,"free of rock");
            FloatAt(new Vector3(16,0,-1),270);
            Row(200,1,0,true);
            Test(water.DepthAt(state.point)>.1f,"bank stop");
            Row(45,0);
            AimBank();
            Test(b.LandKayak(),"lake landing request");
            b.FinishTransfer();
            Test(body.enabled && !b.Afloat,"safe landing "+state.point+" "+b.LandingStatus);
            Test(b.Save(slot) && b.Restore(slot.Read(b.Kit,b.Settings)) && !b.Afloat &&
                b.GetComponentInParent<Trailhead>().GetComponentsInChildren<TouringKayak>().Length==1,"shore restore");
            Test(b.Restore(b.Fresh()),"reset");
            Physics.SyncTransforms();
            Debug.Log("North QA kayak targeting, seat, propulsion, drift, steering, reversal, photography, current, rock, landing and saves passed");
        }

        static void CheckCamp(Backpack b,Camera camera)
        {
            void Test(bool pass,string msg) { if(!pass) throw new Exception("Camp "+msg); }
            void Finish()
            {
                for(int i=0;i<250 && b.Action.Busy;i++) b.Animate(.04f,0,false);
                Test(!b.Action.Busy,"stuck action");
                Physics.SyncTransforms();
            }
            void Step(int index)
            {
                int actual=b.BrewStep(out var why);
                Test(actual==index,"guide "+actual+" vs "+index+" / "+why);
            }
            var slot=new TrekSave("Library/NorthCampTest");
            void RoundTrip()
            {
                if(!b.Save(slot)) throw new Exception("Camp write "+JsonUtility.ToJson(b.State));
                var copy=slot.Read(b.Kit,b.Settings);
                Test(copy!=null,"deserialize camp");
                Test(b.Restore(copy),"restore camp");
                Physics.SyncTransforms();
            }
            var old=b.Fresh();
            old.version=1;
            old.camp=null;
            Directory.CreateDirectory("Library/NorthLegacyTest");
            File.WriteAllText("Library/NorthLegacyTest/north-day01.json",JsonUtility.ToJson(old));
            var migrated=new TrekSave("Library/NorthLegacyTest").Read(b.Kit,b.Settings);
            Test(migrated!=null && migrated.version==4 && migrated.camp.kitchen.fuel==90,"legacy import");
            old=b.Fresh();
            old.version=2;
            old.camp.kitchen.grounds=2;
            old.camp.kitchen.fuel=37;
            var weight=old.Weight(b.Kit);
            File.WriteAllText("Library/NorthLegacyTest/north-day01.json",JsonUtility.ToJson(old));
            migrated=new TrekSave("Library/NorthLegacyTest").Read(b.Kit,b.Settings);
            Test(migrated!=null && migrated.version==4 && migrated.camp.kitchen.grounds==2 &&
                 migrated.camp.kitchen.fuel==37 && Mathf.Approximately(weight,migrated.Weight(b.Kit)),"v2 resources");
            Test(b.Restore(b.Fresh()),"fresh");
            Step(0);
            b.SendMessage("SkyTime");
            var root=b.GetComponentInParent<Trailhead>();
            var ground=root.GetComponentInChildren<WaterBody>().bed;
            var focus=b.GetComponent<Focus>();
            var body=b.GetComponent<CharacterController>();
            void Move(Vector3 p)
            {
                Test(ground.Raycast(new Ray(p+Vector3.up*10,Vector3.down),out var hit,25),"ground");
                body.enabled=false;
                b.transform.SetPositionAndRotation(hit.point+Vector3.up*.06f,Quaternion.identity);
                body.enabled=true;
                camera.transform.localPosition=Vector3.up*1.65f;
                Physics.SyncTransforms();
            }
            old.version=3;old.book=null;
            File.WriteAllText("Library/NorthLegacyTest/north-day01.json",JsonUtility.ToJson(old));
            Test(new TrekSave("Library/NorthLegacyTest").Read(b.Kit,b.Settings)?.book?.tackle==3,"v3 migration");
            Test(!b.CastTarget(.6f,out _),"inland cast");
            Move(new Vector3(7,0,6));
            camera.transform.LookAt(new Vector3(20,0,6));
            b.Equip(Gear.Rod);
            Test(!b.FishingAllowed && b.State.held!=Gear.Rod,"campaign fishing disabled");
            b.TestFishing=true; // Isolated regression coverage for the preserved rod mechanics.
            b.Equip(Gear.Rod);
            for(int i=0;i<20;i++) b.Animate(.04f,0,false);
            Capture(camera,"Spinner");
            for(int trial=0;trial<4;trial++)
            {
                void Tick(float dt,bool press=false,bool hold=false,bool keep=false)=>b.FishTick(dt,press,hold,keep);
                Tick(.03f,true,true); Tick(.65f);
                Test(b.Line==CastPhase.Flight,"shore cast "+b.Hint);
                Tick(.8f); Tick(32);
                Test(b.Line==CastPhase.Bite,"bite");
                if(trial==0){Tick(5);Test(b.Line==CastPhase.Ready,"miss");continue;}
                Tick(.05f,true,true);
                for(int i=0;i<220 && b.Line==CastPhase.Fight;i++) Tick(.1f,false,trial==1 || i%16<9);
                if(trial==1){Test(b.Line==CastPhase.Ready,"line loss");continue;}
                Test(b.Line==CastPhase.Landed,"land");
                Tick(.6f);
                b.Animate(.04f,0,false);
                Capture(camera,"Catch");
                Tick(.02f,trial==2,false,trial==3); Tick(.6f); Tick(.6f);
                Test(b.Cook.fish==trial-2,"single catch");
            }
            RoundTrip();
            Test(b.Cook.fish==1 && b.Line==CastPhase.Ready,"restore fish");
            b.Equip(Gear.Camera);
            for(int i=0;i<30;i++) b.Animate(.04f,0,false);
            Capture(camera,"Viewfinder");
            var clue=root.GetComponentInChildren<Spoor>();
            clue.Inspect();clue.Inspect();
            Test(b.Shutter("Library/FieldQA"+Guid.NewGuid().ToString("N")),"photo");
            RoundTrip();
            Test(b.State.book.seen!=0 && b.State.book.pictures.Count==1 && b.State.held==Gear.Camera,"photo restore");
            Debug.Log("North QA cast, miss, tension, release, keep and restore passed");
            b.TestFishing=false;
            Test(b.Restore(b.Fresh()),"reset after fishing");
            var tin=root.GetComponentInChildren<StoryCache>();
            Test(tin && tin.Inspect()!=null && !b.Blocked,"cache locked");
            b.CheckJournalStart();
            Test(b.State.journey.Current(b.DevChapter)?.id=="birches","journal to second mission");
            Test(b.SetWorldFlag("qa.visit") && !b.SetWorldFlag("qa.visit"),"persistent custom flag");
            b.Report("PhotoLandmark","bend");
            b.Report("PhotoLandmark","bend");
            RoundTrip();
            Test(b.HasWorldFlag("qa.visit") && b.State.journey.Count("view")==1 &&
                b.State.journey.Count("wild")==0 && !b.ShowingTitle,"optional goal and manual restore");
            Move(b.DevChapter.landmarks[0].Point);
            b.SendMessage("CampaignTick");
            camera.transform.LookAt(tin.GetComponent<Collider>().bounds.center);
            Test(focus.CanReach(tin.GetComponent<Collider>()),"cache line of sight");
            Test(tin.Inspect()==null && b.Blocked,"cache opens");
            b.CheckEntry("one");
            Test(b.State.journey.fragments.Count==0,"early fragment");
            b.CheckEntry("letter");
            b.CheckEntry("summer");
            b.CheckEntry("one");
            b.CheckClose();
            b.SendMessage("CampaignTick");
            var auto=new TrekSave("Library/CampaignQA","north-checkpoint.json");
            Test(b.Restore(auto.Read(b.Kit,b.Settings)),"cache checkpoint");
            Test(b.HasWorldFlag("TinOpened") && b.HasWorldFlag("FirstFragmentFiled") &&
                b.HasWorldFlag("BirchBendFound") && b.State.journey.Current(b.DevChapter)?.id=="firstNight",
                "checkpoint flags and third mission");
            var prior=auto.Read(b.Kit,b.Settings);
            prior.journey.flags=null;
            Test(b.Restore(prior) && b.HasWorldFlag("TinOpened"),"pre-flag v4 restore");
            tin.Inspect();
            b.CheckEntry("one");
            b.CheckClose();
            Test(b.State.journey.fragments.Count==1 && b.State.journey.caches.Count==1 &&
                b.State.journey.Count("piece")==1,"single fragment");
            Debug.Log("North QA journal, overlook, cache targeting, prerequisites and checkpoint passed");
            void Place(Site site)
            {
                float distance=site==Site.Tent?2.32f:1.34f;
                for(float z=3;z<=20;z+=.65f)
                for(float x=6;x>=-6;x-=.65f)
                {
                    Vector3 pos=new Vector3(x,0,z);
                    Move(pos-Vector3.forward*distance);
                    if(!b.Suitable(site,pos,0,out var p,out _)) continue;
                    camera.transform.LookAt(p+Vector3.up*.36f);
                    b.Preview(site);
                    b.SpecialFocus(true,out _);
                    Test(b.Action.Busy,"confirm "+site);
                    b.CancelAction();
                    Test(!b.Camp.Out(site),"cancel "+site);
                    b.Preview(site);
                    b.SpecialFocus(true,out _);
                    Finish();
                    Test(b.Camp.Out(site),"place "+site);
                    Test(!b.Suitable(site,pos,0,out _,out _),"overlap "+site);
                    var node=root.GetComponentsInChildren<CampPoint>().Single(c=>c.site==site);
                    camera.transform.LookAt(node.GetComponent<Collider>().bounds.center);
                    Test(focus.CanReach(node.GetComponent<Collider>()),"target "+site);
                    Debug.Log("North QA deployed "+site+" "+p);
                    return;
                }
                throw new Exception("No site "+site);
            }
            Test(!b.Suitable(Site.Tent,FieldPaper.Lake,0,out _,out _),"wet site");
            Place(Site.Pack);
            Test(b.Carried>0 && b.Carried<b.Fresh().Weight(b.Kit)-4,"load");
            Place(Site.Tent);
            for(int i=0;i<10;i++) b.Animate(.04f,0,false);
            Capture(camera,"Shelter");
            var beforeEye=camera.transform.position;
            camera.transform.position+=Vector3.right*2.55f;
            camera.transform.LookAt(b.Camp.At(Site.Tent)+Vector3.up*.55f);
            Capture(camera,"Fly");
            camera.transform.position=beforeEye;
            camera.transform.LookAt(b.Camp.At(Site.Tent)+Vector3.up*.63f);
            var tent=root.GetComponentsInChildren<CampPoint>().Single(c=>c.site==Site.Tent);
            tent.Inspect(); Finish();
            Test(b.Camp.open,"unzip");
            tent.Inspect(); Finish();
            Test(b.Camp.inside,"enter");
            tent.Inspect(); Finish();
            Test(!b.Camp.inside,"exit");
            Debug.Log("North QA shelter passed");
            var wood=root.GetComponentsInChildren<CampPoint>().First(c=>c.site==Site.Branch && c.index>=24);
            Move(wood.transform.position-Vector3.forward);
            camera.transform.LookAt(wood.GetComponent<Collider>().bounds.center);
            wood.Inspect(); Finish();
            Test(!wood.gameObject.activeSelf && b.Camp.wood==b.Settings.sticksPerBundle,"gather");
            Place(Site.Fire);
            var fire=root.GetComponentsInChildren<CampPoint>().Single(c=>c.site==Site.Fire);
            fire.Inspect(); Finish();
            Test(b.Camp.burn>0,"feed");
            fire.Inspect(); Finish();
            Test(b.Camp.lit,"ignite");
            b.UpdateHearth(2);
            Test(b.Camp.burn==b.Settings.burnMinutes-2,"burn");
            b.Camp.glow=1;
            b.UpdateHearth(0);
            for(int i=0;i<20;i++) b.Animate(.04f,0,false);
            b.UpdateHearth(0);
            Capture(camera,"Hearth");
            Move(b.Fresh().position);
            b.UpdateHearth(0);
            Test(!b.Camp.lit,"away");
            Debug.Log("North QA wood and fire passed");
            Place(Site.Stove);
            var burner=root.GetComponentsInChildren<CampPoint>().Single(c=>c.site==Site.Stove);
            void Use(CampPoint at,string verb)
            {
                for(int i=0;i<b.ActionCount(at);i++)
                {
                    if(!b.ActionLabel(i).StartsWith(verb,StringComparison.Ordinal)) continue;
                    b.SelectJob(at,b.ActionAt(i)); Finish(); return;
                }
                throw new Exception("Missing "+verb+" at "+at.site);
            }
            Step(1);
            b.State.waterMl=500;
            b.State.untreated=true;
            foreach(var gear in new[]{Gear.Tent,Gear.Wood,Gear.Bag,Gear.Stove,Gear.Mug,Gear.Pan,Gear.Pot,Gear.Kettle})
            {
                b.Equip(gear);
                for(int i=0;i<22;i++) b.Animate(.04f,0,false);
                if(gear==Gear.Tent || gear==Gear.Stove) { Test(b.State.held!=gear,"deployed duplicate"); continue; }
                Test(b.Hands.Visible==gear && b.Hands.Raised,"hold "+gear);
                Capture(camera,"Held"+gear);
            }
            Test(b.Describe(burner).StartsWith("Place kettle"),"primary kettle");
            Step(2);
            Use(burner,"Place kettle");
            Step(3);
            Test(b.State.held==Gear.None && !b.State.Equip(Gear.Kettle),"attach once");
            Use(burner,"Pour water");
            Test(b.Cook.raw && b.Cook.ml==500 && b.State.waterMl==0,"pour");
            Test(!b.Cook.ReturnWater(b.State,b.Settings) && !b.Cook.PourIn(b.State),"raw transfer");
            Use(burner,"Light stove");
            b.Heat(b.Settings.boilMinutes*.5f);
            Step(4);
            Test(b.Cook.raw && b.Cook.gas,"partial boil");
            RoundTrip();
            Test(b.Cook.raw && b.Cook.gas && b.Cook.heat>.4f && !wood.gameObject.activeSelf,"hot restore");
            camera.transform.LookAt(burner.GetComponent<Collider>().bounds.center);
            b.Heat(b.Settings.boilMinutes*.6f);
            Test(!b.Cook.raw && b.Cook.boiled && b.Cook.fuel<90,"boil");
            Capture(camera,"Boil");
            Use(burner,"Return water");
            Test(b.State.waterMl==500 && !b.State.untreated && b.Cook.ml==0,"conservation");
            Debug.Log("North QA treatment passed");
            Use(burner,"Pour water");
            b.Heat(3);
            Step(5);
            b.SelectJob(burner,Job.Brew);
            Test(b.Action.Busy,"start coffee");
            b.CancelAction();
            Test(b.Cook.grounds==5 && !b.Cook.filter && b.Cook.ml==500,"cancel coffee");
            Use(burner,"Prepare coffee");
            Step(6);
            Test(b.Cook.filter && b.Cook.grounds==4,"grounds");
            burner.Inspect();
            for(int i=0;i<90 && b.Action.Phase<.55f;i++) b.Animate(.03f,0,false);
            Capture(camera,"Pour");
            Finish();
            Test(b.Cook.waiting && b.Cook.mug==250 && b.Cook.ml==250,"coffee");
            Step(7);
            Use(burner,"Pick up coffee");
            Step(8);
            for(int i=0;i<20;i++) b.Animate(.04f,0,false);
            Test(b.Hands.Visible==Gear.Mug,"carry");
            Capture(camera,"Coffee");
            b.Use(Gear.Mug); Finish();
            Test(b.Cook.mug==200 && b.Cook.alert==45,"sip");
            Use(burner,"Return water");
            Use(burner,"Lift off");
            Use(burner,"Place pot");
            Use(burner,"Pour water");
            Use(burner,"Add maple");
            b.Heat(4);
            Test(b.Cook.Ready && b.Cook.oats==2,"meal");
            b.State.nutrition=30;
            Use(burner,"Take ");
            RoundTrip();
            Test(b.State.nutrition==30 && b.Cook.portion==Recipe.Oats && b.State.held==Gear.Meal,"hold meal");
            camera.transform.LookAt(burner.GetComponent<Collider>().bounds.center);
            b.Use(Gear.Meal); b.CancelAction();
            Test(b.State.nutrition==30 && b.Cook.portion==Recipe.Oats,"cancel meal");
            b.Use(Gear.Meal); Finish();
            Test(b.State.nutrition==66 && b.Cook.meal==Recipe.None,"eat");
            Use(burner,"Lift off");
            Use(burner,"Close gas");
            Debug.Log("North QA coffee and oats passed");
            var bag=root.GetComponentsInChildren<CampPoint>().Single(c=>c.site==Site.Pack);
            void Face(CampPoint point,float gap)
            {
                Move(point.transform.position-Vector3.forward*gap);
                camera.transform.LookAt(point.GetComponent<Collider>().bounds.center);
                Test(focus.CanReach(point.GetComponent<Collider>()),"return to "+point.site);
            }
            Face(fire,1.34f);
            Use(fire,"Strike");
            Use(fire,"Place frying pan");
            b.State.waterMl=250;
            Use(fire,"Pour water");
            Use(fire,"Add potato");
            b.Heat(3);
            Test(b.Cook.Ready && b.Cook.hash==1 && b.Cook.host==Site.Fire,"fire skillet");
            Use(fire,"Take "); b.Use(Gear.Meal); Finish();
            b.Cook.fish=1; b.Cook.prepareFish=true; b.State.waterMl=250;
            Use(fire,"Pour water"); Use(fire,"Add fish");
            Test(b.Cook.fish==0 && b.Cook.meal==Recipe.Fish && !b.Cook.AddMeal(),"single portion");
            b.Heat(3);
            Test(b.Cook.Ready,"fish cooked");
            Use(fire,"Take "); b.Use(Gear.Meal); Finish();
            Use(fire,"Lift off");
            Use(fire,"Extinguish");
            Test(!b.Camp.lit && b.Cook.vessel==Vessel.None,"clear heat");
            Debug.Log("North QA campfire skillet passed");
            Face(bag,1.32f);
            Use(bag,"Sit ");
            Test(b.Sitting,"sit");
            for(int i=0;i<20;i++) b.Animate(.04f,0,false);
            b.SendMessage("PoseRest",1f);
            camera.transform.position=b.SeatEye;
            camera.transform.rotation=Quaternion.Euler(52,0,0);
            Capture(camera,"Boots");
            camera.transform.LookAt(bag.GetComponent<Collider>().bounds.center);
            b.Equip(Gear.Mug);
            b.Use(Gear.Mug); Finish();
            Test(b.Sitting && b.Cook.mug==150,"seated sip");
            Use(bag,"Stand");
            Face(tent,2.32f);
            Use(tent,"Enter");
            Use(tent,"Lay sleeping");
            Use(tent,"Zip door");
            b.State.minutes=900;
            b.State.energy=11;
            b.Camp.lit=true;
            Test(!b.Describe(tent).StartsWith("Sleep",StringComparison.Ordinal),"sleep guard");
            b.Camp.lit=false;
            camera.transform.position=b.CabinEye;
            camera.transform.rotation=Quaternion.Euler(18,0,0);
            b.SendMessage("SkyTime");
            Capture(camera,"Inside");
            Use(tent,"Sleep");
            Test(b.State.WorldDay==2 && b.State.Clock==420 && b.State.energy==91 &&
                b.Camp.inside && b.Camp.bed && !b.Camp.open,"overnight");
            b.SendMessage("SkyTime");
            Capture(camera,"Morning");
            camera.transform.rotation=Quaternion.Euler(81,0,0);
            Capture(camera,"Quilt");
            Test(b.State.journey.finished.Contains(1) && b.State.journey.unlocked==2,"chapter completion");
            b.SendMessage("CampaignTick");
            Test(b.Blocked,"transition");
            b.CheckClose();
            var morning=auto.Read(b.Kit,b.Settings);
            Test(morning!=null && morning.journey.unlocked==2 && morning.journey.fragments.Count==1 &&
                morning.camp.inside && b.Restore(morning),"completion checkpoint");
            b.Report("Sleep");
            Test(b.HasWorldFlag("FirstNightSlept") && b.State.journey.finished.Count==1 &&
                b.State.journey.Count("night")==1 && b.State.journey.Count("wild")==0 &&
                !b.ContinueJourney() && b.DevChapter.day==1,"one ending with optional skipped");
            Debug.Log("North QA Day 1 through camp, meal, sleep and Day 2 unlock passed");
            Debug.Log("North QA rest and overnight passed");
            float remaining=b.Cook.fuel;
            RoundTrip();
            Test(b.Camp.inside && b.Camp.bed && b.State.WorldDay==2 && b.Cook.mug==150 &&
                 b.Cook.oats==2 && b.Cook.grounds==4 && !wood.gameObject.activeSelf,"morning restore");
            Use(tent,"Unzip"); Use(tent,"Step outside");
            Face(tent,2.32f);
            Use(tent,"Roll sleeping"); Use(tent,"Pack tent");
            Face(burner,1.34f); Use(burner,"Pack stove");
            Face(fire,1.34f); Use(fire,"Clear fire");
            Face(bag,1.34f); Use(bag,"Wear pack");
            Test(!b.Camp.spots.Any(s=>s.placed) && b.Carried>5 && b.Cook.fuel==remaining,"pack up");
            RoundTrip();
            Test(!b.Camp.spots.Any(s=>s.placed) && !wood.gameObject.activeSelf &&
                b.Camp.reserve==b.Settings.burnMinutes-2 && !b.Camp.open,"packed save");
            Debug.Log("North QA migration, active camp, morning and packing passed");
            b.Equip(Gear.None);
            for(int j=0;j<40;j++) b.Animate(.04f,0,false);
            var sign=root.GetComponentsInChildren<Spoor>().First(c=>c.index==0);
            var prints=sign.GetComponent<Collider>();
            Move(prints.bounds.center-Vector3.forward*.67f);
            camera.transform.LookAt(prints.bounds.center);
            var seen=focus.Find(camera.transform.position,camera.transform.forward);
            Test(seen==prints,"track targeting "+seen+" at "+prints.bounds+" from "+camera.transform.position);
            sign.Inspect();int records=b.State.book.notes.Count;sign.Inspect();
            Test(records==b.State.book.notes.Count,"duplicate spoor");
            for(int i=0;i<b.Settings.ecology.profiles.Length;i++)
            {
                var kind=b.Settings.ecology.profiles[i].kind;
                bool bird=kind==WildKind.Loon;
                var pos=new Vector3(7,0,6);
                Test(ground.Raycast(new Ray(pos+Vector3.up*10,Vector3.down),out var soil,30),"animal floor");
                pos=bird?new Vector3(15,0,6):soil.point;
                var animal=b.SampleAnimal(i,pos,.06f);
                var joint=animal.GetChild(0).GetChild(bird?0:1);
                var pose=joint.localRotation;
                b.SampleAnimal(i,pos,.22f);
                if(!bird) Test(Quaternion.Angle(pose,joint.localRotation)>.05f,"gait "+kind);
                float scale=bird?.45f:animal.localScale.x;
                var target=pos+Vector3.up*(bird?.12f:scale*.74f);
                camera.transform.position=target+new Vector3(2.32f,.42f,1.13f)*scale;
                camera.transform.LookAt(target);
                Capture(camera,"Wild"+kind);
                if(kind==WildKind.Whitetail)
                {
                    b.Equip(Gear.Camera);
                    var folder="Library/WildPhoto"+Guid.NewGuid().ToString("N");
                    int recordsBefore=b.State.book.subjects.Count;
                    Test(b.Shutter(folder) && b.State.book.subjects.Count==recordsBefore+1 &&
                        b.State.book.subjects[recordsBefore].species==kind,"visible subject");
                    var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
                    wall.transform.position=camera.transform.position+camera.transform.forward*.8f;
                    wall.transform.rotation=camera.transform.rotation;
                    wall.transform.localScale=new Vector3(10,10,.12f);
                    Test(b.Shutter(folder) && b.State.book.subjects.Count==recordsBefore+1,"hidden subject");
                    wall.transform.position+=camera.transform.right*5;
                    int mask=b.State.book.photographed;
                    Test(b.Shutter(folder) && b.State.book.subjects.Count==recordsBefore+2 &&
                        b.State.book.photographed==mask,"partial subject and duplicate discovery");
                    wall.SetActive(false);
                    UnityEngine.Object.Destroy(wall);
                    camera.transform.rotation=Quaternion.LookRotation(camera.transform.position-target);
                    Test(b.Shutter(folder) && b.State.book.subjects.Count==recordsBefore+2,"behind lens");
                    Test(b.Save(slot) && slot.Read(b.Kit,b.Settings).book.subjects[recordsBefore].distance>0,"photo metadata");
                    var lens=camera.fieldOfView;
                    var origin=camera.transform.position;
                    camera.transform.LookAt(target);
                    var rotation=camera.transform.rotation;
                    int beforeEdges=b.State.book.pictures.Count;
                    foreach(float zoom in new[]{1f,b.Settings.maxZoom})
                    {
                        camera.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Tan(lens*Mathf.Deg2Rad*.5f)/zoom);
                        float half=Mathf.Tan(camera.fieldOfView*Mathf.Deg2Rad*.5f)*Vector3.Distance(origin,target);
                        foreach(var edge in new[]{Vector3.up,Vector3.down,Vector3.left*camera.aspect,Vector3.right*camera.aspect})
                        {
                            camera.transform.position=origin+rotation*edge*half;
                            Test(b.Shutter(folder),"clipped image "+edge);
                        }
                    }
                    camera.transform.SetPositionAndRotation(origin,rotation);
                    camera.fieldOfView=lens;
                    var companion=b.SampleAnimal(4,pos+camera.transform.right*.86f,.06f);
                    Test(b.Shutter(folder) && b.State.book.subjects.Count>recordsBefore+2,"multiple animals");
                    companion.gameObject.SetActive(false);
                    Test(b.State.book.pictures.Count==beforeEdges+9 &&
                        b.State.book.pictures.Count==b.State.book.captions.Count &&
                        Directory.GetFiles(folder,"*.jpg").Length==13,"consecutive JPEGs");
                    Debug.Log("North QA photo edges, partial, duplicate, multiple, hidden and metadata passed");
                    b.Equip(Gear.None);
                }
                animal.gameObject.SetActive(false);
            }
            Debug.Log("North QA evidence targeting and animal poses passed");
            b.CheckRoutes();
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
            Require(state.Weight(kit)<weight && state.Equip(Gear.Tent),"load and packed tent");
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
            state.version=99;
            Require(!pack.Restore(state),"future save");
            state.version=4;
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
