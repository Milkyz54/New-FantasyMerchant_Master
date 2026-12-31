using FantasyMerchant.Story;
using NUnit.Framework;
using UnityEngine;

public class TidalLettersTests
{
    [Test]
    public void DifferentGuestsCanReceiveOnceEachAndRememberAcrossSaves()
    {
        var book=DebtJournal.Start(1);
        Assert.False(book.OfferSea(1,-1));
        Assert.False(book.OfferSea(1,5));
        for(int i=0;i<5;i++) Assert.True(book.OfferSea(10,i));
        Assert.True(book.Glimpse());
        var restored=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(book.Copy()));
        for(int i=0;i<5;i++) Assert.False(restored.OfferSea(10,i));
        Assert.False(restored.Glimpse());
        Assert.True(restored.OfferSea(11,0));
        Assert.False(restored.OfferSea(10,2));
        Assert.False(book.CanOfferSea(10,0));
    }
}
