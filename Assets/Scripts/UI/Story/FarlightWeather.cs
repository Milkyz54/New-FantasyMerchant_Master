using FantasyMerchant.Environment;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        private WeatherSystem weather;
        private SeasonSystem seasons;
        private Image scenery, mist, frost;
        private static Sprite haze;
        private readonly Image[] drops=new Image[160];
        private float streetSpeed=1f;
        private float nextAmbience;
        private int lastHour=-1;
        private static Sprite Haze()
        {
            if(haze) return haze;
            var t=new Texture2D(128,128,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int y=0;y<128;y++)
            for(int x=0;x<128;x++)
            {
                float r=new Vector2(x/128f-.5f,y/128f-.5f).magnitude;
                t.SetPixel(x,y,new Color(1,1,1,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.16f,.55f,r))));
            }
            t.Apply(false,true);
            return haze=Sprite.Create(t,new Rect(0,0,128,128),Vector2.one*.5f);
        }

        private void Streetscape()
        {
            BuildQuays();
            mist=Icon(overlay,"Mist",Haze());
            mist.preserveAspect=false;
            Stretch(mist.rectTransform);
            frost=Box(overlay,"Frost",Color.clear);
            frost.raycastTarget=false;
            Stretch(frost.rectTransform);
            for(int i=0;i<drops.Length;i++)
            {
                drops[i]=Box(overlay,"Weather"+i,Color.white);
                drops[i].raycastTarget=false;
            }
            Atmosphere();
        }

        private Color TownLight()
        {
            var season=seasons ? seasons.CurrentSeason : SeasonType.Summer;
            var sky=WorldWeather.Of(WeatherSkyRules.Today(weather),season);
            float dusk=Mathf.Clamp01((clock.CurrentHour-16)/4f);
            return sky.tint*Color.Lerp(new Color(1,.976f,.91f),new Color(.48f,.51f,.74f),dusk);
        }

        private void Atmosphere()
        {
            if(timeLabel && lastHour!=clock.CurrentHour)
            {
                lastHour=clock.CurrentHour;
                timeLabel.text=lastHour+":00";
            }
            var kind=weather ? weather.CurrentWeather : WeatherType.Sunny;
            var season=seasons ? seasons.CurrentSeason : SeasonType.Summer;
            var look=WorldWeather.Of(WeatherSkyRules.Today(weather),season);
            streetSpeed=WeatherMovementSpeedRules.ResolveSpeedMultiplier(kind,true);
            var tint=TownLight();
            float night=Mathf.Clamp01((clock.CurrentHour-16)/4f);
            AnimateQuays(look,night,tint);
            scenery.color=tint;
            mist.color=new Color(.72f,.81f,.88f,look.rain>.001f?look.rain*.42f:look.fog*.58f);
            frost.color=new Color(.86f,.94f,1f,look.white*.22f);
            bool wet=look.rain>.01f, snow=look.snow>.01f;
            float amount=wet?look.rain:snow?look.snow:look.leaves*.38f;
            for(int i=0;i<drops.Length;i++)
            {
                var part=drops[i];
                part.enabled=i<amount*drops.Length;
                if(!part.enabled) continue;
                float y=Mathf.Repeat(i*291+travel*(wet?1320:snow?135:85)*(1+i%4*.12f),1110);
                float x=Mathf.Repeat(i*719-y*(wet?.14f:.03f)+Mathf.Sin(travel+i)*(wet?1:50),1920);
                part.color=wet?new Color(.71f,.86f,1,.61f):snow?Color.white:new Color(1,.73f,.72f,.84f);
                At(part,x,y-30,wet?3:8,wet?32:7);
                part.rectTransform.localEulerAngles=Vector3.forward*(wet?-8:travel*44+i);
            }
            if(travel>=nextAmbience)
            {
                nextAmbience=travel+6+Mathf.Repeat(travel,4);
                Ambience(street+Origin,wet);
            }
        }
    }
}
