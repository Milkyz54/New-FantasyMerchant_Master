using System;
using System.Collections.Generic;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using FantasyMerchant.Story;
using UnityEngine;

namespace FantasyMerchant.UI
{
    // All effects in a single receipt, including those not inside the journal.
    internal sealed class ThirdTrade
    {
        private readonly List<Action> undo=new();
        internal WagonStock Bag {get;private set;}
        internal bool Commit(DebtOpening world,DebtJournal book,Func<bool> apply)
        {
            if(!world || world.Book!=book || world.Danger || ErrorModalController.IsVisible) return false;
            var before=JsonUtility.ToJson(book);
            bool saved=false;
            using var bag=Bag=new WagonStock();
            try
            {
                saved=apply() && world.Save();
                return bag.Commit(saved);
            }
            finally
            {
                if(!saved)
                {
                    JsonUtility.FromJsonOverwrite(before,book);
                    for(int i=undo.Count-1;i>=0;i--) undo[i]();
                }
            }
        }
        internal bool Furniture(string key)
        {
            var home=HouseDecorationSystem.Instance;
            if(!home || !home.TryGetDefinition(key,out _) || home.GetVirtualCount(key)==int.MaxValue) return false;
            home.AddToVirtualInventory(key,1);
            undo.Add(()=>home.TryConsumeFromVirtualInventory(key,1));
            return true;
        }
        internal bool Grow(WorldFarmTile plot,bool twin)
        {
            if(!plot || !plot.Brewable(twin)) return false;
            var snapshot=plot.BuildSnapshot();
            undo.Add(()=>plot.RestoreFromSnapshot(snapshot));
            plot.BrewGrowth(twin);
            return true;
        }
    }
}

namespace FantasyMerchant.Farm
{
    public sealed partial class WorldFarmTile
    {
        internal bool Brewable(bool twin)=>!isWilted && (state==WorldFarmTileState.Growing ||
            state==WorldFarmTileState.Seeded) && (!twin || CanFeed(transform.position));
        internal void BrewGrowth(bool twin)
        {
            if(twin){ Feed(); return; }
            var data=GetGrowthData();
            data.plotGrowthProgress+=1;
            data.elapsedGrowthDays=Mathf.Min(data.requiredGrowthDays,Mathf.FloorToInt(data.plotGrowthProgress));
            data.state=data.elapsedGrowthDays>=data.requiredGrowthDays?WorldFarmTileState.Ready:WorldFarmTileState.Growing;
            ApplyGrowthData(data);
        }
    }
}
