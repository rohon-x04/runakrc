using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RunakRC
{
    /// <summary>Simple dance/sway animation for stage and crowd stand-ins.</summary>
    public class Dancer : MonoBehaviour
    {
        public float speed = 6f, amp = 0.12f, sway = 8f, phase;
        Vector3 basePos; Quaternion baseRot;
        void Start() { basePos = transform.localPosition; baseRot = transform.localRotation; phase = Random.value * 6.28f; }
        void Update()
        {
            float t = Time.time * speed + phase;
            transform.localPosition = basePos + Vector3.up * Mathf.Abs(Mathf.Sin(t)) * amp;
            transform.localRotation = baseRot * Quaternion.Euler(0, Mathf.Sin(t * 0.5f) * sway, Mathf.Sin(t) * sway * 0.4f);
        }
    }

    /// <summary>Open world part 3: festival plaza (stage, crowd, food stalls), lake, story contacts with dialogue, home and bar interiors.</summary>
    public partial class OpenWorldMode
    {
        // interior rooms live high in the sky, far from the city
        static readonly Vector3 HomeC = new Vector3(2500f, 900f, 2500f), BarC = new Vector3(2600f, 900f, 2500f);
        Vector3 returnPos; bool introShown;
        List<Material> homeWalls = new List<Material>();
        GameObject dlg;

        void Teleport(Vector3 p)
        {
            hero.cc.enabled = false; hero.transform.position = p; hero.cc.enabled = true;
        }

        void BuildWorld3(Transform t)
        {
            // ---------- lake
            float wr = Jungle.LakeR + 10f;
            Prim.Make(PrimitiveType.Cylinder, t, new Vector3(Jungle.LakeC.x, Jungle.WaterY, Jungle.LakeC.y), new Vector3(wr * 2f, 0.02f, wr * 2f), Mats.Lit(new Color(0.08f, 0.32f, 0.5f), 0.95f, 0.1f), false, "Lake");
            // ---------- festival plaza south of the city
            float ext = H * P + RW / 2f;
            Vector3 pc = new Vector3(-60f, 0f, -(ext + 60f));
            pc.y = terrain != null ? terrain.SampleHeight(pc) : 0f;
            Prim.Make(PrimitiveType.Cylinder, t, pc + Vector3.up * 0.1f, new Vector3(60f, 0.2f, 60f), Mats.Lit(new Color(0.45f, 0.45f, 0.5f), 0.4f, 0f), true, "Plaza");
            Vector3 sp = pc + Vector3.up * 0.2f;
            Prim.Make(PrimitiveType.Cube, t, sp + new Vector3(0, 0.6f, 12f), new Vector3(16f, 1.2f, 8f), Mats.Lit(new Color(0.1f, 0.08f, 0.16f), 0.6f, 0.3f), true, "Stage");
            GameObject screen = Prim.Make(PrimitiveType.Cube, t, sp + new Vector3(0, 5f, 15.8f), new Vector3(16f, 7f, 0.4f), Mats.Glow(new Color(0.7f, 0.2f, 1f, 0.8f)), false, "StageScreen");
            screen.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            for (int sx = -1; sx <= 1; sx += 2)
                Prim.Make(PrimitiveType.Cube, t, sp + new Vector3(sx * 8.5f, 4f, 14f), new Vector3(0.6f, 8f, 0.6f), Mats.Glow(new Color(0.2f, 0.9f, 1f, 0.9f)), false, "StagePillar");
            AddSpot(t, "RUNAK LIVE", sp + new Vector3(0, 0, 7f), 9, new Color(0.8f, 0.3f, 1f), false);
            Color[] cl = { new Color(1f, 0.4f, 0.7f), new Color(0.4f, 0.8f, 1f), new Color(1f, 0.85f, 0.3f), new Color(0.7f, 1f, 0.5f), new Color(0.9f, 0.5f, 1f) };
            for (int i = 0; i < 5; i++)
            {
                GameObject d = Models.Human(t, cl[i], new Color(0.15f, 0.12f, 0.25f), new Color(0.95f, 0.8f, 0.7f), cl[(i + 2) % 5] * 0.6f, 1f);
                d.transform.position = sp + new Vector3(-6f + i * 3f, 1.2f, 12f);
                d.transform.rotation = Quaternion.Euler(0, 180, 0);
                Dancer dn = d.AddComponent<Dancer>(); dn.speed = 7f; dn.amp = 0.15f; dn.sway = 4f;
                d.GetComponent<PuppetRig>().loop = 7 + 13 * (i % 8);
            }
            for (int i = 0; i < 14; i++)
            {
                GameObject d = Models.Human(t, new Color((float)rnd.NextDouble(), (float)rnd.NextDouble(), (float)rnd.NextDouble()), new Color(0.15f, 0.15f, 0.2f), new Color(0.9f, 0.75f, 0.65f), new Color(0.1f, 0.08f, 0.06f), 0.95f + (float)rnd.NextDouble() * 0.15f);
                d.transform.position = sp + new Vector3(-9f + (i % 7) * 3f + (float)rnd.NextDouble(), 0, 3f - (i / 7) * 3f);
                d.transform.rotation = Quaternion.Euler(0, 0, 0);
                Dancer dn = d.AddComponent<Dancer>(); dn.speed = 5f; dn.amp = 0.05f; dn.sway = 3f;
                d.GetComponent<PuppetRig>().loop = (i % 2 == 0 ? 2 : 3) + 13 * (i % 8);
            }
            // food stalls with steam
            for (int i = 0; i < 4; i++)
            {
                Vector3 fp = sp + new Vector3(-24f + i * 10f, 0, -14f);
                Prim.Make(PrimitiveType.Cube, t, fp + new Vector3(0, 0.55f, 0), new Vector3(4f, 1.1f, 1.6f), Mats.Lit(new Color(0.55f, 0.35f, 0.2f), 0.3f, 0f), true, "Counter");
                Prim.Make(PrimitiveType.Cube, t, fp + new Vector3(0, 2.6f, 0), new Vector3(4.4f, 0.15f, 2.2f), Mats.Lit(i % 2 == 0 ? new Color(0.85f, 0.15f, 0.1f) : new Color(0.95f, 0.75f, 0.1f), 0.3f, 0f), false, "Awning");
                for (int sx = -1; sx <= 1; sx += 2) Prim.Make(PrimitiveType.Cylinder, t, fp + new Vector3(sx * 2f, 1.3f, -0.9f), new Vector3(0.1f, 1.3f, 0.1f), Mats.Lit(new Color(0.2f, 0.2f, 0.2f), 0.3f, 0.5f), false, "Pole");
                GameObject vend = Models.Human(t, new Color(0.95f, 0.95f, 0.95f), new Color(0.2f, 0.2f, 0.25f), new Color(0.9f, 0.75f, 0.65f), new Color(0.1f, 0.08f, 0.06f), 1f);
                vend.transform.position = fp + new Vector3(0, 0, 1.4f); vend.transform.rotation = Quaternion.Euler(0, 180, 0);
                vend.AddComponent<Dancer>().amp = 0.03f;
                GameObject st = new GameObject("Steam");
                st.transform.SetParent(t, false); st.transform.position = fp + new Vector3(0.8f, 1.2f, 0); st.transform.rotation = Quaternion.Euler(-90, 0, 0);
                ParticleSystem ps = st.AddComponent<ParticleSystem>();
                ParticleSystem.MainModule mm = ps.main;
                mm.startLifetime = 2.2f; mm.startSpeed = 0.9f; mm.startSize = 0.9f; mm.startColor = new Color(1, 1, 1, 0.18f); mm.gravityModifier = -0.03f;
                ParticleSystem.EmissionModule em = ps.emission; em.rateOverTime = 7f;
                ParticleSystem.ShapeModule sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 12f; sh.radius = 0.2f;
                st.GetComponent<ParticleSystemRenderer>().sharedMaterial = Mats.Glow(new Color(1f, 1f, 1f, 0.2f));
            }
            AddSpot(t, "FOOD STALL (20)", sp + new Vector3(-9f, 0, -11.5f), 7, new Color(1f, 0.7f, 0.2f), false);
            // ---------- story contacts, home and bar doors
            AddSpot(t, "CONTACT: MISAKI", new Vector3(-9f, 0f, -9f), 3, new Color(1f, 0.3f, 0.5f));
            AddSpot(t, "CONTACT: KAITO", new Vector3(-P + 9f, 0f, -P + 9f), 3, new Color(0.3f, 0.6f, 1f));
            AddSpot(t, "CONTACT: REI", new Vector3(P + 9f, 0f, P - 9f), 3, new Color(0.6f, 1f, 0.5f));
            AddSpot(t, "HOME", new Vector3(-9f, 0f, 9f), 4, new Color(0.9f, 0.9f, 0.4f));
            AddSpot(t, "BAR", new Vector3(P + 9f, 0f, -9f), 5, new Color(0.2f, 1f, 0.9f));
            BuildRoom(t, HomeC, true);
            BuildRoom(t, BarC, false);
        }

        void BuildRoom(Transform t, Vector3 c, bool home)
        {
            float S = 16f, Hh = 5f;
            Material floorM = Mats.Lit(home ? new Color(0.55f, 0.4f, 0.28f) : new Color(0.08f, 0.1f, 0.14f), 0.6f, 0.1f);
            Material wallM = Mats.Lit(home ? new Color(0.85f, 0.8f, 0.7f) : new Color(0.1f, 0.14f, 0.2f), 0.2f, 0f);
            if (home) homeWalls.Add(wallM);
            Prim.Make(PrimitiveType.Cube, t, c + new Vector3(0, -0.25f, 0), new Vector3(S, 0.5f, S), floorM, true, "Floor");
            Prim.Make(PrimitiveType.Cube, t, c + new Vector3(0, Hh + 0.25f, 0), new Vector3(S, 0.5f, S), wallM, true, "Ceiling");
            Prim.Make(PrimitiveType.Cube, t, c + new Vector3(0, Hh / 2f, S / 2f), new Vector3(S, Hh, 0.5f), wallM, true, "WallN");
            Prim.Make(PrimitiveType.Cube, t, c + new Vector3(0, Hh / 2f, -S / 2f), new Vector3(S, Hh, 0.5f), wallM, true, "WallS");
            Prim.Make(PrimitiveType.Cube, t, c + new Vector3(S / 2f, Hh / 2f, 0), new Vector3(0.5f, Hh, S), wallM, true, "WallE");
            Prim.Make(PrimitiveType.Cube, t, c + new Vector3(-S / 2f, Hh / 2f, 0), new Vector3(0.5f, Hh, S), wallM, true, "WallW");
            GameObject lamp = Prim.Make(PrimitiveType.Cube, t, c + new Vector3(0, Hh - 0.1f, 0), new Vector3(6f, 0.1f, 6f), Mats.Glow(home ? new Color(1f, 0.95f, 0.8f, 1f) : new Color(0.6f, 0.2f, 1f, 1f)), false, "CeilingLight");
            lamp.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            GameObject pl = new GameObject("RoomLight");
            pl.transform.SetParent(t, false); pl.transform.position = c + Vector3.up * (Hh - 1f);
            Light lt = pl.AddComponent<Light>(); lt.type = LightType.Point; lt.range = 22f; lt.intensity = 1.1f; lt.color = home ? new Color(1f, 0.92f, 0.8f) : new Color(0.7f, 0.5f, 1f);
            lt.shadows = LightShadows.None;
            Material wood = Mats.Lit(new Color(0.4f, 0.26f, 0.15f), 0.3f, 0f);
            if (home)
            {
                Prim.Make(PrimitiveType.Cube, t, c + new Vector3(-5f, 0.5f, 5f), new Vector3(3f, 1f, 4.4f), Mats.Lit(new Color(0.9f, 0.9f, 0.95f), 0.2f, 0f), true, "Bed");
                Prim.Make(PrimitiveType.Cube, t, c + new Vector3(-5f, 1.05f, 6.6f), new Vector3(2.6f, 0.3f, 1f), Mats.Lit(new Color(0.9f, 0.4f, 0.5f), 0.2f, 0f), false, "Pillow");
                Prim.Make(PrimitiveType.Cube, t, c + new Vector3(4f, 0.45f, 5f), new Vector3(4.5f, 0.9f, 1.8f), Mats.Lit(new Color(0.3f, 0.4f, 0.7f), 0.2f, 0f), true, "Sofa");
                Prim.Make(PrimitiveType.Cube, t, c + new Vector3(4f, 0.25f, 2.3f), new Vector3(2.4f, 0.5f, 1.2f), wood, true, "Table");
                Prim.Make(PrimitiveType.Cube, t, c + new Vector3(4f, 1.6f, 7.7f), new Vector3(4f, 2.2f, 0.12f), Mats.Glow(new Color(0.3f, 0.6f, 1f, 1f)), false, "TV");
                Prim.Make(PrimitiveType.Cylinder, t, c + new Vector3(-7f, 0.5f, -6.5f), new Vector3(0.7f, 0.5f, 0.7f), Mats.Lit(new Color(0.5f, 0.3f, 0.2f), 0.2f, 0f), false, "Pot");
                Prim.Make(PrimitiveType.Sphere, t, c + new Vector3(-7f, 1.6f, -6.5f), new Vector3(1.6f, 1.8f, 1.6f), Mats.Lit(new Color(0.15f, 0.6f, 0.25f), 0.2f, 0f), false, "Plant");
                Prim.Make(PrimitiveType.Cube, t, c + new Vector3(-7.7f, 2.6f, 0), new Vector3(0.1f, 2.2f, 5f), Mats.Glow(new Color(0.6f, 0.85f, 1f, 1f)), false, "Window");
                AddSpot(t, "DECORATE ROOM (100)", c + new Vector3(0, 0, 0), 8, new Color(0.9f, 0.6f, 1f), false);
            }
            else
            {
                Prim.Make(PrimitiveType.Cube, t, c + new Vector3(0, 0.6f, 4f), new Vector3(10f, 1.2f, 1.2f), wood, true, "Counter");
                for (int r = 0; r < 2; r++)
                {
                    Prim.Make(PrimitiveType.Cube, t, c + new Vector3(0, 1.8f + r * 1.1f, 7.5f), new Vector3(11f, 0.1f, 0.6f), wood, false, "Shelf");
                    for (int b = 0; b < 16; b++)
                        Prim.Make(PrimitiveType.Cylinder, t, c + new Vector3(-5f + b * 0.65f, 2.05f + r * 1.1f, 7.5f), new Vector3(0.22f, 0.3f, 0.22f), Mats.Glow(new Color(Mathf.Abs(Mathf.Sin(b * 1.7f + r)), Mathf.Abs(Mathf.Sin(b * 0.9f)), Mathf.Abs(Mathf.Cos(b * 1.3f)), 0.9f)), false, "Bottle");
                }
                for (int i = 0; i < 5; i++)
                    Prim.Make(PrimitiveType.Cylinder, t, c + new Vector3(-4f + i * 2f, 0.45f, 2.7f), new Vector3(0.6f, 0.45f, 0.6f), Mats.Lit(new Color(0.8f, 0.1f, 0.2f), 0.3f, 0f), false, "Stool");
                GameObject sign = Prim.Make(PrimitiveType.Cube, t, c + new Vector3(0, 4f, 7.7f), new Vector3(6f, 0.6f, 0.1f), Mats.Glow(new Color(0.2f, 1f, 0.9f, 1f)), false, "NeonSign");
                sign.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                GameObject bt = Models.Human(t, new Color(0.1f, 0.1f, 0.12f), new Color(0.1f, 0.1f, 0.12f), new Color(0.9f, 0.75f, 0.65f), new Color(0.1f, 0.08f, 0.06f), 1f);
                bt.transform.position = c + new Vector3(0, 0, 5.4f); bt.transform.rotation = Quaternion.Euler(0, 180, 0);
                bt.AddComponent<Dancer>().amp = 0.02f;
                Prim.Make(PrimitiveType.Cube, t, c + new Vector3(-5f, 0.45f, -4f), new Vector3(2f, 0.9f, 3.5f), Mats.Lit(new Color(0.5f, 0.1f, 0.5f), 0.2f, 0f), true, "Booth");
            }
            AddSpot(t, home ? "LEAVE HOME" : "LEAVE BAR", c + new Vector3(0, 0, -6.5f), 6, new Color(1f, 0.4f, 0.4f), false);
        }

        // ------------------------------------------------------------ dialogue
        void CloseDialogue() { if (dlg != null) Object.Destroy(dlg); dlg = null; }

        void ShowDialogue(string speaker, string[] lines, System.Action done)
        {
            CloseDialogue();
            int idx = 0;
            dlg = UI.Rect(g.ui.transform, "dialogue", Vector2.zero, Vector2.one).gameObject;
            UI.Panel(dlg.transform, UI.V(0.06f, 0.04f), UI.V(0.94f, 0.34f), new Color(0.04f, 0.05f, 0.12f, 0.92f), "Box");
            UI.Panel(dlg.transform, UI.V(0.06f, 0.30f), UI.V(0.30f, 0.38f), new Color(0.9f, 0.3f, 0.55f, 0.95f), "NameTag");
            UI.Label(dlg.transform, speaker, 34, TextAnchor.MiddleCenter, UI.V(0.06f, 0.30f), UI.V(0.30f, 0.38f), Color.white);
            Text body = UI.Label(dlg.transform, lines[0], 38, TextAnchor.UpperLeft, UI.V(0.08f, 0.10f), UI.V(0.84f, 0.29f), Color.white);
            Button nb = UI.Btn(dlg.transform, "NEXT", UI.V(0.84f, 0.06f), UI.V(0.93f, 0.16f), new Color(0.2f, 0.7f, 0.9f), null, 28);
            nb.onClick.AddListener(() =>
            {
                idx++;
                if (idx >= lines.Length) { CloseDialogue(); if (done != null) done(); }
                else body.text = lines[idx];
            });
        }

        static readonly string[][] ContactLines =
        {
            new[] { "You made it. The streets are not safe tonight.", "Gangs from every corner of the world are fighting over this city.", "Take them down with your katana, and do not let them get away." },
            new[] { "Heard you swing like a legend between the towers.", "A crew is hiding in the next district. Go and shut them down.", "Be fast. The city will not wait." },
            new[] { "The boss has finally shown his face.", "Beat his guards, then beat him. Use your grab to tie them up.", "Come back and I will pay you well." }
        };

        void TalkTo(Spot s)
        {
            int k = s.name.Contains("MISAKI") ? 0 : (s.name.Contains("KAITO") ? 1 : 2);
            string who = s.name.Replace("CONTACT: ", "");
            ShowDialogue(who, ContactLines[(k + Save.story) % 3], () =>
            {
                if (cState == 0) { cNext = 0f; Say("NEW CRIME INCOMING", 1.5f); }
                else Say("FINISH YOUR CURRENT CRIME FIRST", 1.8f);
            });
        }

        void EatAtStall()
        {
            if (Save.coins < 20) { Say("NOT ENOUGH COINS", 1.2f); return; }
            Save.coins -= 20; Save.Commit();
            hero.hp = hero.maxHp; hero.energy = 1f;
            Say("DELICIOUS! HP AND POWER FULL", 1.8f); Sfx.Coin();
        }

        void DecorateRoom()
        {
            if (Save.coins < 100) { Say("NOT ENOUGH COINS", 1.2f); return; }
            Save.coins -= 100; Save.Commit();
            Color c = Pal.Paints[rnd.Next(Pal.Paints.Length)];
            foreach (Material m in homeWalls) m.color = Color.Lerp(c, Color.white, 0.55f);
            Sfx.Coin();
        }

        void TickWorld3()
        {
            if (!introShown && onFoot && hero != null && !riding)
            {
                introShown = true;
                if (PlayerPrefs.GetInt("ow_intro", 0) == 0)
                {
                    PlayerPrefs.SetInt("ow_intro", 1); PlayerPrefs.Save();
                    ShowDialogue("MISAKI", new[] { "Welcome to the city, hero.", "Swing between buildings, fight the gangs, and visit the lake, plaza, bar and your home.", "Find my marker on the map when you want a mission." }, null);
                }
            }
        }
    }
}
