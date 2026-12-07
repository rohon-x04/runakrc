using UnityEngine;

namespace RunakRC
{
    /// <summary>Holds the moving visual parts of a car.</summary>
    public class CarVisual : MonoBehaviour
    {
        public Transform body;
        public Transform[] wheelSpin = new Transform[4];
        public Transform[] frontYaw = new Transform[2];
        public GameObject flames;
        public TrailRenderer[] trails = new TrailRenderer[2];
        public Material paintMat;
    }

    public static class CarBuilder
    {
        /// <summary>Builds a car from primitives. If Resources/Cars/&lt;id&gt;.prefab exists (for example a car
        /// imported from the Asset Store) that model is used as the body instead.</summary>
        public static GameObject Build(CarSpec s, Color paint, out CarVisual vis)
        {
            GameObject root = new GameObject(s.name);
            vis = root.AddComponent<CarVisual>();
            GameObject bodyGo = new GameObject("Body");
            bodyGo.transform.SetParent(root.transform, false);
            vis.body = bodyGo.transform;

            float L = s.L, W = s.W, wr = s.wr;
            Material pm = Mats.LitUnique(paint, 0.75f, 0.45f);
            vis.paintMat = pm;
            Material glass = Mats.Lit(new Color(0.05f, 0.09f, 0.14f), 0.9f, 0.6f);
            Material dark = Mats.Lit(new Color(0.05f, 0.05f, 0.07f), 0.2f, 0f);
            Material tire = Mats.Lit(new Color(0.07f, 0.07f, 0.08f), 0.1f, 0f);
            Material rim = Mats.Lit(new Color(0.85f, 0.87f, 0.92f), 0.8f, 0.9f);

            GameObject prefab = Resources.Load<GameObject>("Cars/" + s.id);
            if (prefab != null)
            {
                GameObject inst = Object.Instantiate(prefab, bodyGo.transform);
                foreach (Collider c in inst.GetComponentsInChildren<Collider>()) Object.Destroy(c);
                inst.transform.localPosition = Vector3.zero;
                inst.transform.localRotation = Quaternion.identity;
                Renderer[] rs = inst.GetComponentsInChildren<Renderer>();
                if (rs.Length > 0)
                {
                    Bounds b = rs[0].bounds;
                    for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
                    float k = L / Mathf.Max(0.01f, b.size.z);
                    inst.transform.localScale *= k;
                    Bounds b2 = rs[0].bounds;
                    for (int i = 1; i < rs.Length; i++) b2.Encapsulate(rs[i].bounds);
                    inst.transform.position += new Vector3(-b2.center.x + root.transform.position.x, -b2.min.y + root.transform.position.y, -b2.center.z + root.transform.position.z);
                }
            }
            else
            {
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(0, 0.57f, 0), new Vector3(W, 0.54f, L), pm);
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(0, 0.83f + 0.26f * 0.4f, -L * 0.06f), new Vector3(W * 0.84f, 0.5f, L * 0.48f), glass);
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(0, 1.11f, -L * 0.06f), new Vector3(W * 0.8f, 0.06f, L * 0.36f), pm);
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(0, 0.34f, 0), new Vector3(W * 0.96f, 0.1f, L * 0.98f), dark);
                Material hl = Mats.Unlit(new Color(1f, 0.96f, 0.84f));
                Material tl = Mats.Unlit(new Color(1f, 0.1f, 0.18f));
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(-W * 0.3f, 0.6f, L / 2f + 0.01f), new Vector3(0.42f, 0.12f, 0.06f), hl);
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(W * 0.3f, 0.6f, L / 2f + 0.01f), new Vector3(0.42f, 0.12f, 0.06f), hl);
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(0, 0.7f, -L / 2f - 0.01f), new Vector3(W * 0.78f, 0.1f, 0.06f), tl);
                // spoiler
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(0, 1.15f, -L / 2f + 0.25f), new Vector3(W * 0.9f, 0.05f, 0.45f), dark);
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(-W * 0.25f, 0.95f, -L / 2f + 0.3f), new Vector3(0.06f, 0.4f, 0.08f), dark);
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(W * 0.25f, 0.95f, -L / 2f + 0.3f), new Vector3(0.06f, 0.4f, 0.08f), dark);
            }

            // wheels (always built, they are also used on custom bodies)
            int wi = 0, fi = 0;
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = 1; sz >= -1; sz -= 2)
                {
                    GameObject pivot = new GameObject("Wheel");
                    pivot.transform.SetParent(bodyGo.transform, false);
                    pivot.transform.localPosition = new Vector3(sx * (W / 2f - 0.02f), wr, sz * L * 0.3f);
                    GameObject spin = new GameObject("Spin");
                    spin.transform.SetParent(pivot.transform, false);
                    GameObject t = Prim.Make(PrimitiveType.Cylinder, spin.transform, Vector3.zero, new Vector3(wr * 2f, 0.17f, wr * 2f), tire);
                    t.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    GameObject r = Prim.Make(PrimitiveType.Cylinder, spin.transform, Vector3.zero, new Vector3(wr * 1.35f, 0.19f, wr * 1.35f), rim);
                    r.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    vis.wheelSpin[wi++] = spin.transform;
                    if (sz > 0 && fi < 2) vis.frontYaw[fi++] = pivot.transform;
                    if (sz < 0)
                    {
                        GameObject tr = new GameObject("Skid");
                        tr.transform.SetParent(bodyGo.transform, false);
                        tr.transform.localPosition = new Vector3(sx * (W / 2f - 0.02f), 0.06f, sz * L * 0.3f);
                        tr.transform.localRotation = Quaternion.Euler(-90, 0, 0);
                        TrailRenderer trail = tr.AddComponent<TrailRenderer>();
                        trail.time = 3.5f;
                        trail.startWidth = 0.34f;
                        trail.endWidth = 0.34f;
                        trail.minVertexDistance = 0.4f;
                        trail.alignment = LineAlignment.TransformZ;
                        trail.sharedMaterial = Mats.Glow(new Color(0.25f, 0.8f, 1f, 0.5f));
                        trail.startColor = new Color(0.25f, 0.8f, 1f, 0.6f);
                        trail.endColor = new Color(0.25f, 0.8f, 1f, 0f);
                        trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        trail.emitting = false;
                        vis.trails[sx < 0 ? 0 : 1] = trail;
                    }
                }
            }

            // nitro flames
            GameObject fl = new GameObject("Flames");
            fl.transform.SetParent(bodyGo.transform, false);
            Material fm = Mats.Glow(new Color(1f, 0.5f, 0.1f, 0.8f));
            Mats.Glow(new Color(0.4f, 0.8f, 1f, 0.9f));
            for (int sx = -1; sx <= 1; sx += 2)
            {
                GameObject f1 = Prim.Make(PrimitiveType.Cube, fl.transform, new Vector3(sx * W * 0.25f, 0.45f, -L / 2f - 0.8f), new Vector3(0.28f, 0.28f, 1.5f), fm);
                f1.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                GameObject f2 = Prim.Make(PrimitiveType.Cube, fl.transform, new Vector3(sx * W * 0.25f, 0.45f, -L / 2f - 0.5f), new Vector3(0.14f, 0.14f, 1.0f), Mats.Glow(new Color(0.4f, 0.8f, 1f, 0.9f)));
                f2.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            fl.SetActive(false);
            vis.flames = fl;
            return root;
        }
    }
}
