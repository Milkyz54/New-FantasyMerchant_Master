using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>
    /// The eye of the town. In the streets it goes with the hero; on the south bank and in the court of the governor it steps back, under the rock it looks
    /// up at the faces, and from the look-out it sees all five of them at once.
    /// </summary>
    [DefaultExecutionOrder(510)]
    public sealed class PlumEye : MonoBehaviour
    {
        /// <summary>Half the height of the view: in the streets, where there is something great to see, and for the whole rock.</summary>
        public const float Street = 9.5f, Wide = 11.25f, Whole = 22.5f;
        private static readonly Vector2 Rock = new(0f, 40.5f);
        private const float Top = 65.5f, Turn = 2.4f;

        // By how far north the hero's feet are: the size of the view, and how much higher than the hero it looks.
        private static readonly (float Y, float Size, float Lift)[] Steps =
        {
            (-29f, Wide, 3.6f), (-21f, Street, 1.8f), (6.5f, Street, 1.8f), (13f, Wide, 6f), (24f, Wide, 6.4f), (30.5f, Wide, 8.6f),
        };

        private Camera view;
        private float size, lift, grow, rise, far;
        private bool whole, known;
        private Rect? room;

        /// <summary>The whole rock is looked at, or the eye is on its way there or back.</summary>
        public bool Away => whole || far > 0f;
        public bool Arrived => whole && far >= 1f;

        /// <summary>Steps back until all five governors are seen, or comes back to the hero.</summary>
        public void LookUp(bool on) => whole = on;

        /// <summary>A room is seen as it is, whole and still; without one it is the street again.</summary>
        public void Enter(Rect? inside)
        {
            room = inside;
            Snap();
        }

        /// <summary>At once to where it belongs, for a hero who was brought somewhere else.</summary>
        public void Snap()
        {
            (known, whole, far) = (false, false, 0f);
            if (view && view.TryGetComponent<CameraFollow2D>(out var follow)) follow.ForceSnapToTarget();
        }

        public static void At(float y, out float size, out float lift)
        {
            int i = 1;
            while (i < Steps.Length - 1 && y > Steps[i].Y) i++;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Steps[i - 1].Y, Steps[i].Y, y));
            (size, lift) = (Mathf.Lerp(Steps[i - 1].Size, Steps[i].Size, t), Mathf.Lerp(Steps[i - 1].Lift, Steps[i].Lift, t));
        }

        private void Update()
        {
            var hero = PlayerStats.Instance;
            if (!view) view = Camera.main;
            if (!view || !hero) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            At(hero.transform.position.y + WorldBodies.HeroFeet.y, out float to, out float up);
            if (!known) (size, lift, grow, rise, known) = (to, up, 0f, 0f, true);
            size = Mathf.SmoothDamp(size, to, ref grow, .5f, 1e8f, dt);
            lift = Mathf.SmoothDamp(lift, up, ref rise, .5f, 1e8f, dt);
            far = Mathf.MoveTowards(far, whole ? 1f : 0f, UI.ReduceMotion.On ? 1f : dt / Turn);
            // The camera takes a new size for the usual one, and lays the player's own zoom over it.
            view.orthographicSize = size;
        }

        private void LateUpdate()
        {
            var hero = PlayerStats.Instance;
            if (!view || !hero) return;
            Vector2 at = hero.transform.position;
            float depth = view.transform.position.z;
            if (room is { } inside)
            {
                view.orthographicSize = Mathf.Min(inside.height * .5f, inside.width * .5f / view.aspect);
                view.transform.position = new Vector3(inside.center.x, inside.center.y, depth);
                WorldMood.Cover(view);
                return;
            }
            float half = view.orthographicSize;
            Vector2 eye = at + Vector2.up * Mathf.Min(lift, half * CameraFollow2D.MostLift);
            if (far > 0f)
            {
                float t = Mathf.SmoothStep(0f, 1f, far);
                eye = Vector2.Lerp(Inside(eye, half, at.y), Rock, t);
                half = Mathf.Lerp(half, Mathf.Min(Whole, PlumMap.Painted.width * .5f / view.aspect), t);
                view.orthographicSize = half;
            }
            eye = Inside(eye, half, far > 0f ? Rock.y : at.y);
            view.transform.position = new Vector3(eye.x, eye.y, depth);
            WorldMood.Cover(view);
        }

        // East of the last lantern there is nothing but mist, and only who walks up to it on the road gets to see that.
        private Vector2 Inside(Vector2 eye, float half, float hero)
        {
            var land = PlumMap.Painted;
            // Frame the complete gate roof at the landing while keeping the hero on screen.
            if (hero < -29f) eye.y = Mathf.Max(eye.y, land.yMin + half + Mathf.SmoothStep(0f, 1.1f, Mathf.InverseLerp(-29f, -31f, hero)));
            float more = PlumMap.Beyond * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(7f, 18f, Mathf.Abs(hero - PlumMap.Last.y)));
            return CameraFollow2D.Within(eye, new Vector2(half * view.aspect, half), Rect.MinMaxRect(land.xMin, land.yMin, land.xMax + more, Top));
        }
    }
}
