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
        Backpack trip;
        void Start() => trip=GetComponent<Backpack>();
        string prompt, message;
        float until;

        void LateUpdate()
        {
            prompt = null;
            if (Cursor.lockState != CursorLockMode.Locked || (trip && trip.Blocked)) return;
            Key key=trip?trip.Keys.interact:Key.E;
            if(trip && trip.CanFill)
            {
                prompt="["+key+"]  "+trip.FillPrompt;
                if(Keyboard.current!=null && Keyboard.current[key].wasPressedThisFrame) trip.Fill();
                return;
            }
            if (!Physics.Raycast(eyes.transform.position, eyes.transform.forward, out var hit, 3.5f)) return;
            var target = hit.collider.GetComponentInParent<IInspectable>();
            if (target == null) return;
            prompt = "["+key+"]  " + target.Prompt;
            if (Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame)
            {
                message = target.Inspect();
                until = Time.time + 4;
            }
        }

        void OnGUI()
        {
            if (trip && trip.Blocked) return;
            string line = Time.time < until ? message : (trip?trip.Hint:null) ?? prompt;
            if (line != null)
                GUI.Box(new Rect(Screen.width / 2 - 220, Screen.height * .82f, 440, 30), line);
        }
    }
}
