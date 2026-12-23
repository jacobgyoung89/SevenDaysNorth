using UnityEngine;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        Itinerary route;
        Journey Story=>State.journey;
        Chapter Today=>route.Day(Story.chapter);
        TrekSave checkpoint,riverCheckpoint;
        bool pendingSave,transition;
        CacheSpec opened;
        GameObject storyRoot;

#if UNITY_EDITOR
        public Chapter DevChapter=>Today;
        public bool TestFishing { get; set; }
        public void DevStart(int day)
        {
            Dismiss();
            StoryReset(day);
            ShowJournal(0);
        }
        void StoryReset(int day)
        {
            State.journey=new Journey{chapter=day,unlocked=day};
            pendingSave=transition=false;
            opened=null;
            BuildStory();
        }
        public void DevComplete(Goal goal)
        {
            if(Story.Done(goal)) return;
            foreach(var id in goal.needs) DevComplete(System.Array.Find(Today.goals,g=>g.id==id));
            if(goal.anyOf?.Length>0 && !System.Array.Exists(goal.anyOf,id=>Story.Done(Today,id)))
                DevComplete(Today.Objective(goal.anyOf[0]));
            if(!string.IsNullOrEmpty(goal.requiresFlag))SetWorldFlag(goal.requiresFlag);
            var group=Today.Group(goal.id);
            if(group!=null && !Story.Available(Today,group))
            {
                var prior=System.Array.Find(Today.missions,m=>m.id==group.after);
                foreach(var id in prior.goals)if(!Today.Objective(id).optional)DevComplete(Today.Objective(id));
            }
            for(int i=0;i<goal.count && !Story.Done(goal);i++) Report(goal.@event,goal.target);
        }
        public void DevUnlock(Entry e)
        {
            if(e.requires!=null) foreach(var id in e.requires) DevUnlock(Today.Find(id));
            TakeEntry(e);
        }
        public void DevCache(CacheSpec cache)
        {
            if(!string.IsNullOrEmpty(cache.requires)) DevComplete(System.Array.Find(Today.goals,g=>g.id==cache.requires));
            InspectCache(cache);
        }
        public void CheckJournalStart(){ShowJournal(0);ReadOpening();Dismiss();}
        public void CheckEntry(string id)=>TakeEntry(Today.Find(id));
        public void CheckClose()=>Dismiss();
#endif
        void BeginCampaign()
        {
            route=JsonUtility.FromJson<Itinerary>(Resources.Load<TextAsset>("Journey").text);
            route.Validate();
            ShowDayTitle();
            checkpoint=new TrekSave(Application.isBatchMode?"Library/CampaignQA":Application.persistentDataPath,"north-checkpoint.json");
            riverCheckpoint=new TrekSave(Application.isBatchMode?"Library/CampaignQA":Application.persistentDataPath,"north-river.json");
            BuildStory();
            Say("Dad’s journal    /    "+Keys.journal+"  Open");
        }

        public bool FishingAllowed
        {
            get
            {
#if UNITY_EDITOR
                if(Application.isBatchMode && TestFishing)return true;
#endif
                return Today.allowFishing;
            }
        }
        public bool HasWorldFlag(string id)=>Story.HasFlag(id);
        public bool SetWorldFlag(string id)
        {
            if(!Story.SetFlag(id))return false;
            pendingSave=true;
            Report("WorldFlag",id);
            return true;
        }
        public bool ContinueJourney()
        {
            if(Action.Busy || Afloat || Carrying || OnRiver || !route.Advance(Story))return false;
            opened=null;
            transition=false;
            BuildStory();
            Dismiss();
            ShowDayTitle();
            pendingSave=true;
            return true;
        }

        void BuildStory()
        {
            if(storyRoot) {storyRoot.SetActive(false);Destroy(storyRoot);}
            storyRoot=owner.Child("Chapter "+Today.day);
            foreach(var spec in Today.caches)
            {
                var tin=Instantiate(Resources.Load<StoryCache>("StoryCache"),spec.Point,Quaternion.identity,storyRoot.transform);
                tin.spec=spec;
                tin.pack=this;
                var mesh=new Facets();
                mesh.Round(zero,.215f,.19f,ForestForms.Paint(0x305351),.21f,8);
                mesh.Round(up*.18f,.225f,.05f,ForestForms.Paint(0xbc6331),.225f,8);
                mesh.Round(up*.23f,.093f,.01f,ForestForms.Paint(0xf4d697),.093f,8);
                owner.Draw(spec.label,mesh,false).transform.SetParent(tin.transform,false);
            }
            foreach(var mark in Today.landmarks)
            {
                if(mark.water)continue;
                for(int i=-1;i<=1;i++)
                {
                    var p=mark.Point;
                    var tree=owner.Child(mark.label);
                    tree.transform.SetParent(storyRoot.transform,false);
                    tree.transform.position=Northwoods.Ground(p.x-(i==0?1.96f:1.48f),p.z+i*.94f);
                    tree.transform.localScale=one*(.72f+i*.11f);
                    tree.AddComponent<MeshFilter>().sharedMesh=owner.Own(new ForestForms(260+i).Tree(Species.Birch,i+1,false));
                    tree.AddComponent<MeshRenderer>().sharedMaterial=snack.GetComponent<MeshRenderer>().sharedMaterial;
                }
            }
        }

        // Event names are open-ended so another activity can publish its own verb.
        public void Report(string action,string target="")
        {
            bool complete=Story.finished.Contains(Today.day);
            if(!Story.Credit(Today,action,target,g=>Say("Journal updated   /   "+g.description))) return;
            pendingSave=true;
            if(!complete && Story.finished.Contains(Today.day)) transition=true;
        }

        void CampaignTick()
        {
            TickTitle();
            if(!Blocked && !Action.Busy)
            {
                foreach(var mark in Today.landmarks)
                {
                    if((transform.position-mark.Point).sqrMagnitude>mark.radius*mark.radius) continue;
                    if(mark.water || Afloat || Story.places.Contains(mark.id) || !Story.Done(Today,mark.requires)) continue;
                    Story.places.Add(mark.id);
                    Report("ReachLocation",mark.id);
                    Report("DiscoverLandmark",mark.id);
                    pendingSave=true;
                }
                if(transition){transition=false;ShowJournal(6);}
            }
            if(pendingSave && !Action.Busy)
            {
                pendingSave=false;
                if(!Save(OnRiver?riverCheckpoint:checkpoint)) Say("Checkpoint failed • save manually");
            }
        }

        void PhotographLandmarks(Camera lens)
        {
            if(OnRiver && SeeFalls(lens))Report("PhotoWaterfall","copper");
            foreach(var mark in Today.landmarks)
            {
                var p=mark.Point+left*1.6f+up*1.7f;
                var v=lens.WorldToViewportPoint(p);
                if(v.z>0 && v.z<40 && v.x>.05f && v.x<.95f && v.y>.05f && v.y<.95f &&
                    !Physics.Linecast(lens.transform.position,p,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                    Report("PhotoLandmark",mark.id);
            }
        }

        internal string InspectCache(CacheSpec spec)
        {
            if(!Story.Done(Today,spec.requires)) return "Check Dad’s directions in the journal first.";
            if(!Story.caches.Contains(spec.id))
            {
                Story.caches.Add(spec.id);
                Report("DiscoverCache",spec.id);
                pendingSave=true;
            }
            ShowJournal(7);
            opened=spec;
            return null;
        }

        void TakeEntry(Entry entry)
        {
            if(Story.entries.Contains(entry.id) || !CanTake(entry)) return;
            Story.entries.Add(entry.id);
            if(entry.kind=="Fragment") Story.fragments.Add(entry.id);
            Report(entry.kind=="Letter"?"ReadLetter":entry.kind=="Photo"?"Interact":"Collect",entry.id);
            if(entry.kind=="Fragment" && Camp.Out(Site.Tent))
            {
                Report("EstablishCamp");
                if(Camp.lit) Report("BuildFire");
                if(Cook.Ready) Report("CookMeal",Cook.meal.ToString());
            }
            pendingSave=true;
            Cue(paper);
        }
    }
}
