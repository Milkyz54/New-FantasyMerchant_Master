using FantasyMerchant.Sounds;
using UnityEngine;

namespace FantasyMerchant.UI
{
    internal static class DebtSounds
    {
        private static AudioClip click, purr;
        public static void Play(MonoBehaviour owner, bool cat)
        {
            if (!cat) SoundHost.Noise("chest", .42f, .82f);
            var source = owner.GetComponent<AudioSource>();
            if (!source) source = owner.gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            if (cat && !purr) purr = Make(true);
            if (!cat && !click) click = Make(false);
            source.clip = cat ? purr : click;
            source.PlayDelayed(cat ? 0 : .3f);
        }

        private static AudioClip Make(bool cat)
        {
            const int hz = 24000;
            var samples = new float[cat ? hz * 2 : hz/6];
            var random = new System.Random(615);
            float rumble = 0;
            for (int i=0;i<samples.Length;i++)
            {
                float t=i/(float)hz;
                float noise=(float)random.NextDouble()*2-1;
                rumble += .06f*(noise-rumble);
                float breath = Mathf.Sin(t*4.9f);
                float pulse = Mathf.Sin(t*151f+breath*1.6f);
                samples[i] = cat ? Mathf.Sin(t*Mathf.PI*.5f)*(.64f+.26f*breath)*
                    (.12f*Mathf.Sin(603*t+3*breath)+.35f*rumble)*(.6f+.4f*pulse) :
                    .15f*Mathf.Exp(-42*t)*(Mathf.Sin(t*2544)+.4f*Mathf.Sin(t*5610)+noise);
            }
            var clip = AudioClip.Create(cat ? "NightpawPurr" : "BellClick",samples.Length,1,hz,false);
            clip.SetData(samples,0);
            return clip;
        }
    }
}
