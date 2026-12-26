using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Keeps the name of the chosen language on the button that leads to the <see cref="LanguagePage"/>.</summary>
    [DisallowMultipleComponent]
    public sealed class LanguageName : MonoBehaviour
    {
        internal Text Label { get; set; }

        private void Start() => Show();
        private void OnEnable()
        {
            GameLanguage.Changed += Show;
            Show();
        }

        private void OnDisable() => GameLanguage.Changed -= Show;

        private void Show()
        {
            if (Label) Label.text = GameLanguage.All[GameLanguage.Now].Name;
        }
    }
}
