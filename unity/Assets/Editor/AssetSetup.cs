using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace RunakRC.EditorTools
{
    /// <summary>Scans the Asset Store packages you imported and wraps matching prefabs into
    /// Assets/Resources/Cars (18 cars) and Assets/Resources/Buildings, which is where the game looks.
    /// Run it from the menu: RunakRC > Setup Imported Assets. Safe to run again.</summary>
    public static class AssetSetup
    {
        static readonly string[] CarIds = { "coupe", "muscle", "roadster", "hyper", "apex", "nova", "specter", "vortex", "inferno", "blaze", "comet", "titan", "raptor", "eclipse", "phoenix", "street", "hatch", "phantom" };   // first 15 = drivable sport cars, last 3 = NPC traffic
        static readonly string[] BadCar = { "wheel", "tire", "tyre", "rim", "part", "wreck", "damaged", "broken", "ui", "demo", "camera", "light", "brake", "door", "hood", "bumper", "collider", "lod", "sign", "road", "terrain" };
        static readonly string[] BuildWords = { "building", "house", "shop", "tower", "skyscraper", "apartment", "store", "hotel", "office", "bank", "mall", "hospital", "church", "market", "cafe", "restaurant", "garage", "block", "residential", "commercial" };
        static readonly string[] BadBuild = { "ui", "demo", "collider", "lod", "road", "sign", "tree", "terrain", "window", "door", "roof", "part", "wall", "fence" };

        class Cand { public string path, name; public Vector3 size; }

        [MenuItem("RunakRC/Setup Imported Assets")]
        public static void Run()
        {
            Directory.CreateDirectory("Assets/Resources/Cars");
            Directory.CreateDirectory("Assets/Resources/Buildings");
            SetupCharacters();
            // 1) cars you placed yourself as Assets/Models/Cars/<id>.glb|fbx|prefab always win
            HashSet<string> explicitIds = new HashSet<string>();
            if (Directory.Exists("Assets/Models/Cars"))
            {
                foreach (string id in CarIds)
                {
                    foreach (string ext in new[] { ".glb", ".gltf", ".fbx", ".prefab" })
                    {
                        string src = "Assets/Models/Cars/" + id + ext;
                        if (File.Exists(src) && AssetDatabase.LoadAssetAtPath<GameObject>(src) != null)
                        {
                            Wrap(src, "Assets/Resources/Cars/" + id + ".prefab");
                            explicitIds.Add(id);
                            Debug.Log("RunakRC car '" + id + "' <- " + src);
                            break;
                        }
                    }
                }
            }
            List<Cand> cars = new List<Cand>(), builds = new List<Cand>();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.StartsWith("Assets/Models/Cars") || path.StartsWith("Assets/Resources/Cars") || path.StartsWith("Assets/Resources/Buildings") || path.StartsWith("Assets/Editor") || path.StartsWith("Assets/Scripts")) continue;
                GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (asset == null) continue;
                string name = asset.name.ToLowerInvariant();
                string lp = path.ToLowerInvariant();
                Vector3 size = Measure(asset);
                if (size == Vector3.zero) continue;
                Cand c = new Cand { path = path, name = asset.name, size = size };
                float len = Mathf.Max(size.x, size.z);
                bool carLike = (name.Contains("car") || name.Contains("vehicle") || name.Contains("sport") || name.Contains("race") || name.Contains("taxi") || name.Contains("truck") || name.Contains("van") || name.Contains("suv") || lp.Contains("/car") || lp.Contains("vehicle"))
                               && !Has(name, BadCar) && len > 2.5f && len < 9f && size.y < 3.5f;
                bool buildLike = Has(name, BuildWords) && !Has(name, BadBuild) && size.y > 4f && len > 4f;
                if (carLike && !buildLike) cars.Add(c);
                else if (buildLike) builds.Add(c);
            }
            cars.Sort((a, b) => string.Compare(a.name, b.name, System.StringComparison.Ordinal));
            builds.Sort((a, b) => string.Compare(a.name, b.name, System.StringComparison.Ordinal));

            int nc = 0;
            for (int i = 0; i < CarIds.Length && cars.Count > 0; i++)
            {
                // spread the picks over the list so different packages are used
                if (explicitIds.Contains(CarIds[i])) { nc++; continue; }
                Cand c = cars[(i * Mathf.Max(1, cars.Count / CarIds.Length)) % cars.Count];
                Wrap(c.path, "Assets/Resources/Cars/" + CarIds[i] + ".prefab");
                Debug.Log("RunakRC car '" + CarIds[i] + "' <- " + c.path);
                nc++;
            }
            foreach (string f in Directory.GetFiles("Assets/Resources/Buildings", "*.prefab")) AssetDatabase.DeleteAsset(f.Replace('\\', '/'));
            int nb = 0;
            foreach (Cand b in builds)
            {
                if (nb >= 60) break;
                Wrap(b.path, "Assets/Resources/Buildings/b" + nb.ToString("00") + "_" + b.name + ".prefab");
                nb++;
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            string msg = "Cars mapped: " + nc + " of 8 (found " + cars.Count + " candidates)\nBuildings mapped: " + nb + " (found " + builds.Count + ")\n\n" +
                         "If a car looks wrong, put the right prefab in Assets/Resources/Cars/<id>.prefab by hand " +
                         "(ids: street, muscle, hyper, coupe, hatch, phantom, roadster, apex). Details are in the Console.";
            Debug.Log("RunakRC setup: " + msg);
            if (!Application.isBatchMode) EditorUtility.DisplayDialog("RunakRC", msg, "OK");
        }

        static readonly string[] LoopWords = { "idle", "walk", "run", "jog", "sprint", "loop", "swim", "dance", "crouch", "stand", "fall", "breath", "drive", "sit" };

        /// <summary>Anime characters: Assets/Models/Characters (FBX/prefab; names with female/girl/woman become the female hero, others the male).
        /// Animations: Assets/Models/Animations/*.fbx (Mixamo "without skin" works). Trees: Assets/Models/Trees.</summary>
        static void SetupCharacters()
        {
            Directory.CreateDirectory("Assets/Resources/Characters");
            Directory.CreateDirectory("Assets/Resources/Animations");
            Directory.CreateDirectory("Assets/Resources/Trees");
            foreach (string folder in new[] { "Assets/Models/Characters", "Assets/Models/Animations" })
            {
                if (!Directory.Exists(folder)) continue;
                foreach (string f in Directory.GetFiles(folder, "*.fbx", SearchOption.AllDirectories))
                {
                    string path = f.Replace('\\', '/');
                    ModelImporter mi = AssetImporter.GetAtPath(path) as ModelImporter;
                    if (mi == null) continue;
                    bool changed = false;
                    if (mi.animationType != ModelImporterAnimationType.Human) { mi.animationType = ModelImporterAnimationType.Human; changed = true; }
                    if (folder.EndsWith("Animations"))
                    {
                        ModelImporterClipAnimation[] ca = mi.defaultClipAnimations;
                        string file = Path.GetFileNameWithoutExtension(path);
                        foreach (ModelImporterClipAnimation c in ca)
                        {
                            if (c.name == "mixamo.com" || ca.Length == 1) c.name = file;
                            string n = c.name.ToLowerInvariant();
                            foreach (string w in LoopWords) if (n.Contains(w)) { c.loopTime = true; break; }
                        }
                        mi.clipAnimations = ca;
                        changed = true;
                    }
                    if (changed) mi.SaveAndReimport();
                }
            }
            if (Directory.Exists("Assets/Models/Animations"))
                foreach (string f in Directory.GetFiles("Assets/Models/Animations", "*.*", SearchOption.AllDirectories))
                {
                    if (f.EndsWith(".meta")) continue;
                    string dst = "Assets/Resources/Animations/" + Path.GetFileName(f);
                    if (!File.Exists(dst)) AssetDatabase.CopyAsset(f.Replace('\\', '/'), dst);
                }
            bool haveM = false, haveF = false;
            if (Directory.Exists("Assets/Models/Characters"))
                foreach (string f in Directory.GetFiles("Assets/Models/Characters", "*.*", SearchOption.AllDirectories))
                {
                    if (f.EndsWith(".meta")) continue;
                    string path = f.Replace('\\', '/');
                    GameObject g = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (g == null) continue;
                    string n = g.name.ToLowerInvariant();
                    bool female = n.Contains("female") || n.Contains("girl") || n.Contains("woman") || n.Contains("lady");
                    if (path.Contains("/NPC/") || path.Contains("/Npc/")) Wrap(path, "Assets/Resources/Characters/npc_" + g.name + ".prefab");
                    else if (female && !haveF) { Wrap(path, "Assets/Resources/Characters/female.prefab"); haveF = true; }
                    else if (!female && !haveM) { Wrap(path, "Assets/Resources/Characters/male.prefab"); haveM = true; }
                    else Wrap(path, "Assets/Resources/Characters/hero_" + g.name + ".prefab");   // extra playable heroes
                }
            WrapFolder("Assets/Models/Animals", "Assets/Resources/Animals");
            WrapFolder("Assets/Models/Rides", "Assets/Resources/Rides");
            if (Directory.Exists("Assets/Models/Weapons"))
                foreach (string f in Directory.GetFiles("Assets/Models/Weapons", "*.*", SearchOption.AllDirectories))
                {
                    if (f.EndsWith(".meta")) continue;
                    string path = f.Replace('\\', '/');
                    if (Path.GetFileNameWithoutExtension(path).ToLowerInvariant().Contains("katana") && AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                    { Directory.CreateDirectory("Assets/Resources/Weapons"); Wrap(path, "Assets/Resources/Weapons/katana.prefab"); break; }
                }
            if (Directory.Exists("Assets/Models/Trees"))
                foreach (string f in Directory.GetFiles("Assets/Models/Trees", "*.*", SearchOption.AllDirectories))
                {
                    if (f.EndsWith(".meta")) continue;
                    string path = f.Replace('\\', '/');
                    if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) continue;
                    Wrap(path, "Assets/Resources/Trees/" + Path.GetFileNameWithoutExtension(path) + ".prefab");
                }
            Debug.Log("RunakRC characters: male=" + haveM + " female=" + haveF + ", animation files in Resources/Animations: " + Directory.GetFiles("Assets/Resources/Animations").Length / 2);
        }

        static void WrapFolder(string from, string to)
        {
            if (!Directory.Exists(from)) return;
            Directory.CreateDirectory(to);
            foreach (string f in Directory.GetFiles(from, "*.*", SearchOption.AllDirectories))
            {
                if (f.EndsWith(".meta")) continue;
                string path = f.Replace('\\', '/');
                if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) continue;
                Wrap(path, to + "/" + Path.GetFileNameWithoutExtension(path) + ".prefab");
            }
        }

        static bool Has(string s, string[] words)
        {
            foreach (string w in words) if (s.Contains(w)) return true;
            return false;
        }

        static Vector3 Measure(GameObject asset)
        {
            GameObject inst = Object.Instantiate(asset);
            try
            {
                Renderer[] rs = inst.GetComponentsInChildren<Renderer>();
                if (rs.Length == 0) return Vector3.zero;
                Bounds b = rs[0].bounds;
                for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
                return b.size;
            }
            finally { Object.DestroyImmediate(inst); }
        }

        static void Wrap(string sourcePath, string targetPath)
        {
            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath);
            GameObject wrapper = new GameObject(Path.GetFileNameWithoutExtension(targetPath));
            GameObject child = (GameObject)PrefabUtility.InstantiatePrefab(src);
            child.transform.SetParent(wrapper.transform, false);
            PrefabUtility.SaveAsPrefabAsset(wrapper, targetPath);
            Object.DestroyImmediate(wrapper);
        }
    }
}
