using System;
using System.Collections;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private void SeaReceipt()
        {
            SceneArt("lastSlip","Future Receipt","ITEM: ONE BLANK PAGE. BUYER: [illegible].");
            ActionAt("WetSlip","Dip the corner in water",655,401,626,()=>Soak(()=>
            {
                SceneArt("lastCrown","Future Receipt","A crown blooms in the wet paper. Under it, a line of tiny letters: ‘Mermaid Shoal’.");
                SoundHost.Noise("debt_water",.55f);
                At(Icon(page,"Crown",TaleArt.Get("crown")),506,-322,288,240);
                ContinueEnd(Aftercare);
            }),Skin.Blue);
        }

        private void ReflectFish()
        {
            if(book.SawReflection || WagonStock.Count("sea_mirror")==0) return;
            var fish=Icon(page,"Mirrorfish",SeaArt.Get("sea_mirror"));
            At(fish,958,512,104,56);
            StartCoroutine(LateReflection(fish));
        }

        private IEnumerator LateReflection(UnityEngine.UI.Image fish)
        {
            yield return new WaitForSecondsRealtime(.5f);
            if(!fish || !fish.isActiveAndEnabled || !MarketOpen || WagonStock.Count("sea_mirror")==0 ||
                !new ThirdTrade().Commit(world,book,book.Glimpse)) yield break;
            SoundHost.Noise("debt_water",.4f);
            var mask=Icon(page,"LateMask",MarketArt("mask"));
            At(mask,926,566,168,156);
            mask.color=new Color(.62f,.80f,1f,.86f);
            mask.rectTransform.localScale=new Vector3(1f,-1f,1f);
            mask.rectTransform.anchoredPosition+=Vector2.down*156f;
            mask.raycastTarget=false;
            yield return new WaitForSecondsRealtime(.5f);
            if(mask) Destroy(mask.gameObject);
        }

        private void SeaGift(int id,int x,int y,int w,Func<bool> present,Action back)
        {
            string item=id switch {1=>"sea_betta",2=>"sea_manta",3=>"sea_crab",_=>"sea_inkcap"};
            if(!Live || !book.CanOfferSea(world.Day,id) || WagonStock.Count(item)==0) return;
            string name=id switch {1=>"Odette",2=>"Caspian",3=>"Nightpaw",_=>"Isolde"};
            string action=id switch {1=>"Give Fan-dancer Betta x1",2=>"Show Starlit Manta",3=>"Give Grumble Crab x1",_=>"Trade Inkcap x1 for a hint"};
            ActionAt("SeaGift",action,x,y,w,()=>
            {
                var trade=new ThirdTrade();
                if(!trade.Commit(world,book,()=>present() && book.OfferSea(world.Day,id) &&
                    (id==2 ? WagonStock.Count(item)>0 : trade.Bag.Remove(item,1)))) return;
                SoundHost.Noise("pearl_note",.5f);
                string reply=id switch {
                    1=>"A bow for me? Wait. Let me put down my fan so I can clap.",
                    2=>"Keep her. See that extra star? That is where the bridge ends in my dreams. Ask Jun at the south bridge after dusk.",
                    3=>"The crab grumbles. Nightpaw grumbles back. A small paw slides the full saucer over to his guest.",
                    _=>Account.Closed?"Wet the corner of the blank-page receipt. A crown is an address, too.":"At the last lantern, look past the light. Ask Jun where the road ends."
                };
                if(id==1 || id==2) AtStall(id==1?"stall2":"stall5",name,reply);
                else SceneArt(id==3?"lastOut":"thirdPot",name,reply);
                At(Icon(page,"SeaToken",SeaArt.Get(item)),id<3?767:1290,id<3?230:300,169,122);
                ActionAt("Back","Back",655,401,626,back,Skin.Blue);
            },Skin.Plum);
        }
    }

    public sealed partial class FarlightScene
    {
        private void SnailTea()
        {
            if(!book.CanOfferSea(world.Day,0) || WagonStock.Count("sea_snail")==0) return;
            PressAt("SeaGift","Give Teapot Snail x1",691,635,869,70,()=>
            {
                var trade=new ThirdTrade();
                if(!trade.Commit(world,book,()=>room==6 && Visit.AtMarket(world.Day) &&
                    book.OfferSea(world.Day,0) && trade.Bag.Remove("sea_snail",1))) return;
                SoundHost.Noise("debt_spoon",.5f);
                ReadScene("Snail",()=>Talk(6),(6,"Hear that whistle? The tea is ready. I shall set a thimble out for the little brewer."));
            },Skin.Plum);
        }

        private void BridgeMeeting()
        {
            SeaSpot.Put(town.transform,"DreamBridge",PlumMap.SouthBridge,"Jun and Caspian",2.1f,32,
                ()=>!town.Telling && world.Hour>=18 && Visit.Met(7) && (book.Fair.Trust(5)>0 || book.Fair.Received(5)),()=>
                {
                    SoundHost.Noise("pearl_bell",.44f);
                    ReadScene("DreamBridge",Explore,(7,"Does the lake make a sound when nobody is listening?"),
                        (-2,"Caspian takes off his hat. A drop falls from the brim."),
                        (-3,"I dream of a street seen from above. Each roof rings a different note when it rains."),
                        (7,"Then the lake has been playing us a song."),
                        (-3,book.Fair.Received(5)?"Take Little Drowned Town to Old Street. Start at the seed shop and follow the roofs.":"I am building it one roof at a time. Come find me at the night market."));
                });
        }
    }
}
