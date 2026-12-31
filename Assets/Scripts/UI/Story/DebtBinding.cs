using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    // A removable cover over the standard draggable window. All measurements are in three-unit dots.
    public sealed partial class DebtJournalPanel
    {
        private static Sprite cover, jadeTab, sealTab, coin, emptyCoin;
        private readonly Image[] folios=new Image[5];

        private void Bind(RectTransform paper)
        {
            if(!cover)
            {
                cover=Cover();
                jadeTab=Tab(false);
                sealTab=Tab(true);
                coin=Stamp(true);
                emptyCoin=Stamp(false);
            }
            At(Icon(paper,"NightpawBinding",cover),-40,-30,1530,900);
            for(int i=0;i<folios.Length;i++)
            {
                folios[i]=Icon(paper,"Folio"+(i+1),emptyCoin);
                At(folios[i],595+54*i,778,45,45);
            }
        }

        private void MarkPage(int selected)
        {
            for(int i=0;i<tabs.Length;i++)
            {
                tabs[i].image.sprite=i==selected?sealTab:jadeTab;
                tabs[i].interactable=i!=selected;
                folios[i].sprite=book.HasPage(i+1)?coin:emptyCoin;
            }
        }

        private const int InkEdge=0x281e33, Bronze=0xad5838, GoldLeaf=0xf2b954, Shine=0xffedac;
        private sealed class Block
        {
            private readonly Texture2D surface;
            internal Block(int w,int h)
            {
                surface=new Texture2D(w,h,TextureFormat.RGBA32,false)
                    {filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                surface.SetPixels32(new Color32[w*h]);
            }
            internal void Fill(int x,int y,int w,int h,int rgb)
            {
                var c=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
                for(int row=y;row<y+h;row++)
                    for(int col=x;col<x+w;col++) surface.SetPixel(col,surface.height-1-row,c);
            }
            internal void Round(int x,int y,int r,int c)
            {
                for(int j=-r;j<=r;j++)
                {
                    int half=Mathf.RoundToInt(Mathf.Sqrt(r*r-j*j));
                    Fill(x-half,y+j,half*2+1,1,c);
                }
            }
            internal Sprite Print()
            {
                surface.Apply(false,true);
                return Sprite.Create(surface,new Rect(0,0,surface.width,surface.height),Vector2.one*.5f,16,0,SpriteMeshType.FullRect);
            }
        }

        private static Sprite Cover()
        {
            var b=new Block(510,300);
            void Rim(int n,int c)=>b.Fill(n,n,510-2*n,300-2*n,c);
            Rim(2,InkEdge); Rim(4,Bronze); Rim(5,GoldLeaf); Rim(6,0x733339);
            Rim(8,0xb34539); Rim(10,0x50243a); Rim(12,GoldLeaf); Rim(13,InkEdge);
            Rim(15,0x154047); Rim(17,0x21605e);
            // Woven silk beneath the five seals.
            for(int x=23;x<490;x+=12)
                for(int y=22;y<285;y+=12)
                    for(int k=0;k<6;k++)
                    {
                        b.Fill(x+k,y+k,1,1,0x266966);
                        b.Fill(x+11-k,y+k,1,1,0x266966);
                    }
            b.Fill(29,18,364,35,InkEdge);
            b.Fill(30,19,362,32,GoldLeaf);
            b.Fill(31,20,360,30,0xffe6b1);
            b.Fill(33,22,356,26,0xffefcb);
            // Folded paper stack, kept clear of the widest journal actions.
            b.Fill(28,93,454,175,InkEdge);
            b.Fill(29,94,452,172,Bronze);
            b.Fill(30,95,450,169,GoldLeaf);
            b.Fill(31,96,448,167,0xe9bb81);
            b.Fill(32,96,446,165,0xffedc6);
            for(int i=0;i<800;i++)
                b.Fill(33+i*137%442,97+i*71%162,2,1,i%2==0?0xfff3d9:0xfbe7bd);
            foreach(int x in new[]{0,509})
            foreach(int y in new[]{0,299})
            {
                void Corner(int a,int d,int w,int h,int c)=>
                    b.Fill(x==0?a:510-a-w,y==0?d:300-d-h,w,h,c);
                Corner(1,1,32,6,InkEdge); Corner(1,1,6,32,InkEdge);
                Corner(2,2,29,4,GoldLeaf); Corner(2,2,4,29,GoldLeaf);
                Corner(4,4,14,14,Bronze); Corner(5,5,12,12,Shine);
                Corner(6,6,10,10,GoldLeaf); Corner(8,8,6,6,InkEdge); Corner(9,9,4,4,0xd54a39);
                Corner(9,9,2,2,Shine);
                for(int j=0;j<9;j++)
                {
                    Corner(20+5*j,8,3,1,GoldLeaf);
                    Corner(8,20+5*j,1,3,GoldLeaf);
                }
                Corner(21,19,2,12,GoldLeaf); Corner(19,21,9,2,GoldLeaf);
            }
            // Nightpaw's silhouette in a full moon, ears breaking the inner rim.
            b.Round(51,35,20,InkEdge); b.Round(51,35,19,GoldLeaf);
            b.Round(51,35,17,Bronze); b.Round(51,35,16,Shine);
            for(int j=0;j<9;j++)
            {
                b.Fill(40,23+j,j+1,1,InkEdge);
                b.Fill(62-j,23+j,j+1,1,InkEdge);
            }
            b.Round(51,36,11,InkEdge); b.Fill(40,32,23,9,InkEdge);
            b.Fill(43,31,16,2,0x584267);
            foreach(int x in new[]{45,55}) b.Fill(x,35,3,5,GoldLeaf);
            b.Fill(50,40,3,1,0xf58670); b.Fill(44,45,15,3,0xbb3834);
            b.Round(51,48,3,Bronze); b.Round(51,47,2,GoldLeaf);
            for(int i=0;i<2;i++)
            {
                int start=i==0?45:308;
                b.Fill(start,276,157,1,GoldLeaf);
                b.Fill(start+5,279,147,1,0x31827b);
                b.Round(start+78,276,4,GoldLeaf); b.Round(start+78,276,2,0x9e3935);
            }
            return b.Print();
        }

        private static Sprite Tab(bool selected)
        {
            var b=new Block(86,31);
            b.Fill(0,1,86,29,InkEdge); b.Fill(1,0,84,31,InkEdge);
            b.Fill(1,2,84,26,selected?GoldLeaf:0x47938a);
            b.Fill(2,3,82,24,selected?0x872735:0x142f3e);
            b.Fill(3,4,80,20,selected?0xbc4138:0x225156);
            b.Fill(4,5,78,1,selected?0xde6341:0x356c69);
            if(selected)
            {
                b.Fill(4,26,78,2,Shine);
                for(int i=0;i<4;i++) b.Fill(39+i,27+i,8-2*i,1,GoldLeaf);
            }
            return b.Print();
        }

        private static Sprite Stamp(bool found)
        {
            var b=new Block(15,15);
            b.Round(7,7,7,InkEdge); b.Round(7,7,6,found?Shine:0x51928b);
            b.Round(7,7,5,found?Bronze:0x143940);
            if(found) b.Round(7,6,4,GoldLeaf);
            b.Fill(5,5,5,5,InkEdge); b.Fill(6,6,3,3,0x285657);
            return b.Print();
        }
    }
}
