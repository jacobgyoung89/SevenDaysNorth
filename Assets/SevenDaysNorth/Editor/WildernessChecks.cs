using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace SevenDaysNorth.Editor
{
    // Run with -batchmode -force-d3d11 -executeMethod SevenDaysNorth.Editor.WildernessChecks.Run.
    public static class WildernessChecks
    {
        const string Key="North.PlayCheck";
        public static void Run()
        {
            if(!Application.isBatchMode) return;
            ShaderUtil.allowAsyncCompilation=false;
            EditorSceneManager.OpenScene(Trailhead.WildernessPath);
            var root=Object.FindAnyObjectByType<Trailhead>();
            foreach(Trailhead.Detail quality in Enum.GetValues(typeof(Trailhead.Detail)))
            {
                root.quality=quality;
                root.Rebuild();
                var signature=Signature(root);
                root.Rebuild();
                if(signature!=Signature(root)) throw new Exception("Generation changed on second pass");
                Debug.Log("North QA "+quality+" "+signature);
            }
            root.quality=Trailhead.Detail.Low;
            root.Rebuild();
            SessionState.SetBool(Key,true);
            Resume();
            EditorApplication.delayCall+=()=>EditorApplication.isPlaying=true;
        }

        static string Signature(Trailhead root)
        {
            var filters=root.GetComponentsInChildren<MeshFilter>();
            var patches=root.GetComponentsInChildren<WaterBody>();
            if(patches.Length!=1 || patches[0].GetComponent<Collider>() || !patches[0].bed ||
               root.GetComponentsInChildren<MeshCollider>().Length!=1 ||
               root.GetComponentsInChildren<TrailSign>().Length!=1 ||
               root.GetComponentsInChildren<LODGroup>().Length<100 ||
               filters.Any(f=>!f.sharedMesh || f.sharedMesh.vertexCount==0))
                throw new Exception("Invalid wilderness contents");
            return filters.Length+" filters, "+filters.Sum(f=>f.sharedMesh.vertexCount)+" vertices";
        }

        [InitializeOnLoadMethod]
        static void Resume()
        {
            if(!Application.isBatchMode || !SessionState.GetBool(Key,false)) return;
            EditorApplication.update-=Check;
            EditorApplication.update+=Check;
        }


        static void Check()
        {
            if(!EditorApplication.isPlaying || !Application.isPlaying || Time.frameCount<15) return;

            SessionState.SetBool(Key,false);
            EditorApplication.update-=Check;
            try
            {
                ShaderUtil.allowAsyncCompilation=false;
                var camera=Camera.main;
                var player=Object.FindAnyObjectByType<Trailhead>().GetComponentInChildren<Hiker>();
                Debug.Log("North QA "+SystemInfo.graphicsDeviceName+" "+SystemInfo.graphicsDeviceType);
                if (!player) throw new Exception("Missing Hiker");
                Debug.Log($"North QA player={player.transform.position} audio={player.GetComponents<AudioSource>().Length} sky={RenderSettings.skybox} focus={player.GetComponent<Focus>()}");
                if(!Physics.Raycast(player.transform.position+Vector3.up,Vector3.down,1.5f) ||
                    !player.GetComponent<Focus>() ||
                    player.GetComponents<AudioSource>().Length!=5 || !RenderSettings.skybox)
                    throw new Exception("Spawn, audio, sky or focus failed");
                // A batch player may have no keyboard or captured cursor, so exercise the actual capsule.
                player.GetComponent<CharacterController>().Move(Vector3.down*.4f);
                if(!player.Grounded) throw new Exception("Capsule missed the trail");
                Debug.Log("North QA grounded="+player.Grounded+" instanced="+(Object.FindAnyObjectByType<Trailhead>().GetComponentInChildren<TreeBatches>()!=null));
                var marker=player.GetComponentInParent<Trailhead>().GetComponentInChildren<TrailSign>();
                Vector3 direction=marker.transform.position-camera.transform.position;
                if(!Physics.Raycast(camera.transform.position,direction,out var hit,3.5f) ||
                    hit.collider.GetComponent<TrailSign>()!=marker) throw new Exception("Trail sign blocked");
                Capture(camera,"Spawn");
                camera.transform.SetPositionAndRotation(new Vector3(7.4f,2.3f,4),Quaternion.Euler(4,77,0));
                Capture(camera,"Lake");
                foreach(string name in new[]{"NorthGrove","NorthLake","NorthSky","NorthFacets"})
                {
                    Shader shader=Resources.Load<Shader>(name);
                    if(!shader || !shader.isSupported || ShaderUtil.ShaderHasError(shader))
                        throw new Exception("Shader error "+name);
                }
                CheckWater(player);
                Debug.Log("North QA passed");
                EditorApplication.Exit(0);
            }
            catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}
        }

        static void CheckWater(Hiker player)
        {
            var capsule=player.GetComponent<CharacterController>();
            var patch=player.GetComponentInParent<Trailhead>().GetComponentInChildren<WaterBody>();
            var wade=player.Water;
            Vector3 center=new Vector3(20,0,6);
            if(patch.DepthAt(center)<3.5f || !float.IsFinite(patch.DepthAt(center)))
                throw new Exception("Missing lake basin");
            void Place(Vector3 point)
            {
                capsule.enabled=false;
                capsule.transform.position=point;
                capsule.enabled=true;
                Physics.SyncTransforms();
            }

            foreach(var outward in new[]{Vector3.left,Vector3.right,Vector3.forward,Vector3.back})
            {
                float radius=outward.x==0?17:12;
                Vector3 bank=center+outward*(radius+1.4f);
                if(!patch.bed.Raycast(new Ray(bank+Vector3.up*6,Vector3.down),out var hit,12))
                    throw new Exception("Missing shore");
                Place(hit.point+Vector3.up*.14f);
                capsule.Move(Vector3.down*.45f);
                bool entered=false,slow=false;
                int rescues=wade.Recoveries;
                for(int i=0;i<140;i++)
                {
                    wade.Move(-outward,false,true,-3,i%19==0?.24f:1f/30);
                    if(wade.Depth>wade.Limit+.001f || player.transform.position.y<-.84f)
                        throw new Exception("Crossed wading limit");
                    entered |= wade.Wet && player.transform.position.y<-.15f;
                    slow |= wade.Depth>.4f && wade.Speed(false,true)==wade.Speed(false,false)
                        && wade.Speed(false,false)<2.5f;
                }
                Debug.Log($"North QA bank={outward} depth={wade.Depth:F3} feet={player.transform.position.y:F3} rescues={wade.Recoveries-rescues}");
                if(!entered || !slow || wade.Depth<wade.Limit-.09f || rescues!=wade.Recoveries)
                    throw new Exception("Wading or depth stop failed");
                for(int i=0;i<150 && wade.Depth>0;i++)
                    wade.Move(outward,false,false,-3,1f/30);
                if(wade.Wet || wade.Depth!=0 || rescues!=wade.Recoveries)
                    throw new Exception("Could not return to bank");
            }
            Place(center+Vector3.down*4);
            wade.Move(Vector3.zero,false,false,-3,.033f);
            if(wade.Recoveries!=1 || patch.DepthAt(player.transform.position)>0)
                throw new Exception("Failed dry ground recovery");
            Debug.Log("North QA water passed");
        }

        static void Capture(Camera camera,string label)
        {
            var rt=RenderTexture.GetTemporary(864,486,24);
            var before=RenderTexture.active;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=rt;
                Object.FindAnyObjectByType<Trailhead>().GetComponentInChildren<TreeBatches>()?.Submit();
                camera.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                File.WriteAllBytes("Library/North"+label+".png",image.EncodeToPNG());
                if(image.GetPixels32().Count(p=>p.r>235 && p.b>235 && p.g<35)>100)
                    throw new Exception("Possible shader error in "+label);
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=before;
                RenderTexture.ReleaseTemporary(rt);
                Object.Destroy(image);
            }
        }
    }
}
