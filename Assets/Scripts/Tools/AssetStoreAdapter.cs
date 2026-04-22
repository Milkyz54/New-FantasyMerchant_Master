using UnityEngine;

public class AssetStoreAdapter : MonoBehaviour
{
    public static AssetStoreAdapter Instance { get; private set; }

    [Header("Audio (assign after importing Audio Manager)")]
    public AudioClip sfxBuildingCollapse;
    public AudioClip sfxInvasionStart;
    public AudioClip sfxCraftSuccess;
    public AudioClip sfxLevelUp;

    [Header("Sprites (assign after importing Character Pack)")]
    public Sprite[] heroSprites;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (BossInvasionManager.Instance != null)
            BossInvasionManager.Instance.OnInvasionStarted += HandleInvasionStarted;

        if (HeroManager.Instance != null)
            HeroManager.Instance.OnHeroLevelUp += HandleHeroLevelUp;

        if (CraftingManager.Instance != null)
            CraftingManager.Instance.OnCraftCompleted += HandleCraftCompleted;
    }

    void OnDestroy()
    {
        if (BossInvasionManager.Instance != null)
            BossInvasionManager.Instance.OnInvasionStarted -= HandleInvasionStarted;
        if (HeroManager.Instance != null)
            HeroManager.Instance.OnHeroLevelUp -= HandleHeroLevelUp;
        if (CraftingManager.Instance != null)
            CraftingManager.Instance.OnCraftCompleted -= HandleCraftCompleted;
    }

    void HandleInvasionStarted(InvasionDifficulty _, BossData __) => PlaySFX(sfxInvasionStart);
    void HandleHeroLevelUp(HeroInstance _) => PlaySFX(sfxLevelUp);
    void HandleCraftCompleted(CraftingRecipeData _, int __) => PlaySFX(sfxCraftSuccess);

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, Camera.main?.transform.position ?? Vector3.zero);
    }

    public Sprite GetHeroSprite(string heroID)
    {
        if (heroSprites == null || heroSprites.Length == 0) return null;
        int idx = System.Array.FindIndex(heroSprites, s => s != null && s.name == heroID);
        return idx >= 0 ? heroSprites[idx] : heroSprites[0];
    }
}
