using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pearlmere
{
    internal static class PearlAccounts
    {
        internal static void Place(PearlCity city)
        {
            if(!SeaSaveBridge.Owner) return;
            var book=DebtSaveBridge.Current(SeaSaveBridge.Owner);
            if(book==null) return;
            if(book.Final.Result==Settlement.Pay)
                SeaSpot.Put(city.transform,"FreeClerk",new Vector2(-20f,-25.3f),"Corin",2f,26,()=>!city.Telling,()=>
                {
                    SoundHost.Noise("pearl_note",.48f);
                    SeaTalk.Play(null,("Corin","Seven. Eight. That striped one twice, I think."),
                        ("You","Still keeping accounts?"),("Corin","No. Counting fish. Because I want to."));
                    At(Icon(SeaTalk.Illustration,"Corin",FantasyMerchant.UI.TaleArt.Get("lastClerk1")),590,130,740,470);
                });
            if(book.Fair.Received(5))
                SeaSpot.Put(city.transform,"LittleTown",PearlMap.OldStreet,"Little Drowned Town",1.65f,26,()=>!city.Telling,()=>
                {
                    SoundHost.Noise("pearl_bell",.48f);
                    SeaTalk.Play(null,("Little Drowned Town","The roofs match Caspian’s model, from the seed shop to the orange tree. Even the gap for the gate."));
                    var strip=Frame(SeaTalk.Illustration,"OldStreet",Skin.Night);
                    At(strip,120,294,1680,260);
                    foreach(var house in PearlMap.OldHouses)
                        At(Icon(strip.transform,house.Art,PearlArt.Get(house.Art)),774+house.At.x*17,32,128,191);
                });
        }
    }
}
