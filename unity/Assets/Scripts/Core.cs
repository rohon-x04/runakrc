using UnityEngine;

namespace RunakRC
{
    public struct CarInput
    {
        public float steer, throttle, brake;
        public bool drift, nitro;
    }

    public class CarSpec
    {
        public string id, name, tag;
        public int price;
        public bool gems;
        public float top, accel, drift, L, W, wr;
        public CarSpec(string id, string name, string tag, int price, bool gems, float top, float accel, float drift, float L, float W, float wr)
        {
            this.id = id; this.name = name; this.tag = tag; this.price = price; this.gems = gems;
            this.top = top; this.accel = accel; this.drift = drift; this.L = L; this.W = W; this.wr = wr;
        }
    }

    public class CarStats
    {
        public float top, accel, driftGrip, nitroPow;
    }

    public static class Cars
    {
        /// <summary>The first PlayerCount entries are the drivable sport cars; the rest are NPC traffic only.</summary>
        public const int PlayerCount = 15;
        public static readonly CarSpec[] All =
        {
            // drivable sport cars (garage, career, quick race, open world)
            new CarSpec("coupe",   "Drift Coupe",   "Built to slide",             0,    false, 55, 33, 1.25f, 4.4f, 1.85f, 0.37f),
            new CarSpec("muscle",  "Muscle GT",     "Heavy hitter, big top end",  1500, false, 58, 34, 0.80f, 4.7f, 2.00f, 0.38f),
            new CarSpec("roadster","Roadster S",    "Low, light and quick",       2500, false, 60, 38, 1.15f, 4.0f, 1.80f, 0.36f),
            new CarSpec("hyper",   "Hyper Concept", "Razor sharp, ultimate speed", 4000, false, 66, 40, 1.10f, 4.5f, 2.05f, 0.37f),
            new CarSpec("apex",    "Apex Zero",     "The ultimate hypercar",      150,  true,  72, 44, 1.05f, 4.6f, 2.10f, 0.37f),
            new CarSpec("nova",    "Nova GT",       "Hypercar, balanced and fast", 120, true,  70, 42, 1.10f, 4.5f, 2.05f, 0.37f),
            new CarSpec("specter", "Specter R",     "Hypercar, drift monster",     160, true,  68, 41, 1.30f, 4.4f, 2.00f, 0.37f),
            new CarSpec("vortex",  "Vortex X",      "Hypercar, brutal launch",     200, true,  74, 46, 0.95f, 4.6f, 2.10f, 0.38f),
            new CarSpec("inferno", "Inferno SV",    "Hypercar, top speed king",    260, true,  78, 45, 1.00f, 4.7f, 2.10f, 0.38f),
            new CarSpec("blaze",   "Blaze RS",      "Track-day sports car",       3000, false, 61, 39, 1.15f, 4.3f, 1.90f, 0.36f),
            new CarSpec("comet",   "Comet S",       "Light and razor quick",      3500, false, 63, 40, 1.10f, 4.2f, 1.85f, 0.36f),
            new CarSpec("titan",   "Titan GT",      "Heavy grand-tour sprinter",  5000, false, 67, 41, 0.90f, 4.8f, 2.05f, 0.38f),
            new CarSpec("raptor",  "Raptor X",      "Hypercar, aggressive aero",   300, true,  75, 46, 1.05f, 4.6f, 2.10f, 0.38f),
            new CarSpec("eclipse", "Eclipse Z",     "Hypercar, night-run legend",  350, true,  76, 45, 1.15f, 4.5f, 2.05f, 0.37f),
            new CarSpec("phoenix", "Phoenix R",     "Hypercar, the ultimate drift", 400, true, 79, 48, 1.20f, 4.7f, 2.10f, 0.38f),
            // NPC traffic only (not drivable by the player)
            new CarSpec("street",  "Street Tuner",  "NPC traffic",                0,    false, 52, 30, 1.00f, 4.1f, 1.80f, 0.37f),
            new CarSpec("hatch",   "Rally Hatch",   "NPC traffic",                0,    false, 50, 36, 1.30f, 3.9f, 1.82f, 0.40f),
            new CarSpec("phantom", "Phantom GT",    "NPC traffic",                0,    false, 62, 36, 1.00f, 4.9f, 1.95f, 0.38f),
        };

        public static CarStats Stats(int i)
        {
            CarSpec s = All[i];
            int e = Save.Up(i, 0), t = Save.Up(i, 1), g = Save.Up(i, 2);
            CarStats st = new CarStats();
            st.top = s.top * (1f + 0.05f * e);
            st.accel = s.accel * (1f + 0.03f * e);
            st.nitroPow = 1f + 0.1f * t;
            st.driftGrip = 1.6f * s.drift * (1f + 0.1f * g);
            return st;
        }
    }

    public static class Pal
    {
        public static readonly Color[] Paints = H("#ff2d55", "#ff7a00", "#ffd400", "#22d36b", "#00c8ff", "#2d6bff", "#8a4dff", "#ff4df0", "#f2f4f8", "#15171d");
        public static readonly Color Cyan = new Color(0.18f, 0.89f, 1f);
        public static readonly Color Pink = new Color(1f, 0.18f, 0.58f);
        public static readonly Color Gold = new Color(1f, 0.85f, 0.3f);

        public static Color[] H(params string[] hex)
        {
            Color[] r = new Color[hex.Length];
            for (int i = 0; i < hex.Length; i++)
            {
                Color c;
                ColorUtility.TryParseHtmlString(hex[i], out c);
                r[i] = c;
            }
            return r;
        }
    }

    public static class Save
    {
        public static int rides = 1, hair = 0;
        public static int suit = 0, suits = 1, orbs = 0, story = 0;
        public static int[] hup = new int[4];
        public static int hero = 0, coins = 300, gems = 5, sel = 0, owned = 1, missions = 0, races = 0, wins = 0;
        public static int[] paint = new int[20];
        static int[] up = new int[60];
        public static string daily = "";
        public static int[] stars = new int[15];
        public static float[] bestLap = new float[3];

        public static int Up(int car, int k) { return up[car * 3 + k]; }
        public static void SetUp(int car, int k, int v) { up[car * 3 + k] = v; }
        public static bool Owns(int i) { return (owned & (1 << i)) != 0; }

        public static void Load()
        {
            coins = PlayerPrefs.GetInt("coins", 300);
            gems = PlayerPrefs.GetInt("gems", 5);
            sel = PlayerPrefs.GetInt("sel", 0);
            hero = PlayerPrefs.GetInt("hero", 0);
            rides = PlayerPrefs.GetInt("rides", 1) | 1; hair = PlayerPrefs.GetInt("hair", 0);
            suit = PlayerPrefs.GetInt("suit", 0); suits = PlayerPrefs.GetInt("suits", 1) | 1;
            orbs = PlayerPrefs.GetInt("orbs", 0); story = PlayerPrefs.GetInt("story", 0);
            for (int i = 0; i < hup.Length; i++) hup[i] = PlayerPrefs.GetInt("hup" + i, 0);
            owned = PlayerPrefs.GetInt("owned", 1) | 1;
            missions = PlayerPrefs.GetInt("missions", 0);
            races = PlayerPrefs.GetInt("races", 0);
            wins = PlayerPrefs.GetInt("wins", 0);
            daily = PlayerPrefs.GetString("daily", "");
            for (int i = 0; i < paint.Length; i++) paint[i] = PlayerPrefs.GetInt("paint" + i, (i * 3) % Pal.Paints.Length);
            for (int i = 0; i < up.Length; i++) up[i] = PlayerPrefs.GetInt("up" + i, 0);
            for (int i = 0; i < stars.Length; i++) stars[i] = PlayerPrefs.GetInt("star" + i, 0);
            for (int i = 0; i < bestLap.Length; i++) bestLap[i] = PlayerPrefs.GetFloat("lap" + i, 0f);
        }

        public static void Commit()
        {
            PlayerPrefs.SetInt("coins", coins);
            PlayerPrefs.SetInt("gems", gems);
            PlayerPrefs.SetInt("sel", sel);
            PlayerPrefs.SetInt("hero", hero);
            PlayerPrefs.SetInt("rides", rides); PlayerPrefs.SetInt("hair", hair);
            PlayerPrefs.SetInt("suit", suit); PlayerPrefs.SetInt("suits", suits);
            PlayerPrefs.SetInt("orbs", orbs); PlayerPrefs.SetInt("story", story);
            for (int i = 0; i < hup.Length; i++) PlayerPrefs.SetInt("hup" + i, hup[i]);
            PlayerPrefs.SetInt("owned", owned);
            PlayerPrefs.SetInt("missions", missions);
            PlayerPrefs.SetInt("races", races);
            PlayerPrefs.SetInt("wins", wins);
            PlayerPrefs.SetString("daily", daily);
            for (int i = 0; i < paint.Length; i++) PlayerPrefs.SetInt("paint" + i, paint[i]);
            for (int i = 0; i < up.Length; i++) PlayerPrefs.SetInt("up" + i, up[i]);
            for (int i = 0; i < stars.Length; i++) PlayerPrefs.SetInt("star" + i, stars[i]);
            for (int i = 0; i < bestLap.Length; i++) PlayerPrefs.SetFloat("lap" + i, bestLap[i]);
            PlayerPrefs.Save();
        }
    }
}
