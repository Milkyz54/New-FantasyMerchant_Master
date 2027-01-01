using FantasyMerchant.Sounds;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        private const float Flyover=5.8f;
        private readonly RectTransform[] sparks=new RectTransform[54];

        private void Arrival(float seconds)
        {
            if(!overlay.Find("Silk"))
            {
                town.Built.Wagon.gameObject.SetActive(false);
                town.Eye.LookUp(true);
                Hud(false);
                overlay.Find("Banner").gameObject.SetActive(false);
                Silk("Silk",960,150);
                Stitch("Place","Plumhollow",68,Cream,21,92);
                Stitch("Quarter","Farlight Market",30,new Color(1,.85f,.5f),-47,46);
                for(int i=0;i<sparks.Length;i++)
                {
                    var spark=Piece(overlay,"Blossom",i%3==0?"v_spark-2":"v_petal-"+i%4);
                    spark.rectTransform.anchorMin=spark.rectTransform.anchorMax=new Vector2(0,1);
                    sparks[i]=spark.rectTransform;
                }
                veil.gameObject.SetActive(true);
                foreach(var petal in petals) petal.gameObject.SetActive(true);
                SoundHost.Noise("plum_eaves",.68f);
            }
            float t=Mathf.Clamp01(seconds/Flyover);
            if(t>=.5f) town.Eye.LookUp(false);
            coach.gameObject.SetActive(t<.89f);
            if(t>=.89f) town.Built.Wagon.gameObject.SetActive(true);
            coach.localScale=Vector3.one;
            Vector3 here=Descent(seconds), berth=Berth();
            Gallop(seconds,here,here.z,5*Mathf.Sin(Ease(2.5f,Flyover*.89f,seconds)*Mathf.PI));
            Trail(seconds,Descent,0);
            Unroll(Ease(.35f,1.15f,seconds)-Ease(5.2f,5.7f,seconds));
            veil.color=new Color(1,.93f,.91f,ReduceMotion.Light*(1-Ease(0,.8f,seconds)));
            for(int i=0;i<sparks.Length;i++)
            {
                int burst=i/18;
                // Two over the rock, the last one where the wheels touch the ground.
                float age=Mathf.Clamp01((seconds-(burst==2?Flyover*.89f-.1f:.45f+burst*1.15f))/(burst==2?.8f:1.64f));
                float angle=i*Mathf.PI/9;
                float radius=(1-(1-age)*(1-age))*(160+i%2*48);
                Vector2 middle=burst==0?new Vector2(399,-371):burst==1?new Vector2(1480,-371):new Vector2(berth.x,-berth.y+12)*Dot;
                sparks[i].anchoredPosition=middle+new Vector2(radius*Mathf.Cos(angle),
                    radius*Mathf.Sin(angle)*(burst==2?.45f:1)-(burst==2?40:173)*age*age);
                sparks[i].localScale=Vector3.one*Mathf.Sin(age*Mathf.PI);
                sparks[i].localEulerAngles=Vector3.forward*(angle*Mathf.Rad2Deg+90);
            }
        }
    }
}
