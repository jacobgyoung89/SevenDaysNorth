using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    [DefaultExecutionOrder(-50)]
    public sealed partial class Backpack : MonoBehaviour
    {
        enum Panel { Walk, Pack, Pause, Reset, Actions, Notes }
        Panel panel;
        public FieldAction Action {get;}=new FieldAction();
        public bool Blocked => panel!=Panel.Walk;
        public TrekState State { get; private set; }
        public TrekSettings Settings { get; private set; }
        public TrailKit Kit { get; private set; }
        public HeldGear Hands { get; private set; }
        public Bindings Keys => Settings.keys;
        public float Pace => State.Pace(load,Settings);
        public bool Sprinting { get; set; }
        public bool CanFill => State.held==Gear.Bottle && hiker.Water.Wet;
        public string FillPrompt => State.waterMl==0?"Collect untreated water":"Empty bottle in pack before refilling";
        public string Hint => Time.unscaledTime<until?message:null;
        TrekSave saves;
        Hiker hiker;
        CharacterController body;
        WaterBody lake;
        Trailhead owner;
        GameObject snack;
        Collider pickup;
        Focus focus;
        AudioSource voice;
        AudioClip paper,click,swallow,bite,breath;
        string message;
        float until,load,nextReminder,travel;
        bool inspect;
        Gear selected=Gear.Map;

        public void Setup(Trailhead root,Hiker player)
        {
            owner=root;
            saves=new TrekSave(Application.persistentDataPath);
            hiker=player;
            focus=GetComponent<Focus>();
            body=GetComponent<CharacterController>();
            Settings=root.trek;
            if(!Keys.Valid())
            {
                Debug.LogWarning("Duplicate or invalid backpack controls. Using defaults for this walk.");
                Settings.keys=new Bindings();
            }
            Kit=TrailKit.Read();
            State=Fresh();
            load=State.Weight(Kit);
            lake=root.GetComponentInChildren<WaterBody>();
            Hands=hiker.eyes.gameObject.AddComponent<HeldGear>();
            Hands.Action=Action;
            Hands.Setup(hiker.eyes,root.quality==Trailhead.Detail.High && Settings.highBeamShadows);
            voice=hiker.eyes.gameObject.AddComponent<AudioSource>();
            voice.playOnAwake=false;
            paper=Sound(0,.24f);
            click=Sound(1,.09f);
            swallow=Sound(2,.52f);
            bite=Sound(3,.34f);
            breath=Sound(4,.95f);
            PlaceStops();
            Signs();
            ReadHabitat();
            BuildCamp();
            soundscape=GetComponent<ForestSound>();
            BeginCampaign();
            LaunchSite();
            SkyTime();
        }

        public TrekState Fresh() => TrekState.New(Kit,Settings,Northwoods.Spawn,Woodland.Heading.eulerAngles.y);

        void PlaceStops()
        {
            var f=new Facets();
            Vector3 p=Northwoods.Ground(Northwoods.Trail(-32)-1.04f,-32);
            f.Round(p-Vector3.up*.1f,.24f,.59f,ForestForms.Paint(0x594435),.21f,10);
            f.Round(p+Vector3.up*.49f,.211f,.012f,ForestForms.Paint(0xcb9f6a),.205f,10);
            owner.Draw("Trail stump",f,false);
            owner.Box("Stump",p+Vector3.up*.24f,new Vector3(.32f,.48f,.32f));
            f=new Facets();
            Vector3 atop=p+Vector3.up*.55f;
            ForestForms.Limb(f,atop-Vector3.right*.12f,atop+Vector3.right*.12f,.052f,.052f,ForestForms.Paint(0xea7b26),6);
            ForestForms.Limb(f,atop-Vector3.right*.042f,atop+Vector3.right*.042f,.054f,.054f,ForestForms.Paint(0xffe9ae),6);
            snack=owner.Draw("Oat bar",f,false);
            var hit=snack.AddComponent<BoxCollider>();
            hit.center=atop;
            hit.size=new Vector3(.32f,.16f,.23f);
            var stop=snack.AddComponent<FieldStop>();
            stop.food=true; stop.trip=this;

            f=new Facets();
            p=FieldPaper.Bend;
            f.Round(p-Vector3.up*.18f,.09f,1.52f,ForestForms.Paint(0x5c3924),.085f);
            Vector3 a=p+Vector3.up*1.21f;
            ForestForms.Limb(f,a-Vector3.right*.35f,a+Vector3.right*.35f,.22f,.22f,ForestForms.Paint(0x72442d),4);
            Vector3 corner=a-new Vector3(.19f,.12f,.23f);
            f.Triangle(corner,corner+Vector3.up*.24f,corner+Vector3.right*.38f,ForestForms.Paint(0xead59a));
            f.Triangle(corner+Vector3.up*.24f,corner+new Vector3(.38f,.24f,0),corner+Vector3.right*.38f,ForestForms.Paint(0xead59a));
            owner.Draw("Register",f,false);
            owner.Box("Birch Bend",p+Vector3.up*.72f,new Vector3(.65f,1.45f,.48f))
                .AddComponent<FieldStop>().trip=this;
        }

        public void Say(string line)
        {
            message=line;
            until=Time.unscaledTime+3.2f;
        }

        public void Discover(int bit)
        {
            if((State.discoveries&bit)!=0) return;
            State.discoveries|=bit;
            Say("Journal updated   /   "+(bit==1?Settings.trailLabel:bit==2?Settings.bendLabel:Settings.lakeLabel));
        }

        public bool ReachFor(Collider target)
        {
            if(Action.Busy || Blocked || State.pickedUp || !target || target.gameObject!=snack ||
                State.counts[(int)Gear.Food]>=Kit[Gear.Food].limit || !focus.CanReach(target)) return false;
            pickup=target;
            Hands.ReachPoint=target.bounds.center;
            return Action.Begin(FieldVerb.PickUp,Gear.Food,.84f,.51f);
        }

        bool TakeBar()
        {
            if(State.pickedUp || !State.Add(Gear.Food,1,Kit)) return false;
            State.pickedUp=true;
            snack.SetActive(false);
            Report("Collect","Food");
            load=State.Weight(Kit);
            Cue(paper);
            return true;
        }

        public void Fill()
        {
            if(Action.Busy || !CanFill || State.waterMl!=0) { Say(FillPrompt); return; }
            Action.Begin(FieldVerb.Collect,Gear.Bottle,.83f,.6f);
        }

        public void Equip(Gear item)
        {
            if(Carrying && item!=Gear.None)return;
            if(Afloat && item!=Gear.None && item!=Gear.Camera)return;
            if(item==Gear.Rod && !FishingAllowed){Say("Fishing is closed for this chapter.");return;}
            var previous=State.held;
            if(Action.Busy || !State.Equip(item)) return;
            if(previous!=item && item!=Gear.None)Report("Equip",item.ToString());
            if(item!=Gear.Camera) ExitFinder();
            if(item!=Gear.Rod) Retrieve();
            inspect=false;
            if(Cook.filter) FoodView();
            Cue(item==Gear.Light?click:paper);
        }

        void Toggle(Gear item) => Equip(State.held==item?Gear.None:item);

        public void Use(Gear item)
        {
            if(Carrying || Afloat && item!=Gear.Camera)return;
            if(Action.Busy) return;
            var deploy=Deployable(item);
            if(deploy.HasValue) { Preview(deploy.Value); return; }
            switch(item)
            {
                case Gear.Camera:
                    if(!Framing && !(Mouse.current?.rightButton.isPressed??false)) Shutter();
                    return;
                case Gear.Meal:
                    if(State.held==Gear.Meal && Cook.portion!=Recipe.None) Action.Begin(FieldVerb.Dine,Gear.Meal,1.9f*Settings.actionDuration,.68f);
                    return;
                case Gear.Mug:
                    if(State.held==Gear.Mug && Cook.mug>0) Action.Begin(FieldVerb.Sip,Gear.Mug,1.5f*Settings.actionDuration,.62f);
                    return;
                case Gear.Food:
                    if(State.counts[(int)item]<=0 || State.nutrition>=100)
                    {
                        Say(State.counts[(int)item]==0?"No bars left.":"Already full.");
                        return;
                    }
                    Open(Panel.Walk);
                    if(Action.Begin(FieldVerb.Consume,item,1.8f,.57f)) Cue(paper);
                    return;
                case Gear.Bottle:
                    if(State.untreated || State.waterMl==0 || State.hydration>=100)
                    {
                        Say(State.untreated?"Untreated water. Do not drink.":State.waterMl==0?"Bottle empty.":"Already hydrated.");
                        return;
                    }
                    Open(Panel.Walk);
                    if(State.held!=item) Equip(item);
                    Action.Begin(FieldVerb.Drink,item,1.95f,.53f);
                    return;
                case Gear.Light:
                    if(State.held!=Gear.Light) Equip(Gear.Light);
                    if(State.battery<=0){ Say("Battery empty."); return; }
                    Action.Begin(FieldVerb.Use,Gear.Light,.26f,.47f);
                    return;
                case Gear.Journal:
                    if(State.held==Gear.Journal && Action.Begin(FieldVerb.Read,item,.48f,.51f)) Cue(paper);
                    return;
                case Gear.Map:
                case Gear.Compass:
                    inspect=!inspect;
                    Cue(paper);
                    break;
                default:return;
            }
            Hands.Use();
            load=State.Weight(Kit);
        }

        public void TogglePack()
        {
            if(panel==Panel.Walk && Camp.Out(Site.Pack) && (Camp.At(Site.Pack)-transform.position).sqrMagnitude>36)
            {
                Locate(Site.Pack);
                return;
            }
            Open(panel==Panel.Pack?Panel.Walk:Panel.Pack);
        }

        public void CancelAction()
        {
            if(Action.Verb==FieldVerb.PickUp && !Action.Committed) Hands.AbortReach();
            if(Action.Verb==FieldVerb.Camp || preview) CancelSite();
            pickup=null;
            Action.End();
        }

        public void Animate(float dt,float motion,bool closeView)
        {
            bool ready=Hands.Visible==Action.Prop && Hands.Raised;
            float before=Action.Phase;
            if(Action.Advance(dt,ready))
            {
                if(Action.Verb==FieldVerb.Camp) CampEvent();
                if(Action.Verb==FieldVerb.Sip) Sip();
                if(Action.Verb==FieldVerb.Dine) EatMeal();
                if(Action.Verb==FieldVerb.PickUp)
                {
                    if(!focus.CanReach(pickup) || !TakeBar())
                    {
                        Hands.AbortReach();
                        CancelAction();
                        Say("Pickup cancelled.");
                    }
                    else Say("Packed one oat bar.");
                }
                if(Action.Verb==FieldVerb.Collect && CanFill && State.Collect(Settings))
                {
                    Cue(swallow);
                    Say("Untreated water collected. Do not drink.");
                }
                if(Action.Verb==FieldVerb.Consume && State.Eat(Settings))
                {
                    Cue(bite);
                    Say("Ate an oat bar.");
                }
                if(Action.Verb==FieldVerb.Drink && State.Drink(Settings))
                {
                    Cue(swallow);
                    Say(State.waterMl+" ml of drinking water left.");
                }
                load=State.Weight(Kit);
                if(Action.Verb==FieldVerb.Read) State.page=(State.page+1)%3;
                if(Action.Verb==FieldVerb.Use)
                {
                    State.beam=!State.beam && State.battery>0;
                    Cue(click);
                }
            }
            if(Action.Verb==FieldVerb.Consume || Action.Verb==FieldVerb.Drink)
            {
                if((before<.18f && Action.Phase>=.18f) || (before<.87f && Action.Phase>=.87f))
                    Cue(Action.Verb==FieldVerb.Drink?click:paper);
            }
            if(preview && Action.Verb==FieldVerb.Camp && preview.site==Site.Tent)
            {
                float t=Action.Phase;
                preview.transform.localScale=new Vector3(.25f+.75f*Action.Window(0,.25f),
                    .06f+.94f*Action.Window(.24f,.71f),.36f+.64f*Action.Window(.08f,.34f));
                if(before<.32f && t>=.32f) Cue(click);
            }
            if(Action.Verb==FieldVerb.Camp && working && !Action.Committed)
            {
                if(operation==Job.Pack && working.site==Site.Tent)
                    shelterMesh.localScale=new Vector3(1-.62f*Action.Window(.4f,.72f),
                        1-.88f*Action.Window(.12f,.54f),1-.52f*Action.Window(.4f,.72f));
                if(operation==Job.Place && working.site!=Site.Tent)
                    working.transform.localScale=Vector3.one*(.04f+.96f*Action.Window(.43f,.71f));
            }
            Hands.Running=Sprinting;
            Hands.Crouched=body.height<1.5f;
            Hands.Present(State,Settings,dt,motion,closeView,Blocked);
            if(Action.Verb==FieldVerb.Camp && Cook.vessel!=Vessel.None)
            {
                if(operation==Job.Pour || operation==Job.Decant)
                    pans[(int)Cook.vessel].gameObject.SetActive(Hands.Visible!=Gear.Work);
                if(operation==Job.Pour || operation==Job.Brew)
                {
                    waitingCup.gameObject.SetActive(false);
                    dripper.gameObject.SetActive(false);
                }
                if(operation==Job.Serve) contents.gameObject.SetActive(false);
            }
            if(Action.Phase>=1) CancelAction();
        }

        void Open(Panel value)
        {
            if(value!=Panel.Walk) { ExitFinder(); CancelAction(); Retrieve(); }
            panel=value;
            Cursor.lockState=Blocked?CursorLockMode.None:CursorLockMode.Locked;
            Cursor.visible=Blocked;
            emptyConfirm=false;
            if(Blocked) Cue(paper);
        }

        void Update()
        {
            if(!hiker) return;
            var kb=Keyboard.current;
            if(kb==null) return;
            var k=Keys;
            if(panel==Panel.Actions) { ListInput(kb); return; }
            if(kb[k.menu].wasPressedThisFrame)
            {
                Open(Blocked?Panel.Walk:Panel.Pause);
                return;
            }
            if(panel==Panel.Notes) { JournalKeys(kb); return; }
            if(!Blocked && (kb[k.journal].wasPressedThisFrame || kb.nKey.wasPressedThisFrame))
            {
                if(!Action.Busy) ShowJournal(kb.nKey.wasPressedThisFrame?3:0);
                return;
            }
            if(kb[k.pack].wasPressedThisFrame)
            {
                TogglePack();
                return;
            }
            if(Blocked || Cursor.lockState!=CursorLockMode.Locked || ChangingSeat) return;
            if(kb.f9Key.wasPressedThisFrame){VisitRiver();return;}
            if(OnRiver && kb.f10Key.wasPressedThisFrame){RecoverRiver();return;}
            if(Carrying){if(kb.kKey.wasPressedThisFrame)EndCarry();return;}
            if(Afloat){BoatKeys(kb);return;}
            if(OnRiver && kb.kKey.wasPressedThisFrame)
            {
                if(!BeginCarry())Say("Aim at the kayak beside the left portage post.");
                return;
            }
            if(Action.Busy)
            {
                if(kb[k.lower].wasPressedThisFrame) { CancelAction(); Equip(Gear.None); }
                return;
            }
            if(preview)
            {
                if(kb[k.lower].wasPressedThisFrame) CancelSite();
                if(kb[k.use].wasPressedThisFrame) rotationStep=(rotationStep+1)%12;
                return;
            }
            if(kb.pKey.wasPressedThisFrame) Toggle(Gear.Camera);
            RestKey(kb);
            if(Action.Busy) return;
            if(kb[k.mug].wasPressedThisFrame)
            {
                if(!Cook.waiting) Toggle(Gear.Mug);
                else Say(Cook.waiting?"Pick up the mug beside the kettle.":"Brew coffee at the kettle.");
            }
            if(kb[k.watch].wasPressedThisFrame) Toggle(Gear.Watch);
            if(Debug.isDebugBuild && kb.f6Key.wasPressedThisFrame) State.minutes+=60;
            if(kb[k.map].wasPressedThisFrame) Toggle(Gear.Map);
            if(kb[k.compass].wasPressedThisFrame) Toggle(Gear.Compass);
            if(kb[k.bottle].wasPressedThisFrame) Toggle(Gear.Bottle);
            if(kb[k.light].wasPressedThisFrame) Use(Gear.Light);
            if(kb[k.lower].wasPressedThisFrame) Equip(Gear.None);
            if(State.held==Gear.Rod) FishingInput(kb);
            else if(kb[k.use].wasPressedThisFrame) Use(State.held);
        }

        void LateUpdate()
        {
            if(!hiker) return;
            var p=transform.position;
            float dt=Time.deltaTime;
            RiverFrame(dt);
            if(!Carrying)BoatFrame(dt);
            Hands.portageGrip=Carrying;
            Hands.shaft=Afloat && !ChangingSeat && State.held==Gear.None?Kayak.paddle:null;
            PoseRest(dt);
            FinderInput(dt);
            Survey(dt);
            travel=Afloat || Carrying?0:new Vector2(body.velocity.x,body.velocity.z).magnitude;
            if(!Blocked && Cursor.lockState==CursorLockMode.Locked)
            {
                bool lit=State.beam;
                if(fastRest) State.Rest(dt*Settings.restMinutesPerSecond,false,Settings);
                else if(!Sleeping) State.Tick(dt,travel>.15f,Sprinting && travel>3.15f,load,Settings);
                if(lit && !State.beam) Say("Battery empty.");
                if((p-FieldPaper.Post).sqrMagnitude<16) Discover(1);
                if((p-FieldPaper.Bend).sqrMagnitude<12) Discover(2);
                if(Northwoods.Shore(p.x,p.z)<2.4f) Discover(4);
                if(Time.time>=nextReminder && Hint==null)
                {
                    float threshold=Settings.lowThreshold;
                    if(State.stamina<threshold) { Say("Catching my breath."); Cue(breath); }
                    else if(State.hydration<threshold) Say("I'm thirsty.");
                    else if(State.nutrition<threshold) Say("Time for a snack.");
                    else if(State.energy<threshold) Say("A minute off my feet would help.");
                    nextReminder=Time.time+(Hint==null?2:32);
                }
            }
            float minutes=!Blocked && Cursor.lockState==CursorLockMode.Locked?dt*Settings.gameMinutesPerSecond:0;
            Heat(minutes);
            UpdateHearth(minutes);
            SkyTime();
            Animate(dt,travel,inspect || (Mouse.current?.rightButton.isPressed??false));
            CampaignTick();
            if(pressingShutter){pressingShutter=false;Shutter();}
        }

        public bool Save(TrekSave target)
        {
            State.position=transform.position;
            State.yaw=transform.eulerAngles.y;
            State.pitch=Afloat?waterPitch:hiker.Pitch;
            return target.Write(State,Kit,Settings);
        }

        public bool Restore(TrekState data)
        {
            if(data==null || !data.Valid(Kit,Settings) || route.Day(data.journey.chapter)==null) return false;
            Vector3 p=data.position;
            if(data.boat.river && (!BuildRiver() || !lake.River(p) || !lake.River(data.boat.point)))return false;
            if(data.boat.carrying && (!AtTakeout(new Vector3(data.boat.fromX,0,data.boat.fromZ)) || !float.IsFinite(data.boat.fromX) || (p-TrailPoint(data.boat,data.boat.carry)).sqrMagnitude>.05f))return false;
            if(!data.boat.aboard)
            {
                if(lake.DepthAt(p)>hiker.Water.Limit ||
                   !lake.Bed(p).Raycast(new Ray(new Vector3(p.x,10,p.z),Vector3.down),out var ground,20) ||
                   Abs(ground.point.y-p.y)>.7f) return false;
                p.y=ground.point.y+.12f;
            }
            if(!data.boat.placed)
            {
                data.boat.placed=true;data.boat.point=Kayak.launch;data.boat.heading=TouringKayak.StartYaw;
                // A pre-kayak walk may have ended in the new mooring.
                var offset=Quaternion.Euler(0,-TouringKayak.StartYaw,0)*(p-Kayak.launch);
                if(Abs(offset.x)<.72f && Abs(offset.z)<2.35f)
                {
                    data.boat.point=new Vector3(10.5f,lake.SurfaceHeight,3.4f);
                    data.boat.heading=0;
                }
            }
            if(Abs(data.boat.point.y-lake.Level(data.boat.point))>.01f)return false;
            if(!ClearForRestore(data,p)) return false;
            // Ambient residents are transient. Never load the capsule or camp
            // inside a blocker belonging to the previous walk.
            foreach(var resident in residents)
            {
                resident.awake=false;
                resident.rig.root.gameObject.SetActive(false);
            }
            survey=0;
            body.enabled=false;
            transform.SetPositionAndRotation(p,Quaternion.Euler(0,data.yaw,0));
            body.enabled=true;
            CancelAction();
            hiker.RestoreLook(data.pitch);
            hiker.Water=new Wading(body,new[]{lake},owner.wading,data.boat.river?River.Bank(River.launch)+Vector3.up*.1f:Northwoods.Spawn);
            Retrieve();
            ExitFinder();
            draft=""; loaded=null;
            bool changeChapter=Story.chapter!=data.journey.chapter;
            State=data;
            Story.RecoverFlags(route);
            titleDay=null;
            if(State.held==Gear.Rod && !FishingAllowed)State.held=Gear.None;
            LandingActive=false;
            seatTime=0;waterPitch=data.pitch;
            Kayak.ResetPose(Boat);
            Hands.shaft=null;Hands.portageGrip=Carrying;
            body.enabled=!Afloat && !Carrying;
            if(Carrying){Kayak.hull.enabled=false;CarryPose();}
            if(Afloat)SeatView();
            if(changeChapter) BuildStory();
            pendingSave=transition=false;
            opened=null;
            fastRest=guiding=false;
            recline=0;
            seatBlend=Camp.seated?1:0;
            SyncCamp();
            if(Camp.inside) hiker.eyes.transform.position=CabinEye;
            if(Sitting) hiker.eyes.transform.position=SeatEye;
            SkyTime();
            load=data.Weight(Kit);
            snack.SetActive(!data.pickedUp);
            inspect=false;
            nextReminder=Time.time+2;
            return true;
        }

        void Cue(AudioClip sound)
        {
            voice.PlayOneShot(sound,owner.ambience*.47f);
            WildlifeNoise(transform.position,sound==click?.72f:.35f);
        }
        static AudioClip Sound(int type,float duration)
        {
            const int rate=16000;
            var samples=new float[(int)(rate*duration)];
            var rng=new System.Random(520+type);
            float low=0;
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/(float)rate;
                float noise=(float)rng.NextDouble()*2-1;
                low+=.12f*(noise-low);
                float x=type==1?(noise+Sin(4700*t))*.52f*Exp(-60*t):
                    type==2?.36f*Sin(2*PI*(265*t-120*t*t))*Pow(Sin(t*13),4)+low*.4f:
                    type==3?noise*.61f*Abs(Sin(75*t))*Exp(-4*t):
                    type==4?low*.8f:noise*.18f+low*.4f;
                samples[i]=x*Sin(PI*t/duration);
            }
            var clip=AudioClip.Create("Gear "+type,samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }

        void OnDestroy()
        {
            Shader.SetGlobalFloat("_NorthNight",0);
            Shader.SetGlobalVector("_SunPath",Vector4.zero);
            Shader.SetGlobalVector("_CampGlow",Vector4.zero);
            foreach(var sound in new[]{gasTrack,boilTrack,pourTrack,clink}) if(sound) Destroy(sound);
            foreach(var sound in wildAudio) if(sound) Destroy(sound);
            if(printImage) Destroy(printImage);
            if(fireTrack) Destroy(fireTrack);
            Cursor.visible=true;
            foreach(var sound in new[]{paper,click,swallow,bite,breath}) if(sound) Destroy(sound);
        }
    }
}
