using UnityEngine;
using UnityEngine.UI;

namespace RunakRC
{
    public abstract class Mode
    {
        protected Game g;
        public GameObject root;
        public virtual void Begin(Game game) { g = game; root = new GameObject(GetType().Name); }
        public virtual void Tick(float dt) { }
        public virtual void End() { if (root != null) Object.Destroy(root); }
    }

    public class CameraRig : MonoBehaviour
    {
        public Transform target;
        public bool orbit;
        public Vector3 orbitCenter;
        public float baseFov = 62f, extraFov, dist = 7.5f, height = 3.3f;
        public float orbitPitch = 10f, orbitDist = 8.5f, orbitIdle = 9f;
        /// <summary>360 degree showroom view: drag to rotate, pinch / wheel to zoom.</summary>
        public void OrbitDrag(Vector2 d)
        {
            if (d.sqrMagnitude < 0.01f) return;
            orbitAng += d.x * 0.3f;
            orbitPitch = Mathf.Clamp(orbitPitch - d.y * 0.2f, -4f, 60f);
            orbitIdle = 0f;
        }
        public void OrbitZoom(float z)
        {
            if (Mathf.Abs(z) < 0.001f) return;
            orbitDist = Mathf.Clamp(orbitDist - z, 5f, 13f);
            orbitIdle = 0f;
        }
        public bool manual;
        public float manualYaw, manualPitch = 14f;
        float camYaw, orbitAng;
        Camera cam;

        void Awake() { cam = GetComponent<Camera>(); }

        public void Snap()
        {
            if (target == null) return;
            camYaw = target.eulerAngles.y;
            transform.position = target.position + Quaternion.Euler(0, camYaw, 0) * new Vector3(0, height, -dist);
            transform.LookAt(target.position + Vector3.up * 1.2f);
        }

        void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime;
            if (orbit)
            {
                orbitIdle += dt;
                if (orbitIdle > 2.5f) orbitAng += dt * 22f;
                Vector3 p = orbitCenter + Quaternion.Euler(orbitPitch, orbitAng, 0) * new Vector3(0, 0, -orbitDist);
                transform.position = p;
                transform.LookAt(orbitCenter + Vector3.up * 0.6f);
                cam.fieldOfView = 45f;
                return;
            }
            if (target == null) return;
            if (manual)
            {
                Vector3 pivot = target.position + Vector3.up * 1.5f;
                Vector3 want2 = pivot + Quaternion.Euler(manualPitch, manualYaw, 0) * new Vector3(0, 0, -dist);
                transform.position = Vector3.Lerp(transform.position, want2, 1f - Mathf.Exp(-14f * dt));
                transform.LookAt(pivot);
                cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 58f, 1f - Mathf.Exp(-5f * dt));
                return;
            }
            camYaw = Mathf.LerpAngle(camYaw, target.eulerAngles.y, 1f - Mathf.Exp(-4.5f * dt));
            Vector3 des = target.position + Quaternion.Euler(0, camYaw, 0) * new Vector3(0, height, -dist);
            transform.position = Vector3.Lerp(transform.position, des, 1f - Mathf.Exp(-9f * dt));
            Vector3 look = target.position + Vector3.up * 1.2f + Quaternion.Euler(0, camYaw, 0) * Vector3.forward * 5f;
            Quaternion want = Quaternion.LookRotation(look - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, want, 1f - Mathf.Exp(-12f * dt));
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, baseFov + extraFov, 1f - Mathf.Exp(-5f * dt));
        }
    }

    public class Game : MonoBehaviour
    {
        public static Game I;
        public Camera cam;
        public CameraRig rig;
        public Light sun;
        public Canvas ui;
        Mode cur, pending;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (I != null) return;
            GameObject go = new GameObject("RunakRC");
            go.AddComponent<Game>();
        }

        void Awake()
        {
            I = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            QualitySettings.shadows = ShadowQuality.HardOnly;
            QualitySettings.shadowDistance = 70f;
            Time.fixedDeltaTime = 1f / 60f;
            Save.Load();

            Mats.Init(
                Load("Lit", "Standard"),
                Load("Unlit", "Unlit/Color"),
                Load("Add", "Legacy Shaders/Particles/Additive"),
                Load("UnlitTex", "Unlit/Texture"));

            foreach (Camera old in FindObjectsOfType<Camera>()) Destroy(old.gameObject);
            GameObject cg = new GameObject("Main Camera");
            cg.tag = "MainCamera";
            cam = cg.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 900f;
            cg.AddComponent<AudioListener>();
            rig = cg.AddComponent<CameraRig>();
            DontDestroyOnLoad(cg);

            GameObject lg = new GameObject("Sun");
            sun = lg.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Hard;
            DontDestroyOnLoad(lg);

            Sfx.Init(gameObject, cg);
            UI.EnsureEventSystem();
            ui = UI.MakeCanvas("UI", 10);
            Go(new IntroMode());
        }

        static Material Load(string n, string shader)
        {
            Material m = Resources.Load<Material>("Mats/" + n);
            if (m != null) return m;
            Shader s = Shader.Find(shader);
            if (s == null) s = Shader.Find("Standard");
            return new Material(s);
        }

        public void Go(Mode m) { pending = m; }

        void Update()
        {
            if (pending != null)
            {
                if (cur != null) cur.End();
                UI.Clear(ui.transform);
                rig.target = null; rig.orbit = false; rig.extraFov = 0; rig.manual = false; rig.dist = 7.5f; rig.height = 3.3f; rig.orbitPitch = 10f; rig.orbitDist = 8.5f; rig.orbitIdle = 9f;
                Sfx.engine.on = false;
                cur = pending; pending = null;
                cur.Begin(this);
            }
            if (cur != null) cur.Tick(Time.deltaTime);
        }

        /// <summary>Sets sky colour, fog, ambient and sun in one call.</summary>
        public void Theme(Color sky, Color fog, float fogDensity, Color ambient, Color sunCol, float sunInt, Vector3 sunEuler)
        {
            cam.backgroundColor = sky;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = fog;
            RenderSettings.fogDensity = fogDensity;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;
            sun.color = sunCol;
            sun.intensity = sunInt;
            sun.transform.rotation = Quaternion.Euler(sunEuler);
        }

        public static Transform Child(Transform p, string n)
        {
            GameObject o = new GameObject(n);
            o.transform.SetParent(p, false);
            return o.transform;
        }

        public static string Time2(float t)
        {
            int m = (int)(t / 60f);
            float s = t - m * 60f;
            return m + ":" + s.ToString("00.00");
        }
    }

    /// <summary>On-screen touch pedals and steering, plus keyboard for editor testing.</summary>
    public class TouchControls
    {
        public HoldButton left, right, gas, brake, drift, nitro;

        public TouchControls(Transform parent)
        {
            Color a = new Color(1f, 1f, 1f, 0.22f);
            left = UI.Hold(parent, "◀", UI.V(0.02f, 0.05f), UI.V(0.12f, 0.30f), a, 70);
            right = UI.Hold(parent, "▶", UI.V(0.13f, 0.05f), UI.V(0.23f, 0.30f), a, 70);
            brake = UI.Hold(parent, "BRAKE", UI.V(0.66f, 0.05f), UI.V(0.77f, 0.22f), new Color(1f, 0.3f, 0.3f, 0.35f), 30);
            gas = UI.Hold(parent, "GAS", UI.V(0.88f, 0.05f), UI.V(0.98f, 0.34f), new Color(0.2f, 1f, 0.5f, 0.35f), 40);
            drift = UI.Hold(parent, "DRIFT", UI.V(0.78f, 0.05f), UI.V(0.87f, 0.22f), new Color(0.3f, 0.8f, 1f, 0.35f), 30);
            nitro = UI.Hold(parent, "NITRO", UI.V(0.78f, 0.25f), UI.V(0.87f, 0.42f), new Color(1f, 0.6f, 0.1f, 0.4f), 30);
        }

        public CarInput Read()
        {
            CarInput c = new CarInput();
            float s = (right.down ? 1f : 0f) - (left.down ? 1f : 0f);
            float t = gas.down ? 1f : 0f, b = brake.down ? 1f : 0f;
            bool d = drift.down, n = nitro.down;
            try
            {
                s += Input.GetAxisRaw("Horizontal");
                t = Mathf.Max(t, Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f);
                b = Mathf.Max(b, Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
                d |= Input.GetKey(KeyCode.Space);
                n |= Input.GetKey(KeyCode.LeftShift);
            }
            catch { }
            c.steer = Mathf.Clamp(s, -1f, 1f); c.throttle = t; c.brake = b; c.drift = d; c.nitro = n;
            return c;
        }
    }
}
