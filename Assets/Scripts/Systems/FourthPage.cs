using System;
using UnityEngine;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;

namespace FantasyMerchant.Story
{
    [Serializable]
    public sealed class FourthPage
    {
        [SerializeField] private int date,visit,misses,invited,offer,gift,points,lessons,pact,delivery,bottles,witness,questions;
        [SerializeField] private bool sofa,called;
        [SerializeField] private int redNight;
        internal bool SawMoon(int day)=>redNight==day;
        public bool LetterAtDoor(int day)=>redNight>0 && day==redNight+1 && invited<redNight;
        public FourthPage Copy()=>(FourthPage)MemberwiseClone();
        public int Date=>date;
        public int Points=>points;
        public int Lessons=>lessons;
        public int Due=>delivery;
        public int Bottles=>bottles;
        public bool Called=>called;
        public bool Coming(int day)=>day>0 && visit==day;
        public bool Invited(int day)=>Coming(day)&&invited==day;
        public bool Available(int day)=>Invited(day)&&offer!=day;
        public bool CanGift(int day)=>Invited(day)&&gift!=day;
        public bool CanClaim(int day)=>delivery>0 && day>=delivery;
        public bool CanTakeSofa=>points>=20 && !sofa;
        public bool Active(int day)=>day>0 && pact==day;
        public bool NeedsWitness=>witness>0;
        public bool Dawn(int day,bool busy,bool blood,int roll)
        {
            if(day<1 || day<date) return false;
            bool newMoon=blood && redNight!=day;
            if(newMoon) redNight=day;
            if(Coming(day))return newMoon;
            bool forced=blood || LetterAtDoor(day) || witness>0 && day>=witness;
            if(day==date && !forced) return false;
            date=day;
            if(forced) visit=day;
            else if(day>=25 && !busy && (visit==0 || day-visit>8))
            {
                if(roll<8 || misses>=13) visit=day;
                else misses++;
            }
            if(visit==day) misses=0;
            return true;
        }
        public bool Archive(DebtJournal book,int day,int floor,string boss)
        {
            if(day<=0 || floor!=7 || boss!="LICH" || !book.HasPage(1) || !book.Collect(DebtClue.Signature,day)) return false;
            witness=day+1;
            return true;
        }
        public bool Invite(DebtJournal book,int day,int hour)
        {
            if(!Coming(day)||Invited(day)||hour<20||hour>=23) return false;
            if(witness>0 && day>=witness && book.Has(DebtClue.Signature))
            {
                if(!book.RecordPage(4)) return false;
                witness=0;
            }
            invited=day;
            return true;
        }
        public bool Choose(int day,int id)
        {
            if(!Available(day)) return false;
            switch(id)
            {
                case 0: pact=day+1;break;
                case 1: case 2:
                    if(delivery!=0 || id==2 && points<10) return false;
                    bottles=id*2;delivery=day+12;break;
                case 3:
                    if(lessons>=6) return false;
                    lessons++;points+=2;break;
                default:return false;
            }
            offer=day;
            return true;
        }
        public bool Present(int day,int id)
        {
            if(!CanGift(day)||id<0||id>2) return false;
            points+=id==0?1:id==1?4:8;
            gift=day;
            return true;
        }
        internal bool Claim(int day)
        {
            if(!CanClaim(day)) return false;
            bottles=delivery=0;
            return true;
        }
        internal bool TakeSofa(){if(!CanTakeSofa)return false;sofa=true;return true;}
        public bool Asked(int i)=>(questions&(1<<i))!=0;
        public bool Ask(DebtJournal b,int i)
        {
            if(!b.HasPage(4)||i<0||i>2||Asked(i)||questions!=0 && (!b.ExtraQuestion||(questions&(questions-1))!=0)) return false;
            questions|=1<<i;return true;
        }
        public bool Call(DebtJournal b)
        {
            if(!b.Solved(6)||called) return false;
            called=true;return true;
        }
        internal static bool LichSpeech(string id)
        {
            if(id!="LICH" || !Application.isPlaying)return false;
            var save=UnityEngine.Object.FindFirstObjectByType<SaveSystem>();
            return save && DebtSaveBridge.Current(save).Solved(3);
        }
        internal static bool PactToday()
        {
            if(!Application.isPlaying || !DailyCycleSystem.Instance) return false;
            var save=UnityEngine.Object.FindFirstObjectByType<SaveSystem>();
            return save && DebtSaveBridge.Current(save).Fourth.Active(DailyCycleSystem.Instance.TotalDaysElapsed+1);
        }
        internal static void Fallen(int floor,string id)
        {
            if(floor!=7 || id!="LICH" || !DailyCycleSystem.Instance) return;
            var save=UnityEngine.Object.FindFirstObjectByType<SaveSystem>();
            if(!save) return;
            var b=DebtSaveBridge.Current(save);
            if(!b.Fourth.Archive(b,DailyCycleSystem.Instance.TotalDaysElapsed+1,floor,id)) return;
            GameClockSaveBridge.CaptureAndSave();
            if(SaveSystemErrorNotifyBridge.TrySaveGame(save)) UI.OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
        }
    }
}
