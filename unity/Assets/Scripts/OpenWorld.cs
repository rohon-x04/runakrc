using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RunakRC
{
    public class OpenWorldMode : Mode
    {
        const float P = 110f, RW = 22f;
        const int H = 3;

        class Traffic { public Transform t; public Vector3 heading; public float speed, target, wait, ignore; public int lastKey = -1; }
        class Ped
        {
            public Transform t; public Vector3 c; public float h, s, dir = 1f, down; public float baseY;
            public GameObject body, npc; public AnimPlayer ap;
            public AnimationClip cWalk, cRun, cIdle;
        }
        class Wave { public Transform t; public Vector3 dir; public float life; }
        Terrain terrain;
        List<Animal> animals = new List<Animal>();
        List<Wave> waves = new List<Wave>();
        GameObject[] npcPrefabs;
        GameObject[] trafficPrefabs;
        AnimationClip[] allClips;
        RectTransform powerFill;
        bool atkReq, dashReq, waveReq;

        System.Random rnd = new System.Random(7);
        ArcadeCar me;
        Hero hero;
        bool onFoot;
        JoystickPad stick; LookPad look;
        GameObject carPanel, footPanel, emotePanel;
        Text actLbl;
        int emotePage;
        bool runToggle, jumpReq;
        float footYaw;
        TouchControls touch;
        List<Traffic> cars = new List<Traffic>();
        List<Ped> peds = new List<Ped>();
        Transform[] coinT; float[] coinWait;
        float spin, bannerT, stuck;
        int earned;

        // missions
        int mState;                 // 1 = go to pickup, 2 = go to drop-off
        Vector3 mA, mB, mTarget;
        float mTime; int mReward; bool rush; float mPause;
        GameObject beacon;

        Text speedTxt, missionTxt, timeTxt, coinTxt, banner, distTxt;
        RectTransform arrow;
        RectTransform nitFill;

        public override void Begin(Game game)
        {
            base.Begin(game);
            g.Theme(new Color(0.5f, 0.78f, 0.9f), new Color(0.62f, 0.8f, 0.72f), 0.0024f, new Color(0.62f, 0.66f, 0.75f), new Color(1f, 0.95f, 0.85f), 1.25f, new Vector3(50, -30, 0));
            BuildCity();
            SpawnPlayer();
            SpawnHero();
            trafficPrefabs = Resources.LoadAll<GameObject>("Traffic");
            SpawnTraffic(22);
            LoadNpcAssets();
            SpawnPeds(60);
            SpawnAnimals(36);
            SpawnCoins(110);
            BuildHud();
            NewMission();
            g.rig.target = me.transform;
            g.rig.Snap();
            Sfx.engine.on = true;
            Time.timeScale = 1f;
        }

        public override void End()
        {
            Save.Commit();
            Time.timeScale = 1f;
            base.End();
        }

        // ---------------------------------------------------------------- city
        void BuildCity()
        {
            Transform city = Game.Child(root.transform, "City");
            float ext = H * P + RW / 2f;
            PhysicMaterial pm = new PhysicMaterial("g"); pm.dynamicFriction = 0f; pm.staticFriction = 0f; pm.frictionCombine = PhysicMaterialCombine.Minimum;
            terrain = Jungle.Build(city, ext + 10f, rnd, pm);

            float len = 2 * H * P + RW;
            Material roadM = Mats.Textured(Tex.Road(true), new Vector2(1, len / 32f), Color.white, 0.25f);
            for (int i = -H; i <= H; i++)
            {
                GameObject v = Prim.Make(PrimitiveType.Cube, city, new Vector3(i * P, 0.025f, 0), new Vector3(RW, 0.05f, len), roadM, false, "RoadZ");
                GameObject h = Prim.Make(PrimitiveType.Cube, city, new Vector3(0, 0.025f, i * P), new Vector3(RW, 0.05f, len), roadM, false, "RoadX");
                h.transform.rotation = Quaternion.Euler(0, 90, 0);
            }
            Material pad = Mats.Lit(new Color(0.17f, 0.17f, 0.19f), 0.25f, 0f);
            for (int i = -H; i <= H; i++)
                for (int j = -H; j <= H; j++)
                    Prim.Make(PrimitiveType.Cube, city, new Vector3(i * P, 0.03f, j * P), new Vector3(RW, 0.06f, RW), pad, false, "Pad");

            Material pave = Mats.Lit(new Color(0.62f, 0.62f, 0.6f), 0.1f, 0f);
            Material park = Mats.Lit(new Color(0.22f, 0.5f, 0.22f), 0.05f, 0f);
            Material trunk = Mats.Lit(new Color(0.3f, 0.2f, 0.12f), 0.1f, 0f);
            Material leaf = Mats.Lit(new Color(0.15f, 0.45f, 0.18f), 0.2f, 0f);
            Texture2D[] wt = null;

            float bs = P - RW;
            for (int bx = -H; bx < H; bx++)
            {
                for (int bz = -H; bz < H; bz++)
                {
                    Vector3 c = new Vector3((bx + 0.5f) * P, 0, (bz + 0.5f) * P);
                    bool isPark = rnd.NextDouble() < 0.12;
                    Prim.Make(PrimitiveType.Cube, city, c + Vector3.up * 0.04f, new Vector3(bs, 0.08f, bs), isPark ? park : pave, false, "Block");
                    float dc = Mathf.Clamp01(1f - c.magnitude / (H * P));
                    if (isPark)
                    {
                        for (int k = 0; k < 9; k++)
                        {
                            Vector3 p = c + new Vector3((float)(rnd.NextDouble() - 0.5) * 60f, 0, (float)(rnd.NextDouble() - 0.5) * 60f);
                            Prim.Make(PrimitiveType.Cylinder, city, p + Vector3.up * 2f, new Vector3(0.8f, 2f, 0.8f), trunk, false, "Trunk");
                            Prim.Make(PrimitiveType.Sphere, city, p + Vector3.up * 5.5f, new Vector3(5f, 4f, 5f), leaf, false, "Crown");
                        }
                        continue;
                    }
                    if (rnd.NextDouble() < 0.3)
                    {
                        AddBuilding(city, c, 68f, 68f, dc, wt);
                    }
                    else
                    {
                        for (int qx = -1; qx <= 1; qx += 2)
                            for (int qz = -1; qz <= 1; qz += 2)
                                AddBuilding(city, c + new Vector3(qx * 17.5f, 0, qz * 17.5f), 30f, 30f, dc, wt);
                    }
                }
            }
            // invisible boundary
            float wallOff = Jungle.Half - 20f;
            Vector3[] pos = { new Vector3(wallOff, 5, 0), new Vector3(-wallOff, 5, 0), new Vector3(0, 5, wallOff), new Vector3(0, 5, -wallOff) };
            Vector3[] sz = { new Vector3(4, 10, wallOff * 2), new Vector3(4, 10, wallOff * 2), new Vector3(wallOff * 2, 10, 4), new Vector3(wallOff * 2, 10, 4) };
            for (int i = 0; i < 4; i++)
            {
                GameObject w = new GameObject("Boundary");
                w.transform.SetParent(city, false);
                w.transform.localPosition = pos[i];
                BoxCollider bc = w.AddComponent<BoxCollider>();
                bc.size = sz[i];
                bc.sharedMaterial = pm;
            }
        }

        void AddBuilding(Transform parent, Vector3 c, float w, float d, float centrality, Texture2D[] wt)
        {
            float maxH = Mathf.Lerp(25f, 40f, (float)rnd.NextDouble()) + centrality * 60f;
            Buildings.Place(parent, c, w, d, rnd, true, maxH);
        }

        Vector3 Node(int i, int j) { return new Vector3(i * P, 0, j * P); }

        // ---------------------------------------------------------------- spawns
        void SpawnPlayer()
        {
            me = ArcadeCar.Spawn(Save.sel, Pal.Paints[Save.paint[Save.sel] % Pal.Paints.Length], new Vector3(0, 0.08f, -40f), 0f, Cars.Stats(Save.sel));
            me.transform.SetParent(root.transform, true);
            me.onHit = v => Sfx.Crash(v / 40f);
        }

        void SpawnTraffic(int n)
        {
            for (int k = 0; k < n; k++)
            {
                bool alongZ = rnd.Next(2) == 0;
                int line = rnd.Next(-H, H + 1);
                int sgn = rnd.Next(2) == 0 ? 1 : -1;
                float along = Mathf.Lerp(-H * P, H * P, (float)rnd.NextDouble());
                Vector3 hd = alongZ ? new Vector3(0, 0, sgn) : new Vector3(sgn, 0, 0);
                Vector3 right = Vector3.Cross(Vector3.up, hd);
                Vector3 pos = alongZ ? new Vector3(line * P, 0.08f, along) : new Vector3(along, 0.08f, line * P);
                pos += right * 5f;
                if ((pos - me.transform.position).magnitude < 50f) { k--; continue; }
                GameObject go;
                Vector3 csize;
                if (trafficPrefabs.Length > 0)
                {
                    GameObject pf = trafficPrefabs[rnd.Next(trafficPrefabs.Length)];
                    go = new GameObject("Traffic_" + pf.name);
                    go.transform.SetParent(root.transform, false);
                    go.transform.position = pos;
                    go.transform.rotation = Quaternion.LookRotation(hd);
                    GameObject inst = Object.Instantiate(pf, go.transform);
                    Buildings.Strip(inst);
                    inst.transform.localRotation = Quaternion.identity;
                    string nm = pf.name.ToLowerInvariant();
                    float len = nm.Contains("onibus") ? 10f : nm.Contains("caminhao") ? 8f : 4.4f;
                    Bounds bb = Buildings.FitLength(inst, len);
                    csize = new Vector3(bb.size.x, Mathf.Max(1.2f, bb.size.y), bb.size.z);
                }
                else
                {
                    int ci = rnd.Next(8);
                    CarVisual v;
                    go = CarBuilder.Build(Cars.All[ci], Pal.Paints[rnd.Next(Pal.Paints.Length)], out v);
                    go.transform.SetParent(root.transform, false);
                    go.transform.position = pos;
                    go.transform.rotation = Quaternion.LookRotation(hd);
                    csize = new Vector3(Cars.All[ci].W * 0.96f, 1.1f, Cars.All[ci].L * 0.98f);
                }
                Rigidbody rb = go.AddComponent<Rigidbody>();
                rb.isKinematic = true;
                BoxCollider bc = go.AddComponent<BoxCollider>();
                bc.center = new Vector3(0, csize.y / 2f, 0);
                bc.size = csize;
                Traffic t = new Traffic { t = go.transform, heading = hd, target = Mathf.Lerp(9f, 15f, (float)rnd.NextDouble()) };
                t.speed = t.target;
                cars.Add(t);
            }
        }

        void LoadNpcAssets()
        {
            List<GameObject> npcs = new List<GameObject>();
            foreach (GameObject c in Resources.LoadAll<GameObject>("Characters")) if (c.name.StartsWith("npc")) npcs.Add(c);
            npcPrefabs = npcs.ToArray();
            List<AnimationClip> good = new List<AnimationClip>();
            foreach (AnimationClip c in Resources.LoadAll<AnimationClip>("Animations")) if (c != null && !c.name.StartsWith("__preview")) good.Add(c);
            allClips = good.ToArray();
        }

        void SpawnPeds(int n)
        {
            Material head = Mats.Lit(new Color(0.9f, 0.72f, 0.58f), 0.2f, 0f);
            for (int k = 0; k < n; k++)
            {
                Ped p = new Ped();
                int bx = rnd.Next(-H, H), bz = rnd.Next(-H, H);
                p.c = new Vector3((bx + 0.5f) * P, 0, (bz + 0.5f) * P);
                p.h = (P - RW) / 2f - 2f;
                p.s = (float)rnd.NextDouble() * 8f * p.h;
                p.dir = rnd.Next(2) == 0 ? 1f : -1f;
                GameObject go = new GameObject("Ped");
                go.transform.SetParent(root.transform, false);
                Color shirt = Color.HSVToRGB((float)rnd.NextDouble(), 0.6f, 0.8f);
                GameObject body = new GameObject("Placeholder");
                body.transform.SetParent(go.transform, false);
                Prim.Make(PrimitiveType.Capsule, body.transform, new Vector3(0, 0.7f, 0), new Vector3(0.5f, 0.7f, 0.5f), Mats.Lit(shirt, 0.1f, 0f), false, "Body");
                Prim.Make(PrimitiveType.Sphere, body.transform, new Vector3(0, 1.55f, 0), new Vector3(0.36f, 0.36f, 0.36f), head, false, "Head");
                p.body = body;
                p.t = go.transform;
                p.baseY = 0.08f;
                go.transform.position = Ring(p, p.s);
                peds.Add(p);
            }
        }

        void SpawnAnimals(int n)
        {
            GameObject[] prefabs = Resources.LoadAll<GameObject>("Animals");
            float lo = H * P + RW / 2f + 50f, hi = Jungle.Half - 70f;
            for (int k = 0; k < n; k++)
            {
                float x = Mathf.Lerp(lo, hi, (float)rnd.NextDouble()) * (rnd.Next(2) == 0 ? -1f : 1f);
                float z = Mathf.Lerp(-hi, hi, (float)rnd.NextDouble());
                if (rnd.Next(2) == 0) { float tmp = x; x = z; z = tmp; }
                Vector3 pos = new Vector3(x, 0, z);
                pos.y = terrain != null ? terrain.SampleHeight(pos) : 0f;
                animals.Add(Animal.Make(root.transform, pos, rnd, prefabs, terrain));
            }
        }

        void SpawnNpcModel(Ped p)
        {
            GameObject inst = Object.Instantiate(npcPrefabs[rnd.Next(npcPrefabs.Length)], p.t);
            Buildings.Strip(inst);
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;
            Buildings.FitHeight(inst, 1.72f);
            Animator an = inst.GetComponentInChildren<Animator>();
            if (an == null) an = inst.AddComponent<Animator>();
            an.applyRootMotion = false;
            p.ap = inst.AddComponent<AnimPlayer>();
            p.ap.Init(an, allClips);
            p.cWalk = p.ap.Find("walk"); p.cRun = p.ap.Find("run", "jog", "sprint"); p.cIdle = p.ap.Find("idle", "stand");
            p.npc = inst;
            p.body.SetActive(false);
        }

        void KnockPed(Ped p)
        {
            if (p.down > 0) return;
            p.down = 3f;
            p.t.rotation = Quaternion.Euler(80f, p.t.eulerAngles.y, 0);
            p.t.position = Ring(p, p.s) + Vector3.up * 0.35f;
            Sfx.Crash(0.3f);
        }

        void OnSlash(Vector3 origin, Vector3 fwd)
        {
            int hits = 0;
            foreach (Ped p in peds)
            {
                Vector3 d = p.t.position - origin; d.y = 0;
                if (p.down <= 0 && d.magnitude < 3.2f && Vector3.Dot(d.normalized, fwd) > 0.1f) { KnockPed(p); hits++; }
            }
            foreach (Animal a in animals)
            {
                Vector3 d = a.t.position - origin; d.y = 0;
                if (a.down <= 0 && d.magnitude < 3.2f && Vector3.Dot(d.normalized, fwd) > 0.1f) { a.Knock(); hits++; }
            }
            if (hits > 0) hero.AddEnergy(0.08f * hits);
            Sfx.Nitro();
        }

        void OnWave(Vector3 origin, Vector3 fwd)
        {
            GameObject w = Prim.Make(PrimitiveType.Cube, root.transform, origin + fwd * 1.5f, new Vector3(5f, 0.08f, 0.5f), Mats.Glow(new Color(0.3f, 0.9f, 1f, 0.7f)), false, "Wave");
            w.transform.rotation = Quaternion.LookRotation(fwd);
            w.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            waves.Add(new Wave { t = w.transform, dir = fwd, life = 1.1f });
            Sfx.Nitro();
        }

        void UpdateWaves(float dt)
        {
            for (int i = waves.Count - 1; i >= 0; i--)
            {
                Wave w = waves[i];
                w.life -= dt;
                w.t.position += w.dir * 34f * dt;
                foreach (Ped p in peds)
                {
                    Vector3 d = p.t.position - w.t.position; d.y = 0;
                    if (p.down <= 0 && d.magnitude < 4f) KnockPed(p);
                }
                foreach (Animal a in animals)
                {
                    Vector3 d = a.t.position - w.t.position; d.y = 0;
                    if (a.down <= 0 && d.magnitude < 4f) a.Knock();
                }
                if (w.life <= 0) { Object.Destroy(w.t.gameObject); waves.RemoveAt(i); }
            }
        }

        Vector3 Ring(Ped p, float s)
        {
            float perim = 8f * p.h;
            s = Mathf.Repeat(s, perim);
            int side = Mathf.Min(3, (int)(s / (2f * p.h)));
            float u = s - side * 2f * p.h - p.h;
            Vector3 o;
            switch (side)
            {
                case 0: o = new Vector3(u, 0, -p.h); break;
                case 1: o = new Vector3(p.h, 0, u); break;
                case 2: o = new Vector3(-u, 0, p.h); break;
                default: o = new Vector3(-p.h, 0, -u); break;
            }
            return p.c + o;
        }

        void SpawnCoins(int n)
        {
            Material gold = Mats.Unlit(Pal.Gold);
            coinT = new Transform[n]; coinWait = new float[n];
            for (int k = 0; k < n; k++)
            {
                bool alongZ = rnd.Next(2) == 0;
                int line = rnd.Next(-H, H + 1);
                float along = Mathf.Lerp(-H * P, H * P, (float)rnd.NextDouble());
                float off = ((float)rnd.NextDouble() - 0.5f) * 14f;
                Vector3 pos = alongZ ? new Vector3(line * P + off, 1.1f, along) : new Vector3(along, 1.1f, line * P + off);
                GameObject c = Prim.Make(PrimitiveType.Cylinder, root.transform, pos, new Vector3(1.8f, 0.12f, 1.8f), gold, false, "Coin");
                c.transform.rotation = Quaternion.Euler(0, 0, 90);
                coinT[k] = c.transform;
            }
        }

        // ---------------------------------------------------------------- HUD
        void BuildHud()
        {
            Transform u = g.ui.transform;
            carPanel = UI.Rect(u, "carPanel", Vector2.zero, Vector2.one).gameObject;
            touch = new TouchControls(carPanel.transform);
            footPanel = UI.Rect(u, "footPanel", Vector2.zero, Vector2.one).gameObject;
            BuildFootUI(footPanel.transform);
            speedTxt = UI.Label(u, "", 72, TextAnchor.UpperRight, UI.V(0.70f, 0.80f), UI.V(0.90f, 0.99f), Color.white);
            UI.Label(u, "KM/H", 26, TextAnchor.UpperRight, UI.V(0.70f, 0.75f), UI.V(0.90f, 0.81f), new Color(1, 1, 1, 0.7f));
            UI.Panel(u, UI.V(0.70f, 0.70f), UI.V(0.90f, 0.74f), new Color(0, 0, 0, 0.5f), "NitroBack");
            nitFill = UI.Panel(u, UI.V(0.70f, 0.70f), UI.V(0.90f, 0.74f), new Color(1f, 0.6f, 0.1f, 0.95f), "NitroFill").rectTransform;
            coinTxt = UI.Label(u, "", 44, TextAnchor.UpperLeft, UI.V(0.02f, 0.90f), UI.V(0.3f, 0.99f), Pal.Gold);
            missionTxt = UI.Label(u, "", 36, TextAnchor.UpperCenter, UI.V(0.25f, 0.88f), UI.V(0.70f, 0.99f), Color.white);
            timeTxt = UI.Label(u, "", 54, TextAnchor.UpperCenter, UI.V(0.35f, 0.78f), UI.V(0.65f, 0.89f), Pal.Cyan);
            distTxt = UI.Label(u, "", 30, TextAnchor.UpperCenter, UI.V(0.35f, 0.72f), UI.V(0.65f, 0.79f), new Color(1, 1, 1, 0.8f));
            banner = UI.Label(u, "", 90, TextAnchor.MiddleCenter, UI.V(0.15f, 0.45f), UI.V(0.85f, 0.7f), Pal.Gold);
            // arrow
            Image a = UI.Panel(u, UI.V(0.495f, 0.64f), UI.V(0.505f, 0.72f), Pal.Gold, "Arrow");
            arrow = a.rectTransform;
            arrow.pivot = new Vector2(0.5f, 0f);
            Button act = UI.Btn(u, "ENTER CAR", UI.V(0.44f, 0.05f), UI.V(0.60f, 0.17f), new Color(0.2f, 0.6f, 0.9f, 0.85f), ToggleCar, 30);
            actLbl = act.GetComponentInChildren<Text>();
            UI.Btn(u, "MENU", UI.V(0.90f, 0.90f), UI.V(0.99f, 0.99f), new Color(0, 0, 0, 0.5f), () => g.Go(new MenuMode()), 28);
            UI.Btn(u, "RESET", UI.V(0.80f, 0.90f), UI.V(0.89f, 0.99f), new Color(0, 0, 0, 0.5f), ResetCar, 28);
        }

        void Say(string s, float d) { banner.text = s; bannerT = d; }

        void ResetCar()
        {
            Vector3 p = me.transform.position; p.y = 0.08f;
            float yaw = Mathf.Round(me.yaw / 90f) * 90f;
            me.Teleport(p, yaw);
        }

        // ---------------------------------------------------------------- missions
        Vector3 RandNode(Vector3 from, float minDist)
        {
            for (int k = 0; k < 40; k++)
            {
                Vector3 n = Node(rnd.Next(-H, H + 1), rnd.Next(-H, H + 1));
                if ((n - from).magnitude >= minDist) return n;
            }
            return Node(H, H);
        }

        void NewMission()
        {
            Vector3 from = me.transform.position;
            rush = rnd.NextDouble() < 0.4;
            mA = RandNode(from, 120f);
            mB = RandNode(mA, 220f);
            if (rush)
            {
                mState = 2; mTarget = mB;
                float d = (mB - from).magnitude;
                mTime = d / 15f + 12f; mReward = 120 + Mathf.RoundToInt(d * 0.35f);
            }
            else
            {
                mState = 1; mTarget = mA;
                float d1 = (mA - from).magnitude, d2 = (mB - mA).magnitude;
                mTime = d1 / 15f + d2 / 17f + 20f; mReward = 150 + Mathf.RoundToInt((d1 + d2) * 0.3f);
            }
            PlaceBeacon();
        }

        void PlaceBeacon()
        {
            if (beacon != null) Object.Destroy(beacon);
            Color c = mState == 1 ? new Color(0.2f, 0.7f, 1f, 0.45f) : new Color(1f, 0.8f, 0.2f, 0.45f);
            beacon = Prim.Make(PrimitiveType.Cylinder, root.transform, mTarget + Vector3.up * 30f, new Vector3(8f, 30f, 8f), Mats.Glow(c), false, "Beacon");
        }

        void TickMission(float dt)
        {
            if (mPause > 0)
            {
                mPause -= dt;
                if (mPause <= 0) NewMission();
                return;
            }
            mTime -= dt;
            Vector3 d = mTarget - ActorPos; d.y = 0;
            if (d.magnitude < 13f)
            {
                if (mState == 1)
                {
                    mState = 2; mTarget = mB; PlaceBeacon(); Say("PICKED UP!", 1.5f); Sfx.Nitro();
                }
                else
                {
                    Save.coins += mReward; earned += mReward; Save.missions++; Save.Commit();
                    Say("+" + mReward + " DELIVERED!", 2.5f); Sfx.Win();
                    if (beacon != null) Object.Destroy(beacon);
                    mState = 0; mPause = 3f;
                }
            }
            else if (mTime <= 0)
            {
                Say("MISSION FAILED", 2.5f); Sfx.Crash(0.6f);
                if (beacon != null) Object.Destroy(beacon);
                mState = 0; mPause = 3f;
            }
        }

        // ---------------------------------------------------------------- loop
        public override void Tick(float dt)
        {
            spin += dt * 220f;
            TickControls(dt);
            UpdateTraffic(dt);
            UpdatePeds(dt);
            UpdateAnimals(dt);
            UpdateWaves(dt);
            UpdateCoins(dt);
            TickMission(dt);

            if (Mathf.Abs(me.fwdSpeed) < 1.5f && me.input.throttle > 0.5f) stuck += dt; else stuck = 0;
            if (stuck > 3f) { ResetCar(); stuck = 0; }

            if (bannerT > 0) { bannerT -= dt; if (bannerT <= 0) banner.text = ""; }
            if (!onFoot)
            {
                Sfx.engine.rpm = Mathf.Clamp01(Mathf.Abs(me.fwdSpeed) / Mathf.Max(1f, me.st.top));
                Sfx.engine.load = me.input.throttle;
                Sfx.engine.boost = me.nitroOn;
            }
            if (!onFoot) g.rig.extraFov = me.nitroOn ? 14f : Mathf.Clamp01(me.Kmh / 260f) * 6f;

            speedTxt.text = Mathf.RoundToInt(me.Kmh).ToString();
            nitFill.anchorMax = new Vector2(0.70f + 0.20f * Mathf.Clamp01(me.nitro), 0.74f);
            coinTxt.text = "COINS " + Save.coins + "\nEARNED +" + earned;
            if (mState != 0)
            {
                missionTxt.text = rush ? "RUSH DELIVERY" : (mState == 1 ? "PICK UP THE PACKAGE" : "DELIVER THE PACKAGE");
                timeTxt.text = Mathf.Max(0, Mathf.CeilToInt(mTime)) + "s";
                Vector3 d = mTarget - ActorPos; d.y = 0;
                distTxt.text = Mathf.RoundToInt(d.magnitude) + " m   -   reward " + mReward;
                float ang = Vector3.SignedAngle(g.cam.transform.forward - Vector3.up * g.cam.transform.forward.y, d, Vector3.up);
                arrow.localRotation = Quaternion.Euler(0, 0, -ang);
                arrow.gameObject.SetActive(true);
            }
            else
            {
                missionTxt.text = "NEXT MISSION SOON...";
                timeTxt.text = ""; distTxt.text = "";
                arrow.gameObject.SetActive(false);
            }
        }

        Vector3 ActorPos { get { return onFoot ? hero.transform.position : me.transform.position; } }

        void SpawnHero()
        {
            hero = Hero.Spawn(Save.hero, me.transform.position + new Vector3(-3f, 0.2f, 0));
            hero.transform.SetParent(root.transform, true);
            hero.onSlash = OnSlash;
            hero.onWave = OnWave;
            hero.gameObject.SetActive(false);
        }

        void BuildFootUI(Transform p)
        {
            stick = UI.Stick(p, UI.V(0.03f, 0.08f), UI.V(0.20f, 0.45f));
            look = UI.Look(p, UI.V(0.45f, 0.25f), UI.V(0.98f, 0.9f));
            UI.Btn(p, "JUMP", UI.V(0.84f, 0.06f), UI.V(0.97f, 0.22f), new Color(0.2f, 0.8f, 0.4f, 0.7f), () => jumpReq = true, 34);
            Button rb = UI.Btn(p, "RUN", UI.V(0.70f, 0.06f), UI.V(0.83f, 0.18f), new Color(0.9f, 0.6f, 0.1f, 0.7f), null, 34);
            rb.onClick.AddListener(() => { runToggle = !runToggle; rb.GetComponentInChildren<Text>().text = runToggle ? "RUN ON" : "RUN"; });
            UI.Btn(p, "SLASH", UI.V(0.84f, 0.24f), UI.V(0.97f, 0.40f), new Color(0.9f, 0.2f, 0.3f, 0.8f), () => atkReq = true, 34);
            UI.Btn(p, "WAVE", UI.V(0.70f, 0.20f), UI.V(0.83f, 0.32f), new Color(0.2f, 0.7f, 0.95f, 0.8f), () => waveReq = true, 34);
            UI.Btn(p, "DASH", UI.V(0.70f, 0.34f), UI.V(0.83f, 0.46f), new Color(0.5f, 0.3f, 0.95f, 0.8f), () => dashReq = true, 34);
            UI.Label(p, "POWER", 24, TextAnchor.MiddleLeft, UI.V(0.02f, 0.80f), UI.V(0.1f, 0.84f), new Color(1, 1, 1, 0.8f));
            UI.Panel(p, UI.V(0.1f, 0.805f), UI.V(0.3f, 0.835f), new Color(0, 0, 0, 0.5f), "PowerBack");
            powerFill = UI.Panel(p, UI.V(0.1f, 0.805f), UI.V(0.3f, 0.835f), new Color(0.3f, 0.9f, 1f, 0.95f), "PowerFill").rectTransform;
            UI.Btn(p, "GRIP", UI.V(0.42f, 0.06f), UI.V(0.50f, 0.15f), new Color(0.3f, 0.3f, 0.4f, 0.8f), ShowGrip, 26);
            UI.Btn(p, "EMOTES", UI.V(0.26f, 0.06f), UI.V(0.40f, 0.17f), new Color(0.7f, 0.3f, 0.9f, 0.75f), () => ShowEmotes(0), 28);
        }

        void ShowEmotes(int page)
        {
            if (emotePanel != null) Object.Destroy(emotePanel);
            AnimationClip[] all = hero.emotes;
            emotePanel = UI.Panel(g.ui.transform, UI.V(0.15f, 0.12f), UI.V(0.85f, 0.88f), new Color(0, 0, 0, 0.85f), "Emotes").gameObject;
            Transform p = emotePanel.transform;
            int per = 12, pages = Mathf.Max(1, Mathf.CeilToInt(all.Length / (float)per));
            emotePage = Mathf.Clamp(page, 0, pages - 1);
            UI.Label(p, "EMOTES  " + (emotePage + 1) + "/" + pages + "   (" + all.Length + " animations)", 40, TextAnchor.MiddleCenter, UI.V(0.05f, 0.88f), UI.V(0.95f, 0.99f), Pal.Cyan);
            if (all.Length == 0) UI.Label(p, "No animations yet.\nImport Mixamo FBX into Assets/Resources/Animations.", 34, TextAnchor.MiddleCenter, UI.V(0.05f, 0.3f), UI.V(0.95f, 0.8f), Color.white);
            for (int k = 0; k < per; k++)
            {
                int idx = emotePage * per + k;
                if (idx >= all.Length) break;
                AnimationClip c = all[idx];
                int col = k % 4, row = k / 4;
                string n = c.name.Length > 18 ? c.name.Substring(0, 18) : c.name;
                UI.Btn(p, n, UI.V(0.03f + col * 0.24f, 0.62f - row * 0.2f), UI.V(0.25f + col * 0.24f, 0.78f - row * 0.2f), new Color(0.3f, 0.2f, 0.6f, 0.95f), () => { hero.PlayEmote(c); Object.Destroy(emotePanel); }, 26);
            }
            UI.Btn(p, "<", UI.V(0.03f, 0.03f), UI.V(0.2f, 0.14f), new Color(0.25f, 0.25f, 0.32f), () => ShowEmotes(emotePage - 1), 40);
            UI.Btn(p, ">", UI.V(0.22f, 0.03f), UI.V(0.39f, 0.14f), new Color(0.25f, 0.25f, 0.32f), () => ShowEmotes(emotePage + 1), 40);
            UI.Btn(p, "CLOSE", UI.V(0.75f, 0.03f), UI.V(0.97f, 0.14f), new Color(0.85f, 0.25f, 0.35f), () => Object.Destroy(emotePanel), 36);
        }

        GameObject gripPanel;
        void ShowGrip()
        {
            if (gripPanel != null) { Object.Destroy(gripPanel); return; }
            gripPanel = UI.Panel(g.ui.transform, UI.V(0.3f, 0.25f), UI.V(0.7f, 0.85f), new Color(0, 0, 0, 0.85f), "Grip").gameObject;
            Transform p = gripPanel.transform;
            UI.Label(p, "KATANA GRIP  (tap until the blade points forward)", 30, TextAnchor.MiddleCenter, UI.V(0.02f, 0.88f), UI.V(0.98f, 0.99f), Pal.Cyan);
            string[] names = { "TURN X", "TURN Y", "TURN Z", "SLIDE" };
            float[] step = { 15f, 15f, 15f, 0.02f };
            for (int i = 0; i < 4; i++)
            {
                int ax = i; float st = step[i];
                float y = 0.66f - i * 0.17f;
                UI.Label(p, names[i], 30, TextAnchor.MiddleLeft, UI.V(0.05f, y), UI.V(0.3f, y + 0.13f), Color.white);
                UI.Btn(p, "-", UI.V(0.35f, y), UI.V(0.55f, y + 0.13f), new Color(0.3f, 0.3f, 0.5f), () => hero.NudgeGrip(ax, -st), 40);
                UI.Btn(p, "+", UI.V(0.6f, y), UI.V(0.8f, y + 0.13f), new Color(0.3f, 0.3f, 0.5f), () => hero.NudgeGrip(ax, st), 40);
            }
            UI.Btn(p, "RESET", UI.V(0.05f, 0.02f), UI.V(0.4f, 0.14f), new Color(0.6f, 0.3f, 0.2f), () => hero.ResetGrip(), 30);
            UI.Btn(p, "DONE", UI.V(0.6f, 0.02f), UI.V(0.95f, 0.14f), new Color(0.2f, 0.6f, 0.4f), () => Object.Destroy(gripPanel), 30);
        }

        void ToggleCar()
        {
            if (onFoot)
            {
                if ((hero.transform.position - me.transform.position).magnitude > 6f) { Say("GET CLOSER TO THE CAR", 1.2f); return; }
                onFoot = false;
                hero.gameObject.SetActive(false);
                g.rig.manual = false; g.rig.target = me.transform; g.rig.dist = 7.5f; g.rig.height = 3.3f;
                Sfx.engine.on = true;
            }
            else
            {
                if (Mathf.Abs(me.fwdSpeed) > 4f) { Say("STOP THE CAR FIRST", 1.2f); return; }
                onFoot = true;
                Vector3 side = me.transform.TransformDirection(Vector3.left) * 2.4f;
                CharacterController cc = hero.cc;
                cc.enabled = false;
                hero.transform.position = me.transform.position + side + Vector3.up * 0.3f;
                cc.enabled = true;
                hero.gameObject.SetActive(true);
                footYaw = me.yaw;
                g.rig.manual = true; g.rig.target = hero.transform; g.rig.dist = 4.5f; g.rig.manualYaw = footYaw;
                Sfx.engine.on = false;
            }
        }

        void TickControls(float dt)
        {
            carPanel.SetActive(!onFoot);
            footPanel.SetActive(onFoot);
            if (onFoot)
            {
                me.input = default(CarInput);
                Vector2 mv = stick.value;
                try
                {
                    mv += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                    if (Input.GetKeyDown(KeyCode.Space)) jumpReq = true;
                    if (Input.GetKey(KeyCode.Q)) footYaw -= 100f * dt;
                    if (Input.GetKey(KeyCode.E)) footYaw += 100f * dt;
                    if (Input.GetKeyDown(KeyCode.F)) ToggleCar();
                    if (Input.GetKeyDown(KeyCode.Z)) atkReq = true;
                    if (Input.GetKeyDown(KeyCode.X)) waveReq = true;
                    if (Input.GetKeyDown(KeyCode.C)) dashReq = true;
                }
                catch { }
                footYaw += look.delta.x * 0.18f;
                g.rig.manualPitch = Mathf.Clamp(g.rig.manualPitch - look.delta.y * 0.12f, -5f, 60f);
                look.delta = Vector2.zero;
                g.rig.manualYaw = footYaw;
                hero.camYaw = footYaw;
                hero.move = Vector2.ClampMagnitude(mv, 1f);
                hero.run = runToggle || Input.GetKey(KeyCode.LeftShift);
                hero.jumpReq |= jumpReq; jumpReq = false;
                hero.attackReq |= atkReq; hero.waveReq |= waveReq; hero.dashReq |= dashReq;
                atkReq = waveReq = dashReq = false;
                powerFill.anchorMax = new Vector2(0.1f + 0.2f * hero.energy, 0.835f);
                float dc = (hero.transform.position - me.transform.position).magnitude;
                actLbl.text = dc < 6f ? "ENTER CAR" : "CAR " + Mathf.RoundToInt(dc) + "m";
                Sfx.engine.rpm = 0f; Sfx.engine.load = 0f; Sfx.engine.boost = false;
            }
            else
            {
                me.input = touch.Read();
                actLbl.text = "EXIT CAR";
                try { if (Input.GetKeyDown(KeyCode.F)) ToggleCar(); } catch { }
            }
        }

        bool Ahead(Vector3 pos, Vector3 h, Vector3 q, float dist)
        {
            Vector3 v = q - pos; v.y = 0;
            float f = Vector3.Dot(v, h);
            if (f < 0.5f || f > dist) return false;
            return Mathf.Abs(Vector3.Dot(v, Vector3.Cross(Vector3.up, h))) < 3.4f;
        }

        bool Valid(Vector3 h, Vector3 p)
        {
            int nx = Mathf.RoundToInt(p.x / P) + (h.x > 0.5f ? 1 : h.x < -0.5f ? -1 : 0);
            int nz = Mathf.RoundToInt(p.z / P) + (h.z > 0.5f ? 1 : h.z < -0.5f ? -1 : 0);
            return Mathf.Abs(nx) <= H && Mathf.Abs(nz) <= H;
        }

        void UpdateTraffic(float dt)
        {
            Vector3 pp = ActorPos;
            foreach (Traffic c in cars)
            {
                Vector3 pos = c.t.position, h = c.heading;
                float want = c.target;
                if (c.ignore > 0) c.ignore -= dt;
                else
                {
                    if (Ahead(pos, h, pp, 16f)) want = 0f;
                    foreach (Traffic o in cars)
                        if (o != c && Ahead(pos, h, o.t.position, 14f)) want = Mathf.Min(want, o.speed * 0.8f);
                }
                c.speed = Mathf.MoveTowards(c.speed, want, (want < c.speed ? 30f : 6f) * dt);
                if (c.speed < 0.5f && want < 0.5f) { c.wait += dt; if (c.wait > 5f) { c.ignore = 2.5f; c.wait = 0; } } else c.wait = 0;
                pos += h * c.speed * dt;

                bool alongX = Mathf.Abs(h.x) > 0.5f;
                float along = alongX ? pos.x : pos.z;
                float node = Mathf.Round(along / P) * P;
                int key = Mathf.RoundToInt(pos.x / P) * 100 + Mathf.RoundToInt(pos.z / P) + 10000;
                if (Mathf.Abs(along - node) < 1.5f && c.lastKey != key)
                {
                    c.lastKey = key;
                    Vector3 right = Vector3.Cross(Vector3.up, h);
                    double r = rnd.NextDouble();
                    Vector3 nh = r < 0.6 ? h : (r < 0.8 ? right : -right);
                    Vector3 np = new Vector3(Mathf.Round(pos.x / P) * P, 0, Mathf.Round(pos.z / P) * P);
                    if (!Valid(nh, np))
                    {
                        if (Valid(h, np)) nh = h;
                        else if (Valid(right, np)) nh = right;
                        else nh = -right;
                    }
                    c.heading = nh; h = nh;
                }
                Vector3 rv = Vector3.Cross(Vector3.up, h);
                if (Mathf.Abs(h.x) > 0.5f)
                {
                    float target = Mathf.Round(pos.z / P) * P + rv.z * 5f;
                    pos.z = Mathf.MoveTowards(pos.z, target, 9f * dt);
                }
                else
                {
                    float target = Mathf.Round(pos.x / P) * P + rv.x * 5f;
                    pos.x = Mathf.MoveTowards(pos.x, target, 9f * dt);
                }
                c.t.position = pos;
                c.t.rotation = Quaternion.Slerp(c.t.rotation, Quaternion.LookRotation(h), 1f - Mathf.Exp(-6f * dt));
            }
        }

        void UpdatePeds(float dt)
        {
            Vector3 pp = ActorPos;
            foreach (Ped p in peds)
            {
                Vector3 here = Ring(p, p.s);
                Vector3 dd = here - pp; dd.y = 0;
                float dist = dd.magnitude;
                // animated NPC models only exist near the player
                if (npcPrefabs.Length > 0)
                {
                    if (p.npc == null && dist < 70f) SpawnNpcModel(p);
                    else if (p.npc != null && dist > 105f) { Object.Destroy(p.npc); p.npc = null; p.ap = null; p.body.SetActive(false); }
                    if (p.npc == null && p.body.activeSelf) p.body.SetActive(false);
                }
                if (p.down > 0)
                {
                    p.down -= dt;
                    if (p.down <= 0) { p.t.rotation = Quaternion.identity; p.t.position = here; }
                    continue;
                }
                float speed = 1.3f;
                if (dist < 16f)
                {
                    speed = 4.5f;
                    float fa = (Ring(p, p.s + 0.8f) - pp).sqrMagnitude, fb = (Ring(p, p.s - 0.8f) - pp).sqrMagnitude;
                    p.dir = fa > fb ? 1f : -1f;
                }
                p.s += p.dir * speed * dt;
                Vector3 next = Ring(p, p.s);
                Vector3 mv = next - here; mv.y = 0;
                p.t.position = next + Vector3.up * (p.baseY + (p.ap == null ? Mathf.Abs(Mathf.Sin(Time.time * speed * 2f)) * 0.05f : 0f));
                if (mv.sqrMagnitude > 1e-6f) p.t.rotation = Quaternion.LookRotation(mv.normalized);
                if (p.ap != null)
                    p.ap.Play(speed > 3f ? (p.cRun ?? p.cWalk ?? p.cIdle) : (p.cWalk ?? p.cIdle), true, 0.2f);
                if (!onFoot && dist < 2.6f && Mathf.Abs(me.fwdSpeed) > 7f)
                {
                    KnockPed(p);
                    Say("WATCH OUT!", 1f);
                }
            }
        }

        void UpdateAnimals(float dt)
        {
            Vector3 pp = ActorPos;
            foreach (Animal a in animals) a.Tick(pp, dt, rnd);
        }

        void UpdateCoins(float dt)
        {
            Vector3 pp = ActorPos;
            for (int i = 0; i < coinT.Length; i++)
            {
                if (coinWait[i] > 0)
                {
                    coinWait[i] -= dt;
                    if (coinWait[i] <= 0) coinT[i].gameObject.SetActive(true);
                    continue;
                }
                coinT[i].rotation = Quaternion.Euler(0, spin, 90);
                Vector3 d = coinT[i].position - pp; d.y = 0;
                if (d.sqrMagnitude < 14f)
                {
                    coinWait[i] = 40f; coinT[i].gameObject.SetActive(false);
                    Save.coins += 5; earned += 5; Sfx.Coin();
                }
            }
        }
    }
}
