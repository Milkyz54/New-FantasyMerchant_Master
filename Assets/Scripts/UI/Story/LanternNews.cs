using FantasyMerchant.Environment;
using FantasyMerchant.Economy;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    internal static class LanternNews
    {
        internal static string WithStall(string line)
        {
            var world=Object.FindFirstObjectByType<DebtOpening>();
            var save=Object.FindFirstObjectByType<FantasyMerchant.Core.SaveSystem>();
            if(!world || !DailyCycleSystem.Instance || world.Power<=0 || world.Riot || !save) return line;
            var fair=FantasyMerchant.Story.DebtSaveBridge.Current(save).Fair;
            var name=fair.SecondTrader();
            return name==null || fair.Date!=DailyCycleSystem.Instance.TotalDaysElapsed+1 ? line :
                GameLanguage.Say(line)+"\n"+GameLanguage.Say("Night Market")+"   19:00   /   "+name;
        }
    }

    public sealed partial class DebtJournalPanel
    {
        private void Rook()
        {
            Clear();
            activeSeller=7;
            var purse=FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            if(!MarketOpen || !Fair.Here(7) || !purse){ FairPage(); return; }
            Counter("Trader","stall7");
            Plaque("Purse",purse.Gold+" G",346);
            for(int i=0;i<2;i++)
            {
                bool sky=i==0;
                int quote=Fair.NewsPrice(sky),date=world.Day,y=i*122;
                bool read=Fair.ReportDate(sky)==date;
                At(Label(page,"Report"+i,sky?"Weather Almanac":"Rumor",32,Ink),404,y,470,90);
                ActionAt(sky?"Almanac":"Rumor",read?"...":GameLanguage.Say("Buy")+"   "+quote+" G",884,y,392,()=>
                {
                    if(read) ShowNews(sky,false);
                    else
                    {
                        Clear();
                        Counter("Trader","stall7");
                        At(Label(page,"Paper",sky?"Weather Almanac":"Rumor",40,Ink,TextAnchor.MiddleCenter),426,40,850,90);
                        At(Label(page,"About",sky?"3 d":"Nightpaw",36,Ink,TextAnchor.MiddleCenter),426,140,850,80);
                        At(Label(page,"Cost","-"+quote+" G",38,InkGold,TextAnchor.MiddleCenter),426,230,850,80);
                        ActionAt("Cancel","Cancel",-14,415,332,Rook,Skin.Blue);
                        ActionAt("ConfirmNews","Confirm",483,402,722,()=>
                        {
                            if((!sky || DailyCycleSystem.Instance.ForecastSource) &&
                                ChangeNight(()=>Fair.BuyNews(sky,date,quote,book),-quote))
                            {
                                SoundHost.Noise("paper",.6f);
                                ShowNews(sky,false);
                            }
                            else Rook();
                        });
                    }
                }).interactable=(read || purse.Gold>=quote) && (!sky || DailyCycleSystem.Instance.ForecastSource);
            }
            ActionAt("Trail","Old Path Map",404,253,872,TrailClue,Skin.Gold);
            ActionAt("Back","Back",-14,415,332,()=>LeaveCounter(7,()=>Trader(7)),Skin.Blue);
            At(Label(page,"Stars","Rook    "+Fair.Trust(7)+"    /    "+Fair.Stars(7)+" ★",31,Ink),390,402,800,80);
        }

        private void TrailClue()
        {
            Clear();
            Backdrop("desk");
            At(Icon(page,"Trail",TaleArt.Get("trail")),20,20,520,360);
            At(Label(page,"Hours","06:00 - 12:00   /   "+GameLanguage.Say("Foggy"),34,InkGold,TextAnchor.MiddleCenter),570,60,706,80);
            At(Label(page,"Clue","Five forest lanterns. Follow the sound of stone.",33,Ink,TextAnchor.MiddleCenter),570,150,706,180);
            ActionAt("Back","Back",432,394,432,Rook,Skin.Blue);
        }

        private void NewsArchive()
        {
            Clear();
            if(Fair.ReportDate(true)>0 && world.Day-Fair.ReportDate(true)<=3)
                ActionAt("Sky","Weather Almanac",235,47,850,()=>ShowNews(true,true));
            if(Fair.GuestDay>=world.Day)
                ActionAt("Visit","Rumor",235,172,850,()=>ShowNews(false,true));
            ActionAt("Back","Back",403,395,490,()=>ShowTab(4),Skin.Blue);
        }

        private void ShowNews(bool sky,bool archive)
        {
            Clear();
            Counter("Rook","stall7");
            At(Label(page,"Title",sky?"Weather Almanac":"Rumor",38,InkGold),419,0,820,85);
            if(sky)
            {
                var source=DailyCycleSystem.Instance.ForecastSource;
                for(int j=1;j<=3 && source;j++)
                {
                    int day=Fair.ReportDate(true)+j;
                    string weather=WeatherHudLabelRules.Format(source.Forecast(day,SeasonSystem.SeasonOn(day)));
                    At(Label(page,"Forecast"+j,"#"+day+"    /    "+GameLanguage.Say(weather),34,Ink),419,97*j,851,85);
                }
            }
            else At(Label(page,"Guest","Nightpaw   /   #"+Fair.GuestDay+"   /   14:00 - 17:00  ?",34,Ink),377,112,882,150);
            ActionAt("Back","Back",400,399,500,()=>{ if(archive) NewsArchive(); else Rook(); },Skin.Blue);
        }
    }
}
