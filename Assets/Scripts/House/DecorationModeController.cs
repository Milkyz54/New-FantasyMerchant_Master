using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Legacy Y-key decoration panel retired — use Tab + <see cref="FantasyMerchant.Farm.FarmDecorationPanel"/> (§D-4).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DecorationModeController : MonoBehaviour
    {
        private const string HostObjectName = "__DecorationModeController";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<DecorationModeController>();
        }
    }
}
