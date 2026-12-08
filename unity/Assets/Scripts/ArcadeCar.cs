using UnityEngine;

namespace RunakRC
{
    /// <summary>Rigidbody-based arcade car: grip, drift, nitro. Collisions are handled by Unity physics,
    /// forward/sideways speed is handled by code so it feels the same on every phone.</summary>
    public class ArcadeCar : MonoBehaviour
    {
        public CarInput input;
        public CarStats st;
        public CarVisual vis;
        public Rigidbody rb;
        public bool controllable = true;
        public float nitro = 1f;
        public bool nitroOn, isDrifting;
        public float fwdSpeed;           // m/s, signed
        public float yaw;
        public float driftScore;         // accumulates while drifting
        public float topBonus = 1f;      // rubber-banding for AI
        public int crashes;
        public System.Action<float> onHit;

        float steerSmooth, wheelRot, roll, pitch, lastVf;
        Quaternion[] wheelBase;
        CarSpec spec;

        public float Kmh { get { return Mathf.Abs(fwdSpeed) * 3.6f * 1.15f; } }

        public static ArcadeCar Spawn(int index, Color paint, Vector3 pos, float yawDeg, CarStats stats)
        {
            CarSpec s = Cars.All[index];
            CarVisual vis;
            GameObject go = CarBuilder.Build(s, paint, out vis);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0, yawDeg, 0);
            ArcadeCar c = go.AddComponent<ArcadeCar>();
            c.spec = s; c.st = stats; c.vis = vis; c.yaw = yawDeg;
            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.mass = 1200f;
            rb.drag = 0f;
            rb.angularDrag = 0f;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            c.rb = rb;
            BoxCollider bc = go.AddComponent<BoxCollider>();
            bc.center = new Vector3(0, 0.56f, 0);
            bc.size = new Vector3(s.W * 0.96f, 1.1f, s.L * 0.98f);
            PhysicMaterial pm = new PhysicMaterial("car");
            pm.dynamicFriction = 0f; pm.staticFriction = 0f; pm.frictionCombine = PhysicMaterialCombine.Minimum; pm.bounciness = 0.05f;
            bc.sharedMaterial = pm;
            return c;
        }

        public void Teleport(Vector3 pos, float yawDeg)
        {
            yaw = yawDeg;
            rb.position = pos;
            rb.rotation = Quaternion.Euler(0, yawDeg, 0);
            rb.velocity = Vector3.zero;
            transform.position = pos;
            transform.rotation = Quaternion.Euler(0, yawDeg, 0);
            fwdSpeed = 0; nitro = Mathf.Max(nitro, 0.3f);
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            CarInput I = controllable ? input : default(CarInput);
            Quaternion q0 = Quaternion.Euler(0, yaw, 0);
            Vector3 fwd = q0 * Vector3.forward, right = q0 * Vector3.right;
            Vector3 v = rb.velocity;
            float vf = Vector3.Dot(v, fwd), vs = Vector3.Dot(v, right);

            nitroOn = I.nitro && nitro > 0.02f && vf > -1f;
            if (nitroOn) nitro = Mathf.Max(0f, nitro - dt * 0.26f);
            float top = st.top * topBonus * (nitroOn ? 1f + 0.28f * st.nitroPow : 1f);
            float acc = st.accel * (nitroOn ? 1.7f * st.nitroPow : 1f);
            float thr = nitroOn ? 1f : I.throttle;

            if (thr > 0.05f)
            {
                if (vf < top) vf += acc * thr * (1f - Mathf.Clamp01(vf / top) * 0.82f) * dt;
                else vf = Mathf.MoveTowards(vf, top, 25f * dt);
            }
            if (I.brake > 0.05f)
            {
                if (vf > 0.5f) vf -= 48f * I.brake * dt;
                else vf = Mathf.Max(-12f, vf - acc * 0.5f * I.brake * dt);
            }
            if (thr < 0.05f && I.brake < 0.05f) vf = Mathf.MoveTowards(vf, 0f, 6f * dt);

            steerSmooth = Mathf.MoveTowards(steerSmooth, I.steer, 5f * dt);
            isDrifting = I.drift && vf > 13f && Mathf.Abs(steerSmooth) > 0.15f;
            float spd = Mathf.Clamp01(Mathf.Abs(vf) / 7f);
            float damp = 1f - 0.38f * Mathf.Clamp01(Mathf.Abs(vf) / Mathf.Max(1f, st.top));
            float rate = 98f * steerSmooth * spd * damp * (isDrifting ? 1.4f : 1f) * (vf >= 0 ? 1f : -1f);

            // world velocity from OLD basis (that is what makes the car slide when the heading turns)
            float grip = isDrifting ? st.driftGrip : 9f;
            vs *= Mathf.Exp(-grip * dt);
            if (isDrifting)
            {
                vf *= 1f - 0.12f * dt;
                nitro = Mathf.Min(1f, nitro + dt * 0.14f);
                driftScore += Mathf.Abs(vs) * Mathf.Abs(vf) * dt * 0.35f;
            }
            Vector3 nv = fwd * vf + right * vs;
            nv.y = v.y;
            rb.velocity = nv;

            yaw += rate * dt;
            rb.MoveRotation(Quaternion.Euler(0, yaw, 0));

            fwdSpeed = vf;
            lastVf = vf;
        }

        void Update()
        {
            if (vis == null) return;
            float dt = Time.deltaTime;
            float sp = fwdSpeed;
            wheelRot += sp * dt / Mathf.Max(0.2f, spec.wr) * Mathf.Rad2Deg;
            if (wheelBase == null)
            {
                wheelBase = new Quaternion[4];
                for (int i = 0; i < 4; i++) wheelBase[i] = vis.wheelSpin[i] != null ? vis.wheelSpin[i].localRotation : Quaternion.identity;
            }
            for (int i = 0; i < 4; i++)
                if (vis.wheelSpin[i] != null) vis.wheelSpin[i].localRotation = wheelBase[i] * Quaternion.Euler(wheelRot, 0, 0);
            for (int i = 0; i < 2; i++)
                if (vis.frontYaw[i] != null) vis.frontYaw[i].localRotation = Quaternion.Euler(0, steerSmooth * 28f, 0);
            float tr = steerSmooth * Mathf.Clamp01(Mathf.Abs(sp) / 30f) * (isDrifting ? 7f : 3.5f);
            roll = Mathf.Lerp(roll, tr, 1f - Mathf.Exp(-8f * dt));
            float tp = nitroOn ? -2.5f : (input.brake > 0.2f ? 2f : 0f);
            pitch = Mathf.Lerp(pitch, tp, 1f - Mathf.Exp(-6f * dt));
            vis.body.localRotation = Quaternion.Euler(pitch, 0, roll);
            if (vis.flames != null && vis.flames.activeSelf != nitroOn) vis.flames.SetActive(nitroOn);
            for (int i = 0; i < 2; i++)
                if (vis.trails[i] != null) vis.trails[i].emitting = isDrifting;
        }

        void OnCollisionEnter(Collision c)
        {
            if (onHit != null && c.relativeVelocity.magnitude > 6f) onHit(c.relativeVelocity.magnitude);
        }
    }
}
