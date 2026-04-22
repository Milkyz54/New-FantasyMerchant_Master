using UnityEngine;

[CreateAssetMenu(fileName = "GamePresentationProfile", menuName = "FantasyMerchant/Presentation Profile")]
public class GamePresentationProfile : ScriptableObject
{
    [Header("Identity")]
    public string profileName = "Default Placeholder";
    [TextArea] public string notes = "Fallback profile that keeps the game playable before final art packs are imported.";

    [Header("Visual Theme")]
    public Color primaryUiColor = new(0.22f, 0.64f, 0.85f);
    public Color secondaryUiColor = new(0.90f, 0.78f, 0.26f);
    public Color dangerUiColor = new(0.86f, 0.28f, 0.20f);

    [Header("Asset Store Mapping (Optional Paths)")]
    public string playerIdleSpritePath = "Art/Production/Characters/player_idle";
    public string townTilesetPath = "Art/Production/Tilesets/town_tileset";
    public string shopPanelSpritePath = "Art/Production/UI/shop_panel";
    public string slashVfxPrefabPath = "Art/Production/VFX/slash_hit";
    public string clickSfxPath = "Art/Production/Audio/click";
    public string bgmTownPath = "Art/Production/Audio/bgm_town";

    [Header("Behavior")]
    public bool logMissingPresentationAssets = true;
}
