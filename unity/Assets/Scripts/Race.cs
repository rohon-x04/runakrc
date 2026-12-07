using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RunakRC
{
    public class LevelDef
    {
        public int index = -1, track, mode, laps = 99, rivals;
        public float aiTop = 46, time;
        public int[] goals = { 1, 2, 3 };
        public string ModeName { get { return mode == 0 ? "RACE" : mode == 1 ? "COINS" : mode == 2 ? "DRIFT" : "TIME"; } }
    }

    public static class Career
    {
        public static readonly LevelDef[] Levels = Build();

        static LevelDef[] Build()
        {
            LevelDef[] r = new LevelDef[15];
            float[] ai = { 46, 52, 58 };
            for (int ci = 0; ci < 3; ci++)
            {
                float m = 1f + ci * 0.3f;
                r[ci * 5 + 0] = new LevelDef { track = ci, mode = 0, laps = 2, rivals = 2, aiTop = ai[ci] };
                r[ci * 5 + 1] = new LevelDef { track = ci, mode = 1, time = 80, goals = new int[] { Mathf.RoundToInt(25 * m), Mathf.RoundToInt(40 * m), Mathf.RoundToInt(55 * m) }, aiTop = ai[ci] };
                r[ci * 5 + 2] = new LevelDef { track = ci, mode = 0, laps = 3, rivals = 3, aiTop = ai[ci] + 3 };
                r[ci * 5 + 3] = new LevelDef { track = ci, mode = 2, time = 60, goals = new int[] { Mathf.RoundToInt(1500 * m), Mathf.RoundToInt(3500 * m), Mathf.RoundToInt(6000 * m) }, aiTop = ai[ci] };
                r[ci * 5 + 4] = new LevelDef { track = ci, mode = 3, laps = 3, goals = new int[] { Mathf.RoundToInt(110 * (1 + ci * 0.04f)), Mathf.RoundToInt(130 * (1 + ci * 0.04f)), Mathf.RoundToInt(148 * (1 + ci * 0.04f)) }, aiTop = ai[ci] };
                for (int k = 0; k < 5; k++) { r[ci * 5 + k].index = ci * 5 + k; r[ci * 5 + k].aiTop += k * 0.6f; }
            }
            return r;
        }
    }

    public class TrackDef
    {
        public string name;
        public Vector2[] ctrl;
        public Color sky, fog, ambient, sun, ground, edgeL, edgeR, wall;
        public float fogDensity, sunInt, bMinH, bMaxH;
        public Vector3 sunEuler;
        public int bCount;
        public bool night;
        public Color[] bldg;
        public Color tree, trunk;

        static Vector2[] P(params float[] v)
        {
            Vector2[] r = new Vector2[v.Length / 2];
            for (int i = 0; i < r.Length; i++) r[i] = new Vector2(v[i * 2], v[i * 2 + 1]);
            return r;
        }

        public static readonly TrackDef[] All =
        {
            new TrackDef {
                name = "Neon City", night = true,
                ctrl = P(0,-250, 180,-240, 320,-120, 290,50, 180,120, 190,230, 60,315, -110,285, -150,150, -270,110, -330,-40, -230,-180),
                sky = new Color(0.03f,0.02f,0.1f), fog = new Color(0.2f,0.07f,0.35f), fogDensity = 0.0032f,
                ambient = new Color(0.38f,0.32f,0.58f), sun = new Color(1f,0.62f,0.38f), sunInt = 1.1f, sunEuler = new Vector3(28,-30,0),
                ground = new Color(0.04f,0.03f,0.08f), edgeL = new Color(1f,0.18f,0.58f), edgeR = new Color(0.18f,0.89f,1f), wall = new Color(0.16f,0.18f,0.27f),
                bCount = 110, bMinH = 20, bMaxH = 90,
                bldg = Pal.H("#2a2a44","#33223f","#1f2d44","#2b2b33"),
                tree = new Color(0.2f,0.1f,0.35f), trunk = new Color(0.1f,0.08f,0.14f) },
            new TrackDef {
                name = "Sakura Run", night = false,
                ctrl = P(0,-270, 200,-270, 350,-150, 350,20, 260,125, 345,235, 270,365, 90,355, 10,240, -120,275, -265,355, -370,245, -345,75, -265,0, -355,-130, -260,-250, -110,-285),
                sky = new Color(0.55f,0.7f,0.95f), fog = new Color(0.91f,0.66f,0.77f), fogDensity = 0.0019f,
                ambient = new Color(0.72f,0.68f,0.74f), sun = new Color(1f,0.95f,0.8f), sunInt = 1.25f, sunEuler = new Vector3(50,-30,0),
                ground = new Color(0.23f,0.36f,0.23f), edgeL = new Color(1f,1f,1f), edgeR = new Color(1f,0.56f,0.75f), wall = new Color(0.72f,0.68f,0.72f),
                bCount = 60, bMinH = 8, bMaxH = 26,
                bldg = Pal.H("#e8d5d0","#d9c3cf","#c9d2d8","#e3d9c4"),
                tree = new Color(1f,0.65f,0.8f), trunk = new Color(0.3f,0.2f,0.15f) },
            new TrackDef {
                name = "Haunted Night", night = true,
                ctrl = P(0,-230, 160,-240, 290,-140, 270,0, 140,50, 180,160, 285,235, 210,340, 40,310, -40,200, -150,270, -285,210, -300,55, -215,-40, -300,-150, -190,-235),
                sky = new Color(0.01f,0f,0.03f), fog = new Color(0.07f,0.1f,0.08f), fogDensity = 0.0055f,
                ambient = new Color(0.32f,0.26f,0.42f), sun = new Color(1f,0.5f,0.2f), sunInt = 0.8f, sunEuler = new Vector3(20,150,0),
                ground = new Color(0.04f,0.06f,0.04f), edgeL = new Color(1f,0.48f,0f), edgeR = new Color(0.49f,1f,0.35f), wall = new Color(0.16f,0.16f,0.16f),
                bCount = 70, bMinH = 14, bMaxH = 48,
                bldg = Pal.H("#1d1a26","#24201c","#161c1a","#241622"),
                tree = new Color(1f,0.5f,0.05f), trunk = new Color(0.12f,0.1f,0.08f) },
        };
    }

    public class RaceMode : Mode
    {
        class Racer
        {
            public ArcadeCar car; public bool ai;
            public int idx, crossings; public float metric;
            public bool finished; public float finishTime, lane, stuck;
        }

        readonly LevelDef L;
        TrackDef T;
        Vector3[] pts, tan;
        int N; float length;
        List<Racer> racers = new List<Racer>();
        Racer me;
        TouchControls touch;
        float t, cd = 3.99f, lapStart, bestLapThis = 0f;
        int lastCount = 4;
        bool running, ended, paused;
        int earned, got;

        Transform[] coinT = new Transform[0]; bool[] coinOn = new bool[0];
        Transform[] nitT = new Transform[0]; bool[] nitOn = new bool[0];
        float spin;

        Text posTxt, lapTxt, timeTxt, speedTxt, infoTxt, banner;
        RectTransform nitFill;
        GameObject pausePanel, resultPanel;
        float bannerT;

        public RaceMode(LevelDef l) { L = l; }

        public override void Begin(Game game)
        {
            base.Begin(game);
            T = TrackDef.All[L.track];
            g.Theme(T.sky, T.fog, T.fogDensity, T.ambient, T.sun, T.sunInt, T.sunEuler);
            BuildTrack();
            BuildScenery();
            BuildPickups();
            SpawnRacers();
            BuildHud();
            g.rig.target = me.car.transform;
            g.rig.Snap();
            Sfx.engine.on = true;
            Time.timeScale = 1f;
        }

        public override void End()
        {
            Time.timeScale = 1f;
            base.End();
        }

        // ------------------------------------------------------------ track
        void BuildTrack()
        {
            Vector2[] c = T.ctrl;
            int M = c.Length, S = 36;
            N = M * S;
            pts = new Vector3[N]; tan = new Vector3[N];
            for (int i = 0; i < M; i++)
            {
                Vector2 p0 = c[(i + M - 1) % M], p1 = c[i], p2 = c[(i + 1) % M], p3 = c[(i + 2) % M];
                for (int s = 0; s < S; s++)
                {
                    float u = s / (float)S, u2 = u * u, u3 = u2 * u;
                    Vector2 q = 0.5f * ((2f * p1) + (-p0 + p2) * u + (2f * p0 - 5f * p1 + 4f * p2 - p3) * u2 + (-p0 + 3f * p1 - 3f * p2 + p3) * u3);
                    pts[i * S + s] = new Vector3(q.x, 0, q.y);
                }
            }
            length = 0;
            for (int i = 0; i < N; i++)
            {
                Vector3 d = pts[(i + 1) % N] - pts[i];
                length += d.magnitude;
                tan[i] = d.normalized;
            }

            float W = 26f;
            Vector3[] verts = new Vector3[N * 2 + 2];
            Vector2[] uvs = new Vector2[N * 2 + 2];
            int[] tris = new int[N * 6];
            float dist = 0;
            for (int i = 0; i <= N; i++)
            {
                int k = i % N;
                Vector3 r = Vector3.Cross(Vector3.up, tan[k]);
                verts[i * 2] = pts[k] - r * W / 2f + Vector3.up * 0.03f;
                verts[i * 2 + 1] = pts[k] + r * W / 2f + Vector3.up * 0.03f;
                uvs[i * 2] = new Vector2(0, dist / 32f);
                uvs[i * 2 + 1] = new Vector2(1, dist / 32f);
                dist += (pts[(k + 1) % N] - pts[k]).magnitude;
            }
            for (int i = 0; i < N; i++)
            {
                int a = i * 2, b = i * 2 + 1, c2 = (i + 1) * 2, d2 = (i + 1) * 2 + 1;
                tris[i * 6 + 0] = a; tris[i * 6 + 1] = c2; tris[i * 6 + 2] = b;
                tris[i * 6 + 3] = b; tris[i * 6 + 4] = c2; tris[i * 6 + 5] = d2;
            }
            Mesh mesh = new Mesh();
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices = verts; mesh.uv = uvs; mesh.triangles = tris;
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            GameObject road = new GameObject("Road");
            road.transform.SetParent(root.transform, false);
            road.AddComponent<MeshFilter>().sharedMesh = mesh;
            road.AddComponent<MeshRenderer>().sharedMaterial = Mats.Textured(Tex.Road(false), Vector2.one, Color.white, 0.25f);

            // ground
            GameObject ground = Prim.Make(PrimitiveType.Cube, root.transform, new Vector3(0, -0.5f, 0), new Vector3(3200, 1f, 3200), Mats.Lit(T.ground, 0.05f, 0f), true, "Ground");
            ground.GetComponent<BoxCollider>().sharedMaterial = Slippery();

            // walls
            Material mL = Mats.Unlit(T.edgeL), mR = Mats.Unlit(T.edgeR);
            Transform walls = Game.Child(root.transform, "Walls");
            for (int i = 0; i < N; i += 3)
            {
                int j = (i + 3) % N;
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 r = Vector3.Cross(Vector3.up, tan[i]);
                    Vector3 a = pts[i] + r * side * (W / 2f + 0.8f);
                    Vector3 b = pts[j] + r * side * (W / 2f + 0.8f);
                    Vector3 mid = (a + b) * 0.5f; mid.y = 0.6f;
                    Vector3 dir = b - a;
                    GameObject w = Prim.Make(PrimitiveType.Cube, walls, mid, new Vector3(1.2f, 1.2f, dir.magnitude + 0.5f), side < 0 ? mL : mR, true, "Wall");
                    w.transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
                    w.GetComponent<BoxCollider>().sharedMaterial = Slippery();
                }
            }

            // start / finish line + arch
            Vector3 sr = Vector3.Cross(Vector3.up, tan[0]);
            GameObject line = Prim.Make(PrimitiveType.Cube, root.transform, pts[0] + Vector3.up * 0.06f, new Vector3(W, 0.02f, 4f), Mats.Textured(Tex.Checker(), new Vector2(8, 1), Color.white, 0.1f), false, "Line");
            line.transform.rotation = Quaternion.LookRotation(tan[0], Vector3.up);
            Material gold = Mats.Unlit(Pal.Gold);
            GameObject beam = Prim.Make(PrimitiveType.Cube, root.transform, pts[0] + Vector3.up * 9f, new Vector3(W + 3f, 1.4f, 1.2f), gold, false, "Arch");
            beam.transform.rotation = Quaternion.LookRotation(tan[0], Vector3.up);
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject pil = Prim.Make(PrimitiveType.Cube, root.transform, pts[0] + sr * side * (W / 2f + 1.6f) + Vector3.up * 4.5f, new Vector3(1.2f, 9f, 1.2f), Mats.Lit(T.wall, 0.3f, 0.2f), false, "Pillar");
                pil.transform.rotation = Quaternion.LookRotation(tan[0], Vector3.up);
            }
        }

        static PhysicMaterial slip;
        static PhysicMaterial Slippery()
        {
            if (slip == null)
            {
                slip = new PhysicMaterial("slip");
                slip.dynamicFriction = 0f; slip.staticFriction = 0f; slip.bounciness = 0f;
                slip.frictionCombine = PhysicMaterialCombine.Minimum;
            }
            return slip;
        }

        float MinDist(Vector3 p)
        {
            float best = 1e9f;
            for (int i = 0; i < N; i += 3)
            {
                float dx = pts[i].x - p.x, dz = pts[i].z - p.z;
                float d = dx * dx + dz * dz;
                if (d < best) best = d;
            }
            return Mathf.Sqrt(best);
        }

        void BuildScenery()
        {
            System.Random rnd = new System.Random(100 + L.track);
            float minX = 1e9f, maxX = -1e9f, minZ = 1e9f, maxZ = -1e9f;
            for (int i = 0; i < N; i++)
            {
                minX = Mathf.Min(minX, pts[i].x); maxX = Mathf.Max(maxX, pts[i].x);
                minZ = Mathf.Min(minZ, pts[i].z); maxZ = Mathf.Max(maxZ, pts[i].z);
            }
            Transform sc = Game.Child(root.transform, "Scenery");
            Texture2D[] texs = new Texture2D[T.bldg.Length];
            for (int i = 0; i < texs.Length; i++) texs[i] = Tex.Windows(10 + i, T.bldg[i] * (T.night ? 1.0f : 1.0f));
            int placed = 0, tries = 0;
            while (placed < T.bCount && tries < T.bCount * 40)
            {
                tries++;
                float x = Mathf.Lerp(minX - 260f, maxX + 260f, (float)rnd.NextDouble());
                float z = Mathf.Lerp(minZ - 260f, maxZ + 260f, (float)rnd.NextDouble());
                if (MinDist(new Vector3(x, 0, z)) < 42f) continue;
                float w = Mathf.Lerp(16f, 32f, (float)rnd.NextDouble()), d = Mathf.Lerp(16f, 32f, (float)rnd.NextDouble());
                float h = Mathf.Lerp(T.bMinH, T.bMaxH, (float)Mathf.Pow((float)rnd.NextDouble(), 1.4f));
                int ti = rnd.Next(texs.Length);
                Material m = Mats.Building(texs[ti], new Vector2(w / 9f, h / 9f), T.night);
                GameObject b = Prim.Make(PrimitiveType.Cube, sc, new Vector3(x, h / 2f, z), new Vector3(w, h, d), m, false, "Building");
                b.transform.rotation = Quaternion.Euler(0, rnd.Next(4) * 15f, 0);
                placed++;
            }
            // roadside trees / pumpkins
            Material trunk = Mats.Lit(T.trunk, 0.1f, 0f), leaf = Mats.Lit(T.tree, 0.2f, 0f);
            for (int i = 0; i < 90; i++)
            {
                int k = rnd.Next(N);
                Vector3 r = Vector3.Cross(Vector3.up, tan[k]);
                float off = (rnd.Next(2) == 0 ? -1f : 1f) * Mathf.Lerp(20f, 34f, (float)rnd.NextDouble());
                Vector3 p = pts[k] + r * off;
                float sz = Mathf.Lerp(0.8f, 1.5f, (float)rnd.NextDouble());
                Prim.Make(PrimitiveType.Cylinder, sc, p + Vector3.up * 2f * sz, new Vector3(0.7f * sz, 2f * sz, 0.7f * sz), trunk, false, "Trunk");
                Prim.Make(PrimitiveType.Sphere, sc, p + Vector3.up * 5f * sz, new Vector3(4.5f * sz, 3.6f * sz, 4.5f * sz), leaf, false, "Crown");
            }
        }

        void BuildPickups()
        {
            Transform pk = Game.Child(root.transform, "Pickups");
            int stepC = L.mode == 1 ? 4 : 9;
            List<Transform> cl = new List<Transform>();
            Material gold = Mats.Unlit(Pal.Gold);
            for (int i = 6; i < N - 6; i += stepC)
            {
                Vector3 r = Vector3.Cross(Vector3.up, tan[i]);
                Vector3 p = pts[i] + r * Mathf.Sin(i * 0.11f) * 7f + Vector3.up * 1.1f;
                GameObject c = Prim.Make(PrimitiveType.Cylinder, pk, p, new Vector3(1.8f, 0.12f, 1.8f), gold, false, "Coin");
                c.transform.rotation = Quaternion.Euler(0, 0, 90);
                cl.Add(c.transform);
            }
            coinT = cl.ToArray(); coinOn = new bool[coinT.Length];
            for (int i = 0; i < coinOn.Length; i++) coinOn[i] = true;
            List<Transform> nl = new List<Transform>();
            Material cy = Mats.Unlit(Pal.Cyan);
            for (int i = 40; i < N; i += 70)
            {
                Vector3 r = Vector3.Cross(Vector3.up, tan[i]);
                GameObject n = Prim.Make(PrimitiveType.Cube, pk, pts[i] - r * 5f * (i % 2 == 0 ? 1 : -1) + Vector3.up * 1.3f, new Vector3(1.4f, 1.4f, 1.4f), cy, false, "Nitro");
                nl.Add(n.transform);
            }
            nitT = nl.ToArray(); nitOn = new bool[nitT.Length];
            for (int i = 0; i < nitOn.Length; i++) nitOn[i] = true;
        }

        void ResetPickups()
        {
            for (int i = 0; i < coinT.Length; i++) { coinOn[i] = true; coinT[i].gameObject.SetActive(true); }
            for (int i = 0; i < nitT.Length; i++) { nitOn[i] = true; nitT[i].gameObject.SetActive(true); }
        }

        // ------------------------------------------------------------ racers
        int Nearest(Vector3 p, int from, bool full)
        {
            int best = from; float bd = 1e18f;
            int a = full ? 0 : -8, b = full ? N - 1 : 36;
            for (int k = a; k <= b; k++)
            {
                int j = full ? k : (from + k + N) % N;
                float dx = pts[j].x - p.x, dz = pts[j].z - p.z;
                float d = dx * dx + dz * dz;
                if (d < bd) { bd = d; best = j; }
            }
            return best;
        }

        void SpawnRacers()
        {
            int total = 1 + L.rivals;
            for (int s = 0; s < total; s++)
            {
                bool isMe = (s == (total > 1 ? 1 : 0));
                int row = s / 2, side = (s % 2 == 0) ? -1 : 1;
                Vector3 r = Vector3.Cross(Vector3.up, tan[0]);
                Vector3 pos = pts[0] - tan[0] * (7f + 8f * row) + r * side * 4f + Vector3.up * 0.05f;
                float yaw = Mathf.Atan2(tan[0].x, tan[0].z) * Mathf.Rad2Deg;
                Racer rc = new Racer();
                if (isMe)
                {
                    rc.car = ArcadeCar.Spawn(Save.sel, Pal.Paints[Save.paint[Save.sel] % Pal.Paints.Length], pos, yaw, Cars.Stats(Save.sel));
                }
                else
                {
                    int ci = (s * 3 + L.index + 2 + 8) % 8;
                    CarStats st = new CarStats { top = L.aiTop, accel = 34f + (L.aiTop - 46f) * 0.3f, driftGrip = 2.6f, nitroPow = 1f };
                    rc.car = ArcadeCar.Spawn(ci, Pal.Paints[(s * 4 + 3) % Pal.Paints.Length], pos, yaw, st);
                    rc.ai = true;
                    rc.lane = ((s % 3) - 1) * 5f;
                }
                rc.car.transform.SetParent(root.transform, true);
                rc.car.controllable = false;
                rc.idx = Nearest(pos, 0, true);
                racers.Add(rc);
                if (isMe)
                {
                    me = rc;
                    rc.car.onHit = v => { Sfx.Crash(v / 40f); };
                }
            }
        }

        // ------------------------------------------------------------ HUD
        void BuildHud()
        {
            Transform u = g.ui.transform;
            touch = new TouchControls(u);
            Color w = Color.white;
            posTxt = UI.Label(u, "", 70, TextAnchor.UpperLeft, UI.V(0.02f, 0.80f), UI.V(0.25f, 0.99f), Pal.Gold);
            lapTxt = UI.Label(u, "", 36, TextAnchor.UpperLeft, UI.V(0.02f, 0.72f), UI.V(0.25f, 0.82f), w);
            timeTxt = UI.Label(u, "", 44, TextAnchor.UpperCenter, UI.V(0.35f, 0.88f), UI.V(0.65f, 0.99f), w);
            infoTxt = UI.Label(u, "", 36, TextAnchor.UpperCenter, UI.V(0.30f, 0.80f), UI.V(0.70f, 0.89f), Pal.Cyan);
            speedTxt = UI.Label(u, "", 72, TextAnchor.UpperRight, UI.V(0.70f, 0.80f), UI.V(0.90f, 0.99f), w);
            UI.Label(u, "KM/H", 26, TextAnchor.UpperRight, UI.V(0.70f, 0.75f), UI.V(0.90f, 0.81f), new Color(1, 1, 1, 0.7f));
            UI.Panel(u, UI.V(0.70f, 0.70f), UI.V(0.90f, 0.74f), new Color(0, 0, 0, 0.5f), "NitroBack");
            Image fill = UI.Panel(u, UI.V(0.70f, 0.70f), UI.V(0.90f, 0.74f), new Color(1f, 0.6f, 0.1f, 0.95f), "NitroFill");
            nitFill = fill.rectTransform;
            banner = UI.Label(u, "", 160, TextAnchor.MiddleCenter, UI.V(0.2f, 0.4f), UI.V(0.8f, 0.8f), Pal.Gold);
            UI.Btn(u, "II", UI.V(0.92f, 0.90f), UI.V(0.99f, 0.99f), new Color(0, 0, 0, 0.5f), TogglePause, 40);
            pausePanel = UI.Panel(u, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.7f), "Pause").gameObject;
            UI.Label(pausePanel.transform, "PAUSED", 100, TextAnchor.MiddleCenter, UI.V(0.2f, 0.7f), UI.V(0.8f, 0.9f), Color.white);
            UI.Btn(pausePanel.transform, "RESUME", UI.V(0.35f, 0.50f), UI.V(0.65f, 0.64f), new Color(0.2f, 0.7f, 0.4f), TogglePause, 50);
            UI.Btn(pausePanel.transform, "RESTART", UI.V(0.35f, 0.34f), UI.V(0.65f, 0.48f), new Color(0.2f, 0.5f, 0.85f), () => { Time.timeScale = 1f; g.Go(new RaceMode(L)); }, 50);
            UI.Btn(pausePanel.transform, "QUIT", UI.V(0.35f, 0.18f), UI.V(0.65f, 0.32f), new Color(0.85f, 0.25f, 0.35f), () => { Time.timeScale = 1f; g.Go(new MenuMode()); }, 50);
            pausePanel.SetActive(false);
        }

        void TogglePause()
        {
            if (ended) return;
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
            pausePanel.SetActive(paused);
            Sfx.engine.on = !paused;
        }

        void Say(string s, float dur) { banner.text = s; bannerT = dur; }

        // ------------------------------------------------------------ loop
        public override void Tick(float dt)
        {
            if (paused) return;
            spin += dt * 220f;
            for (int i = 0; i < coinT.Length; i++)
                if (coinOn[i]) coinT[i].rotation = Quaternion.Euler(0, spin, 90);
            for (int i = 0; i < nitT.Length; i++)
                if (nitOn[i]) nitT[i].rotation = Quaternion.Euler(spin * 0.5f, spin, 0);
            if (bannerT > 0) { bannerT -= dt; if (bannerT <= 0) banner.text = ""; }

            if (!running && !ended)
            {
                cd -= dt;
                int n = Mathf.CeilToInt(cd);
                if (cd > 0)
                {
                    if (n != lastCount) { lastCount = n; Say(n.ToString(), 1f); Sfx.BeepLow(); }
                }
                else
                {
                    running = true; t = 0; lapStart = 0;
                    Say("GO!", 1f); Sfx.BeepHigh();
                    foreach (Racer r in racers) r.car.controllable = true;
                }
            }
            if (running) t += dt;

            // input
            me.car.input = running && !me.finished ? touch.Read() : default(CarInput);
            foreach (Racer r in racers)
            {
                if (r.ai && running) DriveAI(r, dt);
                UpdateProgress(r);
            }
            RankAndHud();
            Pickups();
            UpdateEngine();
            g.rig.extraFov = me.car.nitroOn ? 14f : Mathf.Clamp01(me.car.Kmh / 260f) * 6f;

            // stuck reset for the player
            if (running && !me.finished)
            {
                if (Mathf.Abs(me.car.fwdSpeed) < 1.5f && me.car.input.throttle > 0.5f) me.stuck += dt; else me.stuck = 0;
                if (me.stuck > 2.5f) { Respawn(me); me.stuck = 0; }
            }

            // mode end conditions
            if (running && !ended)
            {
                if ((L.mode == 1 || L.mode == 2) && t >= L.time) Finish();
                else if ((L.mode == 0 || L.mode == 3) && me.finished) Finish();
            }
        }

        void Respawn(Racer r)
        {
            Vector3 p = pts[r.idx] + Vector3.up * 0.1f;
            r.car.Teleport(p, Mathf.Atan2(tan[r.idx].x, tan[r.idx].z) * Mathf.Rad2Deg);
        }

        void DriveAI(Racer r, float dt)
        {
            ArcadeCar c = r.car;
            float vf = c.fwdSpeed;
            float spacing = length / N;
            int look = Mathf.Clamp(Mathf.RoundToInt((11f + Mathf.Abs(vf) * 0.55f) / spacing), 3, 40);
            int ti = (r.idx + look) % N;
            Vector3 right = Vector3.Cross(Vector3.up, tan[ti]);
            Vector3 target = pts[ti] + right * r.lane;
            Vector3 loc = c.transform.InverseTransformPoint(target);
            float ang = Mathf.Atan2(loc.x, loc.z) * Mathf.Rad2Deg;
            float steer = Mathf.Clamp(ang / 22f, -1f, 1f);
            int far = (r.idx + Mathf.RoundToInt((28f + Mathf.Abs(vf) * 0.9f) / spacing)) % N;
            float curve = Vector3.Angle(tan[r.idx], tan[far]);
            // rubber band against the player
            float gap = (me.metric - r.metric) / 150f;
            c.topBonus = 1f + Mathf.Clamp(gap, -0.1f, 0.08f);
            float tgt = c.st.top * c.topBonus * Mathf.Lerp(1f, 0.55f, Mathf.Clamp01(curve / 70f));
            CarInput inp = new CarInput();
            inp.steer = steer;
            inp.throttle = vf < tgt ? 1f : 0f;
            inp.brake = vf > tgt + 4f ? Mathf.Clamp01((vf - tgt) / 15f) : 0f;
            inp.drift = curve > 38f && vf > 24f && Mathf.Abs(steer) > 0.5f;
            inp.nitro = curve < 10f && c.nitro > 0.6f && vf > 20f;
            c.input = inp;
            if (r.finished) { c.controllable = false; }
            if (Mathf.Abs(vf) < 1.5f) r.stuck += dt; else r.stuck = 0;
            if (r.stuck > 2f) { Respawn(r); r.stuck = 0; }
        }

        void UpdateProgress(Racer r)
        {
            int old = r.idx;
            r.idx = Nearest(r.car.transform.position, r.idx, false);
            if (old > N * 3 / 4 && r.idx < N / 4)
            {
                r.crossings++;
                if (r == me) OnLapCross();
                if (running && !r.finished && (L.mode == 0 || L.mode == 3) && r.crossings >= L.laps + 1)
                {
                    r.finished = true; r.finishTime = t;
                    if (r == me) { r.car.controllable = false; }
                }
            }
            else if (old < N / 4 && r.idx > N * 3 / 4) r.crossings--;
            r.metric = r.finished ? 1e7f - r.finishTime : r.crossings * N + r.idx;
        }

        void OnLapCross()
        {
            if (!running) return;
            if (me.crossings >= 2)
            {
                float lt = t - lapStart;
                if (bestLapThis <= 0 || lt < bestLapThis) bestLapThis = lt;
                if (Save.bestLap[L.track] <= 0 || lt < Save.bestLap[L.track]) { Save.bestLap[L.track] = lt; Say("NEW BEST LAP", 2f); }
                else Say(Game.Time2(lt), 1.5f);
            }
            lapStart = t;
            if (L.mode == 1) ResetPickups();
            else if (me.crossings >= 2) ResetPickups();
        }

        void RankAndHud()
        {
            int rank = 1;
            foreach (Racer r in racers) if (r != me && r.metric > me.metric) rank++;
            ArcadeCar c = me.car;
            posTxt.text = L.mode == 0 ? rank + "/" + racers.Count : "";
            if (L.mode == 0 || L.mode == 3) lapTxt.text = "LAP " + Mathf.Clamp(me.crossings, 1, L.laps) + "/" + L.laps;
            else lapTxt.text = "";
            if (L.mode == 1 || L.mode == 2) timeTxt.text = Mathf.Max(0, Mathf.CeilToInt(L.time - t)) + "s";
            else timeTxt.text = running ? Game.Time2(t) : "0:00.00";
            infoTxt.text = L.mode == 1 ? "COINS " + got + " / goal " + L.goals[0] + "-" + L.goals[2] :
                           L.mode == 2 ? "DRIFT " + Mathf.RoundToInt(c.driftScore) + " / goal " + L.goals[0] + "-" + L.goals[2] :
                           "COINS +" + earned;
            speedTxt.text = Mathf.RoundToInt(c.Kmh).ToString();
            nitFill.anchorMax = new Vector2(0.70f + 0.20f * Mathf.Clamp01(c.nitro), 0.74f);
        }

        void Pickups()
        {
            Vector3 p = me.car.transform.position;
            for (int i = 0; i < coinT.Length; i++)
            {
                if (!coinOn[i]) continue;
                Vector3 d = coinT[i].position - p; d.y = 0;
                if (d.sqrMagnitude < 12f)
                {
                    coinOn[i] = false; coinT[i].gameObject.SetActive(false);
                    got++; earned += 10; Sfx.Coin();
                }
            }
            for (int i = 0; i < nitT.Length; i++)
            {
                if (!nitOn[i]) continue;
                Vector3 d = nitT[i].position - p; d.y = 0;
                if (d.sqrMagnitude < 16f)
                {
                    nitOn[i] = false; nitT[i].gameObject.SetActive(false);
                    me.car.nitro = Mathf.Min(1f, me.car.nitro + 0.5f); Sfx.Nitro();
                }
            }
        }

        void UpdateEngine()
        {
            ArcadeCar c = me.car;
            Sfx.engine.rpm = Mathf.Clamp01(Mathf.Abs(c.fwdSpeed) / Mathf.Max(1f, c.st.top));
            Sfx.engine.load = c.input.throttle;
            Sfx.engine.boost = c.nitroOn;
        }

        // ------------------------------------------------------------ finish
        void Finish()
        {
            ended = true; running = false;
            me.car.controllable = false;
            int stars = 0, place = 1, prize = 0;
            float m = 1f + L.track * 0.4f;
            if (L.mode == 0)
            {
                foreach (Racer r in racers) if (r != me && r.finished && r.finishTime < me.finishTime) place++;
                stars = place == 1 ? 3 : place == 2 ? 2 : place == 3 ? 1 : 0;
                prize = Mathf.RoundToInt((place == 1 ? 500 : place == 2 ? 300 : place == 3 ? 200 : 80) * m);
            }
            else if (L.mode == 1)
            {
                stars = got >= L.goals[2] ? 3 : got >= L.goals[1] ? 2 : got >= L.goals[0] ? 1 : 0;
                prize = got * 5;
            }
            else if (L.mode == 2)
            {
                float sc = me.car.driftScore;
                stars = sc >= L.goals[2] ? 3 : sc >= L.goals[1] ? 2 : sc >= L.goals[0] ? 1 : 0;
                prize = Mathf.RoundToInt(sc / 20f);
            }
            else
            {
                float kmh = (length * L.laps / Mathf.Max(1f, me.finishTime)) * 3.6f * 1.15f;
                stars = kmh >= L.goals[2] ? 3 : kmh >= L.goals[1] ? 2 : kmh >= L.goals[0] ? 1 : 0;
                prize = Mathf.RoundToInt(200 * m);
            }
            prize += earned;
            Save.coins += prize;
            Save.races++;
            if (stars > 0 && (L.mode != 0 || place == 1)) Save.wins++;
            int gem = 0;
            if (L.index >= 0)
            {
                if (stars == 3 && Save.stars[L.index] < 3) { Save.gems += 1; gem = 1; }
                if (stars > Save.stars[L.index]) Save.stars[L.index] = stars;
            }
            Save.Commit();
            if (stars > 0) Sfx.Win();
            ShowResult(stars, place, prize, gem);
        }

        void ShowResult(int stars, int place, int prize, int gem)
        {
            Transform u = g.ui.transform;
            resultPanel = UI.Panel(u, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.75f), "Result").gameObject;
            Transform p = resultPanel.transform;
            string head = L.mode == 0 ? (place == 1 ? "YOU WIN!" : "FINISHED " + place + "/" + racers.Count) : (stars > 0 ? "COMPLETE!" : "TRY AGAIN");
            UI.Label(p, head, 110, TextAnchor.MiddleCenter, UI.V(0.1f, 0.72f), UI.V(0.9f, 0.92f), Pal.Gold);
            UI.Label(p, "STARS  " + new string('*', stars) + new string('-', 3 - stars), 70, TextAnchor.MiddleCenter, UI.V(0.1f, 0.58f), UI.V(0.9f, 0.72f), Color.white);
            UI.Label(p, "+" + prize + " COINS" + (gem > 0 ? "   +1 GEM" : ""), 50, TextAnchor.MiddleCenter, UI.V(0.1f, 0.46f), UI.V(0.9f, 0.58f), Pal.Cyan);
            UI.Btn(p, "RETRY", UI.V(0.12f, 0.2f), UI.V(0.36f, 0.36f), new Color(0.2f, 0.5f, 0.85f), () => g.Go(new RaceMode(L)), 50);
            if (L.index >= 0 && L.index < 14 && stars > 0)
                UI.Btn(p, "NEXT", UI.V(0.38f, 0.2f), UI.V(0.62f, 0.36f), new Color(0.2f, 0.7f, 0.4f), () => g.Go(new RaceMode(Career.Levels[L.index + 1])), 50);
            UI.Btn(p, "MENU", UI.V(0.64f, 0.2f), UI.V(0.88f, 0.36f), new Color(0.85f, 0.25f, 0.35f), () => g.Go(new MenuMode()), 50);
        }
    }
}
