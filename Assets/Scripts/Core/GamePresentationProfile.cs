using UnityEngine;

namespace FantasyMerchant.Runtime
{
    [CreateAssetMenu(
        fileName = "GamePresentationProfile",
        menuName = "FantasyMerchant/Config/Game Presentation Profile")]
    public class GamePresentationProfile : ScriptableObject
    {
        [Header("Meta")]
        public string profileName = "Default";
        [TextArea] public string notes;

        [Header("UI Colors")]
        public Color primaryUiColor = Color.white;
        public Color secondaryUiColor = Color.gray;
        public Color dangerUiColor = Color.red;

        [Header("Asset Paths (Resources/Addressables ready)")]
        public string playerIdleSpritePath = string.Empty;
        public string townTilesetPath = string.Empty;
        public string shopPanelSpritePath = string.Empty;
        public string slashVfxPrefabPath = string.Empty;
        public string clickSfxPath = string.Empty;
        public string bgmTownPath = string.Empty;

        [Header("Validation")]
        public bool logMissingPresentationAssets = true;
    }
}
