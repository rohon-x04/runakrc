using UnityEngine;

namespace RunakRC
{
    /// <summary>Better built-in stand-in models (used until real models are imported): a sports-car body with glass, lights,
    /// rims and a spoiler, and a human with limbs, hair and clothes. Real models in Resources always win.</summary>
    public static class Models
    {
        static GameObject Part(PrimitiveType t, Transform p, Vector3 pos, Vector3 sc, Material m, string n)
        {
            return Prim.Make(t, p, pos, sc, m, false, n);
        }

        public static void Car(Transform parent, CarSpec s, Color paint, CarVisual vis)
        {
            float L = s.L, W = s.W;
            float h, cabH, cabL, cabBack;
            switch (s.id)
            {
                case "hyper": case "apex": case "roadster": case "nova": case "specter": case "vortex": case "inferno": case "blaze": case "comet": case "titan": case "raptor": case "eclipse": case "phoenix": h = 0.55f; cabH = 0.42f; cabL = 0.38f; cabBack = -0.02f; break;
                case "hatch": case "street": h = 0.72f; cabH = 0.62f; cabL = 0.55f; cabBack = -0.12f; break;
                case "phantom": h = 0.82f; cabH = 0.58f; cabL = 0.5f; cabBack = -0.08f; break;
                default: h = 0.64f; cabH = 0.5f; cabL = 0.46f; cabBack = -0.06f; break;
            }
            Material body = Mats.Lit(paint, 0.75f, 0.35f);
            Material glass = Mats.Lit(new Color(0.06f, 0.1f, 0.15f), 0.95f, 0.6f);
            Material dark = Mats.Lit(new Color(0.05f, 0.05f, 0.06f), 0.3f, 0f);
            Material chrome = Mats.Lit(new Color(0.85f, 0.87f, 0.9f), 0.9f, 0.9f);
            Material head = Mats.Glow(new Color(1f, 0.95f, 0.8f, 1f));
            Material tail = Mats.Glow(new Color(1f, 0.1f, 0.1f, 1f));
            float groundGap = 0.22f;
            // lower body, hood and trunk blocks give a stepped silhouette
            Part(PrimitiveType.Cube, parent, new Vector3(0, groundGap + h * 0.4f, 0), new Vector3(W, h * 0.8f, L), body, "Lower");
            Part(PrimitiveType.Cube, parent, new Vector3(0, groundGap + h * 0.85f, L * 0.28f), new Vector3(W * 0.94f, h * 0.3f, L * 0.4f), body, "Hood");
            Part(PrimitiveType.Cube, parent, new Vector3(0, groundGap + h * 0.85f, -L * 0.34f), new Vector3(W * 0.94f, h * 0.3f, L * 0.28f), body, "Trunk");
            // cabin
            float cz = L * cabBack;
            GameObject cab = Part(PrimitiveType.Cube, parent, new Vector3(0, groundGap + h + cabH * 0.5f - 0.05f, cz), new Vector3(W * 0.82f, cabH, L * cabL), glass, "Cabin");
            Part(PrimitiveType.Cube, parent, new Vector3(0, groundGap + h + cabH - 0.02f, cz), new Vector3(W * 0.8f, 0.08f, L * cabL * 0.85f), body, "Roof");
            // bumpers, splitter, diffuser
            Part(PrimitiveType.Cube, parent, new Vector3(0, groundGap + 0.12f, L / 2f), new Vector3(W * 1.02f, 0.18f, 0.18f), dark, "FrontBumper");
            Part(PrimitiveType.Cube, parent, new Vector3(0, groundGap + 0.12f, -L / 2f), new Vector3(W * 1.02f, 0.2f, 0.18f), dark, "RearBumper");
            // grille, lights
            Part(PrimitiveType.Cube, parent, new Vector3(0, groundGap + h * 0.4f, L / 2f + 0.01f), new Vector3(W * 0.4f, h * 0.22f, 0.04f), dark, "Grille");
            for (int sx = -1; sx <= 1; sx += 2)
            {
                GameObject hl = Part(PrimitiveType.Cube, parent, new Vector3(sx * W * 0.36f, groundGap + h * 0.55f, L / 2f + 0.02f), new Vector3(W * 0.2f, h * 0.18f, 0.05f), head, "Headlight");
                GameObject tl = Part(PrimitiveType.Cube, parent, new Vector3(sx * W * 0.36f, groundGap + h * 0.6f, -L / 2f - 0.02f), new Vector3(W * 0.22f, h * 0.14f, 0.05f), tail, "Taillight");
                hl.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                tl.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                // mirrors
                Part(PrimitiveType.Cube, parent, new Vector3(sx * (W * 0.5f + 0.06f), groundGap + h + 0.12f, cz + L * cabL * 0.35f), new Vector3(0.12f, 0.08f, 0.16f), body, "Mirror");
                // exhausts
                Part(PrimitiveType.Cylinder, parent, new Vector3(sx * W * 0.22f, groundGap + 0.12f, -L / 2f - 0.05f), new Vector3(0.1f, 0.1f, 0.1f), chrome, "Exhaust").transform.rotation = Quaternion.Euler(90, 0, 0);
            }
            // sporty cars get a wing
            if (s.id == "hyper" || s.id == "apex" || s.id == "nova" || s.id == "specter" || s.id == "vortex" || s.id == "inferno" || s.id == "raptor" || s.id == "eclipse" || s.id == "phoenix" || s.id == "blaze" || s.id == "titan" || s.id == "muscle" || s.id == "coupe")
            {
                Part(PrimitiveType.Cube, parent, new Vector3(0, groundGap + h + 0.3f, -L / 2f + 0.25f), new Vector3(W * 0.92f, 0.06f, 0.4f), dark, "Wing");
                for (int sx = -1; sx <= 1; sx += 2)
                    Part(PrimitiveType.Cube, parent, new Vector3(sx * W * 0.35f, groundGap + h + 0.12f, -L / 2f + 0.25f), new Vector3(0.06f, 0.3f, 0.2f), dark, "WingStrut");
            }
            // wheels: tyre + rim, named so the spin code finds them
            float wr = Mathf.Max(0.3f, s.wr);
            int n = 0;
            for (int sz = 1; sz >= -1; sz -= 2)
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    GameObject w = new GameObject("Wheel" + n);
                    w.transform.SetParent(parent, false);
                    w.transform.localPosition = new Vector3(sx * (W / 2f - 0.12f), wr, sz * L * 0.32f);
                    GameObject tyre = Part(PrimitiveType.Cylinder, w.transform, Vector3.zero, new Vector3(wr * 2f, 0.16f, wr * 2f), dark, "Tyre");
                    tyre.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    GameObject rim = Part(PrimitiveType.Cylinder, w.transform, new Vector3(sx * 0.09f, 0, 0), new Vector3(wr * 1.2f, 0.02f, wr * 1.2f), chrome, "Rim");
                    rim.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    Part(PrimitiveType.Cube, w.transform, new Vector3(sx * 0.1f, 0, 0), new Vector3(0.02f, wr * 1.1f, 0.06f), dark, "Spoke");
                    vis.wheelSpin[n % 4] = w.transform;
                    n++;
                }
        }

        /// <summary>Stand-in person with jointed arms, legs, head and torso (animated by PuppetRig). Height about 1.8 m times scale.</summary>
        public static GameObject Human(Transform parent, Color shirt, Color pants, Color skin, Color hair, float scale)
        {
            GameObject m = new GameObject("Placeholder");
            m.transform.SetParent(parent, false);
            Material sh = Mats.Lit(shirt, 0.2f, 0f), pa = Mats.Lit(pants, 0.2f, 0f), sk = Mats.Lit(skin, 0.2f, 0f), ha = Mats.Lit(hair, 0.3f, 0f), shoe = Mats.Lit(new Color(0.08f, 0.08f, 0.08f), 0.2f, 0f);
            float s = scale;
            Transform rig = Joint(m.transform, "Rig", Vector3.zero);
            Transform torso = Joint(rig, "Torso", new Vector3(0, 0.9f * s, 0));
            Part(PrimitiveType.Cube, torso, new Vector3(0, 0.3f * s, 0), new Vector3(0.5f, 0.6f, 0.26f) * s, sh, "Body");
            Transform head = Joint(torso, "Head", new Vector3(0, 0.62f * s, 0));
            Part(PrimitiveType.Cube, head, Vector3.zero, new Vector3(0.12f, 0.1f, 0.12f) * s, sk, "Neck");
            Part(PrimitiveType.Sphere, head, new Vector3(0, 0.2f * s, 0), new Vector3(0.26f, 0.3f, 0.28f) * s, sk, "Head");
            Part(PrimitiveType.Sphere, head, new Vector3(0, 0.28f * s, -0.03f * s), new Vector3(0.29f, 0.24f, 0.3f) * s, ha, "Hair");
            Transform[] arm = new Transform[2], leg = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                int sx = i == 0 ? -1 : 1;
                arm[i] = Joint(torso, i == 0 ? "ArmL" : "ArmR", new Vector3(sx * 0.33f * s, 0.5f * s, 0));
                Part(PrimitiveType.Capsule, arm[i], new Vector3(0, -0.25f * s, 0), new Vector3(0.14f, 0.32f, 0.14f) * s, sh, "Arm");
                Part(PrimitiveType.Sphere, arm[i], new Vector3(0, -0.62f * s, 0), new Vector3(0.12f, 0.12f, 0.12f) * s, sk, "Hand");
                leg[i] = Joint(rig, i == 0 ? "LegL" : "LegR", new Vector3(sx * 0.13f * s, 0.9f * s, 0));
                Part(PrimitiveType.Capsule, leg[i], new Vector3(0, -0.45f * s, 0), new Vector3(0.18f, 0.42f, 0.18f) * s, pa, "Leg");
                Part(PrimitiveType.Cube, leg[i], new Vector3(0, -0.84f * s, 0.05f * s), new Vector3(0.18f, 0.12f, 0.3f) * s, shoe, "Shoe");
            }
            PuppetRig pr = m.AddComponent<PuppetRig>();
            pr.rig = rig; pr.torso = torso; pr.head = head; pr.armL = arm[0]; pr.armR = arm[1]; pr.legL = leg[0]; pr.legR = leg[1];
            return m;
        }

        static Transform Joint(Transform parent, string name, Vector3 pos)
        {
            GameObject j = new GameObject(name);
            j.transform.SetParent(parent, false);
            j.transform.localPosition = pos;
            return j.transform;
        }
    }
}
