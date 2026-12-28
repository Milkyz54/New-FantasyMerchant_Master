using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        // Street coordinates remain relative to the original market square.
        private static readonly Vector2 Origin=new(816,564);
        private static readonly int[] Roads={350,786,1026,1370};
        private static readonly int[] Alleys={240,720,1176,1416,1896,2352};
        private static readonly int[] NorthSouth={240,720,2352};
        private const int Width=2592, Height=1704;
        private static bool OutsideMarket(Vector2 p)
        {
            p+=Origin;
            foreach(int y in Roads)
                if(p.x>=132 && p.x<=2460 && Mathf.Abs(p.y-y)<=30 && (y==350 || y==1370 || p.x<=890 || p.x>=1700))
                    return true;
            foreach(int x in Alleys)
            {
                if(Mathf.Abs(p.x-x)>24 || p.y<347 || p.y>1376) continue;
                if(x==1896 && p.y>432 && p.y<738) return false;
                if((x==1176 || x==1416) && p.y>527 && p.y<1048) return false;
                return true;
            }
            return false;
        }

        private readonly Image[] walkers=new Image[32];
        private static readonly string[] Animals={"animal_cat","animal_dog","wild_rabbit","animal_chicken"};
        private static string Body(int i) => i<20 ? "passer"+(i%8) : i<28 ? Animals[i%4] : "wild_bird";
        private static Vector2 Route(int i,float t)
        {
            float x,y;
            if(i>=28)
            {
                // Two pairs over the lake and the river. Their flight is independent of foot traffic.
                float bank=i<30?1896:550;
                return new Vector2(bank-150+Mathf.PingPong(t,300),689+Mathf.Sin(t*.018f)*30+12*(i%2));
            }
            if(i%4==0)
            {
                x=NorthSouth[i/4%3];
                y=350+Mathf.PingPong(t,1020);
            }
            else
            {
                y=Roads[(i+i/4)%4]+((i*31)%36-18);
                x=159+Mathf.PingPong(t,2270);
            }
            return new Vector2(x,y);
        }

        private void Passers()
        {
            for(int i=0;i<walkers.Length;i++)
            {
                walkers[i]=Icon(view,"Passer"+i,WorldArt.Get(Body(i)));
                var rt=walkers[i].rectTransform;
                At(rt,0,0,i<20?136:122,i<20?184:116);
                rt.pivot=new Vector2(.5f,0);
            }
            Stroll();
        }

        private void Stroll()
        {
            for(int i=0;i<walkers.Length;i++)
            {
                float t=travel*(i>=28?64:22+i%7*3)+i*319;
                Vector2 p=Route(i,t);
                if(i<28)
                {
                    // Give the player space without pushing them towards the bridge rail.
                    var hero=street+Origin;
                    bool vertical=i%4==0;
                    float along=vertical?p.y-hero.y:p.x-hero.x;
                    float bend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(67,15,Mathf.Abs(along)));
                    if(vertical)
                        p.x+=bend*(hero.x>=p.x?-22:22);
                    else
                    {
                        float middle=Roads[(i+i/4)%4];
                        float side=hero.y>=middle-5?-25:24;
                        p.y=Mathf.Lerp(p.y,middle+side,bend);
                    }
                    if(p.y>750 && p.y<825 && p.x>1170 && p.x<1420)
                        p.y=Mathf.Min(p.y,775);
                }
                var body=walkers[i];
                bool show=Mathf.Abs((street+Origin-p).x)<495 && Mathf.Abs((street+Origin-p).y)<325;
                body.enabled=show;
                if(!show) continue;
                int pose=(int)(travel*5+i)%(i>=28?2:3);
                body.sprite=WorldArt.Get(Body(i)+"-"+pose);
                body.rectTransform.anchoredPosition=new Vector2(Mathf.Round(p.x)*4,-Mathf.Round(p.y)*4);
                body.rectTransform.localScale=new Vector3(Route(i,t+1).x<p.x?-1:1,1,1);
            }
        }
    }
}
