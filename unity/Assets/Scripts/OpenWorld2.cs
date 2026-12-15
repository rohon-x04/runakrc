using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RunakRC
{
    /// <summary>Open world extras: rival gang districts, Chinatown, shops, train stations, rides, wanted level, off-road ramps.</summary>
    public partial class OpenWorldMode
    {
        static readonly string[] Gangs = { "AMERICAN MOB", "TRIAD", "BRATVA", "CARTEL", "YAKUZA" };
        static readonly string[] Districts = { "DOWNTOWN", "CHINATOWN", "RUSSIAN QUARTER", "MEXICAN QUARTER", "LITTLE TOKYO" };
        static readonly Color[] GangCol = { new Color(0.2f, 0.35f, 0.9f), new Color(0.9f, 0.15f, 0.1f), new Color(0.75f, 0.75f, 0.8f), new Color(0.15f, 0.7f, 0.25f), new Color(0.65f, 0.2f, 0.9f) };

        class Spot { public string name; public Vector3 pos; public int kind; public TextMesh label; }   // kind 0 gear, 1 salon, 2 station
        List<Spot> spots = new List<Spot>();
        Button shopBtn; Text shopLbl; Spot nearSpot;
        GameObject modal;
        Ride ride; bool riding;
        int wanted; float wantedT, copCd;
        List<Enemy> cops = new List<Enemy>();

        int ZoneAt(Vector3 p)
        {
            if (Mathf.Abs(p.x) > H * P + RW || Mathf.Abs(p.z) > H * P + RW) return -1;
            int cx = Mathf.RoundToInt(p.x / P), cz = Mathf.RoundToInt(p.z / P);
            if (cx >= 1 && cz <= -1) return 1;
            if (cx <= -1 && cz <= -1) return 2;
            if (cx <= -1 && cz >= 1) return 3;
            if (cx >= 1 && cz >= 1) return 4;
            return 0;
        }

        Color GangTint(Vector3 p) { int z = ZoneAt(p); return z < 0 ? new Color(0.5f, 0.4f, 0.2f) : GangCol[z]; }
        string GangAt(Vector3 p) { int z = ZoneAt(p); return z < 0 ? "OUTLAWS" : Gangs[z]; }

        IEnumerable<Enemy> Hostiles()
        {
            foreach (Enemy e in foes) yield return e;
            foreach (Enemy e in cops) yield return e;
        }

        // ------------------------------------------------------------ world props
        void BuildExtras()
        {
            Transform t = Game.Child(root.transform, "Extras");
            Material red = Mats.Lit(new Color(0.75f, 0.08f, 0.06f), 0.3f, 0f);
            Material gold = Mats.Lit(Pal.Gold, 0.6f, 0.6f);
            Material lan = Mats.Glow(new Color(1f, 0.2f, 0.1f, 0.9f));
            // Chinatown gate + lanterns along the x = 2P street
            float gx = 2 * P, gz = -P - 30f;
            Prim.Make(PrimitiveType.Cube, t, new Vector3(gx - 10f, 5f, gz), new Vector3(1.4f, 10f, 1.4f), red, true, "GatePillar");
            Prim.Make(PrimitiveType.Cube, t, new Vector3(gx + 10f, 5f, gz), new Vector3(1.4f, 10f, 1.4f), red, true, "GatePillar");
            Prim.Make(PrimitiveType.Cube, t, new Vector3(gx, 10.5f, gz), new Vector3(24f, 1.4f, 2f), red, false, "GateBeam");
            Prim.Make(PrimitiveType.Cube, t, new Vector3(gx, 12f, gz), new Vector3(16f, 1.2f, 1.6f), gold, false, "GateRoof");
            for (float z = -4.5f * P + 10f; z < -P; z += 12f)
                for (int sd = -1; sd <= 1; sd += 2)
                {
                    GameObject l = Prim.Make(PrimitiveType.Sphere, t, new Vector3(gx + sd * 10.5f, 7f, z), new Vector3(1.2f, 1.5f, 1.2f), lan, false, "Lantern");
                    l.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            // kiosks: gear shop, hair salon, four train stations
            BuildWorld3(t);
            AddSpot(t, "GEAR SHOP", new Vector3(9f, 0f, 9f), 0, new Color(1f, 0.6f, 0.1f));
            AddSpot(t, "HAIR SALON", new Vector3(-P + 9f, 0f, P + 9f), 1, new Color(1f, 0.4f, 0.8f));
            AddSpot(t, "STATION CHINATOWN", new Vector3(3 * P + 9f, 0f, -3 * P + 9f), 2, new Color(0.3f, 0.8f, 1f));
            AddSpot(t, "STATION RUSSIA", new Vector3(-3 * P + 9f, 0f, -3 * P + 9f), 2, new Color(0.3f, 0.8f, 1f));
            AddSpot(t, "STATION MEXICO", new Vector3(-3 * P + 9f, 0f, 3 * P + 9f), 2, new Color(0.3f, 0.8f, 1f));
            AddSpot(t, "STATION TOKYO", new Vector3(3 * P + 9f, 0f, 3 * P + 9f), 2, new Color(0.3f, 0.8f, 1f));
            // off-road stunt ramps on the hills around the city
            Material ramp = Mats.Lit(new Color(0.55f, 0.4f, 0.2f), 0.1f, 0f);
            float ext = H * P + RW;
            for (int k = 0; k < 12; k++)
            {
                float a = k / 12f * Mathf.PI * 2f + 0.3f;
                float r = ext + 70f + (k % 3) * 70f;
                Vector3 p = new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
                p.x = Mathf.Clamp(p.x, -Jungle.Half + 60f, Jungle.Half - 60f); p.z = Mathf.Clamp(p.z, -Jungle.Half + 60f, Jungle.Half - 60f);
                p.y = terrain != null ? terrain.SampleHeight(p) : 0f;
                GameObject rp = Prim.Make(PrimitiveType.Cube, t, p + Vector3.up * 1.2f, new Vector3(7f, 0.5f, 12f), ramp, true, "Ramp");
                rp.transform.rotation = Quaternion.Euler(-14f, a * Mathf.Rad2Deg + 90f, 0);
            }
        }

        void AddSpot(Transform t, string name, Vector3 pos, int kind, Color c, bool kiosk = true)
        {
            if (kiosk)
            {
                Prim.Make(PrimitiveType.Cube, t, pos + Vector3.up * 1.5f, new Vector3(2.2f, 3f, 2.2f), Mats.Lit(c * 0.8f, 0.3f, 0.2f), true, "Kiosk");
                GameObject b = Prim.Make(PrimitiveType.Cylinder, t, pos + Vector3.up * 16f, new Vector3(2.5f, 16f, 2.5f), Mats.Glow(new Color(c.r, c.g, c.b, 0.35f)), false, "KioskBeam");
                b.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            else Prim.Make(PrimitiveType.Cylinder, t, pos + Vector3.up * 0.05f, new Vector3(2.2f, 0.05f, 2.2f), Mats.Glow(new Color(c.r, c.g, c.b, 0.6f)), false, "SpotRing");
            GameObject lg = new GameObject("Label");
            lg.transform.SetParent(t, false);
            lg.transform.position = pos + Vector3.up * 4.2f;
            TextMesh tm = lg.AddComponent<TextMesh>();
            tm.text = name; tm.fontSize = 60; tm.characterSize = 0.12f; tm.anchor = TextAnchor.MiddleCenter; tm.color = Color.white;
            tm.font = UI.F;
            lg.GetComponent<MeshRenderer>().sharedMaterial = UI.F.material;
            spots.Add(new Spot { name = name, pos = pos, kind = kind, label = tm });
        }

        void BuildExtraUI(Transform p)
        {
            UI.Btn(p, "RIDES", UI.V(0.22f, 0.20f), UI.V(0.36f, 0.30f), new Color(0.9f, 0.5f, 0.1f, 0.85f), () => ShowRides(false), 28);
            shopBtn = UI.Btn(p, "SHOP", UI.V(0.38f, 0.20f), UI.V(0.60f, 0.30f), new Color(0.2f, 0.75f, 0.45f, 0.9f), OpenSpot, 28);
            shopLbl = shopBtn.GetComponentInChildren<Text>();
            shopBtn.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------ shops, salon, stations
        void CloseModal() { if (modal != null) Object.Destroy(modal); modal = null; }

        Transform NewModal(string title)
        {
            CloseModal();
            modal = UI.Rect(g.ui.transform, "modal", Vector2.zero, Vector2.one).gameObject;
            UI.Panel(modal.transform, UI.V(0.08f, 0.08f), UI.V(0.92f, 0.94f), new Color(0.05f, 0.04f, 0.12f, 0.95f), "Bg");
            UI.Label(modal.transform, title, 54, TextAnchor.MiddleLeft, UI.V(0.1f, 0.84f), UI.V(0.6f, 0.94f), Pal.Cyan);
            UI.Label(modal.transform, "COINS " + Save.coins, 36, TextAnchor.MiddleRight, UI.V(0.55f, 0.85f), UI.V(0.78f, 0.93f), Pal.Gold);
            UI.Btn(modal.transform, "CLOSE", UI.V(0.8f, 0.85f), UI.V(0.91f, 0.93f), new Color(0.85f, 0.25f, 0.35f), CloseModal, 28);
            return modal.transform;
        }

        void OpenSpot()
        {
            if (nearSpot == null) return;
            switch (nearSpot.kind)
            {
                case 0: ShowRides(true); break;
                case 1: ShowSalon(); break;
                case 2: ShowStations(); break;
                case 3: TalkTo(nearSpot); break;
                case 4: returnPos = nearSpot.pos + new Vector3(3f, 0.3f, 3f); Teleport(HomeC + new Vector3(0, 0.3f, -4f)); Say("HOME", 1f); break;
                case 5: returnPos = nearSpot.pos + new Vector3(3f, 0.3f, -3f); Teleport(BarC + new Vector3(0, 0.3f, -4f)); Say("BAR", 1f); break;
                case 6: Teleport(returnPos != Vector3.zero ? returnPos : new Vector3(0f, 0.5f, 12f)); break;
                case 7: EatAtStall(); break;
                case 8: DecorateRoom(); break;
                default: Say("THE CROWD LOVES YOU!", 1.5f); break;
            }
        }

        void ShowRides(bool shop)
        {
            Transform m = NewModal(shop ? "GEAR SHOP - RIDES" : "YOUR RIDES");
            for (int i = 0; i < Ride.Names.Length; i++)
            {
                int k = i;
                int col = i % 3, row = i / 3;
                bool own = (Save.rides & (1 << i)) != 0;
                string lbl = Ride.Names[i] + "\n" + (own ? "TAP TO RIDE" : (shop ? "BUY " + Ride.Price[i] : "BUY AT GEAR SHOP"));
                UI.Btn(m, lbl, UI.V(0.1f + col * 0.27f, 0.62f - row * 0.2f), UI.V(0.35f + col * 0.27f, 0.78f - row * 0.2f), own ? new Color(0.2f, 0.55f, 0.35f) : new Color(0.35f, 0.25f, 0.5f), () =>
                {
                    if ((Save.rides & (1 << k)) != 0) { CloseModal(); StartRide(k); return; }
                    if (!shop) { Say("BUY IT AT THE GEAR SHOP", 1.2f); return; }
                    if (Save.coins < Ride.Price[k]) { Say("NOT ENOUGH COINS", 1.2f); Sfx.Crash(0.3f); return; }
                    Save.coins -= Ride.Price[k]; Save.rides |= 1 << k; Save.Commit(); Sfx.Win();
                    ShowRides(true);
                }, 28);
            }
        }

        void ShowSalon()
        {
            Transform m = NewModal("HAIR SALON  (40 coins)");
            for (int i = 0; i < 8; i++)
            {
                int k = i;
                int col = i % 4, row = i / 4;
                UI.Btn(m, i == 0 ? "NATURAL" : "STYLE " + i, UI.V(0.1f + col * 0.2f, 0.55f - row * 0.2f), UI.V(0.28f + col * 0.2f, 0.7f - row * 0.2f), i == 0 ? new Color(0.3f, 0.3f, 0.4f) : Pal.Paints[i] * 0.85f, () =>
                {
                    if (k != 0 && Save.coins < 40) { Say("NOT ENOUGH COINS", 1.2f); return; }
                    if (k != 0) Save.coins -= 40;
                    Save.hair = k; Save.Commit();
                    if (k == 0) Say("Natural hair is back on your next spawn", 1.5f); else hero.ApplyHair(k);
                    Sfx.Coin();
                }, 24);
            }
        }

        void ShowStations()
        {
            Transform m = NewModal("TRAIN STATION  (fast travel 20 coins)");
            int n = 0;
            foreach (Spot s in spots)
            {
                if (s.kind != 2 || s == nearSpot) continue;
                Spot dest = s;
                int col = n % 2, row = n / 2; n++;
                UI.Btn(m, dest.name.Replace("STATION ", ""), UI.V(0.1f + col * 0.41f, 0.62f - row * 0.2f), UI.V(0.49f + col * 0.41f, 0.78f - row * 0.2f), new Color(0.15f, 0.45f, 0.75f), () =>
                {
                    if (Save.coins < 20) { Say("NOT ENOUGH COINS", 1.2f); return; }
                    Save.coins -= 20; Save.Commit();
                    CloseModal();
                    hero.cc.enabled = false;
                    hero.transform.position = dest.pos + new Vector3(3f, 0.3f, 3f);
                    hero.cc.enabled = true;
                    Say("ARRIVED", 1.2f); Sfx.Nitro();
                }, 30);
            }
        }

        // ------------------------------------------------------------ rides
        void StartRide(int type)
        {
            if (riding || !onFoot || hero.Dead) return;
            Vector3 p = hero.transform.position + hero.transform.forward * 2.5f + Vector3.up * (type == 4 || type == 5 ? 2f : 0.2f);
            if (type == 6)
            {
                // boats start at the lake shore
                Vector2 d2 = new Vector2(hero.transform.position.x, hero.transform.position.z) - Jungle.LakeC;
                if (d2.magnitude > Jungle.LakeR + 60f) { Say("BOATS START AT THE LAKE (EAST OF THE CITY)", 2.2f); return; }
                d2 = d2.sqrMagnitude < 1f ? Vector2.left : d2.normalized;
                p = new Vector3(Jungle.LakeC.x + d2.x * (Jungle.LakeR - 10f), Jungle.WaterY, Jungle.LakeC.y + d2.y * (Jungle.LakeR - 10f));
            }
            ride = Ride.Make(root.transform, type, p, hero.transform.eulerAngles.y);
            ride.onFire = RideFire;
            riding = true;
            hero.gameObject.SetActive(false);
            g.rig.target = ride.transform; g.rig.dist = type >= 3 ? 11f : 7f;
            footYaw = ride.yaw;
            Say(Ride.Names[type], 1f);
        }

        void ExitRide()
        {
            if (!riding) return;
            Vector3 p = ride.transform.position + ride.transform.right * 2.5f + Vector3.up * 0.4f;
            if (ride.type == 6)
            {
                Vector2 dd = new Vector2(ride.transform.position.x, ride.transform.position.z) - Jungle.LakeC;
                dd = dd.sqrMagnitude < 1f ? Vector2.left : dd.normalized;
                Vector3 sh = new Vector3(Jungle.LakeC.x + dd.x * (Jungle.LakeR + 8f), 0f, Jungle.LakeC.y + dd.y * (Jungle.LakeR + 8f));
                sh.y = (terrain != null ? terrain.SampleHeight(sh) : 0f) + 0.6f;
                p = sh;
            }
            Object.Destroy(ride.gameObject); ride = null; riding = false;
            hero.cc.enabled = false; hero.transform.position = p; hero.cc.enabled = true;
            hero.gameObject.SetActive(true);
            g.rig.target = hero.transform; g.rig.dist = 4.5f;
        }

        void TickRide(float dt, Vector2 mv)
        {
            bool up = jumpHold.down, down = swingHold.down, fire = atkReq || waveReq;
            try { up |= Input.GetKey(KeyCode.Space); down |= Input.GetKey(KeyCode.V); fire |= Input.GetKey(KeyCode.Z); } catch { }
            atkReq = waveReq = dashReq = grabReq = jumpReq = false;
            ride.Drive(dt, Vector2.ClampMagnitude(mv, 1f), up, down, fire);
            hero.transform.position = ride.transform.position;
            footYaw = Mathf.LerpAngle(footYaw, ride.yaw, 3f * dt);
            g.rig.manualYaw = footYaw;
            actLbl.text = "GET OFF";
            Sfx.engine.rpm = 0f; Sfx.engine.load = 0f; Sfx.engine.boost = false;
            // riding over street thugs
            if (Mathf.Abs(ride.speed) > 10f)
                foreach (Enemy e in Hostiles())
                    if (e != null && e.Alive && (e.transform.position - ride.transform.position).sqrMagnitude < 6f) e.Hit(35f * hero.dmgMul, true, ride.transform.position - ride.transform.forward * 2f);
        }

        void RideFire(Vector3 origin, Vector3 dir, int type)
        {
            Vector3 hit = origin + dir * 45f;
            RaycastHit[] hs = Physics.RaycastAll(origin, dir, 70f, ~0, QueryTriggerInteraction.Ignore);
            float best = 1e9f;
            foreach (RaycastHit h in hs)
                if (!h.collider.transform.IsChildOf(ride.transform) && h.distance < best) { best = h.distance; hit = h.point; }
            float rad = type == 3 ? 9f : 12f;
            GameObject fx = Prim.Make(PrimitiveType.Sphere, root.transform, hit, Vector3.one * rad * 0.9f, Mats.Glow(new Color(1f, 0.55f, 0.1f, 0.6f)), false, "Boom");
            Object.Destroy(fx, 0.3f);
            foreach (Enemy e in Hostiles())
                if (e != null && e.Alive && (e.transform.position - hit).magnitude < rad) e.Hit(70f * hero.dmgMul, true, hit);
            foreach (Ped p in peds)
                if (p.down <= 0 && (p.t.position - hit).magnitude < rad) { KnockPed(p); AddWanted(); }
            foreach (Animal a in animals)
                if (a.down <= 0 && (a.t.position - hit).magnitude < rad) a.Knock();
            Sfx.Crash(1f);
        }

        // ------------------------------------------------------------ wanted / police
        void AddWanted()
        {
            wanted = Mathf.Min(3, wanted + 1);
            wantedT = 25f; if (copCd <= 0f) copCd = 2f;
        }

        string WantedText() { return wanted > 0 ? "WANTED " + new string('*', wanted) + "\n" : ""; }

        string ZoneText()
        {
            int z = ZoneAt(ActorPos);
            return (z < 0 ? "OFF-ROAD MOUNTAINS" : Districts[z] + "  [" + Gangs[z] + "]") + "\n";
        }

        void TickWanted(float dt)
        {
            cops.RemoveAll(e => e == null);
            if (wanted <= 0 || hero == null) return;
            wantedT -= dt;
            if (wantedT <= 0f)
            {
                wanted = 0;
                foreach (Enemy e in cops) Object.Destroy(e.gameObject);
                cops.Clear();
                Say("WANTED LEVEL CLEARED", 1.5f);
                return;
            }
            copCd -= dt;
            int alive = 0;
            foreach (Enemy e in cops) if (e.Alive) alive++;
            if (copCd <= 0f && alive < wanted * 2 && onFoot)
            {
                copCd = 6f;
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f;
                Vector3 p = ActorPos + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 28f;
                p.y = ActorPos.y;
                Enemy c = Enemy.Spawn(root.transform, p, false, hero, npcPrefabs, allClips, new Color(0.15f, 0.3f, 0.9f));
                c.maxHp = c.hp = 90f; c.atkDmg = 7f; c.speed = 4.4f;
                cops.Add(c);
                Say("POLICE!", 1f);
            }
        }

        void UpdateSpots(float dt)
        {
            nearSpot = null;
            if (!onFoot || riding || hero == null) { if (shopBtn != null) shopBtn.gameObject.SetActive(false); }
            Camera cam = g.cam;
            float best = 10f;
            foreach (Spot s in spots)
            {
                if (cam != null) s.label.transform.rotation = Quaternion.LookRotation(s.label.transform.position - cam.transform.position);
                if (!onFoot || riding || hero == null) continue;
                float d = (s.pos - hero.transform.position).magnitude;
                if (d < best) { best = d; nearSpot = s; }
            }
            if (shopBtn != null && onFoot && !riding)
            {
                shopBtn.gameObject.SetActive(nearSpot != null);
                if (nearSpot != null) shopLbl.text = nearSpot.name;
            }
        }

        // ------------------------------------------------------------ minimap / radar
        RectTransform mapBox;
        List<Image> mapDots = new List<Image>();
        int mapUsed;
        const float MapRange = 160f, MapPx = 110f;

        void BuildMinimap(Transform u)
        {
            RectTransform bg = UI.Rect(u, "Minimap", new Vector2(0.985f, 0.885f), new Vector2(0.985f, 0.885f));
            bg.pivot = new Vector2(1f, 1f);
            bg.sizeDelta = new Vector2(MapPx * 2f, MapPx * 2f);
            Image im = bg.gameObject.AddComponent<Image>();
            im.color = new Color(0.02f, 0.05f, 0.1f, 0.55f);
            im.raycastTarget = false;
            mapBox = UI.Rect(bg, "Dots", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            // centre mark (you)
            Image me2 = UI.Panel(bg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white, "You");
            me2.rectTransform.sizeDelta = new Vector2(12f, 12f);
            me2.rectTransform.localRotation = Quaternion.Euler(0, 0, 45f);
            me2.raycastTarget = false;
        }

        void MapDot(Vector3 world, Color c, float size, bool clamp)
        {
            if (mapBox == null) return;
            Vector3 d = world - ActorPos; d.y = 0;
            float yaw = g.cam != null ? g.cam.transform.eulerAngles.y : 0f;
            Vector3 l = Quaternion.Euler(0, -yaw, 0) * d;      // camera forward = up on the map
            Vector2 p = new Vector2(l.x, l.z) * (MapPx / MapRange);
            float m = p.magnitude;
            if (m > MapPx - 6f) { if (!clamp) return; p = p / m * (MapPx - 6f); }
            Image im;
            if (mapUsed < mapDots.Count) im = mapDots[mapUsed];
            else
            {
                im = UI.Panel(mapBox, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white, "Dot");
                im.raycastTarget = false;
                mapDots.Add(im);
            }
            mapUsed++;
            im.gameObject.SetActive(true);
            im.color = c;
            im.rectTransform.sizeDelta = new Vector2(size, size);
            im.rectTransform.anchoredPosition = p;
        }

        void UpdateMinimap()
        {
            if (mapBox == null) return;
            mapUsed = 0;
            foreach (Spot s in spots) MapDot(s.pos, s.kind == 0 ? new Color(1f, 0.6f, 0.1f) : (s.kind == 1 ? new Color(1f, 0.4f, 0.8f) : new Color(0.3f, 0.8f, 1f)), 10f, false);
            if (orbT != null)
                for (int k = 0; k < orbT.Length; k++) if (!orbGot[k]) MapDot(orbT[k].position, new Color(0.4f, 1f, 0.9f), 5f, false);
            foreach (Enemy e in Hostiles()) if (e != null && e.Alive) MapDot(e.transform.position, new Color(1f, 0.2f, 0.2f), 8f, false);
            if (mState != 0) MapDot(mTarget, new Color(0.3f, 1f, 0.4f), 13f, true);
            if (cState != 0) MapDot(cPos, new Color(1f, 0.15f, 0.15f), 15f, true);
            for (int i = mapUsed; i < mapDots.Count; i++) mapDots[i].gameObject.SetActive(false);
        }
    }
}
