using UnityEngine;
using FantasyMerchant.Sounds;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        private AudioSource stream;
        private void Ambience(Vector2 at,bool wet)
        {
            bool water=Mathf.Abs(at.x-550)<176 || Vector2.Distance(at,new Vector2(1880,590))<368;
            if(water) SoundHost.Noise(at.x>1000?"duck":"plop",.48f,.92f,.24f);
            else if(!wet && clock.CurrentHour<19) SoundHost.Noise("bird_"+(1+(int)(Time.unscaledTime%6)),.52f,1.02f,-.35f);
            else if(!wet) SoundHost.Noise("plum_eaves",.55f,1f,.35f);
        }

        private void WaterSound(float dt)
        {
            if(!stream)
            {
                stream=gameObject.AddComponent<AudioSource>();
                stream.playOnAwake=false;
                stream.spatialBlend=0;
                stream.loop=true;
                stream.volume=0;
                stream.clip=SoundTable.Clip(SoundTable.Find("brook"));
            }
            var p=street+Origin;
            float d=Mathf.Min(Mathf.Abs(p.x-550),Vector2.Distance(p,new Vector2(1880,590))-170);
            float target=moving && room<0 && !flying?Mathf.Clamp01((245-d)/180)*.37f:0;
            stream.volume=Mathf.MoveTowards(stream.volume,target,dt*.7f);
            if(stream.volume<=0 && stream.isPlaying) stream.Stop();
            else if(stream.volume>0 && stream.clip && !stream.isPlaying) stream.Play();
        }
    }
}
