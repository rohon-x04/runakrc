using UnityEngine;

namespace RunakRC
{
    /// <summary>Simple kinematic rides for the open world: skateboard, BMX, motorbike, tank, helicopter, plane.</summary>
    public class Ride : MonoBehaviour
    {
        public static readonly string[] Names = { "SKATEBOARD", "BMX", "MOTORBIKE", "TANK", "HELICOPTER", "PLANE", "BOAT" };
        public static readonly int[] Price = { 0, 200, 600, 1500, 2500, 3500, 800 };
        static readonly float[] Top = { 11f, 15f, 36f, 13f, 38f, 60f, 18f };
        public int type; public float yaw, speed, vy;
        public System.Action<Vector3, Vector3, int> onFire;
        bool air; float cd, rise; Transform rotor, lean;
        public bool Flying { get { return type == 4 || type == 5; } }

        public static Ride Make(Transform parent, int type, Vector3 pos, float yaw)
        {
            GameObject go = new GameObject("Ride_" + Names[type]);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            Ride r = go.AddComponent<Ride>();
            r.type = type; r.yaw = yaw;
            GameObject lg = new GameObject("Lean");
            lg.transform.SetParent(go.transform, false);
            r.lean = lg.transform;
            r.Build();
            go.transform.rotation = Quaternion.Euler(0, yaw, 0);
            return r;
        }

        GameObject P(PrimitiveType t, Vector3 pos, Vector3 sc, Color c, string n)
        {
            return Prim.Make(t, lean, pos, sc, Mats.Lit(c, 0.3f, 0.2f), false, n);
        }

        void Rider(float y)
        {
            P(PrimitiveType.Capsule, new Vector3(0, y, 0), new Vector3(0.35f, 0.5f, 0.35f), new Color(0.2f, 0.4f, 0.9f), "Rider");
            P(PrimitiveType.Sphere, new Vector3(0, y + 0.75f, 0), new Vector3(0.28f, 0.28f, 0.28f), new Color(0.95f, 0.8f, 0.7f), "RiderHead");
        }

        static readonly string[] Ids = { "skate", "bmx", "bike", "tank", "heli", "plane", "boat" };
        static readonly float[] Len = { 1.6f, 1.8f, 2.2f, 6.5f, 9f, 9f, 5.5f };

        void Build()
        {
            // a real model in Resources/Rides/<id> (see unity/MESHY.md) replaces the built-in shapes
            GameObject pf = Resources.Load<GameObject>("Rides/" + Ids[type]);
            if (pf != null)
            {
                GameObject inst = Object.Instantiate(pf, lean);
                Buildings.Strip(inst);
                inst.transform.localPosition = Vector3.zero;
                inst.transform.localRotation = Quaternion.identity;
                Buildings.FitLength(inst, Len[type]);
                return;
            }
            Color dark = new Color(0.08f, 0.08f, 0.1f);
            switch (type)
            {
                case 0:
                    P(PrimitiveType.Cube, new Vector3(0, 0.12f, 0), new Vector3(0.35f, 0.05f, 1.3f), new Color(0.9f, 0.2f, 0.4f), "Deck");
                    P(PrimitiveType.Sphere, new Vector3(0.12f, 0.06f, 0.45f), new Vector3(0.12f, 0.12f, 0.12f), dark, "W");
                    P(PrimitiveType.Sphere, new Vector3(-0.12f, 0.06f, -0.45f), new Vector3(0.12f, 0.12f, 0.12f), dark, "W");
                    Rider(1.0f); break;
                case 1:
                    P(PrimitiveType.Cylinder, new Vector3(0, 0.38f, 0.55f), new Vector3(0.7f, 0.02f, 0.7f), dark, "WheelF").transform.rotation = Quaternion.Euler(0, 0, 90);
                    P(PrimitiveType.Cylinder, new Vector3(0, 0.38f, -0.55f), new Vector3(0.7f, 0.02f, 0.7f), dark, "WheelB").transform.rotation = Quaternion.Euler(0, 0, 90);
                    P(PrimitiveType.Cube, new Vector3(0, 0.7f, 0), new Vector3(0.05f, 0.05f, 1.1f), new Color(0.1f, 0.7f, 0.9f), "Frame");
                    Rider(1.25f); break;
                case 2:
                    P(PrimitiveType.Cylinder, new Vector3(0, 0.4f, 0.8f), new Vector3(0.8f, 0.07f, 0.8f), dark, "WheelF").transform.rotation = Quaternion.Euler(0, 0, 90);
                    P(PrimitiveType.Cylinder, new Vector3(0, 0.4f, -0.8f), new Vector3(0.8f, 0.09f, 0.8f), dark, "WheelB").transform.rotation = Quaternion.Euler(0, 0, 90);
                    P(PrimitiveType.Cube, new Vector3(0, 0.75f, 0), new Vector3(0.35f, 0.4f, 1.3f), new Color(0.9f, 0.1f, 0.1f), "Body");
                    P(PrimitiveType.Cube, new Vector3(0, 1.0f, -0.2f), new Vector3(0.3f, 0.1f, 0.6f), dark, "Seat");
                    Rider(1.45f); break;
                case 3:
                    P(PrimitiveType.Cube, new Vector3(0, 0.7f, 0), new Vector3(2.6f, 0.9f, 4.4f), new Color(0.3f, 0.38f, 0.22f), "Hull");
                    P(PrimitiveType.Cube, new Vector3(-1.4f, 0.45f, 0), new Vector3(0.5f, 0.8f, 4.6f), dark, "TrackL");
                    P(PrimitiveType.Cube, new Vector3(1.4f, 0.45f, 0), new Vector3(0.5f, 0.8f, 4.6f), dark, "TrackR");
                    P(PrimitiveType.Cube, new Vector3(0, 1.4f, -0.2f), new Vector3(1.7f, 0.7f, 2f), new Color(0.35f, 0.43f, 0.25f), "Turret");
                    P(PrimitiveType.Cube, new Vector3(0, 1.45f, 2.4f), new Vector3(0.18f, 0.18f, 2.8f), dark, "Barrel"); break;
                case 4:
                    P(PrimitiveType.Capsule, new Vector3(0, 1.3f, 0), new Vector3(1.6f, 1.3f, 1.6f), new Color(0.2f, 0.25f, 0.3f), "Cabin").transform.rotation = Quaternion.Euler(90, 0, 0);
                    P(PrimitiveType.Cube, new Vector3(0, 1.4f, -2.6f), new Vector3(0.25f, 0.25f, 3f), new Color(0.2f, 0.25f, 0.3f), "Tail");
                    P(PrimitiveType.Cube, new Vector3(0, 0.35f, 0), new Vector3(1.4f, 0.1f, 0.1f), dark, "Skid");
                    GameObject rg = P(PrimitiveType.Cube, new Vector3(0, 2.3f, 0), new Vector3(7f, 0.05f, 0.3f), dark, "Rotor");
                    rotor = rg.transform; break;
                case 6:
                    P(PrimitiveType.Cube, new Vector3(0, 0.3f, 0), new Vector3(1.8f, 0.6f, 4.8f), new Color(0.85f, 0.85f, 0.9f), "Hull");
                    P(PrimitiveType.Cube, new Vector3(0, 0.35f, 2.6f), new Vector3(1.0f, 0.5f, 0.9f), new Color(0.85f, 0.85f, 0.9f), "Bow").transform.rotation = Quaternion.Euler(0, 45, 0);
                    P(PrimitiveType.Cube, new Vector3(0, 0.95f, -0.4f), new Vector3(1.3f, 0.7f, 1.5f), new Color(0.15f, 0.4f, 0.75f), "Cabin");
                    P(PrimitiveType.Cube, new Vector3(0, 1.35f, -0.4f), new Vector3(1.4f, 0.08f, 1.6f), dark, "Roof");
                    Rider(1.1f); break;
                default:
                    P(PrimitiveType.Capsule, new Vector3(0, 1f, 0), new Vector3(1.1f, 2.2f, 1.1f), new Color(0.85f, 0.85f, 0.9f), "Fuselage").transform.rotation = Quaternion.Euler(90, 0, 0);
                    P(PrimitiveType.Cube, new Vector3(0, 1f, 0.3f), new Vector3(7f, 0.12f, 1.4f), new Color(0.75f, 0.1f, 0.1f), "Wing");
                    P(PrimitiveType.Cube, new Vector3(0, 1.5f, -2.2f), new Vector3(0.1f, 1.1f, 0.9f), new Color(0.75f, 0.1f, 0.1f), "Fin");
                    P(PrimitiveType.Cube, new Vector3(0, 1f, -2.3f), new Vector3(2.6f, 0.1f, 0.7f), new Color(0.75f, 0.1f, 0.1f), "Tailplane");
                    GameObject pg = P(PrimitiveType.Cube, new Vector3(0, 1f, 2.3f), new Vector3(2.2f, 0.1f, 0.15f), dark, "Rotor");
                    rotor = pg.transform; break;
            }
        }

        float GroundY(Vector3 p, float from)
        {
            RaycastHit[] hs = Physics.RaycastAll(new Vector3(p.x, from, p.z), Vector3.down, from + 50f, ~0, QueryTriggerInteraction.Ignore);
            float best = -1e9f;
            foreach (RaycastHit h in hs) if (!h.collider.transform.IsChildOf(transform) && h.point.y > best) best = h.point.y;
            return best < -1e8f ? 0f : best;
        }

        public void Drive(float dt, Vector2 mv, bool up, bool down, bool fire)
        {
            float top = Top[type];
            bool fly = Flying;
            float thr = mv.y, steer = mv.x;
            if (fly)
            {
                float target = type == 5 ? top * (0.55f + 0.45f * thr) : thr * top;
                speed = Mathf.MoveTowards(speed, target, 20f * dt);
                yaw += steer * (type == 5 ? 70f : 95f) * dt;
                vy = Mathf.MoveTowards(vy, (up ? 14f : 0f) - (down ? 14f : 0f), 30f * dt);
            }
            else
            {
                float tgt = thr * top * (thr < 0 ? 0.4f : 1f);
                speed = Mathf.MoveTowards(speed, tgt, (Mathf.Abs(thr) > 0.05f ? 14f : 9f) * dt);
                float turn = type == 3 ? 60f : 110f;
                yaw += steer * Mathf.Clamp01(Mathf.Abs(speed) / 4f) * turn * Mathf.Sign(speed == 0 ? 1 : speed) * dt;
            }
            Vector3 f = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
            Vector3 pos = transform.position;
            float step = speed * dt;
            if (Mathf.Abs(step) > 0.001f)
            {
                Vector3 o = pos + Vector3.up * (fly ? 0f : 0.9f);
                Vector3 d = f * Mathf.Sign(step);
                RaycastHit[] hs = Physics.RaycastAll(o, d, Mathf.Abs(step) + 1.3f, ~0, QueryTriggerInteraction.Ignore);
                foreach (RaycastHit h in hs)
                {
                    if (h.collider.transform.IsChildOf(transform)) continue;
                    if (!fly && h.normal.y > 0.6f) continue;   // slopes and ramps are fine
                    speed = 0f; step = 0f; break;
                }
            }
            pos += f * step;
            if (fly)
            {
                pos.y += vy * dt;
                float gy = GroundY(pos, 250f);
                if (pos.y < gy + 1.6f) { pos.y = gy + 1.6f; if (vy < 0) vy = 0; }
                if (pos.y > 140f) pos.y = 140f;
            }
            else
            {
                float gy = GroundY(pos, Mathf.Max(pos.y, 0f) + 3f);
                if (type == 6)
                {
                    // boats stay on the lake: shore ahead stops them
                    if (gy > Jungle.WaterY + 0.15f) { pos = transform.position; speed = -speed * 0.25f; gy = GroundY(pos, Mathf.Max(pos.y, 0f) + 3f); }
                    pos.y = Jungle.WaterY; vy = 0f; air = false;
                    gy = -1000f;
                }
                if (up && !air && type != 3 && type != 6) { air = true; vy = 7.5f; }
                if (!air && type != 6)
                {
                    if (gy < pos.y - 0.4f && Mathf.Abs(speed) > 8f) { air = true; vy = Mathf.Clamp(rise, 0f, 10f); }
                    else { rise = Mathf.Max(0f, (gy - pos.y) / Mathf.Max(0.001f, dt)); pos.y = gy; }
                }
                if (air)
                {
                    vy -= 25f * dt; pos.y += vy * dt;
                    if (pos.y <= gy) { pos.y = gy; air = false; vy = 0; }
                }
            }
            transform.position = pos;
            float roll = -steer * Mathf.Clamp01(Mathf.Abs(speed) / top) * (type <= 2 ? 22f : 8f);
            float pitch = fly ? (type == 5 ? -vy * 1.2f : thr * 10f) : (air ? -vy * 2f : 0f);
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
            if (lean != null) lean.localRotation = Quaternion.Euler(0, 0, roll);
            if (rotor != null) rotor.Rotate(0, 1400f * dt, 0);
            if (cd > 0) cd -= dt;
            if (fire && cd <= 0 && (type >= 3) && onFire != null)
            {
                cd = type == 3 ? 0.9f : 0.5f;
                onFire(pos + Vector3.up * 1.5f + f * 2f, type == 3 ? f : (f + Vector3.down * 0.15f).normalized, type);
            }
        }
    }
}
