using UnityEngine;

namespace FantasyMerchant.Farm
{
    public class FarmInteraction : MonoBehaviour
    {
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private FarmSystem farmSystem;
        [SerializeField] private CropData defaultCrop;
        [SerializeField] private FarmTile targetTile;

        private void Update()
        {
            if (targetTile == null || !Input.GetKeyDown(interactKey))
            {
                return;
            }

            Interact(targetTile);
        }

        public void Interact(FarmTile tile)
        {
            if (tile == null || farmSystem == null)
            {
                return;
            }

            if (tile.IsReady)
            {
                farmSystem.Harvest(tile);
                return;
            }

            if (tile.Crop == null)
            {
                if (defaultCrop != null)
                {
                    farmSystem.PlantCrop(tile, defaultCrop);
                }

                return;
            }

            farmSystem.WaterCrop(tile);
        }
    }
}
