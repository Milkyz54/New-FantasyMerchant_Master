using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    internal static class MirrorPlates
    {
        private static readonly Sprite[,] Frames = new Sprite[2,3];

        internal static Sprite Get(int scene,int frame)
        {
            if(scene==3 || scene==4)
            {
                string id=frame==0 ? (scene==3?"thirdTea":"sealMirror") : (scene==3?"teaEcho":"sealEcho")+frame;
                return FantasyMerchant.World.WorldArt.Get(id);
            }
            int row = scene - 1;
            if (!Frames[row,frame])
            {
                var atlas = Resources.Load<Texture2D>("PixelArt/DebtMirrors");
                Frames[row,frame] = Sprite.Create(atlas,new Rect(frame*256,(1-row)*160,256,160),
                    new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);
            }
            return Frames[row,frame];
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
