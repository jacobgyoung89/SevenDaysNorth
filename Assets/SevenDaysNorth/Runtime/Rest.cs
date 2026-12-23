using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        Transform boots;
        float recline,seatBlend;
        bool fastRest;
        public bool Sleeping=>Action.Verb==FieldVerb.Camp && operation==Job.Sleep;
        public bool Sitting=>Camp.seated;
        public float Recline=>recline;
        public float SitBlend=>seatBlend;
        public Vector3 SeatEye=>Camp.seat+up*.95f;
        public Vector3 BedEye=>CabinEye+Quaternion.Euler(0,Camp.spots[1].yaw,0)*new Vector3(0,-.39f,.52f);

        void Seats()
        {
            FitTrousers();
            int count=0;
            foreach(var p in owner.restSpots)
            {
                if(Northwoods.Shore(p.x,p.z)<.85f) continue;
                var go=owner.Box("Rest here",p,new Vector3(.54f,.35f,.46f));
                var node=go.AddComponent<CampPoint>();
                node.pack=this; node.site=Site.Seat; node.index=count++;
            }
        }
        void RestKey(Keyboard kb)
        {
            if(OnRiver)return;
            if(kb[Keys.sit].wasPressedThisFrame && !Camp.inside && !preview && !hiker.Water.Wet)
            {
                StartSeat(!Sitting);
            }
            else if(Sitting && kb[Keys.wait].wasPressedThisFrame)
            {
                if(Camp.lit || Cook.gas) { Say("Put out both heat sources before fast rest."); return; }
                fastRest=!fastRest;
                Say(fastRest?"Time passing   /   "+Keys.wait+"  Resume":"Normal time");
            }
        }
        void StartSeat(bool sit)
        {
            if(!Action.Begin(FieldVerb.Camp,Gear.None,.72f*Settings.actionDuration,.48f)) return;
            working=null;
            operation=sit?Job.Sit:Job.Stand;
        }
        void RestEvent()
        {
            if(operation==Job.Sleep)
            {
                if(!CanSleep) return;
                float hours=Settings.sleepHours;
                State.Rest(hours*60,true,Settings);
                Report("Sleep");
                Say($"Day {State.WorldDay}   /   {State.Clock/60:00}:{State.Clock%60:00}");
                return;
            }
            if(working && !focus.CanReach(working.GetComponent<Collider>())) return;
            Camp.seated=operation==Job.Sit;
            Camp.seat=working && working.site==Site.Seat?working.transform.position+up*.15f:transform.position;
            fastRest=false;
            if(Sitting) Say(Keys.sit+" Stand    /    "+Keys.wait+" Fast rest");
        }
        bool CanSleep=>Camp.inside && Camp.bed && !Camp.open && !Camp.lit && !Cook.gas;
        void PoseRest(float dt)
        {
            seatBlend=MoveTowards(seatBlend,Sitting?1:0,dt*1.65f);
            recline=Sleeping?Action.Window(.02f,.36f)*(1-Action.Window(.77f,1)):0;
            PoseLegs();
            if(Blocked || !Sitting || Camp.lit || Cook.gas) fastRest=false;
        }
        void FadeSleep()
        {
            if(!Sleeping) return;
            float alpha=Action.Window(.22f,.46f)*(1-Action.Window(.67f,.94f));
            GUI.color=new Color(.025f,.03f,.04f,alpha);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
    }
}
