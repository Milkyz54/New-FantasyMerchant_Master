using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InvasionUI : MonoBehaviour
{
    public GameObject rootPanel;
    public TextMeshProUGUI bossNameText;
    public Slider bossHPBar;
    public TextMeshProUGUI timerText;
    public Button fightButton;
    public Button ignoreButton;

    private readonly List<HeroInstance> _selected = new();

    void Start()
    {
        if (BossInvasionManager.Instance != null)
        {
            BossInvasionManager.Instance.OnInvasionStarted += HandleStarted;
            BossInvasionManager.Instance.OnBossHPChanged += HandleHPChanged;
            BossInvasionManager.Instance.OnTimerTick += HandleTimer;
            BossInvasionManager.Instance.OnInvasionResolved += HandleResolved;
        }
        if (fightButton != null) fightButton.onClick.AddListener(HandleFight);
        if (ignoreButton != null) ignoreButton.onClick.AddListener(Hide);
        Hide();
    }

    void OnDestroy()
    {
        if (BossInvasionManager.Instance != null)
        {
            BossInvasionManager.Instance.OnInvasionStarted -= HandleStarted;
            BossInvasionManager.Instance.OnBossHPChanged -= HandleHPChanged;
            BossInvasionManager.Instance.OnTimerTick -= HandleTimer;
            BossInvasionManager.Instance.OnInvasionResolved -= HandleResolved;
        }
    }

    void HandleStarted(InvasionDifficulty _, BossData boss)
    {
        if (rootPanel != null) rootPanel.SetActive(true);
        if (bossNameText != null) bossNameText.text = boss?.bossName ?? "Unknown Boss";
        _selected.Clear();
        if (HeroManager.Instance != null)
            _selected.AddRange(HeroManager.Instance.GetAvailableHeroes());
    }

    void HandleHPChanged(float pct)
    {
        if (bossHPBar != null) bossHPBar.value = pct;
    }

    void HandleTimer(float sec)
    {
        if (timerText != null) timerText.text = $"{Mathf.CeilToInt(sec)}s";
    }

    void HandleResolved(InvasionRecord _) => Hide();

    void HandleFight()
    {
        BossInvasionManager.Instance?.StartFight(_selected);
    }

    void Hide()
    {
        if (rootPanel != null) rootPanel.SetActive(false);
    }
}
