using FantasyMerchant.Environment;
using FantasyMerchant.Sounds;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private static string[] whispers;

        private string RumorLine(out int id)
        {
            if(whispers==null) whispers=Resources.Load<TextAsset>("Data/DebtWhispers").text.Trim().Split('\n');
            var sky=FindFirstObjectByType<WeatherSystem>();
            if(book.Mint.Open(world.Day,world.Hour)){id=20; return whispers[20].Trim().Split('|')[GameLanguage.Code==GameLanguage.Thai?1:0];}
            id=book.DailyRumor(world.Day,sky && (sky.CurrentWeather==WeatherType.Foggy ||
                sky.CurrentWeather==WeatherType.HeavyRain));
            if(id<0 || id>=whispers.Length) return "...";
            var words=whispers[id].Trim().Split('|');
            return words[GameLanguage.Code==GameLanguage.Thai?1:0];
        }

        private void Whisper()
        {
            string line=RumorLine(out int id);
            string art=id<5?"thirdCuff":id<10?"thirdPot":id<15?"thirdLake":id<20?"sealDoor":
                id<25?"thirdCity":id<32?"lanternRow":"barterScale";
            SceneArt(art,"Rumor",line);
            if(id<5) At(Icon(page,"Nightpaw",DebtPictures.Get(4)),46,54,466,281);
            SoundHost.Noise(id<5?"debt_bell":id<10?"debt_pot":id<15?"debt_water":"paper",.55f);
            SealBack(()=>ShowTab(0));
        }
    }
}
