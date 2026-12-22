using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SevenDaysNorth.Editor
{
    static class BuildTrailhead
    {
        // Batch entry point for a closed project.
        public static void ValidateAndSave()
        {
            if (!Application.isBatchMode) return;
            var scene = EditorSceneManager.OpenScene(Trailhead.ScenePath);
            for (int pass = 0; pass < 2; pass++)
            {
                Build();
                var roots = Object.FindObjectsByType<Trailhead>();
                if (roots.Length != 1 || roots[0].GetComponentsInChildren<MeshFilter>().Length != 19 ||
                    roots[0].GetComponentsInChildren<TrailSign>().Length != 1 ||
                    roots[0].GetComponentsInChildren<MeshCollider>().Length != 1 ||
                    roots[0].GetComponentsInChildren<WaterBody>().Length != 1 ||
                    ShaderUtil.ShaderHasError(Resources.Load<Shader>("NorthFacets")))
                    throw new System.Exception("Trailhead validation failed");
            }
            if (!EditorSceneManager.SaveScene(scene)) throw new System.Exception("Save failed");
            Debug.Log("Trailhead validated and saved");
        }

        [MenuItem("Seven Days North/Rebuild Wilderness")]
        static void RebuildWilderness()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var root = Object.FindAnyObjectByType<Trailhead>();
            if (!root || !root.Improved || SceneManager.sceneCount != 1)
            {
                EditorUtility.DisplayDialog("Wilderness","Open Day01_Wilderness alone in Edit Mode.","OK");
                return;
            }
            root.Rebuild();
            Selection.activeObject = root;
            SceneView.lastActiveSceneView?.LookAt(new Vector3(4,2,-12),Quaternion.Euler(18,-9,0),14);
        }

        [MenuItem("Seven Days North/Build Trailhead")]
        static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var scene = SceneManager.GetActiveScene();
            if (scene.path != Trailhead.ScenePath || SceneManager.sceneCount != 1)
            {
                EditorUtility.DisplayDialog("Trailhead","Open Day01_Trailhead alone in Edit Mode.","OK");
                return;
            }
            var lightObject = GameObject.Find("Directional Light");
            if (!Camera.main || !lightObject || !lightObject.TryGetComponent(out Light sun))
            {
                Debug.LogError("Restore the Main Camera and Directional Light first.");
                return;
            }
            var roots = Object.FindObjectsByType<Trailhead>(FindObjectsInactive.Include);
            if (roots.Length > 1 || (roots.Length == 1 && !roots[0].isActiveAndEnabled))
            {
                Debug.LogError("Keep one active Trailhead component.");
                return;
            }
            Trailhead root;
            if (roots.Length == 0)
            {
                var go = new GameObject("Day 01");
                Undo.RegisterCreatedObjectUndo(go,"Create trailhead");
                root = Undo.AddComponent<Trailhead>(go);
            }
            else
            {
                root = roots[0];
                root.Rebuild();
            }
            Undo.RecordObjects(new Object[] {sun,sun.transform},"Autumn sun");
            Trailhead.Atmosphere(sun);
            EditorSceneManager.MarkSceneDirty(scene);
            Selection.activeObject = root;
            if (SceneView.lastActiveSceneView)
                SceneView.lastActiveSceneView.LookAt(new Vector3(3,2,-15),Quaternion.Euler(24,-8,0),20);
        }
    }
}
