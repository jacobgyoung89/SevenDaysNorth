using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        float baseFov,requestedZoom=1,magnification=1,flash;
        bool pressingShutter,aimLatched;
        float keyTime;
        int previousDirection;
        void ZoomInput(float dt,Mouse mouse)
        {
            var kb=Keyboard.current;
            float step=Settings.zoomStep;
            float wheel=mouse.scroll.y.ReadValue();
            if(Abs(wheel)>.001f) requestedZoom+=Sign(wheel)*step;
            int direction=0;
            if(kb!=null)
            {
                if(kb.equalsKey.isPressed || kb.numpadPlusKey.isPressed) direction++;
                if(kb.minusKey.isPressed || kb.numpadMinusKey.isPressed) direction--;
                if(kb[Keys.use].wasPressedThisFrame){requestedZoom=1;direction=0;}
            }
            if(direction!=previousDirection)
            {
                keyTime=0;
                requestedZoom+=direction*step;
            }
            else if(direction!=0)
            {
                keyTime+=dt;
                if(keyTime>.22f) requestedZoom+=direction*dt*Settings.keyboardZoomRate;
            }
            previousDirection=direction;
            requestedZoom=Clamp(requestedZoom,1,Max(1,Settings.maxZoom));
        }
        public bool Framing=>Hands && Hands.eyeBlend>.001f;
        void ExitFinder()
        {
            if(baseFov>0 && hiker && hiker.eyes) hiker.eyes.fieldOfView=baseFov;
            if(Hands) Hands.eyeBlend=0;
            aimLatched=false;previousDirection=0;keyTime=0;
            baseFov=flash=0; magnification=requestedZoom=1; pressingShutter=false;
        }
        void OnDisable()=>ExitFinder();
        void FinderInput(float dt)
        {
            var mouse=Mouse.current;
            if(State.held!=Gear.Camera || Blocked || Action.Busy || mouse==null || Cursor.lockState!=CursorLockMode.Locked)
            {
                if(baseFov>0 || aimLatched) ExitFinder();
                return;
            }
            if(Settings.toggleCameraAim && mouse.rightButton.wasPressedThisFrame) aimLatched=!aimLatched;
            if(!Settings.toggleCameraAim) aimLatched=false;
            bool aim=(Settings.toggleCameraAim?aimLatched:mouse.rightButton.isPressed) &&
                Hands.Visible==Gear.Camera && Hands.Raised;
            if(!aim && baseFov==0) return;
            if(baseFov==0) baseFov=hiker.eyes.fieldOfView;
            float rate=dt/Max(.05f,Settings.raiseSeconds);
            Hands.eyeBlend=MoveTowards(Hands.eyeBlend,aim?1:0,rate);
            if(!Framing){ ExitFinder();return; }
            if(aim) ZoomInput(dt,mouse);
            magnification=MoveTowards(magnification,requestedZoom,dt*Max(5,Settings.keyboardZoomRate));
            float power=SmoothStep(1,magnification,Hands.eyeBlend);
            hiker.eyes.fieldOfView=2*Rad2Deg*Atan(Tan(baseFov*.5f*Deg2Rad)/power);
            pressingShutter=aim && Hands.eyeBlend>=.98f && mouse.leftButton.wasPressedThisFrame;
        }
        void FinderOverlay()
        {
            if(!Framing) return;
            float w=Screen.width,h=Screen.height,x=w*.5f,y=h*.5f;
            var previous=GUI.color;
            void Line(float left,float top,float width,float height)=>
                GUI.DrawTexture(new Rect(left,top,width,height),Texture2D.whiteTexture);
            float alpha=SmoothStep(0,1,Hands.eyeBlend);
            GUI.color=new Color(1,1,1,alpha*.24f);
            for(int i=1;i<3;i++){Line(w*i/3,0,1,h);Line(0,h*i/3,w,1);}
            GUI.color=new Color(1,1,.91f,.88f*alpha);
            for(int i=-1;i<=1;i+=2)
            {
                Line(x+i*17,y-11,1,22);
                Line(x+(i<0?-17:10),y-11,7,1);
                Line(x+(i<0?-17:10),y+11,7,1);
            }
            Line(x-1,y-1,3,3);
            float actual=SmoothStep(1,magnification,Hands.eyeBlend);
            GUI.Box(new Rect(x-92,h-78,184,25),$"1×    /    {actual:0.0}×    /    {Settings.maxZoom:0.#}×");
            GUI.Box(new Rect(x-154,h-49,308,25),"+ / −   Zoom     "+Keys.use+"   Reset     Left click   Shoot");
            if(Hint!=null) GUI.Box(new Rect(x-151,24,302,27),Hint);
            if(Time.unscaledTime<flash)
            {
                GUI.color=new Color(1,1,1,(flash-Time.unscaledTime)*2.4f);
                Line(0,0,w,h);
            }
            GUI.color=previous;
        }
    }
}
