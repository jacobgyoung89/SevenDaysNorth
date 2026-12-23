using UnityEngine;

namespace SevenDaysNorth
{
    // A short overlay on the live soundscape. No scene load, input capture or change to world time.
    public sealed partial class Backpack
    {
        Chapter titleDay;
        float titleElapsed;
        GUIStyle titleInk;
#if UNITY_EDITOR
        public bool TitleDrawn { get; private set; }
#endif
        public bool ShowingTitle=>titleDay!=null;
        public void ShowDayTitle()
        {
#if UNITY_EDITOR
            TitleDrawn=false;
#endif
            titleDay=Today;
            titleElapsed=0;
        }
        void TickTitle()
        {
            if(!ShowingTitle)return;
            // A slow first shader or terrain frame must not consume the entire introduction.
            titleElapsed+=Mathf.Min(.1f,Time.unscaledDeltaTime);
            if(Blocked || Framing || Sleeping || titleElapsed>=route.titleSeconds)titleDay=null;
        }
        public static float TitleOpacity(float elapsed,float duration)
        {
            if(duration<=0)return 0;
            float fade=Mathf.Min(1.25f,duration*.35f);
            return Mathf.SmoothStep(0,1,Mathf.Min(elapsed,duration-elapsed)/fade);
        }
        void DrawDayTitle()
        {
            if(!ShowingTitle || Blocked || Event.current.type!=EventType.Repaint)return;
            float alpha=TitleOpacity(titleElapsed,route.titleSeconds);
            var old=GUI.color;
            var matrix=GUI.matrix;
            float scale=Mathf.Min(Screen.width/1100f,Screen.height/720f);
            GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f,Screen.height*.29f,0),
                Quaternion.identity,Vector3.one*scale);
            titleInk??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter};
            titleInk.normal.textColor=Color.white;
            void Line(string text,int y,int size,bool bold=false)
            {
                titleInk.fontSize=size;
                titleInk.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
                var r=new Rect(-540,y,1080,size+18);
                GUI.color=new Color(0,0,0,.85f*alpha);
                GUI.Label(r,text,titleInk);
                r.y-=2;
                GUI.color=new Color(1,.96f,.82f,alpha);
                GUI.Label(r,text,titleInk);
            }
            GUI.color=new Color(.035f,.09f,.07f,.53f*alpha);
            GUI.DrawTexture(new Rect(-Screen.width/scale/2,-129,Screen.width/scale,258),Texture2D.whiteTexture);
            Line(route.gameTitle,-108,17,true);
            GUI.color=new Color(.9f,.72f,.4f,alpha);
            GUI.DrawTexture(new Rect(-55,-64,110,2),Texture2D.whiteTexture);
            Line(titleDay.dayLabel,-55,20);
            Line(titleDay.title,-19,46,true);
            Line(titleDay.location+", "+route.region,56,21);
#if UNITY_EDITOR
            if(alpha>0)TitleDrawn=true;
#endif
            GUI.matrix=matrix;
            GUI.color=old;
        }
    }
}
