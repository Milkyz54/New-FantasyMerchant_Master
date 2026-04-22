using System.Collections.Generic;
using UnityEngine;

public class HeroRosterUI : MonoBehaviour
{
    public Transform cardContainer;
    public GameObject heroCardPrefab;
    private readonly List<HeroCardUI> _cards = new();

    void Start()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnHourChanged += HandleHourChanged;
        if (HeroManager.Instance != null)
        {
            HeroManager.Instance.OnHeroRecruited += HandleRosterChanged;
            HeroManager.Instance.OnHeroFired += HandleRosterChanged;
        }
        Rebuild();
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnHourChanged -= HandleHourChanged;
        if (HeroManager.Instance != null)
        {
            HeroManager.Instance.OnHeroRecruited -= HandleRosterChanged;
            HeroManager.Instance.OnHeroFired -= HandleRosterChanged;
        }
    }

    void HandleHourChanged(CalendarDate _) => RefreshAll();
    void HandleRosterChanged(HeroInstance _) => Rebuild();

    public void Rebuild()
    {
        foreach (var card in _cards)
            if (card != null) Destroy(card.gameObject);
        _cards.Clear();

        if (HeroManager.Instance == null || cardContainer == null || heroCardPrefab == null) return;
        foreach (var hero in HeroManager.Instance.Heroes)
        {
            var go = Instantiate(heroCardPrefab, cardContainer);
            var card = go.GetComponent<HeroCardUI>();
            if (card != null)
            {
                card.Bind(hero);
                _cards.Add(card);
            }
        }
    }

    void RefreshAll()
    {
        foreach (var card in _cards)
            card?.Refresh();
    }
}
