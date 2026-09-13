using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Marker on a placed-furniture world object for selection / delete in decoration mode.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FurniturePlacementObject : MonoBehaviour
    {
        private string _instanceGuid;

        public string InstanceGuid => _instanceGuid;

        public void Configure(string instanceGuid)
        {
            _instanceGuid = instanceGuid;
        }
    }
}
