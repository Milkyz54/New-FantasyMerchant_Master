using System.Collections;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private void DrawWagon(string key,int x,int y,int w,int h)
        {
            var cat=NightpawWagon.Frames("n_cat");
            var coach=NightpawWagon.Picture("n_wagon");
            if(cat.Length==0 || !coach)
            {
                At(Icon(page,key,DebtPictures.Get(4)),x,y,w,h);
                return;
            }
            float scale=Mathf.Min(w/242f,h/105f);
            float top=y+(h-105*scale)*.5f;
            At(Icon(page,"LanternCoach",coach),x+67*scale,top,175*scale,105*scale);
            var face=Icon(page,key,cat[0]);
            At(face,x,top+9*scale,87*scale,96*scale);
            StartCoroutine(Blink(face,cat));
        }

        private static IEnumerator Blink(UnityEngine.UI.Image face,Sprite[] poses)
        {
            if(poses.Length<9) yield break;
            var beat=new WaitForSecondsRealtime(.2f);
            int step=0;
            while(face && face.isActiveAndEnabled)
            {
                face.sprite=poses[step==13?8:step%8];
                step=(step+1)%24;
                yield return beat;
            }
        }

        private static readonly string[] Recollections={
            "furn_FIG_01","thirdBell","lastIn","furn_FAIR_05","heartScene11",
            "postMinute","heartScene0","heartScene3","postStamp","lastFace3"
        };
    }

    public sealed partial class FarlightScene
    {
        private void StoryDetail(string key,int step)
        {
            string art=key switch
            {
                "P01" when step==0=>"heartScene9",
                "C2" when step==0=>"heartScene1",
                "PH2" when step==0=>"postDue",
                "C3" when step==2=>"thirdTea",
                "C4" when step==0=>"postInk",
                "DreamBridge" when step==2=>"heartScene3",
                "DreamBridge" when step==4 && book.Fair.Received(5)=>"furn_FAIR_06",
                _=>null
            };
            if(art==null) return;
            var sprite=WorldArt.Get(art);
            if(!sprite) return;
            At(Icon(overlay,"StoryDetail",sprite),510,166,900,456);
            string sound=key switch
            {
                "P01" or "C3"=>"debt_spoon", "C2"=>"debt_bell",
                "PH2"=>"seal_stamp","C4"=>"plum_block",_=>"debt_water"
            };
            SoundHost.Noise(sound,.43f);
        }
    }
}
