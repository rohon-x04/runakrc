using UnityEngine;

namespace RunakRC
{
    /// <summary>Places Asset Store building prefabs from Resources/Buildings. The old cube buildings were removed.</summary>
    public static class Buildings
    {
        /// <summary>Removes everything from an imported model that is not mesh: scripts, colliders, cameras, audio, lights, rigidbodies.</summary>
        public static void Strip(GameObject inst)
        {
            foreach (Joint j in inst.GetComponentsInChildren<Joint>(true)) Object.Destroy(j);
            foreach (MonoBehaviour m in inst.GetComponentsInChildren<MonoBehaviour>(true)) if (m != null) { m.enabled = false; Object.Destroy(m); }
            foreach (Camera c in inst.GetComponentsInChildren<Camera>(true)) Object.Destroy(c);
            foreach (AudioListener a in inst.GetComponentsInChildren<AudioListener>(true)) Object.Destroy(a);
            foreach (AudioSource a in inst.GetComponentsInChildren<AudioSource>(true)) Object.Destroy(a);
            foreach (Light l in inst.GetComponentsInChildren<Light>(true)) Object.Destroy(l);
            foreach (Collider c in inst.GetComponentsInChildren<Collider>(true)) Object.Destroy(c);
            foreach (Rigidbody r in inst.GetComponentsInChildren<Rigidbody>(true)) Object.Destroy(r);
        }

        /// <summary>Scales a model to the given height and stands it on its parent's position.</summary>
        public static void FitHeight(GameObject inst, float height)
        {
            Renderer[] rs = inst.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return;
            Bounds b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            inst.transform.localScale *= height / Mathf.Max(0.05f, b.size.y);
            b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            Vector3 p = inst.transform.parent != null ? inst.transform.parent.position : Vector3.zero;
            inst.transform.position += new Vector3(p.x - b.center.x, p.y - b.min.y, p.z - b.center.z);
        }

        /// <summary>Scales a model so its longest horizontal side equals length, centred on its parent, resting on the ground.</summary>
        public static Bounds FitLength(GameObject inst, float length)
        {
            Renderer[] rs = inst.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(inst.transform.position, Vector3.one);
            Bounds b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            inst.transform.localScale *= length / Mathf.Max(0.05f, Mathf.Max(b.size.x, b.size.z));
            b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            Vector3 p = inst.transform.parent != null ? inst.transform.parent.position : Vector3.zero;
            inst.transform.position += new Vector3(p.x - b.center.x, p.y - b.min.y, p.z - b.center.z);
            b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            return b;
        }

        static GameObject[] list;
        static bool warned;

        public static GameObject[] All
        {
            get
            {
                if (list == null) list = Resources.LoadAll<GameObject>("Buildings");
                if (list.Length == 0 && !warned)
                {
                    warned = true;
                    Debug.LogWarning("RunakRC: no building prefabs in Assets/Resources/Buildings (run RunakRC > Setup Imported Assets). The city will have empty blocks.");
                }
                return list;
            }
        }

        /// <summary>Instantiates a random building scaled to fit the footprint. Returns its height or 0 when none exist.</summary>
        public static float Place(Transform parent, Vector3 center, float w, float d, System.Random rnd, bool collider, float maxHeight)
        {
            GameObject[] all = All;
            if (all.Length == 0) return 0f;
            GameObject inst = Object.Instantiate(all[rnd.Next(all.Length)], parent);
            Strip(inst);
            inst.transform.position = Vector3.zero;
            inst.transform.rotation = Quaternion.Euler(0, rnd.Next(4) * 90f, 0);
            Renderer[] rs = inst.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) { Object.Destroy(inst); return 0f; }
            Bounds b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            float s = Mathf.Min(w / Mathf.Max(0.1f, b.size.x), d / Mathf.Max(0.1f, b.size.z));
            if (maxHeight > 0) s = Mathf.Min(s, maxHeight / Mathf.Max(0.1f, b.size.y));
            inst.transform.localScale *= s;
            b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            inst.transform.position += new Vector3(center.x - b.center.x, -b.min.y, center.z - b.center.z);
            float h = b.size.y;
            if (collider)
            {
                GameObject col = new GameObject("BuildingCollider");
                col.transform.SetParent(parent, false);
                col.transform.position = new Vector3(center.x, h / 2f, center.z);
                BoxCollider bc = col.AddComponent<BoxCollider>();
                bc.size = new Vector3(b.size.x, h, b.size.z);
            }
            return h;
        }
    }
}
