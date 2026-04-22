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
    public string playerIdleSpritePath = "Assets/Art/Production/Characters/player_idle.png";
    public string townTilesetPath = "Assets/Art/Production/Tilesets/town_tileset.png";
    public string shopPanelSpritePath = "Assets/Art/Production/UI/shop_panel.png";
    public string slashVfxPrefabPath = "Assets/Art/Production/VFX/slash_hit.prefab";
    public string clickSfxPath = "Assets/Art/Production/Audio/click.wav";
    public string bgmTownPath = "Assets/Art/Production/Audio/bgm_town.wav";

    [Header("Behavior")]
    public bool logMissingPresentationAssets = true;
}
