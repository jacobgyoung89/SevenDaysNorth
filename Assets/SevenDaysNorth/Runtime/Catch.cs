using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using Dice=UnityEngine.Random;

namespace SevenDaysNorth
{
    public enum CastPhase { Ready, Wind, Flight, Drift, Bite, Fight, Landed, Return }
    public sealed partial class Backpack
    {
        public CastPhase Line {get;private set;}
        float timer,waitBite,tension,progress,slack,reelSound;
        int length;
        Stock fish;
        bool keep;
        string CatchName=>fish.name+"   "+length+" cm";
        void Retrieve()
        {
            Line=CastPhase.Ready;
            Hands.strain=Hands.snap=Hands.windup=Hands.showFish=timer=progress=tension=slack=reelSound=0;
            Hands.lineOut=false;
        }
        void FishingInput(UnityEngine.InputSystem.Keyboard keyboard)
        {
            var key=keyboard[Keys.use];
            FishTick(Time.deltaTime,key.wasPressedThisFrame,key.isPressed,keyboard.kKey.wasPressedThisFrame);
        }
        public void FishTick(float dt,bool press,bool held,bool retain)
        {
            if(State.held!=Gear.Rod || Blocked || Action.Busy){Retrieve();return;}
            var cfg=Settings.fishery;
            timer+=dt;
            if(Line>=CastPhase.Flight && Line<CastPhase.Landed &&
                ((transform.position-bank).sqrMagnitude>2.25f || !focus.ClearTo(splash)))
            { Retrieve();Say("Line retrieved • keep a clear path");return; }
            switch(Line)
            {
                case CastPhase.Ready:
                    if(press){timer=0;Line=CastPhase.Wind;}
                    break;
                case CastPhase.Wind:
                    Hands.windup=Clamp01(timer/Max(.1f,cfg.chargeSeconds));
                    if(held) break;
                    if(cfg.stock.Length==0 || !CastTarget(Hands.windup,out splash))
                    {Retrieve();Say("Face open, deeper water near shore");break;}
                    launch=hiker.eyes.transform.position;
                    bank=transform.position;
                    Hands.windup=0; Hands.lineOut=true;Hands.bob=launch+hiker.eyes.transform.forward;
                    timer=0; Line=CastPhase.Flight;Cue(paper);
                    break;
                case CastPhase.Flight:
                    float t=Clamp01(timer/.75f);
                    Hands.snap=1-t*.7f;
                    Hands.bob=Flight(launch,splash,t);
                    if(t<1) break;
                    Cue(swallow);
                    Line=CastPhase.Drift;timer=0;
                    waitBite=Dice.Range(cfg.biteMin,cfg.biteMax)/Max(.25f,State.Clock<360 || State.Clock>1200?cfg.nightActivity:1);
                    break;
                case CastPhase.Drift:
                    if(press){Retrieve();break;}
                    Hands.snap=Max(0,.3f-timer);
                    Hands.bob=splash+up*.015f*Sin(timer*4);
                    if(timer<waitBite) break;
                    float sum=0;
                    foreach(var item in cfg.stock) sum+=item.odds;
                    sum*=Dice.value;
                    fish=cfg.stock[0];
                    foreach(var item in cfg.stock) if((sum-=item.odds)<=0){fish=item;break;}
                    length=Dice.Range(fish.minCm,fish.maxCm+1);
                    Line=CastPhase.Bite;timer=0;Cue(click);Say("A tug   /   R  Hook");
                    break;
                case CastPhase.Bite:
                    Hands.strain=.29f+.18f*Sin(timer*19);
                    Hands.bob=splash-up*.053f*Sin(timer*19);
                    if(timer>cfg.hookWindow){Retrieve();Say("The spinner came free");}
                    else if(press){Line=CastPhase.Fight;timer=0;Say("Hold R to reel • ease off when the rod bows");}
                    break;
                case CastPhase.Fight:
                    tension=Max(0,tension+dt*(held?fish.resistance*(.39f+.16f*Sin(timer*4)):-.69f));
                    slack=held?0:slack+dt;
                    if(slack>4 || tension>1.22f){Retrieve();Say("The fish slipped away");break;}
                    if(held)
                    {
                        progress+=dt/Max(.5f,cfg.reelSeconds);
                        if(timer>=reelSound){Cue(Call(6));reelSound=timer+.5f;}
                    }
                    if(tension>.79f) Say("Ease off   /   release R");
                    else if(!held && tension<.2f) Say("Hold R to reel");
                    Hands.strain=.12f+.73f*tension+.054f*Sin(timer*17);
                    Hands.bob=Vector3.Lerp(splash,bank,progress*.72f)+right*.22f*Sin(timer*3);
                    Hands.bob.y=lake.SurfaceHeight+.025f;
                    if(progress>=1)
                    {
                        Hands.lineOut=false; Hands.strain=0;
                        Line=CastPhase.Landed;timer=0;reelSound=0;
                        Hands.fishScale=length/32f;Hands.perch=fish==cfg.stock[0];
                        Record(CatchName);
                        Report("CatchFish",CatchName);
                    }
                    break;
                case CastPhase.Landed:
                    Hands.showFish=Clamp01(timer*2);
                    Say(CatchName+"   /   K Keep     R Release");
                    if(timer<.5f || !retain && !press) break;
                    if(retain && Cook.fish>=6){Say("Creel full • R Release");break;}
                    keep=retain;Line=CastPhase.Return;timer=0;
                    break;
                case CastPhase.Return:
                    Hands.showFish=1-Clamp01(timer*2);
                    if(timer<.5f) break;
                    if(keep){Cook.fish++;load=State.Weight(Kit);Cue(paper);}
                    else Cue(swallow);
                    Say(keep?"Packed one fish":"Released into the lake");
                    Retrieve();
                    break;
            }
        }
    }
    public sealed partial class HeldGear
    {
        internal float showFish,fishScale;
        internal bool perch;
        Transform striped,bass;
        Transform CatchModel(GameObject go,bool yellow)
        {
            var a=new Craft();
            int color=yellow?0xb9a640:0x697345;
            a.Oval(zero,new Vector3(.128f,.056f,.031f),color,10);
            a.Oval(down*.02f,new Vector3(.109f,.039f,.028f),0xe9dab1,9);
            for(int i=-3;i<=2;i++)
            {
                float x=i*.027f;
                a.Oval(new Vector3(x,.021f,0),new Vector3(.006f,.035f,.031f*(1-Abs(i)*.09f)),yellow?0x485432:0x464d32,6);
                a.Rod(right*x+up*.034f,right*(x+.014f)+up*(.078f-.003f*i*i),.005f,color);
            }
            foreach(int s in new[]{-1,1})
            {
                a.Oval(new Vector3(-.093f,.012f,s*.02f),one*.011f,0xe9ba52,7);
                a.Oval(new Vector3(-.094f,.012f,s*.026f),one*.007f,0x181920,7);
                a.Panel(right*.095f,right*.183f+up*s*.051f,right*.16f,right*.113f-up*s*.016f,color);
                a.Oval(new Vector3(.026f,-.05f,s*.012f),new Vector3(.027f,.018f,.005f),yellow?0xe07a2a:color,7);
            }
            var model=Part("Catch",go.transform);
            ShowMesh(model,a.f.Finish("Catch"),plain);
            return model.transform;
        }
        bool LandPose(Transform rod)
        {
            if(!striped){striped=CatchModel(rod.gameObject,true);bass=CatchModel(rod.gameObject,false);}
            striped.gameObject.SetActive(showFish>0 && perch);bass.gameObject.SetActive(showFish>0 && !perch);
            thread.enabled=showFish<=0;lure.gameObject.SetActive(showFish<=0);
            if(showFish<=0) return false;
            rod.localPosition=down*3;
            var model=perch?striped:bass;
            model.SetPositionAndRotation(transform.TransformPoint(new Vector3(0,-.074f-(1-showFish)*.48f,.38f)),
                transform.rotation*Quaternion.Euler(0,0,4*Sin(Time.time*9)));
            model.localScale=one*fishScale;
            for(int i=-1;i<=1;i+=2) arms.Pose(i<0,TrailArms.Grip.Page,transform.InverseTransformPoint(model.TransformPoint(new Vector3(i*.078f,-.033f,-.016f))),Quaternion.Euler(0,0,i*34));
            return true;
        }
    }
}
