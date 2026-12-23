using UnityEngine;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    public sealed partial class CampState
    {
        public bool Valid(TrekState player,TrekSettings cfg)
        {
            bool Range(float x,float max)=>x>=0 && x<=max;
            if(spots==null || spots.Length!=4 || kitchen==null || collected<0 || (collected>>30)!=0 ||
                !Range(wood,120) || !Range(woodKg,1) || woodKg<=0 || !Range(burn,10800) || !Range(reserve,10800) || (Out(Site.Fire) && reserve>0)) return false;
            if((bed || open || inside) && !Out(Site.Tent) || inside && seated ||
                seated && !Range((seat-player.position).sqrMagnitude,9) ||
                inside && !Range((At(Site.Tent)-player.position).sqrMagnitude,16)) return false;
            for(int i=0;i<4;i++)
            {
                var s=spots[i];
                if(!s.placed) continue;
                if(!Range(Abs(s.point.x),40) || !Range(Abs(s.point.z),44) || !Range(Abs(s.point.y),8) ||
                    !Range(Abs(s.yaw),360)) return false;
            }
            var k=kitchen;
            if(lit && burn<=0 || burn>0 && !Out(Site.Fire) ||
                k.gas && (!Out(Site.Stove) || k.fuel<=0) || !Range(k.fuel,90)) return false;
            if(!Range((int)k.vessel,3) || !Range(k.fish,6) || k.prepareFish && k.fish==0 || !Range((int)k.portion,3) || (k.portion!=Recipe.None && k.meal!=Recipe.None) || !Range((int)k.meal,3) || !Range(k.heat,1) || !Range(k.progress,1) ||
                !Range(k.ml,cfg.capacityMl) || !Range(k.mug,250) || k.mug%50!=0 ||
                !Range(k.oats,3) || !Range(k.hash,2) || !Range(k.grounds,5) || !Range(k.alert,45)) return false;
            if(k.vessel!=Vessel.None && ((k.host!=Site.Fire && k.host!=Site.Stove) || !Out(k.host))) return false;
            if(k.vessel==Vessel.None && (k.ml>0 || k.filter || k.waiting || k.meal!=Recipe.None) ||
                k.vessel!=Vessel.Kettle && k.ml>250 || k.raw && k.boiled ||
                k.ml==0 && (k.raw || k.boiled || k.heat>0) || k.boiled!=(k.heat==1)) return false;
            if(k.filter && !k.CanBrew || k.waiting && (k.mug!=250 || k.vessel!=Vessel.Kettle) ||
                !Available(player.held)) return false;
            if(k.meal!=Recipe.None && (k.meal!=k.Choice || k.ml>0) || k.meal==Recipe.None && k.progress>0) return false;
            return true;
        }
    }

    public sealed partial class Backpack
    {
        // Validate the proposed world, not colliders belonging to the walk being replaced.
        bool ClearForRestore(TrekState data,Vector3 p)
        {
            var previous=State;
            bool wasEnabled=body.enabled;
            bool wasSolid=Kayak.hull.enabled;
            Kayak.hull.enabled=false;
            body.enabled=false;
            try
            {
                State=data;
                SyncCamp();
                for(int i=0;i<points.Length;i++)
                {
                    var s=Camp.spots[i];
                    if(!s.placed) continue;
                    points[i].gameObject.SetActive(false);
                    Camp.spots[i].placed=false;
                    try
                    {
                        if(!Suitable((Site)i,s.point,s.yaw,out var anchor,out _) ||
                            (s.point-anchor).sqrMagnitude>.01f) return false;
                    }
                    finally
                    {
                        Camp.spots[i]=s;
                        points[i].gameObject.SetActive(true);
                    }
                }
                Physics.SyncTransforms();
                var b=data.boat;
                if(!Kayak.motion.Clear(b.point,b.heading))return false;
                if(b.aboard)return true;
                if(b.carrying)return ClearCarry(b,b.carry);
                var local=Quaternion.Euler(0,-b.heading,0)*(p-b.point);
                local.z-=Clamp(local.z,-Watercraft.Half,Watercraft.Half);
                if(local.x*local.x+local.z*local.z<.69f*.69f)return false;
                return !Physics.CheckCapsule(p+Vector3.up*.35f,p+Vector3.up*1.46f,.29f,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            }
            finally
            {
                State=previous;
                SyncCamp();
                body.enabled=wasEnabled;
                Kayak.hull.enabled=wasSolid;
            }
        }
    }
}
