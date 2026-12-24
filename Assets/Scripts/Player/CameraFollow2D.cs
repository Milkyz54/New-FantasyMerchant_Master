using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Player
{
    /// <summary>
    /// Follows the active player. Uses <see cref="Rigidbody2D.position"/> when present so the view matches
    /// physics motion (transform can lag behind RB interpolation until after <see cref="LateUpdate"/> in some setups).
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

        /// <summary>The most the view may rise, in halves of its height: the hero stays a good step above the lower edge.</summary>
        public const float MostLift = .62f;

        /// <summary>Raises the view just far enough for this height to be seen too, for something much taller than the hero. Asked for again every frame.</summary>
        public static void AlsoShow(float top)
        {
            reach = reachAsked == Time.frameCount ? Mathf.Max(reach, top) : top;
            reachAsked = Time.frameCount;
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
            float dt = Mathf.Max(Time.deltaTime, Time.unscaledDeltaTime, 1e-5f);
            float half = TryGetComponent(out Camera view) ? view.orthographicSize : 5f;
            float wanted = reachAsked == Time.frameCount ? Mathf.Clamp(reach + TopMargin - desired.y - half, 0f, half * MostLift) : 0f;
            lift = Mathf.SmoothDamp(lift, wanted, ref liftVelocity, LiftSeconds, 1e8f, dt);
            desired.y += lift;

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
        }

        /// <summary>World point to track: RB position if available (matches movement), else transform.</summary>
        private Vector3 GetFollowWorldPosition()
        {
            if (target == null)
            {
                return transform.position - offset;
            }

            Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 p = rb.position;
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
