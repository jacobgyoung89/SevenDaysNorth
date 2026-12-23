using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SevenDaysNorth
{
    [ExecuteAlways]
    public sealed class Trailhead : MonoBehaviour
    {
        public const string WildernessPath = "Assets/Scenes/Day01_Wilderness.unity";
        public enum Detail { Low, Medium, High }
        public Detail quality;
        [Range(.5f,1.5f)] public float density = 1;
        [Range(0,1)] public float ambience = .65f;
        [Range(2,8)] public int dotSize=4;
        [Range(.1f,1)] public float dotOpacity=.78f;
        public Color dotColor=new Color(1,.96f,.79f);
        public RiverProfile river=new RiverProfile();
        void OnDrawGizmosSelected(){if(Improved && river!=null)river.Draw();}
        public Paddling paddling=new Paddling();
        public TrekSettings trek = new TrekSettings();
        public WadingSettings wading = new WadingSettings();
        public bool Improved => gameObject.scene.path == WildernessPath;
        readonly List<Material> shared = new List<Material>();
        internal Material Surface(string resource)
        {
            var m = new Material(Resources.Load<Shader>(resource)) { hideFlags = HideFlags.DontSave };
            shared.Add(m);
            return m;
        }
        public void BeamShadows(bool enabled)
        {
            foreach(var m in shared)
            {
                if(m.shader.name!="SevenDaysNorth/Grove") continue;
                if(enabled) m.EnableKeyword("NORTH_BEAM_SHADOW");
                else m.DisableKeyword("NORTH_BEAM_SHADOW");
            }
            var trees=generated.GetComponentInChildren<TreeBatches>();
            if(trees) trees.CastBeamShadows=enabled;
        }

        internal Mesh Own(Mesh mesh) { meshes.Add(mesh); return mesh; }

        public const string ScenePath = "Assets/Scenes/Day01_Trailhead.unity";
        [Range(.01f,.4f)] public float sensitivity = .09f;
        public bool headBob = true;
        internal readonly List<Vector3> restSpots=new List<Vector3>();
        internal readonly WildlifeMap wildlifeMap=new WildlifeMap();
        internal readonly List<Vector3> brush=new List<Vector3>();
        readonly List<Mesh> meshes = new List<Mesh>();
        Material material;
        Camera activeEyes;
        GameObject generated;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartDay()
        {
            string path = SceneManager.GetActiveScene().path;
            if (path != ScenePath && path != WildernessPath) return;
            var root = FindAnyObjectByType<Trailhead>();
            if (!root) root = new GameObject("Day 01").AddComponent<Trailhead>();
            root.Play();
        }

        void OnEnable()
        {
            if (Improved || gameObject.scene.path == ScenePath) Rebuild();
        }

        public void Rebuild()
        {
            if (Application.isPlaying && activeEyes) return;
            Clear();
            var shader = Resources.Load<Shader>("NorthFacets");
            if (!shader) { Debug.LogError("NorthFacets shader missing"); return; }
            material = new Material(shader) { hideFlags = HideFlags.DontSave };
            generated = new GameObject("Wilderness (temporary)") { hideFlags = HideFlags.DontSave };
            generated.transform.SetParent(transform,false);
            if (Improved) new Northwoods(this).Build();
            else new Woodland().Build(this);
        }

        internal GameObject Child(string label)
        {
            var go = new GameObject(label) { hideFlags = HideFlags.DontSave };
            go.transform.SetParent(generated.transform,false);
            return go;
        }

        internal GameObject Box(string label,Vector3 center,Vector3 size)
        {
            var go = Child(label);
            go.transform.position = center;
            go.AddComponent<BoxCollider>().size = size;
            return go;
        }

        internal GameObject Draw(string label,Facets source,bool solid)
        {
            var go = Child(label);
            Mesh mesh = source.Finish(label);
            meshes.Add(mesh);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (solid) go.AddComponent<MeshCollider>().sharedMesh = mesh;
            return go;
        }

        public static void Atmosphere(Light sun)
        {
            sun.color = new Color(1,.79f,.54f);
            sun.intensity = 1.65f;
            sun.transform.rotation = Quaternion.Euler(32,-42,0);
            RenderSettings.sun = sun;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(.84f,.78f,.66f);
            RenderSettings.fogStartDistance = 14;
            RenderSettings.fogEndDistance = 67;
        }

        void Play()
        {
            if (!generated) Rebuild();
            Camera eyes = Camera.main;
            var lightObject = GameObject.Find("Directional Light");
            if (!eyes || !lightObject || !lightObject.TryGetComponent(out Light sun))
            {
                Debug.LogError("Trailhead needs Main Camera and Directional Light.");
                return;
            }
            Atmosphere(sun);
            GameObject player = Child("Hiker");
            player.transform.SetPositionAndRotation(Improved ? Northwoods.Spawn : Woodland.Spawn, Woodland.Heading);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.center = Vector3.up*.9f;
            controller.radius = .32f;
            controller.stepOffset = .28f;
            activeEyes = eyes;
            eyes.transform.SetParent(player.transform,false);
            eyes.transform.SetLocalPositionAndRotation(Vector3.up*1.65f,Quaternion.identity);
            eyes.nearClipPlane = .05f;
            eyes.farClipPlane = 85;
            eyes.fieldOfView = 72;
            var hiker = player.AddComponent<Hiker>();
            hiker.Water = new Wading(controller,generated.GetComponentsInChildren<WaterBody>(),wading);
            hiker.eyes = eyes;
            hiker.headBob = headBob;
            hiker.sensitivity = sensitivity;
            player.AddComponent<Focus>().eyes = eyes;
            if (Improved)
            {
                Northwoods.LightScene(sun);
                player.AddComponent<ForestSound>().volume = ambience;
                player.AddComponent<Backpack>().Setup(this,hiker);
            }
        }

        void OnDisable() => Clear();

        static void Release(Object item)
        {
            if (!item) return;
            if (Application.isPlaying) Destroy(item);
            else DestroyImmediate(item);
        }

        void Clear()
        {
            if (activeEyes && generated && activeEyes.transform.IsChildOf(generated.transform))
                activeEyes.transform.SetParent(null,true);
            Release(generated);
            foreach (var mesh in meshes) Release(mesh);
            meshes.Clear();
            brush.Clear();
            wildlifeMap.Clear();
            restSpots.Clear();
            foreach (var m in shared) Release(m);
            shared.Clear();
            Release(material);
        }
    }
}
