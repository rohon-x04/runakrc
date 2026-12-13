using UnityEngine;
using UnityEngine.UI;

namespace RunakRC
{
    /// <summary>Splash / loading screen: dusk showroom shot, title, feature row, loading bar, PRESS TO START.</summary>
    public class IntroMode : Mode
    {
        // change the game title in one place
        const string TitleA = "RUNAK", TitleB = "RC", Tagline = "DRIVE   -   EXPLORE   -   LIVE FREE";
        const string Version = "v1.0.0", Powered = "ROHON_X04";

        Text loadTxt;
        RectTransform barFill;
        Button start;
        Image startImg;
        float t;
        bool loaded;
        static readonly Color Purple = new Color(0.62f, 0.2f, 1f);

        public override void Begin(Game game)
        {
            base.Begin(game);
            g.Theme(new Color(0.12f, 0.08f, 0.25f), new Color(0.45f, 0.22f, 0.5f), 0.006f, new Color(0.5f, 0.4f, 0.65f), new Color(1f, 0.6f, 0.5f), 1.2f, new Vector3(18, 150, 0));

            // wet road with the selected car, slow cinematic orbit
            Transform stage = Game.Child(root.transform, "Stage");
            Prim.Make(PrimitiveType.Cube, stage, new Vector3(0, -0.05f, 0), new Vector3(30, 0.1f, 400), Mats.Lit(new Color(0.06f, 0.06f, 0.09f), 0.95f, 0.6f));
            Prim.Make(PrimitiveType.Cube, stage, new Vector3(0, 0.001f, 0), new Vector3(0.2f, 0.11f, 400), Mats.Unlit(new Color(0.9f, 0.75f, 0.2f)));
            Prim.Make(PrimitiveType.Cube, stage, new Vector3(-14.8f, 0.4f, 0), new Vector3(0.3f, 0.8f, 400), Mats.Unlit(Pal.Pink));
            Prim.Make(PrimitiveType.Cube, stage, new Vector3(14.8f, 0.4f, 0), new Vector3(0.3f, 0.8f, 400), Mats.Unlit(Pal.Cyan));
            CarVisual v;
            GameObject car = CarBuilder.Build(Cars.All[Save.sel], Pal.Paints[Save.paint[Save.sel] % Pal.Paints.Length], out v);
            car.transform.SetParent(stage, false);
            car.transform.rotation = Quaternion.Euler(0, 160, 0);
            g.rig.orbit = true;
            g.rig.orbitCenter = new Vector3(0, 0.3f, 0);
            g.rig.orbitPitch = 6f;
            g.rig.orbitDist = 8f;
            g.rig.orbitIdle = 9f;

            Transform u = g.ui.transform;
            UI.Panel(u, UI.V(0f, 0.78f), UI.V(1f, 1f), new Color(0, 0, 0, 0.35f));
            UI.Panel(u, UI.V(0f, 0f), UI.V(1f, 0.42f), new Color(0, 0, 0, 0.45f));

            UI.Label(u, "POWERED BY", 22, TextAnchor.LowerLeft, UI.V(0.025f, 0.94f), UI.V(0.3f, 0.975f), new Color(1, 1, 1, 0.7f));
            UI.Label(u, Powered, 34, TextAnchor.UpperLeft, UI.V(0.025f, 0.895f), UI.V(0.3f, 0.945f), Color.white).fontStyle = FontStyle.Bold;
            Text sub = UI.Label(u, "Open World\nRacing Adventure", 38, TextAnchor.UpperRight, UI.V(0.68f, 0.84f), UI.V(0.98f, 0.98f), Color.white);
            sub.fontStyle = FontStyle.Italic;

            Texture2D logo = Resources.Load<Texture2D>("Logo");
            if (logo != null)
            {
                // your logo (Assets/Resources/Logo.png) replaces the text title
                RectTransform box = UI.Rect(u, "LogoBox", UI.V(0.28f, 0.40f), UI.V(0.72f, 0.99f));
                GameObject lg = new GameObject("Logo");
                lg.transform.SetParent(box, false);
                RectTransform lr = lg.AddComponent<RectTransform>();
                lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
                RawImage ri = lg.AddComponent<RawImage>();
                ri.texture = logo; ri.raycastTarget = false;
                AspectRatioFitter fit = lg.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                fit.aspectRatio = logo.width / (float)logo.height;
            }
            else
            {
                Text a = UI.Label(u, TitleA, 190, TextAnchor.MiddleRight, UI.V(0.05f, 0.62f), UI.V(0.575f, 0.9f), Color.white);
                a.fontStyle = FontStyle.BoldAndItalic;
                Text b = UI.Label(u, TitleB, 190, TextAnchor.MiddleLeft, UI.V(0.585f, 0.62f), UI.V(0.95f, 0.9f), Purple);
                b.fontStyle = FontStyle.BoldAndItalic;
                UI.Label(u, Tagline, 36, TextAnchor.MiddleCenter, UI.V(0.2f, 0.56f), UI.V(0.8f, 0.63f), Color.white).fontStyle = FontStyle.BoldAndItalic;
                UI.Panel(u, UI.V(0.33f, 0.553f), UI.V(0.67f, 0.558f), Purple);
            }

            start = UI.Btn(u, "PRESS TO START", UI.V(0.34f, 0.28f), UI.V(0.66f, 0.39f), new Color(0.35f, 0.1f, 0.6f, 0.95f), () => g.Go(new MenuMode()), 52);
            startImg = start.GetComponent<Image>();
            start.gameObject.SetActive(false);

            string[] feat = { "REALISTIC\nCARS", "OPEN\nWORLD", "SMOOTH\nCONTROLS", "EPIC\nGAMEPLAY" };
            for (int i = 0; i < 4; i++)
            {
                float x0 = 0.2f + i * 0.15f;
                UI.Label(u, feat[i], 28, TextAnchor.MiddleCenter, UI.V(x0, 0.115f), UI.V(x0 + 0.15f, 0.22f), Color.white).fontStyle = FontStyle.Bold;
                if (i > 0) UI.Panel(u, UI.V(x0, 0.125f), UI.V(x0 + 0.001f, 0.21f), new Color(1, 1, 1, 0.35f));
            }

            UI.Panel(u, UI.V(0.27f, 0.075f), UI.V(0.73f, 0.093f), new Color(0, 0, 0, 0.6f), "BarBack");
            barFill = UI.Panel(u, UI.V(0.27f, 0.075f), UI.V(0.27f, 0.093f), Purple, "BarFill").rectTransform;
            loadTxt = UI.Label(u, "LOADING... 0%", 28, TextAnchor.MiddleCenter, UI.V(0.27f, 0.03f), UI.V(0.73f, 0.072f), Color.white);
            loadTxt.fontStyle = FontStyle.Bold;
            UI.Label(u, Version, 28, TextAnchor.LowerLeft, UI.V(0.02f, 0.015f), UI.V(0.2f, 0.06f), new Color(1, 1, 1, 0.8f));
            UI.Label(u, "Enjoy the Ride...", 36, TextAnchor.LowerRight, UI.V(0.75f, 0.015f), UI.V(0.98f, 0.075f), Color.white).fontStyle = FontStyle.Italic;
            Sfx.engine.on = false;
        }

        public override void Tick(float dt)
        {
            t += dt;
            // The bar is a short intro animation; the game itself builds instantly.
            float p = Mathf.Clamp01(t / 2.6f);
            p = p * p * (3f - 2f * p);
            barFill.anchorMax = new Vector2(0.27f + 0.46f * p, 0.093f);
            loadTxt.text = p >= 1f ? "READY" : "LOADING... " + Mathf.RoundToInt(p * 100f) + "%";
            if (!loaded && p >= 1f)
            {
                loaded = true;
                start.gameObject.SetActive(true);
                Sfx.BeepHigh();
            }
            if (loaded)
            {
                float k = 0.75f + 0.25f * Mathf.Sin(t * 4f);
                startImg.color = new Color(0.35f * k + 0.15f, 0.1f * k, 0.6f * k + 0.2f, 0.95f);
            }
        }
    }
}
