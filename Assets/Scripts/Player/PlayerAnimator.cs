using UnityEngine;
using System;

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

        public void PlayFarmAction(string triggerName)
        {
            if (animator == null || string.IsNullOrWhiteSpace(triggerName))
            {
                return;
            }

            if (!HasParameter(triggerName, AnimatorControllerParameterType.Trigger))
            {
                Debug.Log($"[PlayerAnimator] Missing trigger '{triggerName}' on Animator.");
                return;
            }

            animator.SetTrigger(triggerName);
        }

        private bool HasParameter(string name, AnimatorControllerParameterType type)
        {
            if (animator == null || string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            AnimatorControllerParameter[] parameters = animator.parameters;
            for (int i = 0; i < parameters.Length; i++)
            {
                AnimatorControllerParameter p = parameters[i];
                if (p.type == type && string.Equals(p.name, name, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
