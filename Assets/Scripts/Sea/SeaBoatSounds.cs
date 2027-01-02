using FantasyMerchant.Sounds;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// What the Maybe Tuesday is heard doing: her sails go up and come down, the anchor follows when she has come to rest, the boom swings over as
    /// she comes about, and while she runs her timbers and ropes have something to say. It looks at the boat and never changes her.
    /// </summary>
    [DefaultExecutionOrder(520)]    // after the voyage has moved the boat
    public sealed class SeaBoatSounds : MonoBehaviour
    {
        private const float Furled = 1.2f, AboutAgain = 1.1f, Slow = .4f;

        private static SeaBoatSounds live;

        private SeaVoyage voyage;
        private SeaBoat boat;
        private bool set, turning, anchor;
        private float since, about = AboutAgain, next = 4f;

        /// <summary>How fast the water runs along her, 0 at anchor to 1.</summary>
        public static float Way => live && live.boat.Running ? Mathf.Clamp(live.voyage.Way.magnitude / SeaRules.Speed, Slow, 1f) : 0f;

        private void Awake()
        {
            live = this;
            boat = GetComponent<SeaBoat>();
            voyage = GetComponentInParent<SeaVoyage>();
            set = boat.SailsSet;
        }

        private void OnDestroy()
        {
            if (live == this) live = null;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            since += dt;
            about += dt;
            if (boat.SailsSet != set)
            {
                set = boat.SailsSet;
                since = 0f;
                anchor = !set && !voyage.Leaving;       // whoever is taken off the boat does not hear her being put to bed
                if (set) SoundHost.Noise("boat_sails_up");
                else if (anchor) SoundHost.Noise("boat_sails_down");
            }
            if (anchor && since > Furled && !boat.Running)
            {
                anchor = false;
                SoundHost.Noise("boat_anchor");
            }
            if (boat.Turning && !turning && about >= AboutAgain)
            {
                about = 0f;
                SoundHost.Noise("boat_about");
            }
            turning = boat.Turning;
            if (!boat.Running) return;
            next -= dt * Mathf.Lerp(1f, 2.2f, Mathf.InverseLerp(1f, 4f, boat.Sea));
            if (next > 0f) return;
            next = Random.Range(5f, 11f);
            SoundHost.Noise(Random.value < .6f ? "boat_creak" : "boat_rope", Random.Range(.55f, .9f), Random.Range(.88f, 1.1f), Random.Range(-.5f, .5f));
        }
    }
}
