using UnityEngine;
using UnityEngine.UI;

namespace RunakRC
{
    /// <summary>Hero roster: pick a hero, buy suits, upgrade stats. 360 view by dragging.</summary>
    public class HeroesMode : Mode
    {
        LookPad look;
        Hero model;
        Text title, info, coinTxt;
        Text[] upTxt = new Text[4];
        Text suitTxt; Button suitBtn;
        int view;
        static readonly string[] UpName = { "HEALTH", "KATANA DAMAGE", "POWER REGEN", "SWING SPEED" };
        static readonly string[] SuitName = { "CLASSIC", "CRIMSON", "GOLD", "EMERALD", "NEON", "COBALT", "VIOLET", "PINK", "SNOW", "SHADOW" };

        public override void Begin(Game game)
        {
            base.Begin(game);
            g.Theme(new Color(0.07f, 0.03f, 0.16f), new Color(0.07f, 0.03f, 0.16f), 0.01f, new Color(0.5f, 0.45f, 0.65f), new Color(1f, 0.85f, 0.7f), 1.2f, new Vector3(40, -30, 0));
            Transform s = Game.Child(root.transform, "Stage");
            Prim.Make(PrimitiveType.Cylinder, s, new Vector3(0, -0.1f, 0), new Vector3(5, 0.1f, 5), Mats.Lit(new Color(0.12f, 0.1f, 0.2f), 0.7f, 0.3f));
            Prim.Make(PrimitiveType.Cylinder, s, new Vector3(0, -0.04f, 0), new Vector3(5.3f, 0.03f, 5.3f), Mats.Unlit(Pal.Cyan));
            g.rig.orbit = true;
            g.rig.orbitCenter = new Vector3(0, 1f, 0);
            g.rig.orbitDist = 4.6f; g.rig.orbitPitch = 8f; g.rig.orbitIdle = 14f;
            view = Save.hero % Hero.Roster().Count;
            Transform ui = g.ui.transform;
            look = UI.Look(ui, Vector2.zero, Vector2.one);
            UI.Panel(ui, UI.V(0.52f, 0.04f), UI.V(0.99f, 0.9f), new Color(0.05f, 0.04f, 0.12f, 0.8f), "Side");
            UI.Label(ui, "HEROES", 70, TextAnchor.MiddleLeft, UI.V(0.03f, 0.88f), UI.V(0.45f, 1f), Pal.Cyan);
            coinTxt = UI.Label(ui, "", 38, TextAnchor.MiddleRight, UI.V(0.55f, 0.92f), UI.V(0.82f, 1f), Pal.Gold);
            title = UI.Label(ui, "", 52, TextAnchor.MiddleCenter, UI.V(0.54f, 0.78f), UI.V(0.97f, 0.88f), Color.white);
            info = UI.Label(ui, "", 28, TextAnchor.MiddleCenter, UI.V(0.54f, 0.72f), UI.V(0.97f, 0.78f), new Color(1, 1, 1, 0.8f));
            UI.Btn(ui, "<", UI.V(0.03f, 0.40f), UI.V(0.10f, 0.55f), new Color(0.25f, 0.25f, 0.32f, 0.9f), () => Pick(view - 1), 50);
            UI.Btn(ui, ">", UI.V(0.40f, 0.40f), UI.V(0.47f, 0.55f), new Color(0.25f, 0.25f, 0.32f, 0.9f), () => Pick(view + 1), 50);
            UI.Btn(ui, "USE HERO", UI.V(0.12f, 0.06f), UI.V(0.38f, 0.17f), new Color(0.2f, 0.7f, 0.4f, 0.95f), () => { Save.hero = view; Save.Commit(); Sfx.Coin(); Refresh(); }, 34);
            UI.Btn(ui, "BACK", UI.V(0.84f, 0.92f), UI.V(0.99f, 1f), new Color(0.25f, 0.25f, 0.32f, 0.95f), () => g.Go(new MenuMode()), 30);
            // suits
            UI.Label(ui, "SUIT", 30, TextAnchor.MiddleLeft, UI.V(0.55f, 0.64f), UI.V(0.7f, 0.70f), Pal.Gold);
            UI.Btn(ui, "<", UI.V(0.55f, 0.56f), UI.V(0.62f, 0.64f), new Color(0.3f, 0.3f, 0.45f), () => Suit(-1), 36);
            suitTxt = UI.Label(ui, "", 30, TextAnchor.MiddleCenter, UI.V(0.62f, 0.56f), UI.V(0.78f, 0.64f), Color.white);
            UI.Btn(ui, ">", UI.V(0.78f, 0.56f), UI.V(0.85f, 0.64f), new Color(0.3f, 0.3f, 0.45f), () => Suit(1), 36);
            suitBtn = UI.Btn(ui, "", UI.V(0.86f, 0.56f), UI.V(0.98f, 0.64f), new Color(0.9f, 0.6f, 0.1f), SuitAction, 24);
            // upgrades
            for (int i = 0; i < 4; i++)
            {
                int k = i;
                float y = 0.44f - i * 0.1f;
                upTxt[i] = UI.Label(ui, "", 28, TextAnchor.MiddleLeft, UI.V(0.55f, y), UI.V(0.84f, y + 0.09f), Color.white);
                UI.Btn(ui, "UPGRADE", UI.V(0.85f, y), UI.V(0.98f, y + 0.09f), new Color(0.55f, 0.2f, 0.95f, 0.95f), () => Upgrade(k), 22);
            }
            UI.Label(ui, "Gadgets: POWER regen and SWING SPEED are your gadget upgrades.", 22, TextAnchor.MiddleCenter, UI.V(0.53f, 0.05f), UI.V(0.98f, 0.1f), new Color(1, 1, 1, 0.55f));
            Pick(view);
        }

        int suitView;
        void Pick(int i)
        {
            int n = Hero.Roster().Count;
            view = ((i % n) + n) % n;
            if (model != null) Object.Destroy(model.gameObject);
            model = Hero.Spawn(view, new Vector3(0, 0.1f, 0));
            model.transform.SetParent(root.transform, true);
            model.cc.enabled = false;
            model.enabled = false;
            model.transform.rotation = Quaternion.Euler(0, 160f, 0);
            if (model.anim != null) model.anim.Play(model.anim.Find("idle", "stand", "breath"), true);
            suitView = Save.suit;
            Refresh();
        }

        void Suit(int d)
        {
            int n = SuitName.Length;
            suitView = ((suitView + d) % n + n) % n;
            if (model != null) model.ApplySuit(suitView);
            Refresh();
        }

        bool Owns(int s) { return (Save.suits & (1 << s)) != 0; }
        int SuitCost(int s) { return s * 400; }

        void SuitAction()
        {
            if (Owns(suitView)) { Save.suit = suitView; }
            else if (Save.coins >= SuitCost(suitView)) { Save.coins -= SuitCost(suitView); Save.suits |= 1 << suitView; Save.suit = suitView; Sfx.Win(); }
            else { Sfx.Crash(0.3f); return; }
            Save.Commit(); Refresh();
        }

        void Upgrade(int k)
        {
            int lv = Save.hup[k];
            int cost = 300 * (lv + 1);
            if (lv >= 5 || Save.coins < cost) { Sfx.Crash(0.3f); return; }
            Save.coins -= cost; Save.hup[k]++; Save.Commit(); Sfx.Win(); Refresh();
        }

        void Refresh()
        {
            string nm = Hero.Roster()[view].ToUpper().Replace("HERO_", "").Replace("_", " ");
            title.text = nm + (Save.hero == view ? "  (ACTIVE)" : "");
            info.text = "HP " + (100 + 25 * Save.hup[0]) + "   DMG x" + (1f + 0.2f * Save.hup[1]).ToString("0.0") + "   Story " + Save.story + "   Orbs " + Save.orbs;
            coinTxt.text = "COINS " + Save.coins + "  GEMS " + Save.gems;
            suitTxt.text = SuitName[suitView % SuitName.Length];
            suitBtn.GetComponentInChildren<Text>().text = Save.suit == suitView ? "WEARING" : (Owns(suitView) ? "WEAR" : "BUY " + SuitCost(suitView));
            for (int i = 0; i < 4; i++)
            {
                int lv = Save.hup[i];
                upTxt[i].text = UpName[i] + "  Lv " + lv + "/5" + (lv >= 5 ? "" : "  (" + 300 * (lv + 1) + ")");
            }
        }

        public override void Tick(float dt)
        {
            if (look == null) return;
            g.rig.OrbitDrag(look.delta);
            look.delta = Vector2.zero;
            try { g.rig.OrbitZoom(Input.mouseScrollDelta.y * 0.8f); } catch { }
        }
    }
}
