using UnityEngine;

namespace FantasyMerchant.Player
{
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        public void SetMovement(Vector2 move, Vector2 face)
        {
            if (animator == null)
            {
                return;
            }

            animator.SetFloat("MoveX", move.x);
            animator.SetFloat("MoveY", move.y);
            animator.SetFloat("FaceX", face.x);
            animator.SetFloat("FaceY", face.y);
            animator.SetBool("IsMoving", move != Vector2.zero);
        }
    }
}
