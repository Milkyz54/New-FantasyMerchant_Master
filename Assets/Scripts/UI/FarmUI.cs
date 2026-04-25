using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public class FarmUI : MonoBehaviour
    {
        [SerializeField] private FarmInteraction interaction;
        [SerializeField] private CropData selectedCrop;

        public void SelectCrop(CropData crop)
        {
            selectedCrop = crop;
        }

        public CropData GetSelectedCrop()
        {
            return selectedCrop;
        }
    }
}
