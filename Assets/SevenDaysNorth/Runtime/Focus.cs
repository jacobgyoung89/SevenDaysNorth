using UnityEngine;
using UnityEngine.InputSystem;

namespace SevenDaysNorth
{
    public interface IInspectable
    {
        string Prompt { get; }
        string Inspect();
    }

    public sealed class Focus : MonoBehaviour
    {
        public Camera eyes;
        string prompt, message;
        float until;

        void LateUpdate()
        {
            prompt = null;
            if (Cursor.lockState != CursorLockMode.Locked) return;
            if (!Physics.Raycast(eyes.transform.position, eyes.transform.forward, out var hit, 3.5f)) return;
            var target = hit.collider.GetComponentInParent<IInspectable>();
            if (target == null) return;
            prompt = "[E]  " + target.Prompt;
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                message = target.Inspect();
                until = Time.time + 4;
            }
        }

        void OnGUI()
        {
            string line = Time.time < until ? message : prompt;
            if (line != null)
                GUI.Box(new Rect(Screen.width / 2 - 155, Screen.height * .76f, 310, 28), line);
        }
    }
}
