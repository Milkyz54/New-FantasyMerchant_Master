using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC — Hero physics per tag-based spec (Dynamic + Continuous).</summary>
    public static class WorldMovementPlayerPhysicsTagRules
    {
        public static void ApplyOpenWorldSettings(Rigidbody2D body)
        {
            if (body == null)
            {
                return;
            }

            body.bodyType = RigidbodyType2D.Dynamic;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.linearDamping = 5f;
            body.angularDamping = 0.05f;
            body.gravityScale = 0f;
            body.freezeRotation = true;
        }
    }
}
