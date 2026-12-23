using UnityEditor;
using UnityEngine;
using System.Linq;

namespace SevenDaysNorth.Editor
{
    [CustomEditor(typeof(Backpack))]
    public class CampaignInspector:UnityEditor.Editor
    {
        int day=1,goal,entry,cache;
        string status;
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var pack=(Backpack)target;
            if(!Application.isPlaying || pack.State==null) return;
            EditorGUILayout.LabelField("Campaign testing • live walk",EditorStyles.boldLabel);
            var chapter=pack.DevChapter;
            EditorGUILayout.LabelField("Active mission",pack.State.journey.Current(chapter)?.title??"None");
            if(GUILayout.Button("Replay day title")){pack.CheckClose();pack.ShowDayTitle();}
            day=EditorGUILayout.IntSlider("Chapter",day,1,7);
            if(GUILayout.Button("Start chapter in test forest")) pack.DevStart(day);
            if(GUILayout.Button("Reset campaign only")) pack.DevStart(1);
            if(chapter!=pack.DevChapter) return;
            if(chapter.goals.Length>0)
            {
                goal=Mathf.Clamp(goal,0,chapter.goals.Length-1);
                goal=EditorGUILayout.Popup("Objective",goal,chapter.goals.Select(g=>g.id).ToArray());
                if(GUILayout.Button("Complete objective and prerequisites")) pack.DevComplete(chapter.goals[goal]);
            }
            if(chapter.entries.Length>0)
            {
                entry=Mathf.Clamp(entry,0,chapter.entries.Length-1);
                entry=EditorGUILayout.Popup("Entry",entry,chapter.entries.Select(e=>e.id).ToArray());
                if(GUILayout.Button("Unlock entry")) pack.DevUnlock(chapter.entries[entry]);
            }
            if(chapter.caches.Length>0)
            {
                cache=Mathf.Clamp(cache,0,chapter.caches.Length-1);
                cache=EditorGUILayout.Popup("Cache",cache,chapter.caches.Select(c=>c.label).ToArray());
                if(GUILayout.Button("Test cache discovery")) pack.DevCache(chapter.caches[cache]);
            }
            var slot=new TrekSave("Library/StoryTest");
            if(GUILayout.Button("Save test slot")) status=pack.Save(slot)?"Saved":"Save failed";
            if(GUILayout.Button("Load test slot")) status=pack.Restore(slot.Read(pack.Kit,pack.Settings))?"Loaded":"Load failed";
            EditorGUILayout.LabelField(status??"");
            EditorGUILayout.TextArea(JsonUtility.ToJson(pack.State.journey,true));
        }
    }
}
