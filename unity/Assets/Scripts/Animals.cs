using UnityEngine;

namespace RunakRC
{
    /// <summary>Wandering jungle animals (deer / boar). They use prefabs from Resources/Animals when present,
    /// otherwise simple built-in animals with swinging legs. They run away when you get close.</summary>
    public class Animal
    {
        public Transform t;
        Transform[] legs = new Transform[4];
        Vector3 target;
        float yaw, speed, wait, phase, lowest;
        public float down;
        Terrain terrain;
        bool procedural;

        public static Animal Make(Transform parent, Vector3 pos, System.Random rnd, GameObject[] prefabs, Terrain terrain)
        {
            Animal a = new Animal { terrain = terrain, phase = (float)rnd.NextDouble() * 6f };
            GameObject root = new GameObject("Animal");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            a.t = root.transform;
            if (prefabs != null && prefabs.Length > 0)
            {
                GameObject inst = Object.Instantiate(prefabs[rnd.Next(prefabs.Length)], root.transform);
                Buildings.Strip(inst);
                Buildings.FitHeight(inst, 1.3f);
            }
            else
            {
                a.procedural = true;
                bool deer = rnd.Next(2) == 0;
                float s = deer ? 1f : 0.6f;
                Color c = deer ? new Color(0.55f, 0.38f, 0.2f) : new Color(0.25f, 0.2f, 0.17f);
                Material m = Mats.Lit(c, 0.1f, 0f), dark = Mats.Lit(c * 0.6f, 0.1f, 0f);
                Transform r = root.transform;
                Prim.Make(PrimitiveType.Cube, r, new Vector3(0, 1.0f, 0) * s, new Vector3(0.55f, 0.6f, 1.3f) * s, m, false, "Body");
                Prim.Make(PrimitiveType.Cube, r, new Vector3(0, 1.0f + (deer ? 0.45f : 0.05f), 0.75f) * s, new Vector3(0.22f, deer ? 0.7f : 0.3f, 0.22f) * s, m, false, "Neck");
                Prim.Make(PrimitiveType.Cube, r, new Vector3(0, 1.0f + (deer ? 0.85f : 0.0f), 1.0f) * s, new Vector3(0.26f, 0.28f, 0.5f) * s, dark, false, "Head");
                if (deer)
                {
                    for (int i = -1; i <= 1; i += 2)
                        Prim.Make(PrimitiveType.Cube, r, new Vector3(i * 0.12f, 2.05f, 0.95f) * s, new Vector3(0.04f, 0.5f, 0.04f) * s, dark, false, "Antler");
                }
                int k = 0;
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        GameObject pivot = new GameObject("Leg");
                        pivot.transform.SetParent(r, false);
                        pivot.transform.localPosition = new Vector3(sx * 0.18f, 0.72f, sz * 0.5f) * s;
                        Prim.Make(PrimitiveType.Cube, pivot.transform, new Vector3(0, -0.36f, 0) * s, new Vector3(0.12f, 0.72f, 0.12f) * s, dark, false, "LegMesh");
                        a.legs[k++] = pivot.transform;
                    }
            }
            a.target = pos;
            return a;
        }

        float Ground(Vector3 p) { return terrain != null ? terrain.SampleHeight(p) : 0f; }

        public void Knock()
        {
            if (down > 0) return;
            down = 3f;
            t.rotation = Quaternion.Euler(0, yaw, 88f);
        }

        public void Tick(Vector3 actor, float dt, System.Random rnd)
        {
            if (down > 0)
            {
                down -= dt;
                if (down <= 0) t.rotation = Quaternion.Euler(0, yaw, 0);
                return;
            }
            Vector3 pos = t.position;
            Vector3 away = pos - actor; away.y = 0;
            Vector3 dir = Vector3.zero;
            if (away.magnitude < 16f)
            {
                dir = away.normalized; speed = 7f; wait = 0;
            }
            else if (wait > 0) { wait -= dt; speed = 0f; }
            else
            {
                Vector3 to = target - pos; to.y = 0;
                if (to.magnitude < 2.5f)
                {
                    float h = Jungle.Half - 40f;
                    target = new Vector3(Mathf.Clamp(pos.x + ((float)rnd.NextDouble() - 0.5f) * 60f, -h, h), 0, Mathf.Clamp(pos.z + ((float)rnd.NextDouble() - 0.5f) * 60f, -h, h));
                    wait = 2f + (float)rnd.NextDouble() * 4f;
                    speed = 0;
                }
                else { dir = to.normalized; speed = 1.6f; }
            }
            if (dir.sqrMagnitude > 0.01f)
            {
                // never walk into the city grid
                Vector3 np = pos + dir * speed * dt;
                if (Mathf.Max(Mathf.Abs(np.x), Mathf.Abs(np.z)) < 3f * 110f + 40f) { dir = -dir; np = pos; }
                np.y = Ground(np);
                t.position = np;
                yaw = Mathf.LerpAngle(yaw, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, 1f - Mathf.Exp(-8f * dt));
                t.rotation = Quaternion.Euler(0, yaw, 0);
            }
            else
            {
                Vector3 p2 = pos; p2.y = Ground(pos); t.position = p2;
            }
            if (procedural)
            {
                phase += dt * speed * 3f;
                for (int i = 0; i < 4; i++)
                    if (legs[i] != null) legs[i].localRotation = Quaternion.Euler(Mathf.Sin(phase + (i % 3 == 0 ? 0f : Mathf.PI)) * (speed > 0.1f ? 35f : 0f), 0, 0);
            }
        }
    }
}
