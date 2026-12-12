using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RunakRC
{
    /// <summary>A button that reports "held down" (for gas, brake, nitro, drift).</summary>
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public bool down;
        Image img; Color baseCol;
        void Awake() { img = GetComponent<Image>(); if (img != null) baseCol = img.color; }
        public void OnPointerDown(PointerEventData e) { down = true; if (img != null) img.color = baseCol * 1.6f; }
        public void OnPointerUp(PointerEventData e) { down = false; if (img != null) img.color = baseCol; }
        public void OnPointerExit(PointerEventData e) { down = false; if (img != null) img.color = baseCol; }
        void OnDisable() { down = false; }
    }

    /// <summary>On-screen joystick. value.x = right, value.y = forward.</summary>
    public class JoystickPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public Vector2 value;
        public RectTransform knob;
        RectTransform rt;
        void Awake() { rt = GetComponent<RectTransform>(); }
        public void OnPointerDown(PointerEventData e) { OnDrag(e); }
        public void OnDrag(PointerEventData e)
        {
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, null, out local)) return;
            float r = Mathf.Max(1f, Mathf.Min(rt.rect.width, rt.rect.height) * 0.5f);
            value = Vector2.ClampMagnitude(local / r, 1f);
            if (knob != null) knob.anchoredPosition = value * r * 0.6f;
        }
        public void OnPointerUp(PointerEventData e) { value = Vector2.zero; if (knob != null) knob.anchoredPosition = Vector2.zero; }
        void OnDisable() { value = Vector2.zero; }
    }

    /// <summary>Drag area that rotates the camera.</summary>
    public class LookPad : MonoBehaviour, IDragHandler
    {
        public Vector2 delta;
        public void OnDrag(PointerEventData e) { delta += e.delta; }
    }

    public static class UI
    {
        static Font font;
        public static Font F
        {
            get
            {
                if (font == null)
                {
                    try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
                    if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 32);
                }
                return font;
            }
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null) return;
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
            Object.DontDestroyOnLoad(es);
        }

        public static Canvas MakeCanvas(string name, int order)
        {
            GameObject go = new GameObject(name);
            Canvas c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = order;
            CanvasScaler cs = go.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            cs.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            Object.DontDestroyOnLoad(go);
            return c;
        }

        public static RectTransform Rect(Transform parent, string name, Vector2 aMin, Vector2 aMax)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = aMin; r.anchorMax = aMax;
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            return r;
        }

        public static Image Panel(Transform parent, Vector2 aMin, Vector2 aMax, Color col, string name = "Panel")
        {
            RectTransform r = Rect(parent, name, aMin, aMax);
            Image im = r.gameObject.AddComponent<Image>();
            im.color = col;
            return im;
        }

        public static Text Label(Transform parent, string text, int size, TextAnchor anchor, Vector2 aMin, Vector2 aMax, Color col)
        {
            RectTransform r = Rect(parent, "Text", aMin, aMax);
            Text t = r.gameObject.AddComponent<Text>();
            t.font = F;
            t.text = text;
            t.fontSize = size;
            t.alignment = anchor;
            t.color = col;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Button Btn(Transform parent, string text, Vector2 aMin, Vector2 aMax, Color col, UnityAction onClick, int size = 40)
        {
            Image im = Panel(parent, aMin, aMax, col, "Button");
            Button b = im.gameObject.AddComponent<Button>();
            b.targetGraphic = im;
            ColorBlock cb = b.colors;
            cb.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            cb.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            b.colors = cb;
            if (onClick != null) b.onClick.AddListener(() => { Sfx.Click(); onClick(); });
            Text t = Label(im.transform, text, size, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Color.white);
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 12;
            t.resizeTextMaxSize = size;
            return b;
        }

        public static HoldButton Hold(Transform parent, string text, Vector2 aMin, Vector2 aMax, Color col, int size = 40)
        {
            Image im = Panel(parent, aMin, aMax, col, "Hold");
            HoldButton h = im.gameObject.AddComponent<HoldButton>();
            Label(im.transform, text, size, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Color.white);
            return h;
        }

        public static JoystickPad Stick(Transform parent, Vector2 aMin, Vector2 aMax)
        {
            Image bg = Panel(parent, aMin, aMax, new Color(1, 1, 1, 0.15f), "Stick");
            JoystickPad j = bg.gameObject.AddComponent<JoystickPad>();
            Image k = Panel(bg.transform, UI.V(0.35f, 0.35f), UI.V(0.65f, 0.65f), new Color(1, 1, 1, 0.45f), "Knob");
            k.raycastTarget = false;
            j.knob = k.rectTransform;
            return j;
        }

        public static LookPad Look(Transform parent, Vector2 aMin, Vector2 aMax)
        {
            Image bg = Panel(parent, aMin, aMax, new Color(0, 0, 0, 0.001f), "Look");
            return bg.gameObject.AddComponent<LookPad>();
        }

        public static void Clear(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--) Object.Destroy(t.GetChild(i).gameObject);
        }

        public static Vector2 V(float x, float y) { return new Vector2(x, y); }
    }
}
