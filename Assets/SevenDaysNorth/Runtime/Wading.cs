using UnityEngine;

namespace SevenDaysNorth
{
    [System.Serializable]
    public sealed class WadingSettings
    {
        [Range(.2f,.75f)] public float maxDepth = .7f;
        [Range(.05f,.6f)] public float stopSprintDepth = .25f;
        [Range(.2f,.85f)] public float deepSpeedFraction = .38f;
    }

    // The hiker's movement policy is separate from the reusable depth query.
    public sealed class Wading
    {
        readonly WaterBody[] water;
        readonly WadingSettings settings;
        readonly CharacterController body;
        Vector3 lastDry;
        public float Depth { get; private set; }
        public float Limit => Mathf.Clamp(settings.maxDepth,.2f,.75f);
        public bool Wet { get; private set; }
        public int Recoveries { get; private set; }

        public Wading(CharacterController controller, WaterBody[] patches, WadingSettings tuning, Vector3? drySpawn=null)
        {
            body = controller;
            settings = tuning;
            water = patches;
            lastDry = drySpawn ?? body.transform.position;
        }

        float Sample(Vector3 p, out float level)
        {
            float depth = 0;
            level = float.NegativeInfinity;
            foreach (var patch in water)
            {
                if (!patch) continue;
                float d = patch.DepthAt(p);
                if (d <= depth) continue;
                depth = d;
                level = patch.SurfaceHeight;
            }
            return depth;
        }

        public float Speed(bool crouch, bool sprint)
        {
            float cutoff = Mathf.Clamp(settings.stopSprintDepth,.05f,Limit);
            float boost = sprint ? 2.3f * (1 - Mathf.SmoothStep(0,1,Depth/cutoff)) : 0;
            float pace = crouch ? 1.5f : 3.1f + boost;
            return pace * Mathf.Lerp(1,settings.deepSpeedFraction,Depth/Limit);
        }

        // Substeps prevent tunnelling during long frames. Always allow gravity,
        // even if a forward step would carry the capsule into deep water.
        public void Move(Vector3 direction, bool crouch, bool sprint, float vertical, float dt)
        {
            Vector3 start = body.transform.position;
            Depth = Sample(start,out float surface);
            if (Unsafe(start, surface)) { Recover(); return; }
            int steps = Mathf.Max(1, Mathf.CeilToInt(direction.magnitude * Speed(crouch,sprint) * dt / .18f));
            float seconds = dt / steps;
            for (int i=0; i<steps; i++)
            {
                Vector3 from = body.transform.position;
                Vector3 delta = direction * (Speed(crouch,sprint) * seconds);
                if (delta.sqrMagnitude > 0 && Sample(from+delta,out _) > Limit)
                {
                    // Follow the depth contour when walking diagonally against it.
                    Vector3 dx = Vector3.right*.1f, dz = Vector3.forward*.1f;
                    float x = Sample(from+dx,out _) - Sample(from-dx,out _);
                    float z = Sample(from+dz,out _) - Sample(from-dz,out _);
                    Vector3 gradient = new Vector3(x,0,z);
                    if (float.IsFinite(gradient.sqrMagnitude) && gradient.sqrMagnitude > .000001f)
                        delta = Vector3.ProjectOnPlane(delta,gradient);
                    if (Sample(from+delta,out _) > Limit) delta = Vector3.zero;
                }
                body.Move(delta + Vector3.up * (vertical * seconds));
                Vector3 p = body.transform.position;
                Depth = Sample(p,out surface);
                if (Unsafe(p,surface)) { Recover(); return; }
                if (Depth == 0 && body.isGrounded) lastDry = p;
            }
            // Separate entry and exit thresholds prevent repeated splashes at the edge.
            Wet = Depth > (Wet ? .012f : .045f);
        }

        bool Unsafe(Vector3 feet,float surface) =>
            Depth > Limit + .001f || feet.y < surface - .83f || feet.y < lastDry.y - 8;

        void Recover()
        {
            body.enabled = false;
            body.transform.position = lastDry + Vector3.up*.12f;
            body.enabled = true;
            Depth = 0;
            Wet = false;
            Recoveries++;
        }
    }
}
