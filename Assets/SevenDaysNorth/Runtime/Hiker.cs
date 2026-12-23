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

        Backpack trip;
        Bindings controls;
        public float Pitch => pitch;
        public void RestoreLook(float angle)
        {
            pitch=angle;
            fall=bob=phase=0;
            eyes.transform.localRotation=Quaternion.Euler(pitch,0,0);
            eyes.transform.localPosition=Vector3.up*(body.height-.15f);
        }

        void Start()
        {
            body = GetComponent<CharacterController>();
            trip=GetComponent<Backpack>();
            controls=trip?trip.Keys:new Bindings();
            Cursor.lockState = CursorLockMode.Locked;
        }

        void OnDisable() => Cursor.lockState = CursorLockMode.None;

        void Update()
        {
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            if (keys == null || mouse == null) return;
            if (trip && (trip.Blocked || trip.Carrying || trip.Afloat || trip.ChangingSeat)) return;
            if (!trip && keys.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
            if (mouse.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
            if (Cursor.lockState != CursorLockMode.Locked) return;

            float dt = Time.deltaTime;
            Vector2 look = mouse.delta.ReadValue() * sensitivity;
            transform.Rotate(0, look.x, 0);
            pitch = Mathf.Clamp(pitch - look.y, -85, 85);
            eyes.transform.localRotation = Quaternion.Euler(pitch, 0, 0);

            bool low = keys[controls.crouch].isPressed;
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

            Vector3 input = new Vector3(keys[controls.right].ReadValue() - keys[controls.left].ReadValue(), 0,
                keys[controls.forward].ReadValue() - keys[controls.back].ReadValue()).normalized;
            bool sprint = keys[controls.sprint].isPressed && (!trip || !trip.State.tired);
            if (trip) trip.Sprinting=sprint && !low;
            fall = Grounded ? -3 : Mathf.Max(-35, fall - 18 * dt);
            Vector3 direction = transform.TransformDirection(input);
            if (trip)
            {
                bool reading=trip.State.held==Gear.Map || trip.State.held==Gear.Journal;
                if(reading || trip.Action.Busy) sprint=trip.Sprinting=false;
                if(trip.LockedInPlace || trip.Action.Verb==FieldVerb.PickUp) direction=Vector3.zero;
                direction*=trip.Pace*(reading?.56f:1);
            }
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
            float dip=trip && trip.Action.Busy ? .012f*trip.Settings.cameraMotion*Mathf.Sin(Mathf.PI*trip.Action.Phase) : 0;
            var localEye=Vector3.up*(height-.15f+bob*Mathf.Sin(phase)-dip);
            if(trip && trip.Camp.inside)
            {
                localEye=transform.InverseTransformPoint(Vector3.Lerp(trip.CabinEye,trip.BedEye,trip.Recline));
                eyes.transform.localRotation=Quaternion.Euler(Mathf.Lerp(pitch,-60,trip.Recline),0,0);
            }
            else if(trip && trip.SitBlend>0)
                localEye=Vector3.Lerp(localEye,transform.InverseTransformPoint(trip.SeatEye),Mathf.SmoothStep(0,1,trip.SitBlend));
            eyes.transform.localPosition=Vector3.MoveTowards(eyes.transform.localPosition,localEye,dt*4);
        }
    }
}
