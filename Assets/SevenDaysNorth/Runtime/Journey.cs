using System;
using System.Collections.Generic;
using UnityEngine;

namespace SevenDaysNorth
{
    [Serializable] public class Itinerary
    {
        public Chapter[] chapters;
        public Chapter Day(int day)=>Array.Find(chapters,c=>c.day==day);
    }
    [Serializable] public class Chapter
    {
        public int day,next;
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
    [Serializable] public class Goal
    {
        public string id,@event,target,description;
        public string[] needs;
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
        public bool MapReady=>fragments.Count>=6;
        public bool Valid()
        {
            if(schema!=1 || chapter<1 || unlocked<chapter || unlocked>7 || progress==null ||
               entries==null || caches==null || fragments==null || places==null || finished==null) return false;
            var ids=new HashSet<string>();
            foreach(var t in progress)
                if(t==null || string.IsNullOrEmpty(t.id) || t.value<1 || !ids.Add(t.id)) return false;
            foreach(var list in new[]{entries,caches,fragments,places})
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
                if(Done(g)) notify?.Invoke(g);
            }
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
