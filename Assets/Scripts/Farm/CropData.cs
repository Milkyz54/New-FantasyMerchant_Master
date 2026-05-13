using UnityEngine;

namespace FantasyMerchant.Farm
{
    [CreateAssetMenu(menuName = "FantasyMerchant/Farm/CropData")]
    public class CropData : ScriptableObject
    {
        [SerializeField] private string cropId;
        [SerializeField] private string harvestItemId;
        [SerializeField] private int growDays = 1;
        [SerializeField] private float staminaCost = 1f;
        [SerializeField] private int yieldCount = 1;

        public string CropId => cropId;

        /// <summary>Inventory item id granted on harvest; if empty, falls back to <see cref="CropId"/>.</summary>
        public string HarvestItemId =>
            string.IsNullOrWhiteSpace(harvestItemId) ? cropId : harvestItemId.Trim();

        public int GrowDays => Mathf.Max(1, growDays);
        public float StaminaCost => Mathf.Max(0f, staminaCost);
        public int YieldCount => Mathf.Max(1, yieldCount);
    }
}
