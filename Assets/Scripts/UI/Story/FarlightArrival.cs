using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        private const float Flyover=5.8f;
        private RectTransform panorama;
        private CanvasGroup reveal;
        private readonly RectTransform[] sparks=new RectTransform[54];

        private void Arrival(float seconds)
        {
            if(!panorama)
            {
                panorama=Layer("JadeQuays",WorldArt.Get("plumVale"),Width,Height);
                panorama.SetSiblingIndex(coach.GetSiblingIndex());
                reveal=panorama.gameObject.AddComponent<CanvasGroup>();
                reveal.blocksRaycasts=false;
                overlay.Find("Destination").gameObject.SetActive(false);
                At(Frame(overlay,"Silk",Skin.Night),484,47,952,154);
                At(Label(overlay,"Place","Plumhollow",68,Cream,TextAnchor.MiddleCenter),484,49,952,92);
                At(Label(overlay,"Quarter","Farlight Market",32,new Color(1,.75f,.39f),TextAnchor.MiddleCenter),484,134,952,52);
                for(int i=0;i<sparks.Length;i++)
                    sparks[i]=At(Box(overlay,"Blossom",i%2==0?new Color(1,.69f,.25f):new Color(1,.8f,.84f)),0,0,9,15);
                SoundHost.Noise("plum_eaves",.68f);
            }
            float t=Mathf.Clamp01(seconds/Flyover);
            float u=Mathf.SmoothStep(0,1,t);
            float zoom=Mathf.Lerp(1.52f,4*StreetZoom,u);
            var end=Origin+street+new Vector2(0,-65/StreetZoom);
            var focus=Vector2.Lerp(new Vector2(678,374),end,u);
            focus.y+=84*Mathf.Sin(t*Mathf.PI);
            panorama.localScale=Vector3.one*zoom;
            panorama.anchoredPosition=new Vector2(960,-540)+new Vector2(-focus.x,focus.y)*zoom;
            reveal.alpha=Mathf.SmoothStep(0,1,seconds*2);
            float approach=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.62f,1,t));
            coach.anchoredPosition=new Vector2(Mathf.Lerp(-130,1076,u),-490+167*Mathf.Sin(t*Mathf.PI)+19*Mathf.Sin(seconds*4)-60*approach);
            coach.localScale=Vector3.one*Mathf.Lerp(1,.5f,approach);
            coach.localEulerAngles=Vector3.forward*(7*Mathf.Cos(6*t)*(1-t));
            for(int i=0;i<sparks.Length;i++)
            {
                int burst=i/18;
                float age=Mathf.Clamp01((seconds-.45f-burst*1.15f)/1.64f);
                float angle=i*Mathf.PI/9;
                float radius=(1-(1-age)*(1-age))*(160+i%2*48);
                sparks[i].anchoredPosition=new Vector2((burst==0?399:burst==1?1480:873)+radius*Mathf.Cos(angle),
                    -371+radius*Mathf.Sin(angle)-173*age*age);
                sparks[i].localScale=Vector3.one*Mathf.Sin(age*Mathf.PI);
                sparks[i].localEulerAngles=Vector3.forward*(angle*Mathf.Rad2Deg+90);
            }
        }
    }
}
