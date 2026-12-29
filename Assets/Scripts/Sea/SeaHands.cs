using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// Holds the hero where the boat wants them, at the wheel or on the way aboard, and lets their picture ride the swell with the deck
    /// under it. The hero's own place never moves with the waves, so walking and saving know nothing of them.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class SeaHands : MonoBehaviour
    {
        private PlayerController legs;
        private Rigidbody2D body;
        private WorldMovementPlayerFixedClampBridge firm;
        private WorldMovementPlayerLateClampBridge late;
        private WorldArtSkin skin;
        private Vector3 rest;
        private bool lifted;
        private static SeaHands live;

        /// <summary>The hero's hands are full: aboard at the wheel, or on the way there. Nobody sits down to rest meanwhile.</summary>
        public static bool Busy => live && live.Held;

        public SeaBoat Boat { get; set; }

        /// <summary>The hero stands where <see cref="Hold"/> puts them and does not walk.</summary>
        public bool Held { get; private set; }

        /// <summary>Hands on the wheel.</summary>
        public bool AtWheel { get; set; }

        /// <summary>Something large has just come down beside them.</summary>
        public bool Hurt { get; set; }

        public static SeaHands On(GameObject hero)
        {
            if (!hero) return null;
            var hands = hero.TryGetComponent<SeaHands>(out var known) ? known : hero.AddComponent<SeaHands>();
            hands.legs = hero.GetComponent<PlayerController>();
            hands.body = hero.GetComponent<Rigidbody2D>();
            live = hands;
            if (!hero.GetComponent<SeaPose>()) hero.AddComponent<SeaPose>().Hands = hands;
            return hands;
        }

        public void Hold(Vector2 at)
        {
            if (!Held)
            {
                Held = true;
                Clamps(false);
                if (body)
                {
                    body.linearVelocity = Vector2.zero;
                    body.simulated = false;
                }
                if (legs) legs.enabled = false;     // no steps and no swings
            }
            transform.position = at;
        }

        public void Release()
        {
            if (!Held) return;
            Held = AtWheel = false;
            Vector2 at = transform.position;
            if (body)
            {
                body.simulated = true;
                body.position = at;
                body.linearVelocity = Vector2.zero;
            }
            Clamps(true);
            if (firm) firm.SyncSafePosition(at);
            if (late) late.SyncSafePosition(at);
            if (legs) legs.enabled = legs.CanMove = true;
        }

        private void Clamps(bool on)
        {
            if (!firm) TryGetComponent(out firm);
            if (!late) TryGetComponent(out late);
            if (firm) firm.enabled = on;
            if (late) late.enabled = on;
        }

        // The skin sees by the way it has come whether the hero walks. So the swell is taken off before it looks and put on again after.
        private void Update() => Lower();

        private void Lower()
        {
            if (!lifted) return;
            lifted = false;
            if (skin) skin.transform.localPosition = rest;
        }

        internal void Pose()
        {
            if (!skin) skin = GetComponentInChildren<WorldArtSkin>();
            if (!skin || !skin.Picture || !Boat) return;
            Lower();
            if (AtWheel)
            {
                var work = WorldArt.Get(skin.Id + "_work-0");
                if (work) skin.Picture.sprite = work;
                skin.Picture.flipX = Boat.Way < 0;
            }
            else if (Hurt && WorldArt.Get(skin.Id + "_hurt") is { } dazed && dazed) skin.Picture.sprite = dazed;
            rest = skin.transform.localPosition;
            skin.transform.position += (Vector3)Boat.Swell(transform.position);
            lifted = true;
        }

        private void OnDisable() => Lower();
    }

    /// <summary>Comes after the skin has chosen its picture and before the hero is dressed.</summary>
    [DefaultExecutionOrder(600)]
    public sealed class SeaPose : MonoBehaviour
    {
        public SeaHands Hands { get; set; }

        private void LateUpdate()
        {
            if (Hands) Hands.Pose();
        }
    }
}
