using UnityEngine;

namespace FantasyMerchant.Farm
{
    [CreateAssetMenu(menuName = "FantasyMerchant/Farm/CropData")]
    public class CropData : ScriptableObject
    {
        [SerializeField] private string cropId;
        [SerializeField] private int growDays = 1;
        [SerializeField] private float staminaCost = 1f;
        [SerializeField] private int yieldCount = 1;

        public string CropId => cropId;
        public int GrowDays => Mathf.Max(1, growDays);
        public float StaminaCost => Mathf.Max(0f, staminaCost);
        public int YieldCount => Mathf.Max(1, yieldCount);
    }
}
