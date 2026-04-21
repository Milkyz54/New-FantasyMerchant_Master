// BuildingHealthBar.cs
// เกาะอยู่บน GameObject ของอาคาร → แสดง health bar + เปิด VFX ตาม state
//
// Setup:
// 1. วาง component นี้บน Building GameObject
// 2. ลาก BuildingInstance reference เข้า Inspector
// 3. ลาก VFX GameObjects (smokeVFX, fireVFX) เข้า Inspector
// 4. ลาก Slider สำหรับ health bar เข้า Inspector

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuildingHealthBar : MonoBehaviour
{
    [Header("Data")]
    [Tooltip("BuildingInstance ที่ต้องการ track (ลาก assign จาก script ที่ manage building)")]
    public BuildingInstance trackedBuilding;

    [Header("UI")]
    public Slider     healthSlider;
    public Image      fillImage;          // Image บน Slider Fill
    public TextMeshProUGUI durabilityText; // "120/200"

    [Header("State Colors")]
    public Color colorPerfect  = Color.green;
    public Color colorWorn     = Color.yellow;
    public Color colorCritical = new Color(1f, 0.4f, 0f); // orange
    public Color colorBroken   = Color.red;

    [Header("VFX (assign ใน Inspector)")]
    [Tooltip("Particle System ควัน — เปิดตอน Critical")]
    public GameObject smokeVFX;
    [Tooltip("Particle System ไฟ — เปิดตอน Broken")]
    public GameObject fireVFX;
    [Tooltip("Icon เครื่องหมาย ! ลอยบนหัว")]
    public GameObject warningIcon;

    // ==================== Lifecycle ====================

    void Start()
    {
        ValidateBindings();
        if (trackedBuilding == null)
        {
            Debug.LogWarning($"[BuildingHealthBar] {gameObject.name}: trackedBuilding ยังไม่ได้ assign");
            return;
        }

        // Subscribe events
        trackedBuilding.OnStateChanged += HandleStateChanged;
        trackedBuilding.OnCollapsed    += HandleCollapsed;
        trackedBuilding.OnRepaired     += HandleRepaired;

        // แสดงค่าเริ่มต้น
        RefreshAll();
    }

    void OnDestroy()
    {
        if (trackedBuilding != null)
        {
            trackedBuilding.OnStateChanged -= HandleStateChanged;
            trackedBuilding.OnCollapsed    -= HandleCollapsed;
            trackedBuilding.OnRepaired     -= HandleRepaired;
        }
    }

    // ==================== Event Handlers ====================

    void HandleStateChanged(BuildingInstance building, DurabilityState newState)
    {
        RefreshAll();

        // VFX triggers ตาม Concept: "ควันพุ่ง" = Critical, "ไฟ" = Broken
        smokeVFX?.SetActive(newState == DurabilityState.Critical);
        fireVFX?.SetActive(newState == DurabilityState.Broken);
        warningIcon?.SetActive(newState >= DurabilityState.Critical);
    }

    void HandleCollapsed(BuildingInstance building)
    {
        smokeVFX?.SetActive(false);
        fireVFX?.SetActive(true);
        warningIcon?.SetActive(true);
    }

    void HandleRepaired(BuildingInstance building)
    {
        smokeVFX?.SetActive(false);
        fireVFX?.SetActive(false);
        warningIcon?.SetActive(false);
        RefreshAll();
    }

    // ==================== Refresh ====================

    void RefreshAll()
    {
        if (trackedBuilding?.data == null) return;

        float pct = trackedBuilding.DurabilityPercent;

        // Slider
        if (healthSlider != null)
            healthSlider.value = pct;

        // Color
        if (fillImage != null)
        {
            fillImage.color = trackedBuilding.GetState() switch
            {
                DurabilityState.Perfect  => colorPerfect,
                DurabilityState.Worn     => colorWorn,
                DurabilityState.Critical => colorCritical,
                _                        => colorBroken
            };
        }

        // Text
        if (durabilityText != null)
            durabilityText.text =
                $"{trackedBuilding.CurrentDurability}/{trackedBuilding.data.maxDurability}";
    }

    // ==================== Public (ถ้าต้องการ assign จาก code) ====================

    public void SetTrackedBuilding(BuildingInstance b)
    {
        // Unsubscribe เก่า
        if (trackedBuilding != null)
        {
            trackedBuilding.OnStateChanged -= HandleStateChanged;
            trackedBuilding.OnCollapsed    -= HandleCollapsed;
            trackedBuilding.OnRepaired     -= HandleRepaired;
        }
        trackedBuilding = b;
        if (b != null)
        {
            b.OnStateChanged += HandleStateChanged;
            b.OnCollapsed    += HandleCollapsed;
            b.OnRepaired     += HandleRepaired;
            RefreshAll();
        }
    }

    void ValidateBindings()
    {
        if (healthSlider == null && fillImage == null && durabilityText == null)
            Debug.LogWarning($"[BuildingHealthBar] {gameObject.name}: ยังไม่ได้ bind UI health bar เลย");
    }
}
