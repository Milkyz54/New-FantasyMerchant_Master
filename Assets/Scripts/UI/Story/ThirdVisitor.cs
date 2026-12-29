using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public sealed class ThirdVisitor : MonoBehaviour
    {
        private SpriteRenderer body;
        private bool water;
        private Vector3 origin;
        private string key;
        public static Vector3 LakePosition(Transform bridge)=>
            bridge.TransformPoint(FantasyMerchant.Map.LakeZoneContentLayoutRules.BridgePlankLocalOffsets[5])+Vector3.right*1.2f;

        internal void StartArt(bool crow,bool lake)
        {
            water=lake;
            origin=transform.localPosition;
            key=crow?"debtCrow":lake?"debtSinger":"debtWitch";
            body=gameObject.AddComponent<SpriteRenderer>();
            body.sortingOrder=WorldArt.Standing;
            body.spriteSortPoint=SpriteSortPoint.Pivot;
            body.sprite=WorldArt.Get(key+"0");
        }
        private void Update()
        {
            if(!body) return;
            body.sprite=WorldArt.Get(key+((int)(Time.time*3)%3));
            if(water) body.transform.localPosition=origin+Vector3.up*(.045f*Mathf.Sin(Time.time*2));
        }
    }
}
