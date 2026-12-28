using UnityEngine;

namespace FantasyMerchant.UI
{
    // Painted at 480 x 270, with separate planes for the crossing.
    internal sealed class PlumPainter
    {
        private readonly Color32[] pixels;
        private readonly int width, height;
        private readonly System.Random random = new(2431);
        private const int Plum = 0x422644, Wine = 0x843853, Apricot = 0xffab79, Gold = 0xffd77e,
            Cream = 0xffedb4, Teal = 0x25606a, Moss = 0x598573, Jade = 0x96ac77, Tile = 0x333957,
            Pink = 0xe56b82, Blush = 0xffa299, Mist = 0xffcdac;

        public PlumPainter(int w, int h)
        {
            width=w; height=h; pixels=new Color32[w*h];
        }
        private static Color32 Tint(int c) => new((byte)(c>>16),(byte)(c>>8),(byte)c,255);
        private void Bar(int x,int y,int w,int h,int c)
        {
            var t = Tint(c);
            int x0=Mathf.Max(0,x), x1=Mathf.Min(width,x+w);
            for(int j=Mathf.Max(y,0);j<Mathf.Min(height,y+h);j++)
                for(int i=x0;i<x1;i++) pixels[j*width+i]=t;
        }
        private void Oval(int x,int y,int w,int h,int c)
        {
            for(int k=-h;k<=h;k++)
            {
                int span=Mathf.RoundToInt(w*Mathf.Sqrt(1f-k*k/(float)(h*h)));
                Bar(x-span,y+k,span*2+1,1,c);
            }
        }

        public Sprite Paint()
        {
            var tex=new Texture2D(width,height,TextureFormat.RGBA32,false){filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp};
            tex.SetPixels32(pixels);
            tex.Apply(false,true);
            return Sprite.Create(tex,new Rect(0,0,width,height),new Vector2(.5f,.5f),1,0,SpriteMeshType.FullRect);
        }

        public Sprite Sky()
        {
            for(int y=0;y<height;y++)
            {
                var tint=Color32.Lerp(Tint(0xffba81),Tint(0x5e5288),Mathf.Clamp01((y-85)/182f));
                for(int x=0;x<width;x++) pixels[y*width+x]=tint;
            }
            Oval(351,184,30,30,Cream);
            for(int i=0;i<28;i++)
            {
                int x=random.Next(480), y=random.Next(126,247);
                Bar(x-40,y,75,2,Mist); Bar(x-16,y+2,35,3,Mist); Bar(x-8,y+5,23,2,Mist);
            }
            for(int i=0;i<90;i++) Bar(random.Next(width),random.Next(211,269),1,1,Cream);
            for(int layer=0;layer<3;layer++)
            for(int x=0;x<width;x++)
            {
                int y=(int)(135-17*layer+19*Mathf.Sin(x*.046f+layer*4)+6*Mathf.Sin(x*.15f)+3*Mathf.Cos(x*.23f));
                Bar(x,0,1,y,layer==0 ? 0xc77984 : layer==1 ? 0x8f6281 : 0x594b70);
            }
            Bar(0,0,width,85,0x65648d);
            for(int i=0;i<600;i++)
            {
                int x=random.Next(width), y=random.Next(85);
                Bar(x,y,random.Next(2,18),1,Mathf.Abs(x-349)<random.Next(12,62) ? Apricot : i%2==0 ? 0x9892a5 : 0x514771);
            }
            return Paint();
        }

        private void Roof(int x,int y,int w,int c)
        {
            for(int i=0;i<10;i++)
            {
                int r=w-i*2;
                Bar(x-r,y+i,r*2,1,i==0?Gold:i<3?Plum:c);
                Bar(x-r-2,y+i+1,3,1,Tile); Bar(x+r-1,y+i+1,3,1,Tile);
            }
            Bar(x-w-2,y+3,2,3,Tile); Bar(x+w,y+3,2,3,Tile);
            Bar(x-w+17,y+10,2*w-34,1,Gold);
        }

        public Sprite Town()
        {
            for(int layer=0;layer<2;layer++)
            for(int x=5;x<width;x+=random.Next(26,44))
            {
                int y=random.Next(12,58)-layer*29;
                int floors=random.Next(1,4);
                Bar(x-16,0,32,y+12,Plum);
                for(int i=0;i<floors;i++)
                {
                    int z=y+i*14;
                    Bar(x-15,z,30,14,layer==0 ? Wine : 0x543754);
                    for(int k=-12;k<14;k+=6) Bar(x+k,z+3,3,6,k==0 ? Cream : Apricot);
                    Roof(x,z+11,24,layer==0?Tile:0x322b49);
                }
                Bar(x,y+floors*14+5,1,10,Plum);
            }
            return Paint();
        }

        private void Tree(int x,int y)
        {
            Bar(x-2,y,5,33,Plum);
            for(int k=0;k<16;k++) Bar(x-k,y+14+k,2*k%5+1,3,Plum);
            for(int k=0;k<23;k++)
            {
                int a=x+random.Next(-19,20), b=y+random.Next(25,48);
                Oval(a,b,10,6,Wine); Oval(a,b+3,9,6,Pink); Bar(a-4,b+6,8,2,Blush);
                Bar(a,b+8,2,1,Cream);
            }
        }

        private void Lantern(int x,int y)
        {
            Bar(x,y-8,1,16,Plum);
            Oval(x,y,4,6,Wine); Oval(x,y,3,5,0xea6743); Bar(x-1,y-3,3,7,Gold);
            Bar(x-2,y+5,5,1,Plum); Bar(x-2,y-5,5,1,Plum); Bar(x,y-9,1,3,Apricot);
        }

        public Sprite Valley()
        {
            for(int x=0;x<480;x+=46)
            {
                Oval(x,102,72,random.Next(60,96),Teal);
                Oval(x,106,66,random.Next(55,77),Moss);
            }
            Bar(0,0,480,115,0xb87669);
            for(int y=0;y<117;y+=7)
                for(int x=-8;x<480;x+=17) Bar(x+(y%2)*9,y,16,6,random.Next(2)==0 ? 0xd99174 : 0xe8a17c);
            for(int x=0;x<=480;x+=78) Tree(x,128);
            for(int i=0;i<7;i++)
            {
                int x=i<4 ? 62+i*118 : 89+(i-4)*141;
                int y=i<4 ? 122 : 48;
                var ground=(Color32[])pixels.Clone();
                Oval(x,y+1,51,47,Teal); Oval(x,y+6,49,45,Moss);
                Oval(x,y+8,45,39,Jade); Oval(x,y+4,40,35,0xbd795e);
                for (int j=y-46;j<y;j++)
                    for (int k=x-51;k<=x+51;k++) pixels[j*width+k]=ground[j*width+k];
                Oval(x,y+14,22,22,Plum); Oval(x,y+14,20,20,Gold);
                Oval(x,y+14,18,18,Tile); Bar(x-1,y-1,2,29,Wine);
                for(int j=-12;j<=12;j+=6) Bar(x+j,y+2,3,20,0x935258);
                for(int k=-3;k<=3;k++)
                {
                    Bar(x+10*k,y+35+Mathf.Abs(k),6,3,Teal);
                    Bar(x+10*k,y+38+Mathf.Abs(k),2,2,Blush);
                }
                Roof(x,y+31,38,i%2==0 ? Tile : Wine);
                Lantern(x-25,y+20); Lantern(x+25,y+20);
                Bar(x-41,y-4,82,6,Plum); Bar(x-40,y,80,3,Gold);
            }
            Tree(0,14); Tree(470,22);
            for(int x=0;x<width;x++)
            {
                int y=219-(int)(13*Mathf.Abs(Mathf.Sin(x*Mathf.PI/120)));
                Bar(x,y,1,1,Plum);
                if(x%24==12) Lantern(x,y-7);
            }
            for(int k=0;k<180;k++) Bar(random.Next(480), random.Next(90), 2,1,k%2==0?Blush:Wine);
            return Paint();
        }

        public Sprite Person(int id)
        {
            int robe = new[]{0x276069,0xb94754,0x627745,0x385492,0x994879,0xad583b,0x458270,0x664378}[id];
            int hair = id is 0 or 2 or 5 or 6 ? 0xc9b7ab : Tile;
            Oval(15,3,12,2,0x704153);
            Bar(10,3,4,7,Plum); Bar(18,3,4,7,Plum);
            Oval(16,12,8,8,Plum); Oval(16,12,7,7,robe); Bar(15,6,2,9,Gold);
            for(int i=0;i<3;i++) Bar(17,8+i*3,3,1,Cream);
            foreach(int x in new[]{6,26})
            {
                Oval(x,23,5,6,Plum); Oval(x,23,4,5,Apricot); Oval(x,23,2,3,0xcf7264);
            }
            Oval(16,23,11,10,Plum); Oval(16,23,10,9,Apricot);
            Oval(16,29,10,5,hair); Bar(6,23,2,7,hair); Bar(24,23,2,7,hair);
            foreach(int x in new[]{11,19}) { Bar(x,21,2,4,Plum); Bar(x-1,20,4,1,Pink); Bar(x-1,26,4,1,Plum); }
            Bar(14,18,4,1,Wine);
            if(id==0 || id==5) { Bar(10,18,5,2,hair); Bar(17,18,5,2,hair); }
            if(id==2) { Bar(1,30,30,2,Plum); Bar(4,32,24,2,Gold); Bar(9,34,14,3,Gold); }
            else if(id%2==0 || id==1) { Oval(20,33,6,5,hair); Oval(25,32,3,3,robe); Bar(24,32,2,2,Cream); }
            else { Bar(5,29,22,2,robe); Bar(21,28,3,4,Gold); }
            return Paint();
        }
    }
}
