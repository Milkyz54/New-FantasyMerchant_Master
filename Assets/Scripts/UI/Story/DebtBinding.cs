using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    // The journal lies open on a desk; desk, cover and sheet are one painted stage of 640 by 360 dots. Every town binds it in its own way.
    public sealed partial class DebtJournalPanel
    {
        private static readonly Vector2 Corner=new(-235,-120);       // of the stage, seen from the paper
        private readonly Image[] folios=new Image[5];
        private Image kitten;
        private string town;

        private void Bind(RectTransform paper)
        {
            town=JournalArt.Town;
            At(Icon(paper,"NightpawBinding",JournalArt.Get(town)),Corner.x,Corner.y,1920,1080);
            kitten=JournalArt.Put(paper,"Asleep","nap",Corner.x+1666,Corner.y+888);
            for(int i=0;i<folios.Length;i++)
            {
                folios[i]=JournalArt.Put(paper,"Folio"+(i+1),town+"seal-0",0,0);
                var size=folios[i].rectTransform.sizeDelta;
                At(folios[i],Corner.x+960+93*(i-2)-size.x*.5f,Corner.y+969-size.y*.5f,size.x,size.y);
            }
        }

        private void MarkPage(int selected)
        {
            for(int i=0;i<tabs.Length;i++)
            {
                tabs[i].image.sprite=JournalArt.Get(town+i+(i==selected?"-1":"-0"));
                tabs[i].interactable=i!=selected;
                folios[i].sprite=JournalArt.Get(town+(book.HasPage(i+1)?"seal-1":"seal-0"));
            }
        }
    }
}
