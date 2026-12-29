using System.Collections.Generic;
using FantasyMerchant.Story;

namespace FantasyMerchant.NPC
{
    public static class PlumCourt
    {
        public static string Id(int person)=>person switch
        {
            4=>"plum_lian",7=>"plum_jun",3=>"plum_yushan",_=>null
        };
        internal static void Register(IDictionary<string,NPCData> roster)
        {
            void Guest(int n,string name,string gender)
            {
                var key=Id(n);
                roster[key]=new NPCData{id=key,nameEn=name,gender=gender,location="Plumhollow",
                    shopOpenHour=10,shopCloseHour=18,dateable=true,dislikedGiftIds=new List<string>()};
            }
            Guest(4,"Lian","Female");
            Guest(7,"Jun","Male");
            Guest(3,"Yu Shan","Male");
        }
        public static bool Spouse(int n)=>Id(n)!=null && MarriageSystem.Instance &&
            MarriageSystem.Instance.GetMarriedNpcId()==Id(n);
        public static float Tide(float existing)=>Spouse(3)?System.Math.Min(.15f,existing+.05f):existing;
        public static bool Eligible(DebtJournal book,int person,int day)=>Id(person)!=null&&book!=null&&
            book.Final.Closed&&day>book.Final.SignedOn&&book.Visit.Points(person)>=100;
        public static bool Square(DebtJournal book,int day,int hour)=>book!=null&&book.Final.Open(day)&&hour>=10&&hour<18;
    }
}
