using UnityEngine;

namespace FantasyMerchant.UI
{
    internal static class DebtPictures
    {
        private static readonly Sprite[] Cache = new Sprite[5];

        public static Sprite Get(int id)
        {
            if (Cache[id]) return Cache[id];
            if (id<4 && Resources.Load<Texture2D>("PixelArt/DebtClues") is { } sheet)
                return Cache[id]=Sprite.Create(sheet,new Rect(id*72,0,72,44),new Vector2(.5f,.12f),24,0,SpriteMeshType.FullRect);
            if (id==4 && FantasyMerchant.World.NightpawWagon.Picture("n_wagon") is { } coach) return Cache[id]=coach;
            if (id==4 && FantasyMerchant.World.WorldArt.Has("plumWagon"))
                return Cache[id]=FantasyMerchant.World.WorldArt.Get("plumWagon");
            var tex = new Texture2D(72, 44, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(new Color32[72 * 44]);
            const int ink = 0x322037, night = 0x423957, lilac = 0x78618a, red = 0xbc4550, rose = 0xf48b79;
            const int brown = 0x793f39, oak = 0xb56541, brass = 0xf3ad43, light = 0xffe597, ivory = 0xfff5d2;
            void Box(int x, int y, int w, int h, int c)
            {
                var color = new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);
                for (int i = x; i < x + w; i++)
                    for (int j = y; j < y + h; j++) tex.SetPixel(i, j, color);
            }
            void Disc(int x, int y, int r, int c)
            {
                for (int j = -r; j <= r; j++)
                {
                    int w = Mathf.RoundToInt(Mathf.Sqrt(r*r - j*j));
                    Box(x-w, y+j, w*2+1, 1, c);
                }
            }
            void Lamp(int x, int y)
            {
                Box(x-1,y-6,2,12,ink); Box(x-3,y-4,6,9,brown);
                Box(x-2,y-3,4,7,brass); Box(x-1,y-2,2,4,ivory);
                Box(x-2,y-6,4,1,red);
            }
            if (id == 0)
            {
                Disc(36,34,6,ink); Disc(36,34,4,brass); Disc(36,34,2,night);
                Disc(36,18,14,ink); Disc(36,18,12,oak); Disc(34,20,10,brass);
                Box(27,21,3,5,light); Box(30,26,4,2,ivory);
                Box(21,15,31,4,brown); Box(22,17,29,2,light);
                Box(34,4,3,9,ink); Disc(35,12,3,ink);
                Box(42,21,2,7,brown); Box(39,20,5,2,brown); Box(39,22,2,2,brown);
            }
            else if (id == 2)
            {
                Box(6,4,31,37,brown); Box(7,5,29,35,ivory); Box(9,10,25,28,0x817673);
                Disc(21,27,9,0x473c48); Disc(21,26,7,0xaaa69e);
                Box(15,24,13,2,0xc3b9aa); Box(19,28,9,1,0xd1c8b9);
                Box(12,10,19,8,night); Box(17,16,9,2,light);
                for (int k=0;k<4;k++) Box(14+k*4,12,2,2,brass);
                Box(32,3,34,28,oak); Box(33,4,32,26,ivory);
                for (int k=0;k<3;k++) Box(37,25-3*k,22-k,1,oak);
                Box(39,14,1,3,night); Box(40,13,1,2,night); Box(41,12,3,1,night);
                Box(44,13,1,2,night); Box(45,14,1,3,night); Box(44,10,1,4,night);
                Box(43,8,1,2,night); Box(41,7,2,1,night); Box(39,6,2,1,night);
                Box(38,7,1,2,night); Box(39,9,3,1,night); Box(42,10,3,1,night);
                Disc(60,8,5,red); Box(59,6,2,5,brass);
            }
            else if (id == 3)
            {
                Box(18,4,36,36,brown); Box(19,5,34,34,ivory);
                for (int k=0;k<8;k++) Box(21+k*4,4,2,2,ivory);
                for (int k=0;k<4;k++) Box(23,33-4*k,25-k,1,oak);
                Box(23,12,10,2,night); Box(23,9,6,1,night);
                Disc(45,13,7,red); Lamp(45,13);
            }
            else
            {
                // A wooden wagon with separate shafts, wheels and a hanging lantern.
                Box(33,10,32,3,brown); Box(37,12,29,13,ink);
                for (int k=0;k<3;k++) Box(38,14+k*3,27,2,oak);
                Box(39,15,2,14,brass); Box(62,15,2,14,brass);
                Box(38,26,28,6,brown); Box(40,32,24,3,red); Box(43,35,18,2,rose);
                for (int k=0;k<5;k++) Box(38+k*6,25,4,5,k%2==0?red:brass);
                foreach (int x in new[] {43,60})
                {
                    Disc(x,8,6,ink); Disc(x,8,4,oak); Disc(x,8,2,brass);
                }
                Lamp(37,24);
                Disc(21,14,11,ink); Disc(21,15,9,night);
                Box(13,3,5,8,ink); Box(24,3,5,8,ink); Box(11,3,6,2,ivory); Box(23,3,6,2,ivory);
                for(int k=0;k<8;k++)
                {
                    Box(5,31+k,10-k,1,ink); Box(17+k,31+k,10-k,1,ink);
                }
                Box(7,31,3,4,rose); Box(22,31,3,4,rose);
                Disc(16,24,12,ink); Disc(16,25,10,night); Box(10,33,8,1,lilac);
                foreach (int x in new[] {9,19})
                {
                    Box(x,23,5,5,light); Box(x+2,23,2,5,ink); Box(x,27,2,1,ivory);
                }
                Box(15,21,3,2,rose); Box(7,18,6,1,lilac); Box(20,18,6,1,lilac);
                Box(10,13,16,3,red); Box(11,15,12,1,rose);
                Disc(16,13,3,brass); Box(15,12,2,2,brown);
                if (id==1) { Box(12,11,9,1,ivory); Box(20,12,1,4,ivory); }
            }
            tex.Apply(false, true);
            return Cache[id] = Sprite.Create(tex, new Rect(0,0,72,44), new Vector2(.5f,.12f), 24, 0, SpriteMeshType.FullRect);
        }
    }
}
