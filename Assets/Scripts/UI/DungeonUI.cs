using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DungeonUI : MonoBehaviour
{
    public TextMeshProUGUI floorText;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI heroHPText;
    public Slider staminaBar;
    public Image warningFlash;
    public Button advanceButton;
    public Button escapeButton;

    void Start()
    {
        if (DungeonManager.Instance != null)
        {
            DungeonManager.Instance.OnFloorChanged += HandleFloorChanged;
            DungeonManager.Instance.OnRunEnded += HandleRunEnded;
            DungeonManager.Instance.OnMidnightWarning += HandleMidnightWarning;
        }
        if (advanceButton != null) advanceButton.onClick.AddListener(() => DungeonManager.Instance?.AdvanceFloor());
        if (escapeButton != null) escapeButton.onClick.AddListener(() => DungeonManager.Instance?.Escape());
        RefreshRuntime();
    }

    void OnDestroy()
    {
        if (DungeonManager.Instance != null)
        {
            DungeonManager.Instance.OnFloorChanged -= HandleFloorChanged;
            DungeonManager.Instance.OnRunEnded -= HandleRunEnded;
            DungeonManager.Instance.OnMidnightWarning -= HandleMidnightWarning;
        }
    }

    void Update() => RefreshRuntime();

    void RefreshRuntime()
    {
        var dm = DungeonManager.Instance;
        if (dm == null) return;
        if (floorText != null) floorText.text = $"Floor {dm.CurrentFloor}";
        if (goldText != null) goldText.text = $"Gold {dm.GoldThisRun}";
        var hero = dm.ActiveHero;
        if (heroHPText != null)
            heroHPText.text = hero == null ? "-" : $"{hero.CurrentHP}/{hero.MaxHP}";
        if (staminaBar != null && hero != null)
            staminaBar.value = hero.maxStamina > 0 ? (float)hero.CurrentStamina / hero.maxStamina : 0f;
        if (advanceButton != null)
            advanceButton.interactable = hero != null && hero.CurrentStamina >= dm.staminaPerFloor;
    }

    void HandleFloorChanged(int floor)
    {
        if (floorText != null) floorText.text = $"Floor {floor}";
    }

    void HandleRunEnded(DungeonRunReport report)
    {
        if (goldText != null) goldText.text = $"Run Ended: {report.result} (+{report.goldEarned})";
        if (warningFlash != null) warningFlash.enabled = false;
    }

    void HandleMidnightWarning(float _)
    {
        if (warningFlash != null) warningFlash.enabled = true;
    }
}
