using System.Collections.Generic;
using UnityEngine;

namespace RunakRC
{
    /// <summary>Material factory. The base materials are real assets created by the editor build script,
    /// so their shaders are always included in the player build.</summary>
    public static class Mats
    {
        static Material lit, unlit, add, unlitTex;
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

        public static void Init(Material l, Material u, Material a, Material ut)
        {
            lit = l; unlit = u; add = a; unlitTex = ut;
            cache.Clear();
        }

        public static Material LitUnique(Color c, float smooth, float metal)
        {
            Material m = new Material(lit);
            m.color = c;
            m.SetFloat("_Glossiness", smooth);
            m.SetFloat("_Metallic", metal);
            m.enableInstancing = true;
            return m;
        }

        public static Material Lit(Color c, float smooth = 0.3f, float metal = 0f)
        {
            string k = "L" + ColorUtility.ToHtmlStringRGBA(c) + smooth.ToString("F2") + metal.ToString("F2");
            Material m;
            if (cache.TryGetValue(k, out m) && m != null) return m;
            m = LitUnique(c, smooth, metal);
            cache[k] = m;
            return m;
        }

        public static Material Unlit(Color c)
        {
            string k = "U" + ColorUtility.ToHtmlStringRGBA(c);
            Material m;
            if (cache.TryGetValue(k, out m) && m != null) return m;
            m = new Material(unlit);
            m.color = c;
            m.enableInstancing = true;
            cache[k] = m;
            return m;
        }

        public static Material Glow(Color c)
        {
            string k = "G" + ColorUtility.ToHtmlStringRGBA(c);
            Material m;
            if (cache.TryGetValue(k, out m) && m != null) return m;
            m = new Material(add);
            m.SetColor("_TintColor", c);
            cache[k] = m;
            return m;
        }

        public static Material Building(Texture2D t, Vector2 tiling, bool glow)
        {
            Material m = glow ? new Material(unlitTex) : LitUnique(Color.white, 0.2f, 0f);
            m.mainTexture = t;
            m.mainTextureScale = tiling;
            return m;
        }

        public static Material Textured(Texture2D t, Vector2 tiling, Color tint, float smooth)
        {
            Material m = LitUnique(tint, smooth, 0f);
            m.mainTexture = t;
            m.mainTextureScale = tiling;
            return m;
        }
    }

    /// <summary>Primitive meshes without the default colliders.</summary>
    public static class Prim
    {
        static readonly Dictionary<PrimitiveType, Mesh> meshes = new Dictionary<PrimitiveType, Mesh>();

        static Mesh M(PrimitiveType t)
        {
            Mesh m;
            if (meshes.TryGetValue(t, out m) && m != null) return m;
            GameObject g = GameObject.CreatePrimitive(t);
            m = g.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.Destroy(g);
            meshes[t] = m;
            return m;
        }

        public static GameObject Make(PrimitiveType t, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool boxCollider = false, string name = null)
        {
            GameObject go = new GameObject(name ?? t.ToString());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = M(t);
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            if (boxCollider) go.AddComponent<BoxCollider>();
            return go;
        }

        public static GameObject Cube(Transform parent, Vector3 pos, Vector3 scale, Material mat, bool collider = false)
        {
            return Make(PrimitiveType.Cube, parent, pos, scale, mat, collider, "Cube");
        }
    }

    /// <summary>Procedural textures so the project needs no art files.</summary>
    public static class Tex
    {
        public static Texture2D Road(bool city)
        {
            int w = 128, h = 256;
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, true);
            Color32[] px = new Color32[w * h];
            System.Random rnd = new System.Random(5);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int v = 40 + rnd.Next(0, 12);
                    Color32 c = new Color32((byte)v, (byte)v, (byte)(v + 6), 255);
                    if ((x >= 4 && x < 7) || (x >= 121 && x < 124)) c = new Color32(215, 215, 222, 255);
                    if (city)
                    {
                        if ((x >= 60 && x < 62) || (x >= 66 && x < 68)) c = new Color32(232, 185, 35, 255);
                    }
                    else
                    {
                        if (x >= 62 && x < 66 && (y % 64) < 36) c = new Color32(235, 235, 240, 255);
                    }
                    px[y * w + x] = c;
                }
            }
            t.SetPixels32(px);
            t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Bilinear;
            t.anisoLevel = 4;
            t.Apply(true);
            return t;
        }

        public static Texture2D Windows(int seed, Color wallCol)
        {
            int w = 64, h = 128;
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, true);
            Color32[] px = new Color32[w * h];
            System.Random rnd = new System.Random(seed);
            Color32 wall = (Color32)wallCol;
            for (int i = 0; i < px.Length; i++) px[i] = wall;
            for (int r = 0; r < 12; r++)
            {
                for (int q = 0; q < 6; q++)
                {
                    bool lit = rnd.NextDouble() < 0.5;
                    Color32 c = lit ? (rnd.NextDouble() < 0.7 ? new Color32(255, 217, 138, 255) : new Color32(143, 211, 255, 255)) : new Color32(52, 68, 92, 255);
                    for (int yy = 0; yy < 7; yy++)
                        for (int xx = 0; xx < 6; xx++)
                            px[(r * 10 + 4 + yy) * w + (q * 10 + 3 + xx)] = c;
                }
            }
            t.SetPixels32(px);
            t.wrapMode = TextureWrapMode.Repeat;
            t.Apply(true);
            return t;
        }

        public static Texture2D Noise(Color a, Color b, int seed)
        {
            int n = 64;
            Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, true);
            Color32[] px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float v = Mathf.PerlinNoise(x * 0.12f + seed * 13f, y * 0.12f + seed * 7f) * 0.6f + Mathf.PerlinNoise(x * 0.5f + seed, y * 0.5f) * 0.4f;
                    px[y * n + x] = (Color32)Color.Lerp(a, b, v);
                }
            t.SetPixels32(px);
            t.wrapMode = TextureWrapMode.Repeat;
            t.Apply(true);
            return t;
        }

        public static Texture2D Checker()
        {
            Texture2D t = new Texture2D(16, 4, TextureFormat.RGBA32, false);
            t.filterMode = FilterMode.Point;
            for (int y = 0; y < 4; y++)
                for (int x = 0; x < 16; x++)
                    t.SetPixel(x, y, ((x + y) % 2 == 0) ? Color.white : new Color(.07f, .07f, .07f));
            t.Apply();
            return t;
        }
    }
}
