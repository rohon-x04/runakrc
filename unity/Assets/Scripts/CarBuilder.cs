using System.Collections.Generic;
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

    /// <summary>Builds cars from Asset Store models stored as prefabs in Resources/Cars/&lt;id&gt;.
    /// The old primitive car bodies were removed; if a prefab is missing a plain grey box is shown
    /// and a warning is logged so you can see which car still needs a model.</summary>
    public static class CarBuilder
    {
        static readonly HashSet<string> warned = new HashSet<string>();

        public static GameObject Build(CarSpec s, Color paint, out CarVisual vis)
        {
            GameObject root = new GameObject(s.name);
            vis = root.AddComponent<CarVisual>();
            GameObject bodyGo = new GameObject("Body");
            bodyGo.transform.SetParent(root.transform, false);
            vis.body = bodyGo.transform;
            float L = s.L, W = s.W;

            GameObject prefab = Resources.Load<GameObject>("Cars/" + s.id);
            if (prefab != null)
            {
                GameObject inst = Object.Instantiate(prefab, bodyGo.transform);
                inst.name = "Model";
                Buildings.Strip(inst);
                inst.transform.localPosition = Vector3.zero;
                inst.transform.localRotation = Quaternion.Euler(0, PlayerPrefs.GetFloat("yaw_" + s.id, 0f), 0);
                Renderer[] rs = inst.GetComponentsInChildren<Renderer>();
                if (rs.Length > 0)
                {
                    Bounds b = Encap(rs);
                    if (b.size.x > b.size.z * 1.3f) { inst.transform.localRotation = Quaternion.Euler(0, 90 + PlayerPrefs.GetFloat("yaw_" + s.id, 0f), 0); b = Encap(rs); }
                    inst.transform.localScale *= L / Mathf.Max(0.01f, b.size.z);
                    b = Encap(rs);
                    Vector3 rp = root.transform.position;
                    inst.transform.position += new Vector3(rp.x - b.center.x, rp.y - b.min.y, rp.z - b.center.z);
                }
                Paint(rs, paint, vis);
                FindWheels(inst.transform, vis);
            }
            else
            {
                if (warned.Add(s.id)) Debug.LogWarning("RunakRC: no model for car '" + s.id + "'. Put a prefab at Assets/Resources/Cars/" + s.id + ".prefab (or run RunakRC > Setup Imported Assets).");
                Material m = Mats.Lit(new Color(0.5f, 0.5f, 0.55f), 0.3f, 0f);
                Prim.Make(PrimitiveType.Cube, bodyGo.transform, new Vector3(0, 0.6f, 0), new Vector3(W, 1.0f, L), m);
            }

            // skid trails behind the rear wheels
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject tr = new GameObject("Skid");
                tr.transform.SetParent(bodyGo.transform, false);
                tr.transform.localPosition = new Vector3(side * (W / 2f - 0.1f), 0.06f, -L * 0.3f);
                tr.transform.localRotation = Quaternion.Euler(-90, 0, 0);
                TrailRenderer trail = tr.AddComponent<TrailRenderer>();
                trail.time = 3.5f;
                trail.startWidth = 0.34f; trail.endWidth = 0.34f;
                trail.minVertexDistance = 0.4f;
                trail.alignment = LineAlignment.TransformZ;
                trail.sharedMaterial = Mats.Glow(new Color(0.25f, 0.8f, 1f, 0.5f));
                trail.startColor = new Color(0.25f, 0.8f, 1f, 0.6f);
                trail.endColor = new Color(0.25f, 0.8f, 1f, 0f);
                trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                trail.emitting = false;
                vis.trails[side < 0 ? 0 : 1] = trail;
            }

            // nitro flames
            GameObject fl = new GameObject("Flames");
            fl.transform.SetParent(bodyGo.transform, false);
            for (int sx = -1; sx <= 1; sx += 2)
            {
                GameObject f1 = Prim.Make(PrimitiveType.Cube, fl.transform, new Vector3(sx * W * 0.25f, 0.45f, -L / 2f - 0.8f), new Vector3(0.28f, 0.28f, 1.5f), Mats.Glow(new Color(1f, 0.5f, 0.1f, 0.8f)));
                f1.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                GameObject f2 = Prim.Make(PrimitiveType.Cube, fl.transform, new Vector3(sx * W * 0.25f, 0.45f, -L / 2f - 0.5f), new Vector3(0.14f, 0.14f, 1.0f), Mats.Glow(new Color(0.4f, 0.8f, 1f, 0.9f)));
                f2.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            fl.SetActive(false);
            vis.flames = fl;
            return root;
        }

        static Bounds Encap(Renderer[] rs)
        {
            Bounds b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            return b;
        }

        /// <summary>Tints materials whose name looks like car paint. Models that name them otherwise stay as authored.</summary>
        static void Paint(Renderer[] rs, Color paint, CarVisual vis)
        {
            foreach (Renderer r in rs)
            {
                Material[] ms = r.materials;   // instances
                bool changed = false;
                for (int i = 0; i < ms.Length; i++)
                {
                    string n = ms[i].name.ToLowerInvariant();
                    if (n.Contains("body") || n.Contains("paint") || n.Contains("carpaint") || n.Contains("chassis"))
                    {
                        if (ms[i].HasProperty("_Color")) ms[i].color = paint;
                        if (ms[i].HasProperty("_BaseColor")) ms[i].SetColor("_BaseColor", paint);
                        vis.paintMat = ms[i];
                        changed = true;
                    }
                }
                if (changed) r.materials = ms;
            }
        }

        /// <summary>Finds wheel transforms by name so they can spin. Front-wheel steering is not guessed.</summary>
        static void FindWheels(Transform model, CarVisual vis)
        {
            List<Transform> found = new List<Transform>();
            foreach (Transform t in model.GetComponentsInChildren<Transform>())
            {
                string n = t.name.ToLowerInvariant();
                bool w = n.Contains("wheel") || n.Contains("tire") || n.Contains("tyre") || n.Contains("rim");
                if (!w || t.childCount > 8) continue;
                // skip children of an already found wheel
                bool nested = false;
                foreach (Transform f in found) if (t.IsChildOf(f)) { nested = true; break; }
                if (nested) continue;
                found.Add(t);
            }
            for (int i = 0; i < 4 && i < found.Count; i++) vis.wheelSpin[i] = found[i];
        }
    }
}
