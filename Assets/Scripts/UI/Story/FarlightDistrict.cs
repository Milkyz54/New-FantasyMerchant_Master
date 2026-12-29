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
        private static readonly int[] Alleys={240,720,1176,1416,1896,2352,2700,3160,3620};
        private const int Citizens=134, GroundCount=150;
        private readonly float[] progress=new float[GroundCount];
        private const int Width=3840, Height=1704;
        private static bool OutsideMarket(Vector2 p)
        {
            p+=Origin;
            foreach(int y in Roads)
                if(p.x>=132 && p.x<=3700 && Mathf.Abs(p.y-y)<=(Mathf.Abs(p.x-555)<148?21:30) && (y==350 || y==1370 || p.x<=890 || p.x>=1700))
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

        private readonly Image[] walkers=new Image[GroundCount+4];
        private static readonly string[] Animals={"animal_cat","animal_dog","wild_rabbit","animal_chicken"};
        private static string Body(int i) => i<Citizens ? "passer"+((i+i/6)%8) : i<GroundCount ? Animals[i%4] : "wild_bird";
        private static Vector2 Route(int i,float t)
        {
            float x,y;
            if(i>=GroundCount)
            {
                // Two pairs over the lake and the river. Their flight is independent of foot traffic.
                float bank=i<GroundCount+2?1896:550;
                return new Vector2(bank-150+Mathf.PingPong(t,300),689+Mathf.Sin(t*.018f)*30+12*(i%2));
            }
            // Twenty-five disjoint beats per lane. Keep the centre clear for doors and Jun.
            int lane=i%6, beat=i/6;
            x=150+beat*143+Mathf.PingPong(t,110);
            float offset=Mathf.Lerp(18,28,Mathf.InverseLerp(148,190,Mathf.Abs(x-555)));
            y=Roads[lane<2?0:lane<4?lane-1:3]+(lane%2==0?-offset:offset);
            return new Vector2(x,y);
        }

        // Test the same foot area in both directions. Birds fly above the street.
        private static bool Touches(Vector2 a,Vector2 b) =>
            Mathf.Abs(a.x-b.x)<21 && Mathf.Abs(a.y-b.y)<13;

        private bool Free(Vector2 point)
        {
            if(!OnStreet(point)) return false;
            for(int i=0;i<GroundCount;i++)
                if(Touches(Route(i,progress[i]+i*319),point+Origin)) return false;
            return true;
        }

        private void Passers()
        {
            for(int i=0;i<walkers.Length;i++)
            {
                walkers[i]=Icon(view,"Passer"+i,WorldArt.Get(Body(i)));
                var rt=walkers[i].rectTransform;
                At(rt,0,0,i<Citizens?136:122,i<Citizens?184:116);
                rt.pivot=new Vector2(.5f,0);
            }
            Stroll();
        }

        private void Stroll()
        {
            for(int i=0;i<walkers.Length;i++)
            {
                float t=travel*64+i*319;
                if(i<GroundCount)
                {
                    float before=progress[i];
                    float next=before+Mathf.Min(.09f,Time.unscaledDeltaTime)*(18+i%7*2);
                    if(!Touches(Route(i,next+i*319),street+Origin)) progress[i]=next;
                    t=progress[i]+i*319;
                }
                Vector2 p=Route(i,t);
                var body=walkers[i];
                bool show=Mathf.Abs((street+Origin-p).x)<495 && Mathf.Abs((street+Origin-p).y)<325;
                body.enabled=show;
                if(!show) continue;
                int step=(int)(travel*5+i);
                int pose=i<Citizens ? (step%2==0?0:1+step/2%2) : step%(i>=GroundCount?2:3);
                body.sprite=WorldArt.Get(Body(i)+"-"+pose);
                body.rectTransform.anchoredPosition=new Vector2(Mathf.Round(p.x)*4,-Mathf.Round(p.y)*4);
                body.rectTransform.localScale=new Vector3(Route(i,t+1).x<p.x?-1:1,1,1);
            }
        }
    }
}
