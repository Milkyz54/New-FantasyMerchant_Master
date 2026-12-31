using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        private static readonly string[] West={"p_crates","p_sacks","p_trays","p_carp","p_silks","p_jars","p_stove","p_notice","p_chess","p_drum","p_table","p_silks"};
        private static readonly string[] East={"p_chess","p_stove","p_sacks","p_jars","p_parasols","p_lion0","p_jars","p_crates","p_lion1","p_pine0","p_jars","p_trays"};
        private static readonly string[] Cues={"seal_low","plum_block","paper","plum_eaves","plum_eaves","seal_knock","debt_spoon","paper"};

        private static void Detail(Transform parent,string name,Sprite sprite,int x,int y,int w,int h)
        {
            At(Icon(parent,name,sprite),x,y,w,h);
        }

        private void Furnish(int key)
        {
            void Put(string art,int x,int baseY,int size)
            {
                var pic=PlumArt.Get(art);
                if(!pic) return;
                int h=Mathf.RoundToInt(size*pic.rect.height/pic.rect.width);
                Detail(view,art,pic,x-size/2,baseY-h,size,h);
            }
            Put(West[key],370,620,key==3?135:West[key]=="p_stove"?150:232);
            Put(East[key],1550,620,key==5?142:East[key]=="p_stove"?150:218);
            Put("p_bamboo0",99,834,182);
            Put("p_bamboo1",1817,848,148);
            Put("p_plum2",key%2==0?604:1312,420,275);
            Put("p_string236",960,310,682);
            if(key==6 || key==10)
            {
                Put("p_table",356,865,282);
                Put("p_table",1554,865,282);
                Put("p_bench",356,935,170);
                Put("p_bench",1554,935,170);
            }
            else
            {
                Put(key is 1 or 2?"p_sacks":key==4?"p_silks":"p_jars",367,850,183);
                Put(key==3?"p_crates":key==7?"p_notice":"p_trays",1557,852,193);
            }
            if(key<=5)
            {
                int slot=0;
                void Exhibit(string art)
                {
                    int x=slot++ switch {0=>698,1=>1084,_=>1168};
                    Detail(view,"Display",WorldArt.Get(art),x,309,80,80);
                }
                if(key==0) for(int i=0;i<3;i++) Exhibit("i_"+Visit.Request(i));
                else foreach(var item in FarlightGoods.Catalog)
                    if(item.who==key && slot<3) Exhibit((key==4?"furn_":"i_")+item.id);
            }
            else Put(key==7?"p_notice":"p_jars",1138,392,155);
            if(room==Study) return;
            bool shop=room<7;
            var who=shop?Portrait(room):PlumArt.Get("hf_"+PlumFolk.All[8+(room-9)%10].Id);
            int left=shop?202*4:176*4;
            Detail(view,shop?"Keeper":"Resident",who,left-74,(shop?166:176)*4-158,148,158);
        }

        // The jade rail stays outside the paper so it never covers text or trade controls.
        private static void Lacquer(Transform parent,int x,int y,int w,int h)
        {
            void Line(int a,int b,int width,int height,Color32 color)
            {
                var band=Box(parent,"Inlay",color);
                band.sprite=null;
                band.raycastTarget=false;
                At(band,a,b,width,height);
            }
            Color32 jade=new(22,77,81,255), gold=new(252,196,95,255), cinnabar=new(149,41,46,255);
            Line(x-12,y-12,w+24,h+24,jade);
            Line(x-7,y-7,w+14,h+14,gold);
            Line(x-4,y-4,w+8,h+8,cinnabar);
            foreach(int a in new[]{x-14,x+w-40})
            {
                Line(a,y-16,54,8,gold); Line(a,y+h+8,54,8,gold);
                Detail(parent,"Tassel",PlumArt.Get("p_lamp"),a-42,y-38,76,196);
            }
        }

        private void MerchantFrame(int id)
        {
            var frame=Node(overlay,"MerchantAlcove");
            At(frame,242,239,342,316);
            frame.gameObject.AddComponent<RectMask2D>();
            Detail(frame,"WindowLight",QuayWoodwork.Get(id),-340,-12,1024,576);
            At(Frame(overlay,"MerchantName",Skin.Night),242,551,342,79);
            Detail(overlay,"Lanterns",PlumArt.Get("p_string236"),241,236,344,154);
        }
    }
}
