using System.Collections;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Applies NC colliders after layout bootstraps (Forest expanded scale, CommercialZone).</summary>
    [DisallowMultipleComponent]
    internal sealed class WorldMovementColliderSceneHost : MonoBehaviour
    {
        private IEnumerator Start()
        {
            for (int i = 0; i < 4; i++)
            {
                yield return null;
                WorldMovementColliderBootstrap.ApplyForActiveScene();
            }

            Destroy(gameObject);
        }
    }
}
