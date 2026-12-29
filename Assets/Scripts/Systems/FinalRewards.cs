using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Story
{
    public static class FinalRewards
    {
        private static SaveSystem owner;
        private static int checkedFrame=-1;
        public static FinalAccount Current
        {
            get
            {
                if(!Application.isPlaying)return null;
                if(!owner && checkedFrame!=Time.frameCount)
                {
                    checkedFrame=Time.frameCount;
                    owner=Object.FindFirstObjectByType<SaveSystem>();
                }
                return owner?DebtSaveBridge.Current(owner).Final:null;
            }
        }
        public static int Price(int price)
        {
            if(!Application.isPlaying || !DailyCycleSystem.Instance || price<=0)return price;
            return Current?.Festival(DailyCycleSystem.Instance.TotalDaysElapsed+1)==true
                ?Mathf.Max(1,(int)((9L*price+5)/10)):price;
        }
    }
}
