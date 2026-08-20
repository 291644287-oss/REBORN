using UnityEngine;

namespace Reborn
{
    public static class GunSoundPack
    {
        private static AudioClip pistolClip;
        private static AudioClip magnumClip;
        private static AudioClip lmgClip;
        private static AudioClip powderClip;

        public static AudioClip GetClip(int variant)
        {
            switch (variant)
            {
                case 1: return Load(ref pistolClip, "Audio/22 Pistol");
                case 2: return Load(ref magnumClip, "Audio/22 Magnum");
                case 3: return Load(ref lmgClip, "Audio/lmg_fire01");
                case 4: return Load(ref powderClip, "Audio/Black Powder");
                default: return GunshotSynthesizer.GetClip("Rifle");
            }
        }

        public static float GetPitch(int variant)
        {
            switch (variant)
            {
                case 1: return 1.05f;
                case 2: return 0.92f;
                case 3: return 0.9f;
                case 4: return 0.96f;
                default: return 1f;
            }
        }

        private static AudioClip Load(ref AudioClip cache, string path)
        {
            if (cache == null) cache = Resources.Load<AudioClip>(path);
            return cache;
        }
    }

}
namespace Reborn
{
    public static class GunshotSynthesizer
    {
        private const int SampleRate = 48000;
        private static AudioClip rifleClip;
        private static AudioClip pistolClip;
        private static AudioClip sniperClip;

        public static AudioClip GetClip(string weaponKind)
        {
            if (weaponKind == "Pistol") return pistolClip != null ? pistolClip : (pistolClip = Build(0.35f, 0.8f, 2100f, 0.30f, 0.035f, 0.42f));
            if (weaponKind == "Sniper") return sniperClip != null ? sniperClip : (sniperClip = Build(0.95f, 0.34f, 1700f, 0.50f, 0.085f, 0.90f));
            return rifleClip != null ? rifleClip : (rifleClip = Build(0.5f, 0.62f, 1950f, 0.38f, 0.045f, 0.55f));
        }

        private static AudioClip Build(float duration, float crackWeight, float crackFreq, float bodyWeight, float mechanicalDelay, float echoWeight)
        {
            int total = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[total];

            float subStart = Random.Range(150f, 190f);
            float bodyFreq = Random.Range(240f, 300f);
            float lowPass = Mathf.Clamp(crackFreq / 2100f, 0.25f, 1f);
            float noiseLow = 0f;
            float noiseMid = 0f;

            for (int i = 0; i < total; i++)
            {
                float t = i / (float)SampleRate;

                float subFreq = subStart * Mathf.Lerp(1f, 0.52f, Mathf.Clamp01(t / 0.09f));
                float sub = Mathf.Sin(2f * Mathf.PI * subFreq * t) * Mathf.Exp(-t * 26f) * 0.5f;

                float n = Random.value * 2f - 1f;
                noiseLow += (n - noiseLow) * (lowPass * 0.55f);
                noiseMid += (n - noiseMid) * (0.22f);
                float crack = (noiseLow * 0.5f + noiseMid * 0.5f) * Mathf.Exp(-t * 115f) * crackWeight;

                float body = Mathf.Sin(2f * Mathf.PI * bodyFreq * t) * Mathf.Exp(-t * 17f) * bodyWeight;

                float s = sub + crack + body;

                float mt = t - mechanicalDelay;
                if (mt > 0f)
                {
                    float mech = Mathf.Sin(2f * Mathf.PI * Random.Range(1250f, 1650f) * mt) * Mathf.Exp(-mt * 60f) * 0.22f;
                    s += mech;
                }

                float et = t - 0.18f;
                if (echoWeight > 0f && et > 0f)
                {
                    float echo = Mathf.Sin(2f * Mathf.PI * bodyFreq * et) * Mathf.Exp(-et * 9f) * echoWeight * 0.2f;
                    s += echo;
                }

                data[i] = s;
            }

            Normalize(data, 0.95f);
            FadeOut(data, 0.025f);
            FadeIn(data, 0.0015f);
            AudioClip clip = AudioClip.Create("REBORN_SynthGunshot2", total, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static void Normalize(float[] data, float target)
        {
            float peak = 0.001f;
            for (int i = 0; i < data.Length; i++) peak = Mathf.Max(peak, Mathf.Abs(data[i]));
            if (peak <= 0.001f) return;
            float scale = target / peak;
            for (int i = 0; i < data.Length; i++) data[i] *= scale;
        }

        private static void FadeIn(float[] data, float seconds)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(seconds * SampleRate), 1, data.Length);
            for (int i = 0; i < n; i++) data[i] *= i / (float)n;
        }

        private static void FadeOut(float[] data, float seconds)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(seconds * SampleRate), 1, data.Length);
            int start = data.Length - n;
            for (int i = 0; i < n; i++) data[start + i] *= 1f - i / (float)n;
        }
    }
}