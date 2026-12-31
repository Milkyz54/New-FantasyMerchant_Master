using System;
using UnityEngine;

namespace FantasyMerchant.UI
{
    // Same 640 x 360 grid as the town at the south bridge. Coordinates start at the top.
    internal sealed class QuayWoodwork
    {
        private const int Ink=0x281829, Plum=0x512033, Red=0x93262b, Coral=0xd8422d, Brass=0xbc6931, Gold=0xf6bb52, Light=0xffedaa;
        private static readonly int[] Silk={0x166460,0xa6342a,0x797125,0x244b82,0x992048,0x563369,0x176076,0x354165,0x3d5883,0x8a3431,0x296459,0x674569};
        private static readonly Sprite[] Rooms=new Sprite[Silk.Length];
        private readonly Color32[] pixels=new Color32[640*360];
        private readonly System.Random rng;
        private readonly int tone, id;

        internal static Sprite Get(int key)
        {
            if(!Rooms[key]) Rooms[key]=new QuayWoodwork(key).Paint();
            return Rooms[key];
        }

        private QuayWoodwork(int index)
        {
            id=index;
            tone=Silk[id];
            rng=new System.Random(680+id);
        }

        private void Bar(int x,int y,int w,int h,int c)
        {
            var color=new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
            for(int j=Math.Max(0,y);j<Math.Min(360,y+h);j++)
                for(int i=Math.Max(0,x);i<Math.Min(640,x+w);i++) pixels[(359-j)*640+i]=color;
        }
        private void Disc(int x,int y,int r,int c,int height=0)
        {
            if(height==0) height=r;
            for(int j=-height;j<=height;j++)
            {
                int dx=(int)(r*Math.Sqrt(Math.Max(0,1-j*j/(double)(height*height))));
                Bar(x-dx,y+j,dx*2+1,1,c);
            }
        }
        private void Frame(int x,int y,int w,int h,int c,int edge=Gold)
        {
            Bar(x,y,w,h,Ink); Bar(x+1,y+1,w-2,h-2,Brass);
            Bar(x+1,y+1,w-3,h-3,edge); Bar(x+2,y+2,w-4,h-4,c);
        }
        private void Timber(int x,int y,int w,int h)
        {
            Frame(x,y,w,h,0x77332a,0x9d5035);
            Bar(x+2,y+2,w-4,2,0xce7641);
            Bar(x+2,y+h-4,w-4,2,Plum);
            for(int k=0;k<w/4;k++) Bar(x+rng.Next(2,w-8),y+rng.Next(4,h-3),rng.Next(2,7),1,0x602638);
        }
        private void Lamp(int x,int y,int color)
        {
            Bar(x-1,16,3,y-16,Ink); Bar(x,16,1,y-16,Gold);
            Disc(x,y,11,Ink,14); Disc(x,y,10,color,13);
            Disc(x-1,y-2,8,Coral,10); Disc(x-1,y-2,6,0xff8835,10);
            for(int i=-8;i<=8;i+=4) Bar(x+i,y-9,1,19,Red);
            Disc(x-1,y,4,Gold); Disc(x-1,y,2,Light);
            Frame(x-6,y-15,13,5,Red); Frame(x-6,y+11,13,5,Red);
            Bar(x,y+16,1,6,Gold);Disc(x,y+21,2,Gold);
            Bar(x-2,y+24,5,11,Red);Bar(x-1,y+24,2,10,Coral);
        }
        private void MountainWindow()
        {
            Disc(320,95,78,Ink);Disc(320,95,75,Gold);Disc(320,95,73,Red);Disc(320,95,70,Ink);
            for(int y=-68;y<=68;y++)
            {
                int l=(int)Math.Sqrt(68*68-y*y);
                for(int x=-l;x<=l;x++)
                {
                    int c=y<-39?0x648ea8:y<-20?0x95bbc0:y<-5?0xffcc9c:0xffdfad;
                    if((x-24)*(x-24)+(y+26)*(y+26)<196) c=0xfff3bd;
                    if(y>-19+13*Math.Sin(x*.095+id)+6*Math.Sin(x*.21)) c=0x887890;
                    if(y>-6+10*Math.Sin(x*.13)+3*Math.Sin(x*.35)) c=0x3b6577;
                    if(y>9) c=y<13?0x80b9aa:0x237183;
                    Bar(320+x,95+y,1,1,c);
                }
                if(y>10 && y%3==0 && l>27) Bar(333+rng.Next(6),95+y,rng.Next(3,10),1,Gold);
            }
            for(int i=-1;i<=1;i+=2)
            {
                int x=320+i*47;
                Bar(x,45,3,100,Plum); Bar(x,45,1,100,Brass);
                for(int y=58;y<135;y+=18) Frame(x+(i<0?-10:1),y,12,13,Plum,Brass);
            }
        }
        private void Case(int x,int top,int style)
        {
            Timber(x,top,118,168-top);
            for(int y=top+6;y<140;y+=34)
            {
                Frame(x+6,y,106,31,0x402133,0x874032);
                for(int i=0;i<5;i++)
                {
                    int a=x+19+i*20,b=y+26;
                    int c=Silk[(i+style+y)%Silk.Length];
                    if(style==7 || style==4 || (style==9 && i%2==0))
                    {
                        for(int j=-8;j<8;j+=5)
                        {
                            int h=rng.Next(15,24);
                            Frame(a+j,b-h,5,h,c,Brass);Bar(a+j+1,b-h+3,3,5,Light);
                        }
                    }
                    else if(style==0 || style==2)
                    {
                        Frame(a-10,y+2,20,27,0x792f25,Brass);
                        Frame(a-7,y+6,14,7,Light,Brass);Disc(a,b-7,3,Ink);Disc(a,b-8,2,Gold);
                    }
                    else
                    {
                        int r=rng.Next(6,10);
                        Disc(a,b-r,r,Ink);Disc(a,b-r-1,r-1,style==6?0xb3dcda:c);
                        Bar(a-4,b-r*2,9,4,Gold);Bar(a-5,b-r*2,11,2,Plum);
                        Bar(a-3,b-r-3,2,4,Light);Bar(a-r+2,b-5,r*2-3,2,style==6?0x344b82:Gold);
                    }
                }
                Bar(x+4,y+30,110,2,Brass);
            }
        }
        private void Carpet(int x,int y,int w,int h)
        {
            Frame(x,y,w,h,tone);
            Frame(x+5,y+5,w-10,h-10,tone,Brass);
            for(int j=10;j<h-8;j+=8)
                for(int i=10+(j/8%2)*4;i<w-8;i+=8)
                    if((i-w/2)*(i-w/2)+(j-h/2)*(j-h/2)>1400)
                    {
                        Bar(x+i,y+j,3,1,tone+0x0b0b07);
                        Bar(x+i+1,y+j-1,1,3,tone+0x0b0b07);
                    }
            for(int i=24;i<w-24;i+=8)
            {
                Bar(x+i,y+4,3,3,Gold);
                Bar(x+i,y+h-7,3,3,Gold);
            }
            for(int i=0;i<4;i++)
            {
                int a=x+(i%2==0?8:w-22),b=y+(i<2?8:h-22);
                Frame(a,b,14,14,tone);Frame(a+4,b+4,6,6,Gold);
            }
            int mx=x+w/2,my=y+h/2;
            Disc(mx,my,35,Brass);Disc(mx,my,33,tone);
            for(int i=0;i<8;i++)
            {
                int a=mx+(int)(18*Math.Cos(i*Math.PI/4)),b=my+(int)(18*Math.Sin(i*Math.PI/4));
                Disc(a,b,10,Gold);Disc(a,b,8,tone);Disc(a,b,3,Brass);
            }
            Disc(mx,my,9,Gold);Disc(mx,my,6,Red);Disc(mx,my,3,Light);
            for(int i=2;i<w;i+=4) Bar(x+i,y+h,2,4,Brass);
        }
        private Sprite Paint()
        {
            Bar(0,0,640,360,Ink);
            for(int y=157;y<360;y+=14)
                for(int x=-(y%5)*23;x<640;x+=101)
                {
                    int color=new[]{0x985539,0x9f593d,0xa86140,0xaa6745}[rng.Next(4)];
                    Bar(x,y,100,13,color);Bar(x,y,100,1,0xc47b4f);
                    for(int i=0;i<10;i++) Bar(x+rng.Next(78),y+rng.Next(2,12),rng.Next(3,22),1,i%2==0?0x894339:0xb76a42);
                }
            for(int i=0;i<640;i+=16)
            {
                Frame(i,8,16,151,tone,Plum);
                for(int j=34;j<156;j+=16) Frame(i+2,j,12,14,tone,Brass);
            }
            MountainWindow();
            Case(62,37,id);
            Case(460,id%2==0?37:71,id==0?5:id);
            for(int i=0;i<640;i+=32)
            {
                Frame(i,0,32,26,Red,Brass);
                Frame(i+4,5,24,16,tone);
                Disc(i+16,13,5,Gold);Disc(i+16,12,3,Light);
            }
            foreach(int x in new[]{25,183,437,595})
            {
                Frame(x,0,20,182,Red,Plum);Bar(x+4,3,4,169,Coral);
                foreach(int y in new[]{18,26,152,163}) Frame(x-4,y,28,7,Gold,Brass);
                Frame(x-6,168,32,16,0x8d7281);Bar(x-4,170,28,3,0xe6b78b);
            }
            foreach(int x in new[]{217,424}) Lamp(x,55,Red);
            if(id==4) for(int i=0;i<5;i++) Lamp(256+i*32,43+Math.Abs(i-2)*7,tone);
            Carpet(216,182,208,151);
            if(id==6 || id==10) { Carpet(55,194,126,112); Carpet(459,194,126,112); }
            Timber(227,131,186,45);
            for(int i=0;i<6;i++)
            {
                Frame(231+i*30,146,28,25,tone,Brass);
                Frame(235+i*30,149,20,19,tone,Plum);
                Disc(245+i*30,157,5,Gold);Disc(245+i*30,157,3,Plum);
            }
            Timber(221,120,198,24);
            Bar(222,140,196,2,Gold);
            for(int i=0;i<2;i++)
            {
                int x=i==0?57:450;
                Timber(x,200,133,25);
                Timber(x+6,222,12,17);Timber(x+115,222,12,17);
                if(id==6 || id==10) continue;
                Timber(x+10,276,112,19);
                for(int k=0;k<5;k++) Frame(x+14+21*k,284,20,20,tone,Brass);
            }
            for(int y=0;y<360;y++)
                for(int x=0;x<640;x++)
                {
                    float side=Mathf.Min(x,639-x);
                    float light=1f-Mathf.Clamp01((64-side)/64f)*.57f-Mathf.Clamp01((y-316)/44f)*.35f;
                    var c=pixels[(359-y)*640+x];
                    int dx=Math.Abs(x-320)-103,dy=y-55;
                    float glow=Mathf.Max(0,1-(dx*dx+dy*dy)/4800f);
                    if(y>156 && y<190 && (x<196 || x>444)) light*=.68f+(y-157)*.009f;
                    if(y>=176 && y<196 && x>222 && x<419) light*=.61f+(y-176)*.019f;
                    if(y>224 && y<246 && (x>54 && x<191 || x>449 && x<583)) light*=.7f+(y-224)*.012f;
                    if(y>=294 && y<316 && (x>64 && x<180 || x>456 && x<572) && id!=6 && id!=10) light*=.74f;
                    if(y>164) light+=.035f*Mathf.Sin(x*.043f+y*.08f);
                    light=Mathf.Min(1f,light);
                    pixels[(359-y)*640+x]=new Color32((byte)Math.Min(255,c.r*light+58*glow),(byte)Math.Min(255,c.g*light+29*glow),(byte)(c.b*light),255);
                }
            var t=new Texture2D(640,360,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            t.SetPixels32(pixels); t.Apply(false,true);
            return Sprite.Create(t,new Rect(0,0,640,360),Vector2.one*.5f,16,0,SpriteMeshType.FullRect);
        }
    }
}
