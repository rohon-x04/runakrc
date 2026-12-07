using UnityEngine;

namespace RunakRC
{
    /// <summary>Procedural engine sound, attached to the AudioListener so it needs no audio files.</summary>
    public class EngineSynth : MonoBehaviour
    {
        public volatile float rpm;      // 0..1
        public volatile float load;     // 0..1
        public volatile bool boost;
        public volatile bool on;
        double phase, phase2;
        int sampleRate = 48000;

        void Awake() { sampleRate = AudioSettings.outputSampleRate; }

        void OnAudioFilterRead(float[] data, int channels)
        {
            if (!on) return;
            float f = 38f + rpm * 150f + (boost ? 25f : 0f);
            float amp = 0.035f + load * 0.05f;
            double inc = f / sampleRate, inc2 = f * 2.01 / sampleRate;
            for (int i = 0; i < data.Length; i += channels)
            {
                phase += inc; if (phase > 1) phase -= 1;
                phase2 += inc2; if (phase2 > 1) phase2 -= 1;
                float saw = (float)(phase * 2 - 1);
                float sq = phase2 < 0.5 ? 1f : -1f;
                float s = (saw * 0.7f + sq * 0.25f) * amp;
                for (int c = 0; c < channels; c++) data[i + c] += s;
            }
        }
    }

    public static class Sfx
    {
        static AudioSource src;
        static AudioClip coin, nitro, crash, click, beepLow, beepHigh, win;
        public static EngineSynth engine;
        public static bool mute;

        public static void Init(GameObject host, GameObject listenerHost)
        {
            src = host.AddComponent<AudioSource>();
            src.spatialBlend = 0f;
            coin = Tone(1250, 0.12f, 0.35f, 1.5f);
            nitro = Tone(300, 0.35f, 0.3f, 2.2f);
            crash = Noise(0.28f, 0.5f);
            click = Tone(700, 0.05f, 0.3f, 1f);
            beepLow = Tone(520, 0.2f, 0.4f, 1f);
            beepHigh = Tone(1040, 0.45f, 0.4f, 1f);
            win = Tone(880, 0.5f, 0.35f, 1.4f);
            engine = listenerHost.AddComponent<EngineSynth>();
        }

        static AudioClip Tone(float f, float dur, float vol, float sweep)
        {
            int sr = 22050, n = (int)(sr * dur);
            float[] d = new float[n];
            double ph = 0;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                double fr = f * (1 + (sweep - 1) * t);
                ph += fr / sr;
                d[i] = (float)System.Math.Sin(ph * 2 * System.Math.PI) * vol * (1 - t);
            }
            AudioClip c = AudioClip.Create("tone", n, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        static AudioClip Noise(float dur, float vol)
        {
            int sr = 22050, n = (int)(sr * dur);
            float[] d = new float[n];
            System.Random r = new System.Random(3);
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                d[i] = ((float)r.NextDouble() * 2 - 1) * vol * (1 - t) * (1 - t);
            }
            AudioClip c = AudioClip.Create("noise", n, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        static void P(AudioClip c, float v = 1f) { if (!mute && src != null && c != null) src.PlayOneShot(c, v); }
        public static void Coin() { P(coin); }
        public static void Nitro() { P(nitro); }
        public static void Crash(float v = 1f) { P(crash, Mathf.Clamp01(v)); }
        public static void Click() { P(click); }
        public static void BeepLow() { P(beepLow); }
        public static void BeepHigh() { P(beepHigh); }
        public static void Win() { P(win); }
    }
}
