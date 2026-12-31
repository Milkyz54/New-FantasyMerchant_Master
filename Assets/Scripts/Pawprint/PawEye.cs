using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>The eye of the harbor: it goes with the hero, or with the shadow the hero walks in, and sees a room as it is, whole and still.</summary>
    [DefaultExecutionOrder(515)]
    public sealed class PawEye : MonoBehaviour
    {
        /// <summary>Half the height of the view in the streets.</summary>
        public const float Street = 9f;
        private const float Lift = 1.4f, Glide = .28f;

        private Camera view;
        private Vector2 at, speed;
        private bool known;
        private Rect? room;

        /// <summary>Whom it follows instead of the hero.</summary>
        public Transform Whom { get; set; }
        /// <summary>What it looks at for as long as this is set.</summary>
        public Vector2? Look { get; set; }
        /// <summary>How much farther than usual it sees, or nearer when it is below 0: a turn on the wheel, a ride, a dance.</summary>
        public float Far { get; set; }

        public void Enter(Rect? inside)
        {
            room = inside;
            Snap();
        }

        /// <summary>At once to where it belongs, for a hero who was brought somewhere else.</summary>
        public void Snap()
        {
            known = false;
            if (view && view.TryGetComponent<CameraFollow2D>(out var follow)) follow.ForceSnapToTarget();
        }

        private void Update()
        {
            if (!view) view = Camera.main;
            // The camera takes a new size for the usual one, and lays the player's own zoom over it.
            if (view) view.orthographicSize = Street * (1f + .45f * Far);
        }

        private void LateUpdate()
        {
            var hero = PlayerStats.Instance;
            if (!view || !hero) return;
            float depth = view.transform.position.z;
            if (room is { } inside)
            {
                view.orthographicSize = Mathf.Min(inside.height * .5f, inside.width * .5f / view.aspect);
                view.transform.position = new Vector3(inside.center.x, inside.center.y, depth);
                WorldMood.Cover(view);
                return;
            }
            float half = view.orthographicSize;
            Vector2 to = Look ?? (Vector2)(Whom ? Whom.position : hero.transform.position) + Vector2.up * Lift;
            to = CameraFollow2D.Within(to, new Vector2(half * view.aspect, half), PawMap.Painted);
            if (!known) (at, speed, known) = (to, Vector2.zero, true);
            // The hero is followed closely, as everywhere; only what is looked at is glided to.
            at = Vector2.SmoothDamp(at, to, ref speed, Look.HasValue || Whom || (to - at).sqrMagnitude > 9f ? Glide : .06f, 1e8f, Mathf.Min(Time.unscaledDeltaTime, .05f));
            view.transform.position = new Vector3(at.x, at.y, depth);
            WorldMood.Cover(view);
        }
    }
}
