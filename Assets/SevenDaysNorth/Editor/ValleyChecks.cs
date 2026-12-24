using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace SevenDaysNorth.Editor
{
    // Isolated batch project only. No scene saves and no campaign events.
    public static class ValleyChecks
    {
        const string Pending="North.ValleyChecks";
        public static void Run()
        {
            if(!Application.isBatchMode)return;
            EditorSceneManager.OpenScene(ValleyBlockout.ScenePath);
            SessionState.SetBool(Pending,true);
            Resume();
            EditorApplication.delayCall+=()=>EditorApplication.isPlaying=true;
        }
        [InitializeOnLoadMethod]
        static void Resume()
        {
            if(!SessionState.GetBool(Pending,false))return;
            EditorApplication.update-=Check;
            EditorApplication.update+=Check;
        }
        static void Require(bool ok,string why)
        {
            if(!ok)throw new Exception("Valley QA "+why);
        }
        static void Check()
        {
            if(!Application.isPlaying || Time.frameCount<18)return;
            EditorApplication.update-=Check;
            SessionState.SetBool(Pending,false);
            try
            {
                var valley=Object.FindAnyObjectByType<ValleyBlockout>();
                Require(valley && valley.Walker && Camera.main,"initialization");
                var sibling=new GameObject("Authored sibling");
                sibling.transform.SetParent(valley.transform);
                int triangles=valley.Triangles;
                int planted=valley.Planted;
                Require(planted>0 && Vector3.Distance(valley.Walker.transform.position,
                    valley.Ground(valley.Survey.Region(2).Flat))<.5f,"Upper Falls entry");
                foreach(string shader in new[]{"ForestFloor","Tannin","RiverMist","NorthGrove"})
                {
                    var asset=Resources.Load<Shader>(shader);
                    Require(asset && asset.isSupported && !ShaderUtil.ShaderHasError(asset),shader);
                }
                Debug.Log($"Valley QA first build {valley.BuildMilliseconds:F0} ms, {triangles} triangles, river {valley.RiverLength:F0} m");
                for(int i=0;i<2;i++)
                {
                    valley.Rebuild();
                    Require(valley.Triangles==triangles && valley.Planted==planted && sibling && sibling.activeInHierarchy &&
                        valley.GetComponentsInChildren<MeshCollider>().Length==100 &&
                        valley.GetComponentsInChildren<Hiker>().Length==1,"regeneration "+i);
                    Debug.Log($"Valley QA regeneration {i+1}: {valley.BuildMilliseconds:F0} ms");
                }
                var data=valley.Survey;
                valley.Walker.enabled=false;
                var ids=new HashSet<string>();
                foreach(var site in data.sites)
                {
                    Require(ids.Add(site.id) && data.Find(site.id)==site,site.id);
                    CheckGround(valley,site.Flat);
                    Require(valley.Walkable(valley.Ground(site.Flat)),"unsafe site "+site.id);
                }
                for(int i=1;i<=8;i++)
                {
                    Require(data.sites.Count(s=>s.region==i)==1,"region "+i);
                    valley.Visit(i);
                    valley.Walker.Move(Vector3.down*.35f);
                    Require(valley.Walker.isGrounded,"spawn "+i);
                }
                float total=0;
                foreach(var path in data.paths)total+=Walk(valley,path);
                Require(valley.Recoveries==0 && valley.GetComponentsInChildren<Backpack>().Length==0,"survey isolation");
                Debug.Log($"Valley QA passed {ids.Count} sites, {data.paths.Length} paths, {total:F0} m");
                EditorApplication.Exit(0);
            }
            catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}
        }

        static void CheckGround(ValleyBlockout valley,Vector3 p)
        {
            var expected=valley.Ground(p);
            Require(Physics.Raycast(expected+Vector3.up*3,Vector3.down,out var hit,4) &&
                Mathf.Abs(hit.point.y-expected.y)<.04f,"surface "+expected);
        }
        static float Walk(ValleyBlockout valley,ValleySurvey.Path path)
        {
            var body=valley.Walker;
            var p=path.points;
            body.enabled=false;
            body.transform.position=valley.Ground(p[0].Flat)+Vector3.up*.12f;
            body.enabled=true;
            body.Move(Vector3.down*.4f);
            float length=0,grade=0;
            for(int i=1;i<p.Length;i++)
            {
                Vector3 a=p[i-1].Flat,b=p[i].Flat;
                float span=Vector3.Distance(a,b);
                int count=Mathf.CeilToInt(span/.2f);
                var previous=valley.Ground(a);
                for(int j=1;j<=count;j++)
                {
                    var target=valley.Ground(Vector3.Lerp(a,b,(float)j/count));
                    float slope=Mathf.Abs(target.y-previous.y)*count/span;
                    grade=Mathf.Max(grade,slope);
                    length+=Vector3.Distance(previous,target);
                    previous=target;
                    var channel=valley.Survey.Channel(target.z);
                    if(!valley.Walkable(target) || target.x>=channel.x-channel.y || slope>.85f)throw new Exception("Unsafe trail "+path.name+" at "+target+" grade "+slope);
                    var delta=Vector3.ProjectOnPlane(target-body.transform.position,Vector3.up);
                    body.Move(Vector3.ClampMagnitude(delta,.24f)+Vector3.down*.19f);
                    if(Vector3.Distance(body.transform.position,target)>.42f)
                        throw new Exception("Capsule stuck "+path.name+" at "+target+" body "+body.transform.position);
                }
            }
            Debug.Log($"Valley QA {path.name}: {length:F1} m, maximum slope {Mathf.Atan(grade)*Mathf.Rad2Deg:F1} degrees");
            return length;
        }
    }
}
