using UnityEngine;

namespace FantasyMerchant.Story
{
    public sealed partial class LanternFair
    {
        [SerializeField] private int skyDate,rumorDate,guestDay;
        public int ReportDate(bool sky)=>sky?skyDate:rumorDate;
        public int GuestDay=>guestDay;
        public bool HasNews(int today)=>(skyDate>0 && today>=skyDate && today-skyDate<=3) ||
            (rumorDate>0 && today>=rumorDate && today<=guestDay);
        public int NewsPrice(bool sky)=>Stars(7)>=2?(sky?95:57):(sky?100:60);
        public bool BuyNews(bool sky,int date,int quote,DebtJournal journal)
        {
            if(!Here(7) || date!=day || quote!=NewsPrice(sky) || ReportDate(sky)==day) return false;
            if(sky) skyDate=day;
            else
            {
                var preview=journal.Wagon.Copy();
                int next=day;
                do
                {
                    next++;
                    preview.ObserveMorning(next,journal);
                } while(!preview.Arrives(next) && next-day<32);
                if(!preview.Arrives(next)) return false;
                guestDay=next;
                rumorDate=day;
            }
            Credit(7,quote);
            return true;
        }

        // Contents are disclosed at the counter and checked again before payment.
        [SerializeField] private int parcelDate,parcels;
        public int ParcelsLeft=>parcelDate==day?System.Math.Max(0,2-parcels):2;
        public int ParcelPrice=>Stars(6)>=2?190:200;
        public (string item,int amount) Parcel=>((day+2-ParcelsLeft)%4) switch
        {
            0=>("SilverOre",2), 1=>("Crystal",1), 2=>("AurethianTile",1), _=>("SilverOre",2)
        };
        public bool BuyParcel(int date,int count,int quote)
        {
            if(!Here(6) || date!=day || count!=ParcelsLeft || count<1 || quote!=ParcelPrice) return false;
            if(parcelDate!=day){parcelDate=day;parcels=0;}
            parcels++;
            Credit(6,quote);
            return true;
        }

        public string SecondTrader()
        {
            int seen=0;
            for(int i=0;i<8;i++) if(Here(i) && ++seen==2) return Names[i];
            return null;
        }
    }
}
