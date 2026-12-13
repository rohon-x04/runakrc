using UnityEngine;
using UnityEngine.UI;

namespace RunakRC
{
    public class MenuMode : Mode
    {
        Transform menuP, careerP, garageP, quickP;
        Text coinTxt;
        Transform showroom;
        LookPad look;
        int viewCar;
        Text carName, carTag, carStatsTxt, buyLbl;
        Button buyBtn;
        Text[] upTxt = new Text[3];
        static readonly string[] UpName = { "ENGINE", "TURBO", "GRIP" };
        static readonly Color Bg = new Color(0.05f, 0.04f, 0.12f, 0.78f);
        static readonly Color Btn1 = new Color(0.55f, 0.2f, 0.95f, 0.95f);
        static readonly Color Btn2 = new Color(0.1f, 0.5f, 0.85f, 0.95f);
        static readonly Color Btn3 = new Color(0.9f, 0.2f, 0.45f, 0.95f);
        static readonly Color Grey = new Color(0.25f, 0.25f, 0.32f, 0.95f);

        public override void Begin(Game game)
        {
            base.Begin(game);
            g.Theme(new Color(0.07f, 0.03f, 0.16f), new Color(0.07f, 0.03f, 0.16f), 0.01f, new Color(0.45f, 0.4f, 0.6f), new Color(1f, 0.85f, 0.7f), 1.2f, new Vector3(40, -30, 0));
            // showroom
            showroom = Game.Child(root.transform, "Showroom");
            GameObject disc = Prim.Make(PrimitiveType.Cylinder, showroom, new Vector3(0, -0.1f, 0), new Vector3(9, 0.1f, 9), Mats.Lit(new Color(0.12f, 0.1f, 0.2f), 0.7f, 0.3f));
            Prim.Make(PrimitiveType.Cylinder, showroom, new Vector3(0, -0.04f, 0), new Vector3(9.4f, 0.03f, 9.4f), Mats.Unlit(Pal.Pink));
            viewCar = Save.sel;
            g.rig.orbit = true;
            g.rig.orbitCenter = Vector3.zero;
            SpawnShowCar();

            Transform ui = g.ui.transform;
            look = UI.Look(ui, Vector2.zero, Vector2.one);
            coinTxt = UI.Label(ui, "", 40, TextAnchor.MiddleRight, UI.V(0.55f, 0.92f), UI.V(0.98f, 1f), Pal.Gold);
            menuP = UI.Rect(ui, "menu", Vector2.zero, Vector2.one);
            careerP = UI.Rect(ui, "career", Vector2.zero, Vector2.one);
            garageP = UI.Rect(ui, "garage", Vector2.zero, Vector2.one);
            quickP = UI.Rect(ui, "quick", Vector2.zero, Vector2.one);
            BuildMenu(); BuildCareer(); BuildGarage(); BuildQuick();
            Show(menuP);
        }

        public override void Tick(float dt)
        {
            if (look == null) return;
            g.rig.OrbitDrag(look.delta);
            look.delta = Vector2.zero;
            try
            {
                float z = Input.mouseScrollDelta.y * 0.8f;
                if (Input.touchCount == 2)
                {
                    Touch a = Input.GetTouch(0), b = Input.GetTouch(1);
                    float prev = ((a.position - a.deltaPosition) - (b.position - b.deltaPosition)).magnitude;
                    float now = (a.position - b.position).magnitude;
                    z += (now - prev) * 0.02f;
                }
                g.rig.OrbitZoom(z);
            }
            catch { }
        }

        void Show(Transform p)
        {
            menuP.gameObject.SetActive(p == menuP);
            careerP.gameObject.SetActive(p == careerP);
            garageP.gameObject.SetActive(p == garageP);
            quickP.gameObject.SetActive(p == quickP);
            coinTxt.text = "🪙 " + Save.coins + "    💎 " + Save.gems;
            coinTxt.text = "COINS " + Save.coins + "    GEMS " + Save.gems;
            if (p == garageP) RefreshGarage();
            if (p == careerP) BuildCareer();
        }

        void SpawnShowCar()
        {
            for (int i = showroom.childCount - 1; i >= 0; i--)
                if (showroom.GetChild(i).name != "Cylinder") Object.Destroy(showroom.GetChild(i).gameObject);
            CarVisual v;
            GameObject c = CarBuilder.Build(Cars.All[viewCar], Pal.Paints[Save.paint[viewCar] % Pal.Paints.Length], out v);
            c.transform.SetParent(showroom, false);
            c.transform.localPosition = Vector3.zero;
            c.transform.localRotation = Quaternion.Euler(0, -35, 0);
        }

        // ---------------- main menu
        void BuildMenu()
        {
            Transform p = menuP;
            UI.Label(p, "RUNAK RC", 140, TextAnchor.MiddleLeft, UI.V(0.05f, 0.72f), UI.V(0.6f, 0.95f), Pal.Cyan);
            UI.Label(p, "STREET RACING  -  DRIFT  -  OPEN WORLD", 34, TextAnchor.MiddleLeft, UI.V(0.055f, 0.66f), UI.V(0.6f, 0.73f), Color.white);
            UI.Btn(p, "CAREER", UI.V(0.05f, 0.46f), UI.V(0.32f, 0.60f), Btn1, () => Show(careerP), 54);
            UI.Btn(p, "QUICK RACE", UI.V(0.05f, 0.30f), UI.V(0.32f, 0.44f), Btn2, () => Show(quickP), 48);
            UI.Btn(p, "OPEN WORLD", UI.V(0.34f, 0.46f), UI.V(0.61f, 0.60f), Btn3, () => g.Go(new OpenWorldMode()), 48);
            UI.Btn(p, "GARAGE", UI.V(0.34f, 0.30f), UI.V(0.61f, 0.44f), Grey, () => Show(garageP), 48);
            bool can = Save.daily != System.DateTime.Now.ToString("yyyyMMdd");
            Button d = UI.Btn(p, can ? "DAILY BONUS +100" : "BONUS CLAIMED", UI.V(0.05f, 0.14f), UI.V(0.32f, 0.26f), can ? new Color(0.9f, 0.7f, 0.1f, 0.95f) : Grey, null, 34);
            d.onClick.AddListener(() =>
            {
                if (Save.daily == System.DateTime.Now.ToString("yyyyMMdd")) return;
                Save.daily = System.DateTime.Now.ToString("yyyyMMdd");
                Save.coins += 100; Save.Commit(); Sfx.Coin(); Show(menuP);
                d.GetComponentInChildren<Text>().text = "BONUS CLAIMED";
            });
            Button hb = UI.Btn(p, "", UI.V(0.34f, 0.14f), UI.V(0.61f, 0.26f), Grey, null, 32);
            Text hl = hb.GetComponentInChildren<Text>();
            hl.text = "HERO: " + Hero.Roster()[Save.hero % Hero.Roster().Count].ToUpper().Replace("HERO_", "");
            hb.onClick.AddListener(() => { Save.hero = (Save.hero + 1) % Hero.Roster().Count; Save.Commit(); hl.text = "HERO: " + Hero.Roster()[Save.hero].ToUpper().Replace("HERO_", ""); });
            UI.Label(p, "Races " + Save.races + "   Wins " + Save.wins + "   Missions " + Save.missions, 30, TextAnchor.MiddleLeft, UI.V(0.05f, 0.04f), UI.V(0.6f, 0.12f), new Color(1, 1, 1, 0.6f));
        }

        // ---------------- career
        void BuildCareer()
        {
            UI.Clear(careerP);
            Transform p = careerP;
            UI.Panel(p, Vector2.zero, Vector2.one, Bg);
            UI.Label(p, "CAREER", 80, TextAnchor.MiddleLeft, UI.V(0.04f, 0.86f), UI.V(0.5f, 0.98f), Pal.Cyan);
            UI.Btn(p, "BACK", UI.V(0.84f, 0.88f), UI.V(0.97f, 0.97f), Grey, () => Show(menuP), 36);
            string[] tn = { "NEON CITY", "SAKURA RUN", "HAUNTED NIGHT" };
            for (int t = 0; t < 3; t++)
            {
                UI.Label(p, tn[t], 40, TextAnchor.MiddleLeft, UI.V(0.04f, 0.70f - t * 0.27f), UI.V(0.3f, 0.78f - t * 0.27f), Pal.Gold);
                for (int k = 0; k < 5; k++)
                {
                    int idx = t * 5 + k;
                    LevelDef L = Career.Levels[idx];
                    bool unlocked = idx == 0 || Save.stars[idx - 1] > 0;
                    string s = new string('*', Save.stars[idx]);
                    float x0 = 0.04f + k * 0.186f;
                    string label = (idx + 1) + "\n" + L.ModeName + "\n" + (unlocked ? (s.Length > 0 ? s : "-") : "LOCKED");
                    int cap = idx;
                    UI.Btn(p, label, UI.V(x0, 0.56f - t * 0.27f), UI.V(x0 + 0.17f, 0.70f - t * 0.27f), unlocked ? Btn1 : Grey, () =>
                    {
                        if (!(cap == 0 || Save.stars[cap - 1] > 0)) return;
                        g.Go(new RaceMode(Career.Levels[cap]));
                    }, 28);
                }
            }
        }

        // ---------------- quick race
        void BuildQuick()
        {
            Transform p = quickP;
            UI.Panel(p, Vector2.zero, Vector2.one, Bg);
            UI.Label(p, "QUICK RACE", 80, TextAnchor.MiddleLeft, UI.V(0.04f, 0.86f), UI.V(0.5f, 0.98f), Pal.Cyan);
            UI.Btn(p, "BACK", UI.V(0.84f, 0.88f), UI.V(0.97f, 0.97f), Grey, () => Show(menuP), 36);
            string[] tn = { "NEON CITY", "SAKURA RUN", "HAUNTED NIGHT" };
            for (int t = 0; t < 3; t++)
            {
                int tt = t;
                float best = Save.bestLap[t];
                UI.Btn(p, tn[t] + "\nBest lap " + (best > 0 ? Game.Time2(best) : "--"), UI.V(0.06f + t * 0.3f, 0.35f), UI.V(0.33f + t * 0.3f, 0.7f), Btn2, () =>
                {
                    g.Go(new RaceMode(new LevelDef { index = -1, track = tt, mode = 0, laps = 3, rivals = 3, aiTop = 46 + tt * 4, goals = new int[] { 3, 2, 1 } }));
                }, 40);
            }
        }

        // ---------------- garage
        void BuildGarage()
        {
            Transform p = garageP;
            UI.Panel(p, UI.V(0.62f, 0f), UI.V(1f, 1f), Bg);
            UI.Label(p, "DRAG TO ROTATE 360    PINCH TO ZOOM", 28, TextAnchor.MiddleLeft, UI.V(0.03f, 0.03f), UI.V(0.6f, 0.1f), new Color(1, 1, 1, 0.7f));
            UI.Btn(p, "BACK", UI.V(0.02f, 0.88f), UI.V(0.14f, 0.97f), Grey, () => { viewCar = Save.sel; SpawnShowCar(); Show(menuP); }, 36);
            UI.Btn(p, "<", UI.V(0.02f, 0.45f), UI.V(0.08f, 0.58f), Grey, () => { viewCar = (viewCar + 7) % 8; SpawnShowCar(); RefreshGarage(); }, 60);
            UI.Btn(p, ">", UI.V(0.54f, 0.45f), UI.V(0.6f, 0.58f), Grey, () => { viewCar = (viewCar + 1) % 8; SpawnShowCar(); RefreshGarage(); }, 60);
            carName = UI.Label(p, "", 60, TextAnchor.MiddleLeft, UI.V(0.64f, 0.88f), UI.V(0.99f, 0.98f), Color.white);
            carTag = UI.Label(p, "", 28, TextAnchor.MiddleLeft, UI.V(0.64f, 0.82f), UI.V(0.99f, 0.89f), new Color(1, 1, 1, 0.7f));
            carStatsTxt = UI.Label(p, "", 30, TextAnchor.UpperLeft, UI.V(0.64f, 0.63f), UI.V(0.99f, 0.81f), Pal.Cyan);
            UI.Btn(p, "TURN CAR 180", UI.V(0.14f, 0.88f), UI.V(0.32f, 0.97f), Grey, () =>
            {
                string k = "yaw_" + Cars.All[viewCar].id;
                PlayerPrefs.SetFloat(k, (PlayerPrefs.GetFloat(k, 0f) + 180f) % 360f);
                PlayerPrefs.Save();
                SpawnShowCar();
            }, 24);
            buyBtn = UI.Btn(p, "", UI.V(0.64f, 0.50f), UI.V(0.98f, 0.61f), Btn3, OnBuy, 40);
            buyLbl = buyBtn.GetComponentInChildren<Text>();
            for (int i = 0; i < Pal.Paints.Length; i++)
            {
                int pi = i;
                float x = 0.64f + i * 0.034f;
                UI.Btn(p, "", UI.V(x, 0.42f), UI.V(x + 0.03f, 0.48f), Pal.Paints[i], () =>
                {
                    if (!Save.Owns(viewCar)) return;
                    Save.paint[viewCar] = pi; Save.Commit(); SpawnShowCar();
                }, 10);
            }
            for (int k = 0; k < 3; k++)
            {
                int kk = k;
                float y = 0.30f - k * 0.1f;
                upTxt[k] = UI.Label(p, "", 30, TextAnchor.MiddleLeft, UI.V(0.64f, y), UI.V(0.84f, y + 0.09f), Color.white);
                UI.Btn(p, "UPGRADE", UI.V(0.85f, y + 0.005f), UI.V(0.99f, y + 0.085f), Btn2, () => OnUpgrade(kk), 26);
            }
        }

        void RefreshGarage()
        {
            CarSpec s = Cars.All[viewCar];
            carName.text = s.name.ToUpper();
            carTag.text = s.tag;
            CarStats st = Cars.Stats(viewCar);
            carStatsTxt.text = "TOP SPEED  " + Mathf.RoundToInt(st.top * 3.6f * 1.15f) + " km/h\nACCEL  " + st.accel.ToString("0.0") + "\nDRIFT  " + st.driftGrip.ToString("0.00");
            if (Save.Owns(viewCar))
            {
                bool sel = Save.sel == viewCar;
                buyLbl.text = sel ? "SELECTED" : "SELECT";
            }
            else buyLbl.text = "BUY  " + s.price + (s.gems ? " GEMS" : " COINS");
            for (int k = 0; k < 3; k++)
            {
                int lv = Save.Up(viewCar, k);
                upTxt[k].text = UpName[k] + "  " + lv + "/5\n" + (lv >= 5 ? "MAX" : (200 * (lv + 1)) + " coins");
            }
            coinTxt.text = "COINS " + Save.coins + "    GEMS " + Save.gems;
        }

        void OnBuy()
        {
            CarSpec s = Cars.All[viewCar];
            if (Save.Owns(viewCar)) { Save.sel = viewCar; Save.Commit(); RefreshGarage(); return; }
            if (s.gems) { if (Save.gems < s.price) { Sfx.Crash(0.4f); return; } Save.gems -= s.price; }
            else { if (Save.coins < s.price) { Sfx.Crash(0.4f); return; } Save.coins -= s.price; }
            Save.owned |= 1 << viewCar; Save.sel = viewCar; Save.Commit(); Sfx.Win();
            RefreshGarage();
        }

        void OnUpgrade(int k)
        {
            if (!Save.Owns(viewCar)) return;
            int lv = Save.Up(viewCar, k);
            if (lv >= 5) return;
            int cost = 200 * (lv + 1);
            if (Save.coins < cost) { Sfx.Crash(0.4f); return; }
            Save.coins -= cost; Save.SetUp(viewCar, k, lv + 1); Save.Commit(); Sfx.Coin();
            RefreshGarage();
        }
    }
}
