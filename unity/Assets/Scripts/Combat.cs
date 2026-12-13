using System.Collections.Generic;
using UnityEngine;

namespace RunakRC
{
    /// <summary>Street thug or crime boss. Uses an npc* character model from Resources/Characters if present, else a coloured capsule.</summary>
    public class Enemy : MonoBehaviour
    {
        public float hp = 60f, maxHp = 60f, atkDmg = 8f, speed = 3.6f;
        public bool boss, tied, down;
        public Hero target;
        float stun, atkCd, guardT, deadT, pullTarget;
        bool pulling, guarding;
        Vector3 knock;
        Transform body;
        AnimPlayer ap; AnimationClip cIdle, cRun, cHit, cAtk;
        LineRenderer line;
        float baseY;

        public bool Alive { get { return !down && !tied; } }

        public static Enemy Spawn(Transform parent, Vector3 pos, bool isBoss, Hero target, GameObject[] npcPrefabs, AnimationClip[] clips, Color tint = default(Color))
        {
            GameObject go = new GameObject(isBoss ? "Boss" : "Thug");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            Enemy e = go.AddComponent<Enemy>();
            e.boss = isBoss; e.target = target;
            e.maxHp = e.hp = isBoss ? 320f : 60f;
            e.atkDmg = isBoss ? 14f : 8f;
            e.speed = isBoss ? 4.4f : 3.6f;
            float scale = isBoss ? 1.25f : 1f;
            GameObject m = null;
            if (npcPrefabs != null && npcPrefabs.Length > 0)
            {
                m = Object.Instantiate(npcPrefabs[Random.Range(0, npcPrefabs.Length)], go.transform);
                Buildings.Strip(m);
                m.transform.localPosition = Vector3.zero; m.transform.localRotation = Quaternion.identity;
                Renderer[] rs = m.GetComponentsInChildren<Renderer>();
                if (rs.Length > 0)
                {
                    Bounds b = rs[0].bounds;
                    for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
                    m.transform.localScale *= 1.75f * scale / Mathf.Max(0.1f, b.size.y);
                    b = rs[0].bounds;
                    for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
                    m.transform.position += new Vector3(pos.x - b.center.x, pos.y - b.min.y, pos.z - b.center.z);
                    foreach (Renderer r in rs)
                    {
                        Material[] ms = r.materials;
                        for (int k = 0; k < ms.Length; k++) if (ms[k].HasProperty("_Color")) ms[k].color = Color.Lerp(ms[k].color, tint.a > 0f ? tint : (isBoss ? new Color(0.5f, 0.05f, 0.05f) : new Color(0.6f, 0.15f, 0.15f)), 0.45f);
                        r.materials = ms;
                    }
                }
                Animator an = m.GetComponentInChildren<Animator>();
                if (an == null) an = m.AddComponent<Animator>();
                if (an.avatar != null && an.avatar.isHuman && clips != null && clips.Length > 0)
                {
                    an.applyRootMotion = false;
                    e.ap = go.AddComponent<AnimPlayer>();
                    e.ap.Init(an, clips);
                    e.cIdle = e.ap.Find("idle", "stand");
                    e.cRun = e.ap.Find("run", "walk", "jog");
                    e.cHit = e.ap.Find("hit", "damage", "react");
                    e.cAtk = e.ap.Find("punch", "attack", "slash", "kick");
                }
            }
            else
            {
                m = new GameObject("Placeholder");
                m.transform.SetParent(go.transform, false);
                Color c = tint.a > 0f ? (isBoss ? tint * 0.7f : tint) : (isBoss ? new Color(0.45f, 0.05f, 0.08f) : new Color(0.7f, 0.18f, 0.18f)); c.a = 1f;
                Prim.Make(PrimitiveType.Capsule, m.transform, new Vector3(0, 0.9f * scale, 0), new Vector3(0.6f, 0.9f, 0.6f) * scale, Mats.Lit(c, 0.2f, 0f), false, "Body");
                Prim.Make(PrimitiveType.Sphere, m.transform, new Vector3(0, 1.85f * scale, 0), new Vector3(0.42f, 0.42f, 0.42f) * scale, Mats.Lit(new Color(0.9f, 0.75f, 0.65f), 0.2f, 0f), false, "Head");
                Prim.Make(PrimitiveType.Cube, m.transform, new Vector3(0, 1.1f * scale, 0.35f), new Vector3(0.1f, 0.1f, 0.6f) * scale, Mats.Lit(new Color(0.15f, 0.15f, 0.15f), 0.3f, 0f), false, "Club");
            }
            e.body = m != null ? m.transform : go.transform;
            e.baseY = pos.y;
            return e;
        }

        void OnDestroy() { if (line != null) Object.Destroy(line.gameObject); }

        /// <summary>Damage from the hero. Returns false when the guard absorbed a light hit.</summary>
        public bool Hit(float dmg, bool heavy, Vector3 from)
        {
            if (down || tied) return false;
            if (guarding && !heavy)
            {
                knock = (transform.position - from).normalized * 3f;
                Sfx.Crash(0.2f);
                return false;
            }
            if (guarding && heavy) { guarding = false; guardT = 0; stun = 1.4f; }   // guard break
            hp -= dmg;
            knock = (transform.position - from).normalized * (heavy ? 9f : 4f); knock.y = 0;
            if (ap != null && cHit != null) ap.Play(cHit, false, 0.05f);
            if (hp <= 0f) { down = true; deadT = 2.5f; }
            return true;
        }

        public void Pull() { if (!down && !tied) { pulling = true; stun = 0.2f; } }

        void Tie()
        {
            pulling = false; tied = true; deadT = 6f;
            if (line != null) line.enabled = false;
            Sfx.Nitro();
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (down || tied)
            {
                Quaternion tilt = Quaternion.Euler(down ? 85f : 0f, transform.eulerAngles.y, 0);
                if (down) body.localRotation = Quaternion.Slerp(body.localRotation, Quaternion.Euler(85f, 0, 0), 8f * dt);
                else body.localScale = Vector3.Lerp(body.localScale, new Vector3(1f, 0.6f, 1f) * (boss ? 1.1f : 1f), 5f * dt);
                deadT -= dt;
                if (deadT <= 0f) { if (down) Object.Destroy(gameObject); }
                if (down && deadT > 0f) return;
                if (tied) return;
                return;
            }
            if (target == null) return;
            Vector3 to = target.transform.position - transform.position; to.y = 0;
            float dist = to.magnitude;
            if (knock.sqrMagnitude > 0.01f) { transform.position += knock * dt; knock = Vector3.MoveTowards(knock, Vector3.zero, 18f * dt); }
            if (pulling)
            {
                if (line == null)
                {
                    GameObject lg = new GameObject("GrabLine");
                    line = lg.AddComponent<LineRenderer>();
                    line.positionCount = 2; line.startWidth = 0.06f; line.endWidth = 0.06f;
                    line.sharedMaterial = Mats.Glow(new Color(0.3f, 0.9f, 1f, 0.9f));
                    line.useWorldSpace = true;
                }
                line.enabled = true;
                line.SetPosition(0, target.transform.position + Vector3.up * 1.2f);
                line.SetPosition(1, transform.position + Vector3.up * 1.2f);
                if (dist > 1.9f) transform.position += to.normalized * 26f * dt;
                else Tie();
                return;
            }
            if (stun > 0f) { stun -= dt; return; }
            if (target.Dead) { if (ap != null && cIdle != null) ap.Play(cIdle, true); return; }
            if (dist > 0.1f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to.normalized), 1f - Mathf.Exp(-9f * dt));
            // guard: now and then raise the guard for a short time (light hits bounce off, heavy hits break it)
            if (guardT > 0f) { guardT -= dt; if (guardT <= 0f) guarding = false; }
            else if (dist < 6f && Random.value < 0.25f * dt) { guarding = true; guardT = 1.6f; }
            if (atkCd > 0f) atkCd -= dt;
            if (dist > 40f) return;
            if (dist > 1.9f && !guarding)
            {
                transform.position += to.normalized * speed * dt;
                if (ap != null && cRun != null) ap.Play(cRun, true);
            }
            else
            {
                if (ap != null && cIdle != null) ap.Play(cIdle, true);
                if (!guarding && atkCd <= 0f && dist < 2.4f)
                {
                    atkCd = boss ? 1.1f : 1.5f;
                    if (ap != null && cAtk != null) ap.Play(cAtk, false, 0.05f);
                    target.Damage(atkDmg);
                }
            }
            // stay on the ground
            RaycastHit rh;
            Vector3 o = transform.position + Vector3.up * 2f;
            if (Physics.Raycast(o, Vector3.down, out rh, 6f, ~0, QueryTriggerInteraction.Ignore) && !rh.collider.transform.IsChildOf(transform))
                transform.position = new Vector3(transform.position.x, Mathf.Lerp(transform.position.y, rh.point.y, 12f * dt), transform.position.z);
        }
    }
}
