using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A — kinematic player in open world so MovePosition respects blocking.</summary>
    [DefaultExecutionOrder(-20)]
    [DisallowMultipleComponent]
    public sealed class WorldMovementPlayerRigidbodyPolicyBridge : MonoBehaviour
    {
        private Rigidbody2D body;
        private RigidbodyType2D savedBodyType;
        private bool saved;

        public static void EnsureOnPlayer(GameObject player)
        {
            if (player == null || player.GetComponent<WorldMovementPlayerRigidbodyPolicyBridge>() != null)
            {
                return;
            }

            player.AddComponent<WorldMovementPlayerRigidbodyPolicyBridge>();
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (body != null)
            {
                savedBodyType = body.bodyType;
                saved = true;
            }
        }

        private void OnEnable()
        {
            ApplyForScene();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            RestoreBodyType();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyForScene();
        }

        private void ApplyForScene()
        {
            if (body == null)
            {
                return;
            }

            if (WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                if (!saved)
                {
                    savedBodyType = body.bodyType;
                    saved = true;
                }

                WorldMovementPlayerPhysicsTagRules.ApplyOpenWorldSettings(body);
                return;
            }

            RestoreBodyType();
        }

        private void RestoreBodyType()
        {
            if (body == null || !saved)
            {
                return;
            }

            body.bodyType = savedBodyType;
        }
    }
}
