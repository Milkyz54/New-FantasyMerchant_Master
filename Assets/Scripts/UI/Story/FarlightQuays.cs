using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        // Front steps of the pavilions in plum_vale.py. The door prompt faces the street.
        private static readonly Vector2[] Homes={
            new(341,319),new(966,319),new(1570,319),new(2100,319),
            new(350,754),new(354,994),new(354,1338),new(2210,1338),
            new(2024,1338),new(2100,994),new(2238,754),new(912,1338),
            new(1580,1338),new(1300,319)
        };
        private static readonly Vector2[] Grove={
            new(403,714),new(692,705),new(403,957),new(410,1260),
            new(816,715),new(1176,741),new(1416,741),new(1774,736),
            new(1820,691),new(2160,692),new(2284,952),new(780,977),
            new(1748,980),new(846,975),new(130,730),new(847,283),
            new(667,484),new(2238,499),new(1555,470),new(1030,1310)
        };
        private readonly Image[] canopy=new Image[Grove.Length];
        private readonly Image[] lightPools=new Image[2*(Homes.Length+7)+24];
        private readonly Image[] glints=new Image[120];
        private readonly Image[] pools=new Image[4*22+6*10];
        private readonly RectTransform[] skiffs=new RectTransform[4], paddles=new RectTransform[4];
        private Image lightning;
        private float thunderAt;
        private static Sprite shine,runoffShape;

        private static Sprite Pool(bool lamp)
        {
            var tex=new Texture2D(128,64,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            for(int x=0;x<128;x++)
            for(int y=0;y<64;y++)
            {
                float dx=x/64f-1,dy=y/32f-1;
                float edge=1-dx*dx-dy*dy;
                float a=lamp?Mathf.Pow(Mathf.Max(0,edge),3):
                    Mathf.Clamp01(10*(edge-.18f*Mathf.Sin(x*.23f+y*.7f)-.12f*Mathf.Sin(y*2)))*(.75f+.2f*Mathf.Cos(y*2));
                tex.SetPixel(x,y,new Color(1,1,1,a));
            }
            tex.Apply(false,true);
            return Sprite.Create(tex,new Rect(0,0,128,64),Vector2.one*.5f);
        }

        private void BuildQuays()
        {
            if(!shine) shine=Pool(true);
            if(!runoffShape) runoffShape=Pool(false);
            scenery.transform.SetAsFirstSibling();
            for(int i=0;i<pools.Length;i++)
            {
                pools[i]=Icon(view,"Flood"+i,runoffShape);
                pools[i].preserveAspect=false;
                pools[i].transform.SetSiblingIndex(1);
            }
            for(int i=0;i<canopy.Length;i++)
            {
                var p=Grove[i];
                var tree=canopy[i]=Icon(view,"WindTree"+i,WorldArt.Get(i%3==0?"grand0":"willow"));
                int w=56+i%4*5;
                At(tree,0,0,w*4,w*5);
                tree.rectTransform.pivot=new Vector2(.5f,0);
                tree.rectTransform.anchoredPosition=new Vector2(p.x*4,-p.y*4);
            }
            for(int i=0;i<lightPools.Length;i++)
            {
                int j=i/2;
                bool bridge=j>=Homes.Length+7;
                int n=j-Homes.Length-7;
                Vector2 p=bridge?new Vector2(434+124*(n%3),Roads[n/3]):j<Homes.Length?Homes[j]:Doors[j-Homes.Length]+Origin;
                float h=j<Homes.Length?(j<4 || j==13?55:76):49;
                if(bridge) p.y+=i%2==0?-69:15;
                else p+=new Vector2(i%2==0?-65:65,-h);
                var lamp=lightPools[i]=Icon(view,"Lantern"+i,shine);
                lamp.preserveAspect=false;
                At(lamp,(p.x-42)*4,(p.y-42)*4,336,336);
            }
            for(int i=0;i<glints.Length;i++)
            {
                glints[i]=Box(view,"Current"+i,Color.clear);
                glints[i].raycastTarget=false;
            }
            for(int i=0;i<skiffs.Length;i++)
            {
                var boat=skiffs[i]=Node(view,"FlowerBoat"+i);
                At(boat,0,0,368,248);
                At(Icon(boat,"Hull",WorldArt.Get("rowboat")),0,64,368,184);
                At(Icon(boat,"Vendor",WorldArt.Get("passer"+(i*2+1))),71,4,98,132);
                for(int j=0;j<3;j++)
                    At(Icon(boat,"Cargo",WorldArt.Get("flowers"+j)),150+j*36,78+j%2*17,93,52);
                var oar=paddles[i]=At(Box(boat,"Oar",new Color(.51f,.26f,.12f)),0,0,9,148);
                oar.pivot=new Vector2(.5f,1);
                oar.anchoredPosition=new Vector2(109,-94);
                At(Box(oar,"Blade",new Color(.87f,.56f,.23f)),-5,113,19,35);
            }
            lightning=Box(overlay,"SummerLightning",Color.clear);
            lightning.raycastTarget=false;
            Stretch(lightning.rectTransform);
        }

        private void AnimateQuays(WorldWeather.Look look,float night,Color tint)
        {
            var here=street+Origin;
            for(int i=0;i<canopy.Length;i++)
            {
                canopy[i].color=tint;
                canopy[i].rectTransform.localEulerAngles=Vector3.forward*
                    ((1+look.wind*4)*Mathf.Sin(travel*2+Grove[i].x*.012f)+.5f*Mathf.Sin(travel*4+i));
            }
            foreach(var body in walkers) body.color=Color.Lerp(Color.white,tint,.66f);
            for(int i=0;i<lightPools.Length;i++)
                lightPools[i].color=new Color(1,.62f,.14f,night*(.48f+.05f*Mathf.Sin(travel*4+i)));
            for(int i=0;i<skiffs.Length;i++)
            {
                float lo=Roads[i]+68,hi=i==3?1500:Roads[i+1]-59;
                float y=Mathf.Lerp(lo,hi,.5f+.49f*Mathf.Cos(travel*.23f+i));
                float x=555+20*Mathf.Sin(travel*.34f+i*5);
                skiffs[i].anchoredPosition=new Vector2(x*4-184,-y*4+234+4*Mathf.Sin(travel*4));
                paddles[i].localEulerAngles=Vector3.forward*(-35+27*Mathf.Sin(travel*3+i));
            }
            bool storm=look.storm>.01f;
            for(int i=0;i<pools.Length;i++)
            {
                var pool=pools[i];
                pool.enabled=storm;
                if(!storm) continue;
                float x=i<88?158+i%22*106:Alleys[(i-88)/10];
                float y=i<88?Roads[i/22]+14*Mathf.Sin(i*4):405+(i-88)%10*99;
                pool.enabled=OnStreet(new Vector2(x,y)-Origin) && Mathf.Abs(x-555)>150;
                At(pool,(x-(i<88?52:23))*4,(y-13)*4,i<88?416:184,104);
                pool.color=new Color(.27f,.58f,.74f,.69f+.09f*Mathf.Sin(travel*3+i));
            }
            if(storm && travel>=thunderAt)
            {
                thunderAt=travel+11;
                SoundHost.Noise("thunder_far",.55f);
            }
            lightning.color=new Color(.81f,.88f,1,storm?.19f*Mathf.Clamp01(1-(travel+11-thunderAt)*2):0);
            for(int i=0;i<glints.Length;i++)
            {
                var strip=glints[i];
                bool pond=i>=80;
                float y=pond?590+80*Mathf.Sin(i*7.3f):Mathf.Floor(here.y-195)+Mathf.Repeat(i*43+travel*(19+i%9)-Mathf.Floor(here.y),300);
                float x=pond?1970+110*Mathf.Cos(i*3.4f):555+Mathf.Sin(y/117)*12+(i*41%151)-75;
                bool draw=Mathf.Abs(here.x-x)<265;
                if(!pond) foreach(int road in Roads) if(Mathf.Abs(y-road)<57) draw=false;
                strip.enabled=draw;
                if(!draw) continue;
                strip.color=new Color(.71f,1,.95f,(.36f+.32f*Mathf.Sin(i+travel*3))*(1-night*.7f));
                At(strip,(x+Mathf.Sin(travel+i)*4)*4,y*4,8+i%9*5,4);
            }
        }
    }
}
