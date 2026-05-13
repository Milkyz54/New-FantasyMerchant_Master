using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Marker for spawn / return anchors built by <see cref="HouseInteriorManager"/>.
    /// </summary>
    public sealed class HouseSpawnPoint : MonoBehaviour
    {
        public enum Role
        {
            InteriorPlayerSpawn = 0,
            MainWorldReturn = 1,
            BedSleepAnchor = 2
        }

        [SerializeField] private Role spawnRole = Role.InteriorPlayerSpawn;

        public Role SpawnRole => spawnRole;

        public void Configure(Role role)
        {
            spawnRole = role;
        }
    }
}
