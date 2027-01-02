using UnityEngine;
using FantasyMerchant.City;

namespace FantasyMerchant.UI
{
    public sealed class TrophyRuntime : MonoBehaviour
    {
        private TrophyPage hall;
        private HeroDetailPanel progress;
        private bool showing;
        public static void Install(HeroDetailPanel hero)
        {
            var runtime = hero.gameObject.AddComponent<TrophyRuntime>();
            runtime.progress = hero;
            TrophyBook.Current.Attach(hero.transform);
        }
        public void Show(Canvas canvas)
        {
            if (!hall)
            {
                hall = TrophyPage.Make(transform, TrophyBook.Current);
                hall.ProgressAsked += Back;
            }
            showing = true;
            canvas.gameObject.SetActive(false);
            hall.Open(true);
        }
        private void Back()
        {
            showing = false;
            hall.Close();
            progress.Close();
            progress.Open();
            progress.Settle();
        }
        private float next;
        private void OnEnable()
        {
            PlacedBuildingDemolishBridge.TornDown += TrophyBook.Removed;
            Player.PlayerStats.OnHpChanged += TrophyBook.Health;
        }
        private void OnDisable()
        {
            PlacedBuildingDemolishBridge.TornDown -= TrophyBook.Removed;
            Player.PlayerStats.OnHpChanged -= TrophyBook.Health;
        }
        private void Update()
        {
            TrophyBook.Current.Bind();
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + .25f;
            TrophyBook.Current.Survey();
        }

        private void LateUpdate()
        {
            if (!hall || !showing) return;
            if (!progress.IsPanelOpen || !hall.IsOpen)
            {
                showing = false;
                hall.Close();
                progress.Close();
            }
        }
    }
}
