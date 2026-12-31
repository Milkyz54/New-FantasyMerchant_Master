using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    internal static class MirrorPlates
    {
        internal static Sprite Get(int scene,int frame)
        {
            // On the lake, in the shop of mirrors, in a bowl of tea, in the study.
            return TaleArt.Get(scene==4 && frame==0 ? "sealMirror" : "mirror"+scene+"_"+frame);
        }

        internal static IEnumerator Move(Image image,int scene,int reply)
        {
            yield return new WaitForSecondsRealtime(scene == 1 ? .5f : .25f);
            if (!image || !image.isActiveAndEnabled) yield break;
            image.sprite = Get(scene,1);
            yield return new WaitForSecondsRealtime(.28f);
            if (image && image.isActiveAndEnabled && reply != 2) image.sprite = Get(scene,2);
        }
    }
}
