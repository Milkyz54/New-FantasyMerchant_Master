// CarbonVisualManager.cs
// จัดการ Visual Effects สำหรับ Overclock — Carbon Emissions, Sky Changes, NPC Reactions

using UnityEngine;

public class CarbonVisualManager : MonoBehaviour
{
    public static CarbonVisualManager Instance { get; private set; }

    [Header("Sky & Environment")]
    public Material skyboxMaterial;
    public Color normalSkyColor = Color.blue;
    public Color carbonSkyColor = Color.gray;
    public float carbonTransitionSpeed = 1f;

    [Header("Particle Effects")]
    public ParticleSystem carbonParticles;
    public int maxCarbonParticles = 100;

    private float _currentCarbonLevel = 0f; // 0-1
    private bool _isOverclocking = false;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        UpdateVisuals();
        // Subscribe to overclock events if needed
        // For now, manual calls from BuildingInstance or DailyCycleManager
    }

    // ==================== API ====================

    public void SetCarbonLevel(float level)
    {
        _currentCarbonLevel = Mathf.Clamp01(level);
        _isOverclocking = _currentCarbonLevel > 0f;
        UpdateVisuals();
    }

    public void OnOverclockStarted(BuildingInstance building)
    {
        _isOverclocking = true;
        SetCarbonLevel(0.5f); // example
        Debug.Log($"[Carbon] Overclock started for {building.data.buildingNameTH} — carbon emissions increased");
    }

    public void OnOverclockEnded(BuildingInstance building)
    {
        _isOverclocking = false;
        SetCarbonLevel(0f);
        Debug.Log($"[Carbon] Overclock ended for {building.data.buildingNameTH} — emissions normalized");
    }

    public void OnBuildingExplosion(BuildingInstance building)
    {
        // Screen shake, particles burst
        ScreenShake.Instance?.Shake(0.5f, 0.3f);
        if (carbonParticles != null)
        {
            carbonParticles.Emit(50);
        }
        Debug.Log($"[Carbon] 💥 Building explosion! Carbon spike");
    }

    // ==================== Internal ====================

    void UpdateVisuals()
    {
        if (skyboxMaterial != null)
        {
            Color targetColor = Color.Lerp(normalSkyColor, carbonSkyColor, _currentCarbonLevel);
            skyboxMaterial.SetColor("_Tint", targetColor);
        }

        if (carbonParticles != null)
        {
            var emission = carbonParticles.emission;
            emission.rateOverTime = Mathf.Lerp(0, maxCarbonParticles, _currentCarbonLevel);
        }
    }
}