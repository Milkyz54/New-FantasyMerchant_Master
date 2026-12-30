using System.Collections;
using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private void WeighingPlate()
        {
            var plate=At(Icon(page,"Scale",WorldArt.Get("barterScale")),0,0,531,354);
            StartCoroutine(ScaleTaps(plate));
        }

        private IEnumerator ScaleTaps(RectTransform plate)
        {
            var start=plate.anchoredPosition;
            for(int i=0;i<2;i++)
            {
                if(!plate || !plate.gameObject.activeInHierarchy) yield break;
                SoundHost.Noise("step_wood",.49f,i==0?1.3f:1.18f);
                plate.anchoredPosition=start+Vector2.down*6;
                yield return new WaitForSecondsRealtime(.08f);
                if(!plate) yield break;
                plate.anchoredPosition=start;
                yield return new WaitForSecondsRealtime(.16f);
            }
        }

        private static bool Hungry()
        {
            var hero=PlayerStats.Instance;
            return hero && hero.CurrentHp>0 && hero.CurrentHp<=hero.MaxHp*.3f;
        }

        private void MaskedVisitor()
        {
            bool tea=book.Final.Result==Settlement.Sign && book.Final.Face;
            var man=At(Icon(page,"Masked",WorldArt.Get(tea?"lastMask":"fairStand8")),32,0,344,280);
            if(tea) SoundHost.Noise("debt_spoon");
            if(!Fair.CatRecognised && book.HasPage(3))
                StartCoroutine(Greeting(man,At(Icon(page,"Kitten",DebtPictures.Get(4)),0,174,172,105)));
            if(!Fair.SharedFish && Hungry())
                ActionAt("FreeFish",ItemDatabase.GetItemDisplayName("GrilledFish")+" +1",0,298,389,()=>
                {
                    if(!Hungry() || !MarketOpen || Fair.SharedFish) return;
                    using var bag=new WagonStock();
                    if(bag.Commit(ChangeNight(()=> Fair.ShareFish() && bag.Give("GrilledFish")))) Barter();
                    else if(!ErrorModalController.IsVisible)
                    {
                        SceneArt("fairStand8","Masked Merchant","Bag full!");
                        SealBack(Barter);
                    }
                },Skin.Gold);
        }

        private IEnumerator Greeting(RectTransform man,RectTransform cat)
        {
            var start=cat.anchoredPosition;
            for(float t=0;t<1.6f;t+=Time.unscaledDeltaTime)
            {
                if(!cat || !cat.gameObject.activeInHierarchy || !man) yield break;
                cat.anchoredPosition=start+new Vector2(93*Mathf.SmoothStep(0,1,t*1.7f),t>.5f?9*Mathf.Sin(t*13):0);
                if(t>.88f && man.localScale.x>0)
                {
                    man.anchoredPosition+=Vector2.right*man.rect.width;
                    man.localScale=new Vector3(-1,1,1);
                }
                yield return null;
            }
            if(cat && cat.gameObject.activeInHierarchy && Live && !Fair.CatRecognised)
                ChangeNight(()=>Fair.RecogniseCat(book));
        }
    }
}
