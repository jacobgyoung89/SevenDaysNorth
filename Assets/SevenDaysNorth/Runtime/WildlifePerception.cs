using UnityEngine;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    // One accumulator per resident. Visual detection and hearing are independent.
    internal sealed class WildlifePerception
    {
        internal float awareness,last,nearTime,noise;
        internal int level;
        internal bool visible;
        internal Vector3 stimulus;
        public void Reset(float now)
        {
            last=now;level=0;visible=false;noise=nearTime=awareness=0;
        }
        internal void Hear(Vector3 point,float strength)
        {
            if(strength<=noise) return;
            noise=strength;stimulus=point;
        }
        internal void Observe(Animal animal,CharacterController player,Vector3 eye,WildlifeMap map,
            float pace,bool running,bool low,float now)
        {
            var s=animal.spec;
            float dt=Clamp(now-last,0,1);last=now;
            var root=animal.root;
            var origin=animal.neck.position+Vector3.up*(s.aquatic?.18f:.22f*root.localScale.x);
            var delta=eye-origin;
            float d=Vector3.Distance(root.position,player.transform.position);
            float visualRange=s.range*s.sight*(low?.59f:1);
            var horizontal=Vector3.ProjectOnPlane(delta,Vector3.up).normalized;
            visible=d<=visualRange && Vector3.Dot(horizontal,root.forward)>=Cos(s.fieldOfView*.5f*Deg2Rad);
            if(visible && Physics.Raycast(origin,delta.normalized,out var hit,delta.magnitude,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) visible=hit.collider==player;
            if(visible)
            {
                int count=CeilToInt(delta.magnitude/.22f);
                for(int i=1;i<count;i++)
                    if(!map.ClearAt(origin+delta*(i/(float)count),.025f,true)){visible=false;break;}
            }
            float speed=Clamp01(pace/5);
            float loudness=pace<.12f?0:low?.22f:running?1.25f:.5f+.35f*speed;
            float audible=Clamp01(loudness-d/Max(.1f,s.hearingRange*s.hearing));
            if(visible || audible>noise) stimulus=player.transform.position;
            float close=Clamp01(1-d/s.playerSpace);
            float sight=visible?(1-.72f*d/Max(.1f,visualRange))*(low?.42f:1):0;
            bool sensed=visible || audible>0 || noise>0 || close>0;
            nearTime=MoveTowards(nearTime,sensed?6:0,dt);
            float gain=(sight*(21+speed*29)+audible*50+close*90+nearTime*1.6f)*s.caution;
            awareness=Clamp(awareness+(sensed?gain:-s.decay)*dt+noise*35,0,100);
            noise=0;
            int next=awareness>=s.avoidAt?3:awareness>=s.alertAt?2:awareness>=s.cautiousAt?1:0;
            float threshold=level==3?s.avoidAt:level==2?s.alertAt:s.cautiousAt;
            if(next>=level || awareness<=Max(0,threshold-9)) level=next;
        }
    }

    public sealed partial class Backpack
    {
        public void WildlifeNoise(Vector3 point,float strength)
        {
            foreach(var a in residents)
            {
                if(!a.awake) continue;
                var s=a.rig.spec;
                float distance=Vector3.Distance(point,a.rig.root.position);
                a.senses.Hear(point,Clamp01(strength-distance/Max(.1f,s.hearingRange*s.hearing)));
            }
        }
#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            if(!Application.isPlaying || Settings==null || !Settings.ecology.debugWildlife) return;
            foreach(var a in residents)
            {
                if(!a.awake) continue;
                var t=a.rig.root; var s=a.rig.spec;var p=t.position;
                UnityEditor.Handles.color=Color.green;
                UnityEditor.Handles.DrawWireDisc(p,Vector3.up,s.range*s.sight);
                UnityEditor.Handles.DrawWireArc(p,Vector3.up,Quaternion.Euler(0,-s.fieldOfView*.5f,0)*t.forward,s.fieldOfView,s.range*s.sight*.85f);
                for(int i=-1;i<=1;i+=2) Gizmos.DrawRay(p,Quaternion.Euler(0,i*s.fieldOfView*.5f,0)*t.forward*s.range*s.sight*.85f);
                UnityEditor.Handles.color=Color.yellow;
                UnityEditor.Handles.DrawWireDisc(p,Vector3.up,s.hearingRange*s.hearing);
                UnityEditor.Handles.color=Color.red;
                UnityEditor.Handles.DrawWireDisc(p,Vector3.up,s.playerSpace);
                if(a.moving)
                {
                    Gizmos.color=Color.cyan;
                    Gizmos.DrawLine(p,a.goal);Gizmos.DrawSphere(a.goal,.12f);
                    Gizmos.DrawRay(p,Direction(a,a.travelled)*1.6f);
                }
                UnityEditor.Handles.Label(p+Vector3.up*2,$"{s.kind}  {a.rig.mode}  {a.senses.awareness:F0}/100  LOS {a.senses.visible}\n"+
                    $"Active  {HabitatAt(p)}   {a.speed:F1} m/s   site {a.site?.use.ToString()??"none"}   audio {(a.source && a.source.isPlaying?"on":"quiet")}\n"+
                    (a.rig.mode==BehaviourMode.Recovery?"Blocked • recovering":a.moving?$"Progress check {a.check-Time.time:F1}s":"Stopped"));
            }
        }
#endif
    }
}
