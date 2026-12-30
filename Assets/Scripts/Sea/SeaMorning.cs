using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The morning after the Overdue Fleet has rowed somebody home: when the night is over and the bedroom is light again, waking up is told, in full the first
    /// time and in a moment afterwards. Nothing in it changes anything; the night itself is that of every other evening.
    /// </summary>
    public sealed class SeaMorning : MonoBehaviour
    {
        public const string Scene = "Main";
        private const float Calm = .2f, Noon = 12f;
        private float calm;

        private void Update()
        {
            var log = SeaSaveBridge.Now;
            if (!log.homeDue) return;
            bool night = SleepSequence.IsRunning || SceneCurtain.Covers || StaminaDepletionHandler.Instance && StaminaDepletionHandler.Instance.Busy;
            calm = !night && SeaNow.Free && !SeaNow.Danger ? calm + Mathf.Min(Time.unscaledDeltaTime, .05f) : 0f;
            if (calm < Calm) return;
            calm = 0f;
            log.homeDue = false;
            if (SeaNow.Hour >= Noon) return;                      // the morning went by without a quiet moment
            bool known = log.homeKnown;
            log.homeKnown = true;
            PearlStage.Show(known ? SeaTales.Again : SeaTales.Waking, SeaArt.Forget);
        }
    }
}
