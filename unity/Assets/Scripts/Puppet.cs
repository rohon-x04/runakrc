using UnityEngine;

namespace RunakRC
{
    /// <summary>Code-driven animation for the built-in stand-in people: walk cycle, idle and 104 emotes
    /// (13 moves x 8 styles). Real rigged characters use animation clips instead.</summary>
    public class PuppetRig : MonoBehaviour
    {
        public Transform rig, torso, head, armL, armR, legL, legR;
        public float walk;          // 0..1 how fast the character is walking
        public int loop = -1;       // emote index to repeat forever (stage dancers), -1 for none
        int emote = -1; float emoteT, emoteLen, phase;

        static readonly string[] Moves = { "Wave", "Double Wave", "Clap", "Cheer", "Flex", "Spin", "Bow", "Shuffle", "Robot", "Salute", "Stretch", "Kick", "Headbang" };
        static readonly string[] Styles = { "Classic", "Fast", "Chill", "Hyper", "Proud", "Shy", "Smooth", "Party" };
        static readonly float[] SpeedMul = { 1f, 1.4f, 0.7f, 1.8f, 1f, 1.2f, 0.85f, 1.5f };
        static readonly float[] AmpMul = { 1f, 1f, 1.2f, 0.9f, 1.3f, 0.8f, 1.1f, 1f };
        static readonly float[] BobAdd = { 0f, 0.04f, 0f, 0.08f, 0.02f, 0f, 0.05f, 0.1f };
        static readonly float[] Lean = { 0f, 0f, 0f, 0f, 8f, -8f, 0f, 5f };

        public static int Count { get { return Moves.Length * Styles.Length; } }
        public static string Name(int i) { i = Mathf.Clamp(i, 0, Count - 1); return Styles[i / Moves.Length] + " " + Moves[i % Moves.Length]; }

        public void Play(int i) { emote = Mathf.Clamp(i, 0, Count - 1); emoteT = 0f; emoteLen = 4.5f; }
        public void Cancel() { emote = -1; }
        public bool Emoting { get { return emote >= 0; } }

        struct Pose { public float lx, lz, rx, rz, llx, rlx, tyaw, tpitch, hx, hy, bob, rootYaw; }

        void Update()
        {
            if (rig == null) return;
            float dt = Time.deltaTime;
            phase += dt;
            if (loop >= 0 && emote < 0) { emote = loop; emoteT = 0f; emoteLen = 1e9f; }
            Pose p = new Pose();
            if (emote >= 0 && walk < 0.1f)
            {
                emoteT += dt;
                if (emoteT > emoteLen) emote = -1;
                else p = EmotePose(emote, emoteT);
            }
            else
            {
                if (emote >= 0) emote = -1;
                float w = Mathf.Clamp01(walk);
                float sw = Mathf.Sin(phase * 9f) * w;
                p.llx = sw * 35f; p.rlx = -sw * 35f;
                p.lx = -sw * 30f; p.rx = sw * 30f;
                p.bob = Mathf.Abs(Mathf.Cos(phase * 9f)) * 0.04f * w;
                p.tpitch = w * 5f + Mathf.Sin(phase * 1.6f) * 1f;
                p.lz = 4f; p.rz = 4f;   // arms slightly away from the body
            }
            float k = 1f - Mathf.Exp(-16f * dt);
            Aim(armL, Quaternion.Euler(p.lx, 0, -p.lz), k);
            Aim(armR, Quaternion.Euler(p.rx, 0, p.rz), k);
            Aim(legL, Quaternion.Euler(p.llx, 0, 0), k);
            Aim(legR, Quaternion.Euler(p.rlx, 0, 0), k);
            Aim(torso, Quaternion.Euler(p.tpitch, p.tyaw, 0), k);
            Aim(head, Quaternion.Euler(p.hx, p.hy, 0), k);
            rig.localPosition = new Vector3(0, p.bob, 0);
            rig.localRotation = Quaternion.Euler(0, p.rootYaw, 0);
        }

        static void Aim(Transform t, Quaternion q, float k)
        {
            if (t != null) t.localRotation = Quaternion.Slerp(t.localRotation, q, k);
        }

        Pose EmotePose(int idx, float time)
        {
            int move = idx % Moves.Length, style = idx / Moves.Length;
            float t = time * SpeedMul[style], a = AmpMul[style];
            Pose p = new Pose();
            float s = Mathf.Sin(t * 8f), s01 = 0.5f + 0.5f * Mathf.Sin(t * 3f - 1.57f);
            p.lz = 4f; p.rz = 4f;
            p.bob = BobAdd[style] * Mathf.Abs(Mathf.Sin(t * 6f));
            p.tyaw = Lean[style] * 0.5f;
            switch (move)
            {
                case 0: p.rz = 140f + s * 20f * a; break;
                case 1: p.rz = 140f + s * 20f * a; p.lz = 140f - s * 20f * a; break;
                case 2: p.lx = p.rx = -85f; p.lz = -12f + Mathf.Sin(t * 10f) * 14f * a; p.rz = -12f + Mathf.Sin(t * 10f) * 14f * a; break;
                case 3: p.lz = p.rz = 160f + s * 10f; p.bob += 0.15f * Mathf.Abs(Mathf.Sin(t * 5f)) * a; break;
                case 4: p.lz = p.rz = 90f + s * 8f * a; p.tpitch = -6f; p.hx = -8f; break;
                case 5: p.lz = p.rz = 60f; p.rootYaw = t * 300f; break;
                case 6: p.tpitch = 50f * s01 * a; p.hx = 20f * s01; p.lx = p.rx = 10f; break;
                case 7: p.llx = s * 35f * a; p.rlx = -s * 35f * a; p.lx = -s * 30f * a; p.rx = s * 30f * a; p.bob += 0.05f * Mathf.Abs(s); p.tyaw = s * 12f; break;
                case 8:
                    {
                        int q = Mathf.FloorToInt(t * 4f);
                        float r1 = Mathf.Repeat(Mathf.Sin(q * 12.9898f) * 43758.5453f, 1f), r2 = Mathf.Repeat(Mathf.Sin(q * 78.233f) * 43758.5453f, 1f);
                        p.lx = -90f * r1; p.rx = -90f * r2; p.lz = 90f * r2; p.rz = 90f * r1; p.hy = (r1 - 0.5f) * 60f; break;
                    }
                case 9: p.rx = -115f; p.rz = 20f; p.hy = 0f; break;
                case 10: p.lz = p.rz = 170f; p.tpitch = -14f * s01 * a; p.hx = -15f; break;
                case 11: p.rlx = -75f * s01 * a; p.lz = p.rz = 35f; p.tpitch = 8f; break;
                default: p.hx = 25f * s * a; p.lx = -20f * s; p.rx = 20f * s; p.lz = p.rz = 15f; p.tpitch = 6f * s; break;
            }
            if (style == 3 || style == 5 || style == 7) { float tmp = p.lz; p.lz = p.rz; p.rz = tmp; tmp = p.lx; p.lx = p.rx; p.rx = tmp; tmp = p.llx; p.llx = p.rlx; p.rlx = tmp; }
            p.tyaw += Lean[style] * 0.3f;
            return p;
        }
    }
}
