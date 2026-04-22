using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroCardUI : MonoBehaviour
{
    public Image heroImage;
    public TextMeshProUGUI nameText;
    public Slider hpBar;
    public Slider staminaBar;
    public TextMeshProUGUI fatigueText;
    public TextMeshProUGUI moraleText;
    public Button sendDungeonButton;

    private HeroInstance _hero;

    public void Bind(HeroInstance hero)
    {
        _hero = hero;
        Refresh();
        if (sendDungeonButton != null)
        {
            sendDungeonButton.onClick.RemoveAllListeners();
            sendDungeonButton.onClick.AddListener(() =>
            {
                if (_hero != null)
                    DungeonManager.Instance?.StartRun(_hero);
            });
        }
    }

    public void Refresh()
    {
        if (_hero == null) return;
        if (nameText != null) nameText.text = $"{_hero.nameTH} Lv{_hero.level}";
        if (hpBar != null) hpBar.value = _hero.MaxHP > 0 ? (float)_hero.CurrentHP / _hero.MaxHP : 0f;
        if (staminaBar != null) staminaBar.value = _hero.maxStamina > 0 ? (float)_hero.CurrentStamina / _hero.maxStamina : 0f;
        if (fatigueText != null) fatigueText.text = $"Fatigue {Mathf.RoundToInt(_hero.Fatigue * 100)}%";
        if (moraleText != null) moraleText.text = _hero.Morale.ToString();

        if (heroImage != null)
            heroImage.sprite = AssetStoreAdapter.Instance?.GetHeroSprite(_hero.heroID);
    }
}
