using UnityEngine;
using UnityEngine.InputSystem;

namespace SevenDaysNorth
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class Hiker : MonoBehaviour
    {
        [Range(.01f, .4f)] public float sensitivity = .09f;
        public bool headBob = true;
        public Camera eyes;
        CharacterController body;
        float pitch, fall, phase, bob;
        public Wading Water { get; internal set; }
        public bool Grounded => body.isGrounded;

        void Start()
        {
            body = GetComponent<CharacterController>();
            Cursor.lockState = CursorLockMode.Locked;
        }

        void OnDisable() => Cursor.lockState = CursorLockMode.None;

        void Update()
        {
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            if (keys == null || mouse == null) return;
            if (keys.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
            if (mouse.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
            if (Cursor.lockState != CursorLockMode.Locked) return;

            float dt = Time.deltaTime;
            Vector2 look = mouse.delta.ReadValue() * sensitivity;
            transform.Rotate(0, look.x, 0);
            pitch = Mathf.Clamp(pitch - look.y, -85, 85);
            eyes.transform.localRotation = Quaternion.Euler(pitch, 0, 0);

            bool low = keys.leftCtrlKey.isPressed;
            if (!low && body.height < 1.8f)
                low = Physics.SphereCast(transform.position + Vector3.up * (body.height - .32f),
                    .29f, Vector3.up, out _, 1.8f - body.height, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore);
            float height = Mathf.MoveTowards(body.height, low ? 1.12f : 1.8f, dt * 3);
            if (height != body.height)
            {
                body.height = height;
                body.center = Vector3.up * (height / 2);
            }

            Vector3 input = new Vector3(keys.dKey.ReadValue() - keys.aKey.ReadValue(), 0,
                keys.wKey.ReadValue() - keys.sKey.ReadValue()).normalized;
            bool sprint = keys.leftShiftKey.isPressed;
            fall = Grounded ? -3 : Mathf.Max(-35, fall - 18 * dt);
            Vector3 direction = transform.TransformDirection(input);
            if (Water != null)
            {
                int before = Water.Recoveries;
                Water.Move(direction, low, sprint, fall, dt);
                if (before != Water.Recoveries) fall = 0;
            }
            else
            {
                float speed = low ? 1.5f : sprint ? 5.4f : 3.1f;
                body.Move((direction * speed + Vector3.up * fall) * dt);
            }
            float pace = new Vector2(body.velocity.x, body.velocity.z).magnitude;
            phase += pace * dt * 3;
            bob = Mathf.Lerp(bob, headBob && Grounded && pace > .2f ? .022f : 0, dt * 9);
            eyes.transform.localPosition = Vector3.up * (height - .15f + bob * Mathf.Sin(phase));
        }
    }
}
