using System;
using System.Collections.Generic;
using UnityEngine;

namespace SevenDaysNorth
{
    [Serializable] public class Itinerary
    {
        public Chapter[] chapters;
        public string gameTitle,region;
        public float titleSeconds;
        public void Validate()
        {
            var days=new HashSet<int>();
            var ids=new HashSet<string>();
            void Require(bool ok,string id)
            {
                if(!ok)throw new InvalidOperationException("Invalid campaign definition: "+id);
            }
            Require(chapters!=null && titleSeconds>0,"itinerary");
            foreach(var c in chapters)
            {
                Require(days.Add(c.day) && c.day>=1 && c.day<=7 &&
                    (c.next==0 || c.next>c.day && Day(c.next)!=null),"day "+c.day);
                Require(c.missions!=null && c.goals!=null && c.entries!=null && c.caches!=null && c.landmarks!=null,c.title);
                var previous=new HashSet<string>();
                var assigned=new HashSet<string>();
                foreach(var m in c.missions)
                {
                    Require(!string.IsNullOrEmpty(m.id) && (string.IsNullOrEmpty(m.after) || previous.Contains(m.after)) &&
                        previous.Add(m.id) && m.goals?.Length>0,m.id);
                    foreach(var id in m.goals)Require(c.Objective(id)!=null && assigned.Add(id),id);
                    Require(Array.Exists(m.goals,id=>!c.Objective(id).optional),m.id);
                }
                var visiting=new HashSet<string>();
                var checkedGoals=new HashSet<string>();
                void Visit(string id)
                {
                    if(checkedGoals.Contains(id))return;
                    var g=c.Objective(id);
                    Require(g!=null && visiting.Add(id),"missing or cyclic objective "+id);
                    foreach(var dep in g.needs)Visit(dep);
                    if(g.anyOf!=null)foreach(var dep in g.anyOf)Visit(dep);
                    var group=c.Group(id);
                    if(group!=null && !string.IsNullOrEmpty(group.after))
                        foreach(var dep in Array.Find(c.missions,m=>m.id==group.after).goals)
                            if(!c.Objective(dep).optional)Visit(dep);
                    visiting.Remove(id);
                    checkedGoals.Add(id);
                }
                foreach(var g in c.goals)
                {
                    Require(!string.IsNullOrEmpty(g.id) && ids.Add(g.id) && !string.IsNullOrEmpty(g.@event) &&
                        g.count>0 && g.needs!=null && (g.optional || assigned.Contains(g.id)),g.id);
                    Visit(g.id);
                }
                var checkedEntries=new HashSet<string>();
                void VisitEntry(string id)
                {
                    if(checkedEntries.Contains(id))return;
                    var e=c.Find(id);
                    Require(e!=null && visiting.Add(id),"missing or cyclic entry "+id);
                    if(e.requires!=null)foreach(var dep in e.requires)VisitEntry(dep);
                    visiting.Remove(id);
                    checkedEntries.Add(id);
                }
                foreach(var e in c.entries)
                {
                    Require(!string.IsNullOrEmpty(e.id) && ids.Add(e.id),e.id);
                    VisitEntry(e.id);
                }
                foreach(var p in c.landmarks)Require(ids.Add(p.id) &&
                    (string.IsNullOrEmpty(p.requires) || c.Objective(p.requires)!=null),p.id);
                foreach(var cache in c.caches)
                {
                    Require(ids.Add(cache.id) && (string.IsNullOrEmpty(cache.requires) || c.Objective(cache.requires)!=null),cache.id);
                    foreach(var id in cache.contents)Require(c.Find(id)!=null,id);
                }
                Require(string.IsNullOrEmpty(c.opening) || c.Find(c.opening)!=null,c.opening);
                Require(string.IsNullOrEmpty(c.page) || c.Find(c.page)!=null,c.page);
                Require(!c.playable || Array.Exists(c.goals,g=>!g.optional),c.title);
            }
            Require(Day(1)?.playable==true,"start");
        }

        public Chapter Next(Journey story)
        {
            var current=Day(story.chapter);
            return current!=null && story.finished.Contains(current.day) &&
                current.next>0 && current.next<=story.unlocked ? Day(current.next) : null;
        }
        public bool Advance(Journey story)
        {
            var next=Next(story);
            if(next==null || !next.playable || next.day<=story.chapter)return false;
            story.chapter=next.day;
            return true;
        }
        public Chapter Day(int day)=>Array.Find(chapters,c=>c.day==day);
    }
    [Serializable] public class Chapter
    {
        public int day,next;
        public bool playable,allowFishing;
        public string dayLabel;
        public Mission[] missions;
        public Goal Objective(string id)=>Array.Find(goals,g=>g.id==id);
        public Mission Group(string id)=>Array.Find(missions,m=>Array.IndexOf(m.goals,id)>=0);
        public string title,location,intro,map,directions,opening,page;
        public Goal[] goals;
        public Entry[] entries;
        public Waypoint[] landmarks;
        public CacheSpec[] caches;
        public Entry Find(string id)=>Array.Find(entries,e=>e.id==id);
    }
    [Serializable] public class Waypoint
    {
        public string id,label,requires;
        public bool water,shoreline;
        public float z,offset,radius;
        public Vector3 Point=>water?new Vector3(offset,0,z):Northwoods.Ground(Northwoods.Trail(z)+offset,z);
    }
    [Serializable] public class CacheSpec:Waypoint
    {
        public string[] contents;
    }
    [Serializable] public class Entry
    {
        public string id,kind,title,text,image,audio;
        public string[] requires;
    }
    [Serializable] public class Mission
    {
        public string id,title,after;
        public string[] goals;
    }
    [Serializable] public class Goal
    {
        public string id,@event,target,description;
        public string[] needs,anyOf;
        public string requiresFlag,setFlag;
        public int count;
        public bool optional;
    }
    [Serializable] public class Tally { public string id; public int value; }

    // IDs are stable across chapters. Only committed gameplay events reach this ledger.
    [Serializable] public class Journey
    {
        public int schema=1,chapter=1,unlocked=1;
        public List<Tally> progress=new();
        public List<string> entries=new(),caches=new(),fragments=new(),places=new();
        public List<int> finished=new();
        // Additive v4 data. A missing list in earlier saves represents an empty world.
        public List<string> flags=new();
        public bool HasFlag(string id)=>flags!=null && flags.Contains(id);
        public bool SetFlag(string id)
        {
            if(string.IsNullOrWhiteSpace(id) || HasFlag(id))return false;
            (flags??=new List<string>()).Add(id);
            return true;
        }
        public void RecoverFlags(Itinerary route)
        {
            foreach(var day in route.chapters)
            {
                foreach(var g in day.goals)
                    if(Done(g))SetFlag(g.setFlag);
                foreach(var m in day.missions)
                    if(MissionDone(day,m))SetFlag(MissionFlag(day,m));
            }
        }
        static string MissionFlag(Chapter c,Mission m)=>$"mission.{c.day}.{m.id}";
        public bool MissionDone(Chapter c,Mission m)
        {
            foreach(var id in m.goals)
            {
                var goal=c.Objective(id);
                if(!goal.optional && !Done(goal))return false;
            }
            return true;
        }
        public bool Available(Chapter c,Mission m)=>m==null || string.IsNullOrEmpty(m.after) ||
            MissionDone(c,Array.Find(c.missions,other=>other.id==m.after));
        public Mission Current(Chapter c)
        {
            foreach(var m in c.missions)
                if(Available(c,m) && !MissionDone(c,m))return m;
            return null;
        }
        public bool MapReady=>fragments.Count>=6;
        public bool Valid()
        {
            if(schema!=1 || chapter<1 || unlocked<chapter || unlocked>7 || progress==null ||
               entries==null || caches==null || fragments==null || places==null || finished==null) return false;
            var ids=new HashSet<string>();
            foreach(var t in progress)
                if(t==null || string.IsNullOrEmpty(t.id) || t.value<1 || !ids.Add(t.id)) return false;
            flags??=new List<string>();
            foreach(var list in new[]{entries,caches,fragments,places,flags})
            {
                ids.Clear();
                foreach(var id in list) if(string.IsNullOrEmpty(id) || !ids.Add(id)) return false;
            }
            return fragments.TrueForAll(entries.Contains);
        }
        public int Count(string id)
        {
            foreach(var t in progress) if(t.id==id) return t.value;
            return 0;
        }
        public bool Done(Goal g)=>Count(g.id)>=g.count;
        public bool Done(Chapter c,string id)
        {
            if(string.IsNullOrEmpty(id)) return true;
            foreach(var g in c.goals) if(g.id==id) return Done(g);
            return false;
        }
        public bool Ready(Chapter c,Goal g)
        {
            if(!Available(c,c.Group(g.id)) || !string.IsNullOrEmpty(g.requiresFlag) && !HasFlag(g.requiresFlag))return false;
            if(g.anyOf!=null && g.anyOf.Length>0 && !Array.Exists(g.anyOf,id=>Done(c,id)))return false;
            foreach(var id in g.needs) if(!Done(c,id)) return false;
            return true;
        }
        public bool Credit(Chapter c,string action,string target,Action<Goal> notify)
        {
            bool changed=false;
            // Snapshot eligibility so one event cannot satisfy successive steps.
            var matches=Array.FindAll(c.goals,g=>g.@event==action &&
                (string.IsNullOrEmpty(g.target) || g.target==target) && !Done(g) && Ready(c,g));
            foreach(var g in matches)
            {
                var t=progress.Find(p=>p.id==g.id);
                if(t==null) progress.Add(t=new Tally{id=g.id});
                t.value++;
                changed=true;
                if(Done(g))
                {
                    SetFlag(g.setFlag);
                    notify?.Invoke(g);
                }
            }
            // Mark before dispatch so a follow-up event cannot award this mission twice.
            if(changed)
                foreach(var m in c.missions)
                    if(MissionDone(c,m) && SetFlag(MissionFlag(c,m)))
                        Credit(c,"CompleteMission",m.id,notify);
            if(changed && !finished.Contains(c.day) && Array.Exists(c.goals,g=>!g.optional) &&
                Array.TrueForAll(c.goals,g=>g.optional || Done(g)))
            {
                finished.Add(c.day);
                unlocked=Math.Max(unlocked,c.next);
                Credit(c,"CompleteChapter",c.day.ToString(),notify);
            }
            return changed;
        }
    }
}
