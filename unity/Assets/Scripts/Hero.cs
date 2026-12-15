using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace RunakRC
{
    /// <summary>Plays any number of humanoid AnimationClips by name with cross-fades (no AnimatorController needed).
    /// Put clips (e.g. Mixamo FBX) in Assets/Resources/Animations and they are all picked up.</summary>
    public class AnimPlayer : MonoBehaviour
    {
        PlayableGraph graph;
        AnimationMixerPlayable mixer;
        AnimationClipPlayable[] slot = new AnimationClipPlayable[2];
        AnimationClip[] slotClip = new AnimationClip[2];
        bool[] used = new bool[2];
        int cur = -1, prev = -1;
        float blend = 1f, fadeDur = 0.2f;
        bool loop, ready;
        public AnimationClip[] clips = new AnimationClip[0];
        public AnimationClip Current;

        public void Init(Animator a, AnimationClip[] all)
        {
            clips = all ?? new AnimationClip[0];
            graph = PlayableGraph.Create("RunakHero");
            graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            mixer = AnimationMixerPlayable.Create(graph, 2);
            AnimationPlayableOutput output = AnimationPlayableOutput.Create(graph, "anim", a);
            output.SetSourcePlayable(mixer);
            graph.Play();
            ready = true;
        }

        public AnimationClip Find(params string[] keys)
        {
            foreach (string k in keys)
                foreach (AnimationClip c in clips)
                    if (c != null && c.name.ToLowerInvariant() == k) return c;
            foreach (string k in keys)
                foreach (AnimationClip c in clips)
                    if (c != null && c.name.ToLowerInvariant().Contains(k)) return c;
            return null;
        }

        public void Play(AnimationClip c, bool looping, float fade = 0.2f)
        {
            if (!ready || c == null) return;
            if (looping && c == Current && cur >= 0) return;
            int next = cur == 0 ? 1 : 0;
            if (used[next]) { mixer.DisconnectInput(next); slot[next].Destroy(); used[next] = false; }
            slot[next] = AnimationClipPlayable.Create(graph, c);
            mixer.ConnectInput(next, slot[next], 0);
            used[next] = true; slotClip[next] = c;
            prev = cur;
            cur = next;
            Current = c; loop = looping;
            fadeDur = fade;
            blend = prev < 0 ? 1f : 0f;
            mixer.SetInputWeight(cur, blend);
        }

        public bool Finished
        {
            get { return !ready || cur < 0 || loop || slot[cur].GetTime() >= slotClip[cur].length - 0.03; }
        }

        void Update()
        {
            if (!ready || cur < 0) return;
            blend = Mathf.Min(1f, blend + Time.deltaTime / Mathf.Max(0.01f, fadeDur));
            mixer.SetInputWeight(cur, blend);
            if (prev >= 0 && used[prev])
            {
                mixer.SetInputWeight(prev, 1f - blend);
                if (blend >= 1f) { mixer.DisconnectInput(prev); slot[prev].Destroy(); used[prev] = false; prev = -1; }
            }
            if (loop && slot[cur].GetTime() >= slotClip[cur].length - 0.03) slot[cur].SetTime(0);
        }

        void OnDestroy() { if (graph.IsValid()) graph.Destroy(); }
    }

    /// <summary>Third-person on-foot character (anime male / female from Resources/Characters/male|female).</summary>
    public class Hero : MonoBehaviour
    {
        public CharacterController cc;
        public AnimPlayer anim;
        public Transform model;
        public Vector2 move;        // x right, y forward (camera relative)
        public bool run, jumpReq;
        public float camYaw;
        public AnimationClip[] emotes = new AnimationClip[0];
        public PuppetRig rig;
        public int EmoteCount { get { return placeholder && rig != null ? PuppetRig.Count : emotes.Length; } }
        public string EmoteName(int i) { return placeholder && rig != null ? PuppetRig.Name(i) : (i >= 0 && i < emotes.Length ? emotes[i].name : ""); }
        public void PlayEmoteIndex(int i)
        {
            if (placeholder && rig != null) rig.Play(i);
            else if (i >= 0 && i < emotes.Length) PlayEmote(emotes[i]);
        }
        // combat / powers
        public System.Action<Vector3, Vector3, bool> onSlash;
        public System.Action<Vector3, Vector3> onWave, onGrab;
        public bool attackReq, dashReq, waveReq, grabReq, jumpHeld, swingHeld;
        public float hp = 100f, maxHp = 100f, dmgMul = 1f, regen = 0.04f, swingMul = 1f;
        public bool Dead { get { return hp <= 0f; } }
        public string state = "";
        bool swinging;
        Vector3 anchor, svel, air;
        float ropeLen, wallT, wallRun, comboT;
        int comboStep;
        LineRenderer rope;
        AnimationClip cSwing, cGlide, cClimb, hitClip;
        public float energy = 1f;
        GameObject katana;
        AnimationClip slashClip, dashClip;
        float atkCd, dashT, dashCd, swing;
        bool handKatana;

        static System.Collections.Generic.List<string> roster;
        public static System.Collections.Generic.List<string> Roster()
        {
            if (roster == null)
            {
                roster = new System.Collections.Generic.List<string>();
                foreach (GameObject g in Resources.LoadAll<GameObject>("Characters"))
                    if (!g.name.StartsWith("npc")) roster.Add(g.name);
                roster.Sort((a, b) => string.Compare(a, b, System.StringComparison.Ordinal));
                if (roster.Remove("female")) roster.Insert(0, "female");
                if (roster.Remove("male")) roster.Insert(0, "male");
                if (roster.Count == 0) { roster.Add("male"); roster.Add("female"); }
            }
            return roster;
        }


        float vy, emoteT;
        AnimationClip idle, walk, jog, jump, fall;
        bool placeholder;
        static bool warned;

        public static Hero Spawn(int which, Vector3 pos)
        {
            which = which % Roster().Count;
            GameObject root = new GameObject("Hero_" + Roster()[which]);
            root.transform.position = pos;
            Hero h = root.AddComponent<Hero>();
            h.cc = root.AddComponent<CharacterController>();
            h.cc.height = 1.8f; h.cc.radius = 0.35f; h.cc.center = new Vector3(0, 0.9f, 0);
            h.cc.stepOffset = 0.4f; h.cc.slopeLimit = 55f; h.cc.skinWidth = 0.05f;

            GameObject prefab = Resources.Load<GameObject>("Characters/" + Roster()[which]);
            if (prefab != null)
            {
                GameObject inst = Object.Instantiate(prefab, root.transform);
                Buildings.Strip(inst);
                inst.transform.localPosition = Vector3.zero;
                inst.transform.localRotation = Quaternion.identity;
                Renderer[] rs = inst.GetComponentsInChildren<Renderer>();
                if (rs.Length > 0)
                {
                    Bounds b = rs[0].bounds;
                    for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
                    float k = 1.75f / Mathf.Max(0.1f, b.size.y);
                    inst.transform.localScale *= k;
                    b = rs[0].bounds;
                    for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
                    inst.transform.position += new Vector3(pos.x - b.center.x, pos.y - b.min.y, pos.z - b.center.z);
                }
                h.model = inst.transform;
                Animator an = inst.GetComponentInChildren<Animator>();
                if (an == null) an = inst.AddComponent<Animator>();
                an.applyRootMotion = false;
                h.anim = root.AddComponent<AnimPlayer>();
                AnimationClip[] all = Resources.LoadAll<AnimationClip>("Animations");
                System.Collections.Generic.List<AnimationClip> good = new System.Collections.Generic.List<AnimationClip>();
                foreach (AnimationClip c in all) if (c != null && !c.name.StartsWith("__preview")) good.Add(c);
                h.anim.Init(an, good.ToArray());
                if (good.Count == 0 && !warned) { warned = true; Debug.LogWarning("RunakRC: no animation clips in Assets/Resources/Animations (run RunakRC > Setup Imported Assets)."); }
                if (an.avatar == null || !an.avatar.isHuman) Debug.LogWarning("RunakRC: character model has no Humanoid avatar, animations will not play. Import it as Humanoid (Setup Imported Assets does this for FBX).");
                h.idle = h.anim.Find("idle", "stand", "breath");
                h.walk = h.anim.Find("walk");
                h.jog = h.anim.Find("run", "jog", "sprint");
                h.jump = h.anim.Find("jump");
                h.fall = h.anim.Find("fall", "jump");
                h.emotes = h.anim.clips;
                h.slashClip = h.anim.Find("slash", "sword", "attack", "katana");
                h.dashClip = h.anim.Find("dash", "roll", "dodge");
                h.cSwing = h.anim.Find("swing", "hang", "web");
                h.cGlide = h.anim.Find("glide", "fly", "float");
                h.cClimb = h.anim.Find("climb", "wall");
                h.hitClip = h.anim.Find("hit", "damage", "react");
            }
            else
            {
                if (!warned) { warned = true; Debug.LogWarning("RunakRC: no character in Assets/Resources/Characters (male.prefab / female.prefab). Using a placeholder."); }
                h.placeholder = true;
                h.rig = m.GetComponent<PuppetRig>();
                bool male = which % 2 == 0;
                GameObject m = Models.Human(root.transform,
                    male ? new Color(0.2f, 0.4f, 0.9f) : new Color(0.95f, 0.4f, 0.7f),
                    male ? new Color(0.12f, 0.12f, 0.18f) : new Color(0.2f, 0.15f, 0.3f),
                    new Color(0.95f, 0.8f, 0.7f),
                    male ? new Color(0.1f, 0.1f, 0.15f) : new Color(0.6f, 0.2f, 0.9f), 1f);
                h.model = m.transform;
            }
            h.katana = BuildKatana(h);
            h.maxHp = 100f + 25f * Save.hup[0];
            h.hp = h.maxHp;
            h.dmgMul = 1f + 0.2f * Save.hup[1];
            h.regen = 0.04f * (1f + 0.25f * Save.hup[2]);
            h.swingMul = 1f + 0.15f * Save.hup[3];
            h.ApplySuit(Save.suit);
            h.ApplyHair(Save.hair);
            return h;
        }

        static GameObject BuildKatana(Hero h)
        {
            GameObject prefab = Resources.Load<GameObject>("Weapons/katana");
            GameObject k;
            if (prefab != null) { k = Object.Instantiate(prefab); Buildings.Strip(k); }
            else
            {
                k = new GameObject("Katana");
                Material steel = Mats.Lit(new Color(0.85f, 0.88f, 0.95f), 0.9f, 0.9f);
                Material dark = Mats.Lit(new Color(0.08f, 0.06f, 0.1f), 0.3f, 0f);
                Material gold = Mats.Lit(Pal.Gold, 0.7f, 0.8f);
                Prim.Make(PrimitiveType.Cube, k.transform, new Vector3(0, 0, 0.12f), new Vector3(0.035f, 0.035f, 0.28f), dark, false, "Handle");
                Prim.Make(PrimitiveType.Cube, k.transform, new Vector3(0, 0, 0.27f), new Vector3(0.11f, 0.012f, 0.05f), gold, false, "Tsuba");
                Prim.Make(PrimitiveType.Cube, k.transform, new Vector3(0, 0, 0.75f), new Vector3(0.012f, 0.04f, 0.95f), steel, false, "Blade");
                GameObject glow = Prim.Make(PrimitiveType.Cube, k.transform, new Vector3(0, 0.02f, 0.75f), new Vector3(0.016f, 0.01f, 0.95f), Mats.Glow(new Color(0.3f, 0.9f, 1f, 0.8f)), false, "Edge");
                glow.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            Animator an = h.model != null ? h.model.GetComponentInChildren<Animator>() : null;
            Transform hand = (an != null && an.isHuman) ? an.GetBoneTransform(HumanBodyBones.RightHand) : null;
            if (hand != null)
            {
                k.transform.SetParent(hand, false);
                k.transform.localScale = Vector3.one / Mathf.Max(0.001f, hand.lossyScale.x);
                h.handKatana = true;
                h.katana = k;
                h.ApplyGrip();   // saved grip (GRIP button in game)
            }
            else
            {
                k.transform.SetParent(h.transform, false);
                k.transform.localPosition = new Vector3(0.32f, 1.0f, 0.25f);
                k.transform.localRotation = Quaternion.identity;
            }
            return k;
        }

        // grip calibration, saved on the phone: rotation x/y/z (degrees) and offset along the bone
        public static Vector4 Grip
        {
            get { return new Vector4(PlayerPrefs.GetFloat("grip_rx", -90f), PlayerPrefs.GetFloat("grip_ry", 0f), PlayerPrefs.GetFloat("grip_rz", 0f), PlayerPrefs.GetFloat("grip_py", 0.04f)); }
        }

        public void NudgeGrip(int axis, float delta)
        {
            string[] keys = { "grip_rx", "grip_ry", "grip_rz", "grip_py" };
            PlayerPrefs.SetFloat(keys[axis], Grip[axis] + delta);
            PlayerPrefs.Save();
            ApplyGrip();
        }

        public void ResetGrip()
        {
            foreach (string k in new[] { "grip_rx", "grip_ry", "grip_rz", "grip_py" }) PlayerPrefs.DeleteKey(k);
            ApplyGrip();
        }

        public void ApplyGrip()
        {
            if (katana == null || !handKatana) return;
            Vector4 g = Grip;
            katana.transform.localRotation = Quaternion.Euler(g.x, g.y, g.z);
            katana.transform.localPosition = new Vector3(0, g.w, 0);
        }

        public void AddEnergy(float e) { energy = Mathf.Clamp01(energy + e); }

        public void PlayEmote(AnimationClip c)
        {
            if (anim == null || c == null) return;
            anim.Play(c, false, 0.25f);
            emoteT = Mathf.Max(1f, c.length);
        }

        public void Damage(float d)
        {
            if (hp <= 0f || dashT > 0f) return;
            hp = Mathf.Max(0f, hp - d);
            if (anim != null && hitClip != null && hp > 0f) PlayEmote(hitClip);
            Sfx.Crash(0.35f);
        }

        public void Revive(Vector3 pos)
        {
            hp = maxHp;
            cc.enabled = false; transform.position = pos; cc.enabled = true;
            swinging = false; air = Vector3.zero; vy = 0;
        }

        /// <summary>Tints clothing (real models: materials named like suit/cloth/outfit/body; placeholder: its body).</summary>
        public void ApplySuit(int i)
        {
            Color c = Pal.Paints[Mathf.Abs(i) % Pal.Paints.Length];
            if (model == null) return;
            string[] keys = { "suit", "cloth", "outfit", "shirt", "jacket", "costume", "uniform", "body" };
            foreach (Renderer r in model.GetComponentsInChildren<Renderer>())
            {
                if (placeholder && r.gameObject.name != "Body") continue;
                Material[] ms = r.materials;
                bool ch = false;
                for (int k = 0; k < ms.Length; k++)
                {
                    string n = ms[k].name.ToLowerInvariant();
                    bool hit = placeholder;
                    foreach (string key in keys) if (n.Contains(key)) hit = true;
                    if (hit && ms[k].HasProperty("_Color")) { ms[k].color = c; ch = true; }
                }
                if (ch) r.materials = ms;
            }
        }

        /// <summary>Hair colour from the salon (materials named hair; placeholder: its Hair sphere).</summary>
        public void ApplyHair(int i)
        {
            if (model == null || i <= 0) return;
            Color c = Pal.Paints[Mathf.Abs(i) % Pal.Paints.Length];
            foreach (Renderer r in model.GetComponentsInChildren<Renderer>())
            {
                Material[] ms = r.materials;
                bool ch = false;
                for (int k = 0; k < ms.Length; k++)
                {
                    bool hit = placeholder ? r.gameObject.name == "Hair" : ms[k].name.ToLowerInvariant().Contains("hair");
                    if (hit && ms[k].HasProperty("_Color")) { ms[k].color = c; ch = true; }
                }
                if (ch) r.materials = ms;
            }
        }

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (!cc.isGrounded && Mathf.Abs(hit.normal.y) < 0.3f) wallT = 0.2f;
        }

        bool TryStartSwing()
        {
            Vector3 origin = transform.position + Vector3.up * 1.5f;
            Vector3[] dirs =
            {
                (transform.forward * 0.8f + Vector3.up).normalized,
                (transform.forward * 0.4f + Vector3.up).normalized,
                (transform.forward + Vector3.up * 0.5f).normalized
            };
            foreach (Vector3 d in dirs)
            {
                RaycastHit[] hits = Physics.RaycastAll(origin, d, 60f, ~0, QueryTriggerInteraction.Ignore);
                float best = 1e9f; Vector3 bp = Vector3.zero; bool ok = false;
                foreach (RaycastHit rh in hits)
                {
                    if (rh.collider.transform.IsChildOf(transform)) continue;
                    if (rh.distance < best && rh.point.y > transform.position.y + 4f) { best = rh.distance; bp = rh.point; ok = true; }
                }
                if (ok)
                {
                    swinging = true; anchor = bp;
                    ropeLen = Mathf.Min(best, 55f);
                    svel = (air.sqrMagnitude > 1f ? air : transform.forward * 8f) + Vector3.up * Mathf.Max(0f, vy);
                    if (rope == null)
                    {
                        GameObject rg = new GameObject("Rope");
                        rg.transform.SetParent(transform, false);
                        rope = rg.AddComponent<LineRenderer>();
                        rope.positionCount = 2; rope.startWidth = 0.05f; rope.endWidth = 0.05f;
                        rope.sharedMaterial = Mats.Unlit(new Color(0.95f, 0.95f, 1f));
                        rope.useWorldSpace = true;
                        rope.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                    rope.enabled = true;
                    return true;
                }
            }
            return false;
        }

        void EndSwing()
        {
            swinging = false;
            air = new Vector3(svel.x, 0, svel.z);
            vy = svel.y + 2f;
            if (rope != null) rope.enabled = false;
        }

        void UpdateSwing(float dt, Vector3 inDir)
        {
            Vector3 c = transform.position + Vector3.up * 1.4f;
            svel += Vector3.down * 22f * dt;
            svel += inDir * 10f * swingMul * dt;
            Vector3 hv = new Vector3(svel.x, 0, svel.z);
            if (hv.magnitude > 1f) svel += hv.normalized * 5f * swingMul * dt;
            Vector3 nc = c + svel * dt;
            Vector3 off = nc - anchor;
            if (off.magnitude > ropeLen) { off = off.normalized * ropeLen; nc = anchor + off; }
            Vector3 mv = nc - c;
            svel = mv / Mathf.Max(0.0001f, dt);
            if (svel.magnitude > 48f) svel = svel.normalized * 48f;
            cc.Move(mv);
            if (hv.sqrMagnitude > 1f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(hv.normalized), 1f - Mathf.Exp(-8f * dt));
            rope.SetPosition(0, transform.position + Vector3.up * 1.6f);
            rope.SetPosition(1, anchor);
            if (cc.isGrounded && svel.y < 0f) EndSwing();
        }

        void Update()
        {
            float dt = Time.deltaTime;
            energy = Mathf.Clamp01(energy + regen * dt);
            if (atkCd > 0) atkCd -= dt;
            if (dashCd > 0) dashCd -= dt;
            if (comboT > 0) comboT -= dt; else comboStep = 0;
            if (hp <= 0f) { attackReq = waveReq = dashReq = grabReq = false; return; }

            if (attackReq && atkCd <= 0 && !swinging)
            {
                comboStep = comboT > 0 ? comboStep % 3 + 1 : 1;
                comboT = 0.9f;
                bool heavy = comboStep == 3;
                atkCd = heavy ? 0.7f : 0.38f; swing = 0.3f;
                if (anim != null && slashClip != null) PlayEmote(slashClip);
                if (onSlash != null) onSlash(transform.position + Vector3.up, transform.forward, heavy);
            }
            if (waveReq && energy >= 0.5f && atkCd <= 0.25f)
            {
                energy -= 0.5f; atkCd = 0.6f; swing = 0.3f;
                if (anim != null && slashClip != null) PlayEmote(slashClip);
                if (onWave != null) onWave(transform.position + Vector3.up * 1.1f, transform.forward);
            }
            if (grabReq && energy >= 0.35f)
            {
                energy -= 0.35f;
                if (onGrab != null) onGrab(transform.position + Vector3.up, transform.forward);
            }
            if (dashReq && energy >= 0.25f && dashCd <= 0)
            {
                energy -= 0.25f; dashCd = 0.6f; dashT = 0.18f;
                if (anim != null && dashClip != null) PlayEmote(dashClip);
            }
            attackReq = waveReq = dashReq = grabReq = false;
            if (swing > 0)
            {
                swing -= dt;
                if (!handKatana && katana != null) katana.transform.localRotation = Quaternion.Euler(0, Mathf.Lerp(-70f, 70f, 1f - Mathf.Clamp01(swing / 0.3f)), 0);
                if (swing <= 0 && !handKatana && katana != null) katana.transform.localRotation = Quaternion.identity;
            }
            if (dashT > 0)
            {
                dashT -= dt;
                cc.Move(transform.forward * 42f * dt + Vector3.down * 2f * dt);
                return;
            }

            Vector3 dir = Quaternion.Euler(0, camYaw, 0) * new Vector3(move.x, 0, move.y);
            float mag = Mathf.Clamp01(move.magnitude);
            bool grounded = cc.isGrounded;
            if (wallT > 0) wallT -= dt;

            // ---- web swing (hold SWING)
            if (swingHeld && !swinging && !grounded) TryStartSwing();
            else if (swingHeld && !swinging && grounded) { vy = 7f; }
            if (!swingHeld && swinging) EndSwing();
            if (swinging)
            {
                state = "swing";
                UpdateSwing(dt, dir.normalized * mag);
                if (anim != null && !placeholder) anim.Play(cSwing ?? fall ?? idle, true, 0.15f);
                jumpReq = false;
                return;
            }

            float speed = mag < 0.05f ? 0f : (run ? 6.8f : (mag > 0.6f ? 4.6f : 2.2f));
            state = "";
            if (grounded) { air = Vector3.zero; wallRun = 0f; if (vy < 0) vy = -2f; }
            if (jumpReq && grounded) { vy = 6.2f; emoteT = 0; }
            jumpReq = false;
            vy -= 18f * dt;

            bool wallRunning = false, gliding = false;
            if (!grounded && wallT > 0f && jumpHeld && wallRun < 1.5f)
            {
                wallRunning = true; wallRun += dt; vy = 4.5f; state = "wallrun";
            }
            else if (!grounded && jumpHeld && vy < 0.5f)
            {
                gliding = true; state = "glide";
                vy = Mathf.Max(vy, -2.8f);
                air = Vector3.MoveTowards(air, transform.forward * 14f, 14f * dt);
            }
            if (!grounded && !gliding) air = Vector3.MoveTowards(air, Vector3.zero, 2.5f * dt);

            Vector3 v = dir.normalized * speed + air;
            v.y = vy;
            cc.Move(v * dt);
            if (speed > 0.1f || air.sqrMagnitude > 4f)
            {
                emoteT = 0;
                Vector3 fd = speed > 0.1f ? dir : air;
                if (fd.sqrMagnitude > 0.001f)
                {
                    Quaternion q = Quaternion.LookRotation(new Vector3(fd.x, 0, fd.z));
                    transform.rotation = Quaternion.Slerp(transform.rotation, q, 1f - Mathf.Exp(-12f * dt));
                }
            }
            if (emoteT > 0) emoteT -= dt;

            if (placeholder)
            {
                if (rig != null) rig.walk = grounded ? Mathf.Clamp01(speed / 4.6f) : 0f;
                return;
            }
            if (anim == null) return;
            if (wallRunning) anim.Play(cClimb ?? jog ?? idle, true, 0.15f);
            else if (gliding) anim.Play(cGlide ?? fall ?? idle, true, 0.2f);
            else if (!grounded && vy > 0.5f) anim.Play(jump ?? idle, false, 0.1f);
            else if (!grounded && vy < -3f) anim.Play(fall ?? idle, true, 0.15f);
            else if (emoteT > 0 && !anim.Finished) { /* let the emote play */ }
            else if (speed > 3.5f) anim.Play(jog ?? walk ?? idle, true);
            else if (speed > 0.1f) anim.Play(walk ?? jog ?? idle, true);
            else anim.Play(idle, true, 0.25f);
        }
    }
}
