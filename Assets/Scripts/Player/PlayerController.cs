using UnityEngine;

namespace FantasyMerchant.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private bool eightDirectional;
        [SerializeField] private PlayerAnimator animator;

        private Rigidbody2D rb;
        private Vector2 moveInput;
        private Vector2 lastDir = Vector2.down;

        public Vector2 FacingDir => lastDir;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");

            if (!eightDirectional)
            {
                moveInput = SnapToCardinal(moveInput);
            }

            moveInput = moveInput.normalized;
            if (moveInput != Vector2.zero)
            {
                lastDir = moveInput;
            }

            animator?.SetMovement(moveInput, lastDir);
        }

        private void FixedUpdate()
        {
            rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
        }

        private static Vector2 SnapToCardinal(Vector2 value)
        {
            if (value == Vector2.zero)
            {
                return Vector2.zero;
            }

            if (Mathf.Abs(value.x) >= Mathf.Abs(value.y))
            {
                return new Vector2(Mathf.Sign(value.x), 0f);
            }

            return new Vector2(0f, Mathf.Sign(value.y));
        }
    }
}
