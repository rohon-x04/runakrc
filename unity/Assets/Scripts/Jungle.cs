using UnityEngine;

namespace RunakRC
{
    /// <summary>Jungle island around the city: hilly terrain, dense trees, rocks. Trees use prefabs from
    /// Resources/Trees (your Asset Store / downloaded packs) and fall back to simple built-in trees.</summary>
    public static class Jungle
    {
        public const float Size = 2800f;
        public const float Half = Size / 2f;
        const float MaxH = 55f;
        /// <summary>Lake east of the city: the terrain is carved to its lowest level and a water disk covers it.</summary>
        public static Vector2 LakeC = new Vector2(600f, 0f);
        public const float LakeR = 85f, WaterY = 1.0f;
        public static bool InLake(float x, float z) { return Vector2.Distance(new Vector2(x, z), LakeC) < LakeR + 15f; }

        public static Terrain Build(Transform parent, float cityHalf, System.Random rnd, PhysicMaterial pm)
        {
            int res = 513;
            LakeC = new Vector2(cityHalf + 250f, 0f);
            TerrainData td = new TerrainData();
            td.heightmapResolution = res;
            td.size = new Vector3(Size, MaxH, Size);
            float[,] hs = new float[res, res];
            for (int j = 0; j < res; j++)
            {
                for (int i = 0; i < res; i++)
                {
                    float x = (i / (float)(res - 1) - 0.5f) * Size;
                    float z = (j / (float)(res - 1) - 0.5f) * Size;
                    float d = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) - cityHalf;
                    float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(d / 220f));
                    float n = Mathf.PerlinNoise(x * 0.004f + 50f, z * 0.004f + 50f) * 0.7f + Mathf.PerlinNoise(x * 0.015f, z * 0.015f) * 0.3f;
                    hs[j, i] = t * (0.12f + 0.88f * n) * 0.75f;
                    float ld = Vector2.Distance(new Vector2(x, z), LakeC);
                    if (ld < LakeR + 45f) hs[j, i] = Mathf.Lerp(0f, hs[j, i], Mathf.SmoothStep(0f, 1f, (ld - LakeR) / 45f));
                }
            }
            td.SetHeights(0, 0, hs);

            // two ground layers (grass, dirt) painted by height/noise
            TerrainLayer grass = new TerrainLayer();
            grass.diffuseTexture = Tex.Noise(new Color(0.12f, 0.35f, 0.1f), new Color(0.2f, 0.5f, 0.15f), 1);
            grass.tileSize = new Vector2(14, 14);
            TerrainLayer dirt = new TerrainLayer();
            dirt.diffuseTexture = Tex.Noise(new Color(0.3f, 0.22f, 0.12f), new Color(0.42f, 0.32f, 0.2f), 2);
            dirt.tileSize = new Vector2(18, 18);
            td.terrainLayers = new[] { grass, dirt };
            int ar = 128;
            td.alphamapResolution = ar;
            float[,,] am = new float[ar, ar, 2];
            for (int y = 0; y < ar; y++)
                for (int x = 0; x < ar; x++)
                {
                    float nx = x / (float)(ar - 1), ny = y / (float)(ar - 1);
                    float steep = td.GetSteepness(nx, ny) / 45f;
                    float n = Mathf.PerlinNoise(nx * 18f, ny * 18f);
                    float dw = Mathf.Clamp01(steep * 1.3f + (n - 0.55f));
                    am[y, x, 0] = 1f - dw; am[y, x, 1] = dw;
                }
            td.SetAlphamaps(0, 0, am);

            GameObject go = Terrain.CreateTerrainGameObject(td);
            go.name = "JungleTerrain";
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(-Half, 0, -Half);
            Terrain terrain = go.GetComponent<Terrain>();
            terrain.heightmapPixelError = 12f;
            terrain.basemapDistance = 220f;
            terrain.drawInstanced = true;
            Material tm = Resources.Load<Material>("Mats/Terrain");
            if (tm != null) terrain.materialTemplate = tm;
            TerrainCollider tc = go.GetComponent<TerrainCollider>();
            if (tc != null) tc.sharedMaterial = pm;

            Plant(parent, terrain, cityHalf, rnd);
            return terrain;
        }

        static void Plant(Transform parent, Terrain terrain, float cityHalf, System.Random rnd)
        {
            Transform root = Game.Child(parent, "JungleProps");
            GameObject[] treePrefabs = Resources.LoadAll<GameObject>("Trees");
            Material trunk = Mats.Lit(new Color(0.32f, 0.22f, 0.13f), 0.1f, 0f);
            Material[] leaf =
            {
                Mats.Lit(new Color(0.1f, 0.38f, 0.12f), 0.2f, 0f),
                Mats.Lit(new Color(0.16f, 0.5f, 0.16f), 0.2f, 0f),
                Mats.Lit(new Color(0.08f, 0.3f, 0.14f), 0.2f, 0f)
            };
            Material rock = Mats.Lit(new Color(0.4f, 0.4f, 0.38f), 0.1f, 0f);
            int count = treePrefabs.Length > 0 ? 1500 : 2100;
            int placed = 0, tries = 0;
            while (placed < count && tries < count * 6)
            {
                tries++;
                float x = ((float)rnd.NextDouble() - 0.5f) * (Size - 40f);
                float z = ((float)rnd.NextDouble() - 0.5f) * (Size - 40f);
                if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < cityHalf + 12f || InLake(x, z)) continue;
                float y = terrain.SampleHeight(new Vector3(x, 0, z));
                Vector3 p = new Vector3(x, y, z);
                float s = Mathf.Lerp(0.8f, 2.0f, (float)rnd.NextDouble());
                if (treePrefabs.Length > 0)
                {
                    GameObject inst = Object.Instantiate(treePrefabs[rnd.Next(treePrefabs.Length)], root);
                    Buildings.Strip(inst);
                    inst.transform.position = p;
                    inst.transform.rotation = Quaternion.Euler(0, rnd.Next(360), 0);
                    inst.transform.localScale *= s;
                }
                else
                {
                    float th = 5f * s;
                    Prim.Make(PrimitiveType.Cylinder, root, p + Vector3.up * th * 0.5f, new Vector3(0.7f * s, th * 0.5f, 0.7f * s), trunk, false, "Trunk");
                    Material lm = leaf[rnd.Next(leaf.Length)];
                    Prim.Make(PrimitiveType.Sphere, root, p + Vector3.up * (th + 1.2f * s), new Vector3(5.5f * s, 3.4f * s, 5.5f * s), lm, false, "Crown");
                    Prim.Make(PrimitiveType.Sphere, root, p + new Vector3(1.6f * s, th + 3f * s, 0.6f * s), new Vector3(3.6f * s, 2.6f * s, 3.6f * s), lm, false, "Crown");
                }
                // trees near the city edge block the cars
                if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < cityHalf + 260f)
                {
                    CapsuleCollider cc = new GameObject("TreeCollider").AddComponent<CapsuleCollider>();
                    cc.transform.SetParent(root, false);
                    cc.transform.position = p + Vector3.up * 2f;
                    cc.radius = 0.7f * s; cc.height = 4f;
                }
                placed++;
            }
            for (int i = 0; i < 400; i++)
            {
                float x = ((float)rnd.NextDouble() - 0.5f) * (Size - 40f);
                float z = ((float)rnd.NextDouble() - 0.5f) * (Size - 40f);
                if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < cityHalf + 12f || InLake(x, z)) continue;
                float s = Mathf.Lerp(1f, 4f, (float)rnd.NextDouble());
                float y = terrain.SampleHeight(new Vector3(x, 0, z));
                GameObject r = Prim.Make(PrimitiveType.Sphere, root, new Vector3(x, y + 0.3f * s, z), new Vector3(2f * s, 1.3f * s, 1.7f * s), rock, false, "Rock");
                r.transform.rotation = Quaternion.Euler(0, rnd.Next(360), 0);
            }
            // merge the static scenery into a few draw calls (primitives only; prefab trees keep their own batching)
            if (treePrefabs.Length == 0) StaticBatchingUtility.Combine(root.gameObject);
        }
    }
}
