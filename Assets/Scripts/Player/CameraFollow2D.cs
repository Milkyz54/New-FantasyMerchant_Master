using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Player
{
    /// <summary>
    /// Follows the active player where the player is seen: the transform moves evenly between two steps of physics,
    /// <see cref="Rigidbody2D.position"/> jumps from step to step and would make the hero tremble in the view.
    /// </summary>
    [DefaultExecutionOrder(500)]
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
        [SerializeField, Min(0.01f)] private float followSpeed = 28f;
        private Vector3 smoothVelocity;
        private bool initialSnapComplete;
        private static Transform guest;
        private static float guestUntil;
        private bool gliding;
        private const float LiftSeconds = .35f, TopMargin = .95f;       // the floor number stands along the upper edge
        private static float reach;
        private static int reachAsked = -1;
        private float lift, liftVelocity;
        private static float farTop;
        private static int farAsked = -1;
        private float near, given, wide = 1f, wideVelocity;
        private bool stepped;
        private Rect land;
        private float landAsked = -1f;

        /// <summary>The painted ground fades out over its last bit; the view ends before that.</summary>
        public const float Hem = 1.5f;

        /// <summary>Where the middle of the view goes so that it stays over the land; a view wider than the land looks at its middle.</summary>
        public static Vector2 Within(Vector2 eye, Vector2 half, Rect land)
        {
            Vector2 low = land.min + half, high = land.max - half;
            return new Vector2(low.x > high.x ? land.center.x : Mathf.Clamp(eye.x, low.x, high.x), low.y > high.y ? land.center.y : Mathf.Clamp(eye.y, low.y, high.y));
        }

        /// <summary>The size of the view this scene was set up with; the player's own zoom and steps back come on top.</summary>
        public float Usual => near;

        /// <summary>The most the view may rise, in halves of its height: the hero stays a good step above the lower edge.</summary>
        public const float MostLift = .62f;

        /// <summary>Raises the view just far enough for this height to be seen too, for something much taller than the hero. Asked for again every frame.</summary>
        public static void AlsoShow(float top)
        {
            reach = reachAsked == Time.frameCount ? Mathf.Max(reach, top) : top;
            reachAsked = Time.frameCount;
        }

        /// <summary>The most the view may widen to take in a great building.</summary>
        public const float MostWide = 1.42f;

        /// <summary>Raises the view and steps back until this height is in sight, for a building taller than the screen. Asked for again every frame.</summary>
        public static void StepBack(float top)
        {
            AlsoShow(top);
            farTop = farAsked == Time.frameCount ? Mathf.Max(farTop, top) : top;
            farAsked = Time.frameCount;
        }

        /// <summary>Looks at something else for a while, then glides back to the player.</summary>
        public static void LookAt(Transform what, float seconds)
        {
            guest = what;
            guestUntil = Time.time + seconds;
        }

        private void Awake()
        {
            RefreshFollowTransform();
            if (target != null)
            {
                SnapToTargetImmediate();
                initialSnapComplete = true;
            }
        }

        private void Start()
        {
            RefreshFollowTransform();
            if (target != null && !initialSnapComplete)
            {
                SnapToTargetImmediate();
                initialSnapComplete = true;
            }
        }

        private void Update()
        {
            CameraZoom.Listen();
            if (target == null || target.GetComponent<PlayerController>() == null)
            {
                target = null;
                RefreshFollowTransform();
                if (target != null && target.GetComponent<PlayerController>() != null)
                {
                    SnapToTargetImmediate();
                    initialSnapComplete = true;
                }
            }
        }

        public void Initialize(Transform followTarget)
        {
            target = followTarget;
            smoothVelocity = Vector3.zero;
            SnapToTargetImmediate();
            initialSnapComplete = true;
        }

        /// <summary>Immediate follow snap (e.g. house interior warp at Y offset).</summary>
        public void ForceSnapToTarget()
        {
            Physics2D.SyncTransforms();
            RefreshFollowTransform();
            if (target == null)
            {
                return;
            }

            SnapToTargetImmediate();
            initialSnapComplete = true;
        }

        private void LateUpdate()
        {
            Physics2D.SyncTransforms();
            RefreshFollowTransform();

            if (target == null)
            {
                return;
            }

            if (!initialSnapComplete)
            {
                SnapToTargetImmediate();
                initialSnapComplete = true;
            }

            Vector3 desired = GetFollowWorldPosition() + offset;
            // Real time carries the view through a pause. Where the game's seconds are fixed for each picture (tests, recording) real time
            // has nothing to do with them, and one late frame would make the view jump.
            bool fixedPace = Time.captureDeltaTime > 0f && Time.timeScale > 0f;
            float dt = Mathf.Max(Time.deltaTime, fixedPace ? 0f : Time.unscaledDeltaTime, 1e-5f);
            float half = 5f;
            if (TryGetComponent(out Camera view))
            {
                TakeSize(view);
                // Whoever has gone close wants to stay close, also in front of a great building.
                float zoom = CameraZoom.Factor, need = zoom;
                if (farAsked == Time.frameCount && zoom >= 1f)
                    need = Mathf.Clamp((farTop + TopMargin - desired.y) / (1f + MostLift) / near, zoom, Mathf.Max(zoom, MostWide));
                if (need > zoom) stepped = true;
                wide = Mathf.SmoothDamp(wide, need, ref wideVelocity, stepped ? LiftSeconds * 1.6f : .13f, 1e8f, dt);
                if (Mathf.Abs(wide - need) < .002f)
                {
                    wide = need;
                    stepped = need > zoom;
                }
                half = given = view.orthographicSize = near * wide;
            }
            float wanted = reachAsked == Time.frameCount ? Mathf.Clamp(reach + TopMargin - desired.y - half, 0f, half * MostLift) : 0f;
            lift = Mathf.SmoothDamp(lift, wanted, ref liftVelocity, LiftSeconds, 1e8f, dt);
            desired.y += lift;
            desired = OverLand(desired, GetFollowWorldPosition(), view);

            float smoothTime = Mathf.Max(0.01f, 1f / followSpeed);
            bool away = guest != null && Time.time < guestUntil && guest.gameObject.scene == gameObject.scene;
            if (away)
            {
                desired = guest.position + offset;
                gliding = true;
            }
            else if (gliding && ((Vector2)(transform.position - desired)).sqrMagnitude < .04f)
            {
                gliding = false;
            }

            if (gliding)
            {
                smoothTime = .32f;
            }
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desired,
                ref smoothVelocity,
                smoothTime,
                1e8f,
                dt);
        }

        private void SnapToTargetImmediate()
        {
            if (target == null)
            {
                return;
            }

            transform.position = GetFollowWorldPosition() + offset;
            smoothVelocity = Vector3.zero;
            lift = liftVelocity = 0f;
            landAsked = -1f;
            if (!TryGetComponent(out Camera view)) return;
            TakeSize(view);
            wide = CameraZoom.Factor;
            wideVelocity = 0f;
            stepped = false;
            given = view.orthographicSize = near * wide;
            transform.position = OverLand(transform.position, GetFollowWorldPosition(), view);
        }

        // Out on the wide land only: rooms, and the house that stands far above the yard, are looked at as they are.
        private Vector3 OverLand(Vector3 eye, Vector2 hero, Camera view)
        {
            if (!view) return eye;
            if (landAsked < 0f || Time.unscaledTime > landAsked + .5f)
            {
                landAsked = Time.unscaledTime;
                SpriteRenderer ground = FantasyMerchant.World.WorldArt.Country;
                land = ground && target && ground.gameObject.scene == target.gameObject.scene ? new Rect(ground.bounds.min, ground.bounds.size) : default;
                if (land.width > 60f) land = new Rect(land.min + Vector2.one * Hem, land.size - Vector2.one * Hem * 2f);
                else land = default;
            }
            if (land.width <= 0f || !land.Contains(hero)) return eye;
            Vector2 middle = Within(eye, new Vector2(view.orthographicSize * view.aspect, view.orthographicSize), land);
            return new Vector3(middle.x, middle.y, eye.z);
        }

        // Whoever sets a scene up decides the size; a size that is not the one set here is a new one.
        private void TakeSize(Camera view)
        {
            if (near <= 0f || Mathf.Abs(view.orthographicSize - given) > .001f) near = view.orthographicSize;
        }

        private const float Warped = 1f;

        /// <summary>World point to track: the transform, or the RB position where that has just been put somewhere else.</summary>
        private Vector3 GetFollowWorldPosition()
        {
            if (target == null)
            {
                return transform.position - offset;
            }

            Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 p = target.position;
                if ((rb.position - p).sqrMagnitude > Warped * Warped) p = rb.position;
                return new Vector3(p.x, p.y, target.position.z);
            }

            return target.position;
        }

        /// <summary>Prefer Player in the same scene as this camera (avoids tracking a DontDestroyOnLoad / other-scene tagged object).</summary>
        private void RefreshFollowTransform()
        {
            Scene camScene = gameObject.scene;
            GameObject[] tagged = GameObject.FindGameObjectsWithTag("Player");
            for (int i = 0; i < tagged.Length; i++)
            {
                if (tagged[i] != null &&
                    tagged[i].scene == camScene &&
                    tagged[i].GetComponent<PlayerController>() != null)
                {
                    target = tagged[i].transform;
                    return;
                }
            }

            PlayerController[] controllers = FindObjectsByType<PlayerController>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int c = 0; c < controllers.Length; c++)
            {
                if (controllers[c] != null && controllers[c].gameObject.scene == camScene)
                {
                    target = controllers[c].transform;
                    return;
                }
            }

            GameObject byTag = GameObject.FindGameObjectWithTag("Player");
            if (byTag != null && byTag.GetComponent<PlayerController>() != null)
            {
                target = byTag.transform;
                return;
            }

            if (target != null && target.GetComponent<PlayerController>() != null)
            {
                return;
            }

            PlayerController pc = FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
            if (pc != null)
            {
                target = pc.transform;
                return;
            }

            target = null;
        }
    }
}
