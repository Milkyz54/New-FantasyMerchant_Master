namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC-A.5 coverage — shop NPCs (Tina / Millie / Vitra / …) are built at runtime by
    /// <c>ShopInteriorNpcSpawner</c>, so they can appear after the four-frame collider bootstrap window
    /// has closed. The only rescan watcher in the project runs in Main and keys off livestock pen count,
    /// which never fires in the shop interiors, so those NPCs keep their interact trigger but never get
    /// the solid child from <see cref="WorldMovementActorColliderBridge"/> — the hero walks through them.
    /// Same lesson as the gather nodes in Fix 7: late-spawned content needs a rescan, not a one-shot pass.
    /// </summary>
    public static class WorldMovementActorSolidRescanRules
    {
        /// <summary>Sentinel for "no scan has run for this scene yet".</summary>
        public const int UnknownActorCount = -1;

        /// <summary>
        /// Rescans are gated on a cheap population probe so the ensure pass (which searches every actor
        /// type) only runs when actors actually appeared or left.
        /// </summary>
        public static bool ShouldEnsureActorColliders(int currentActorCount, int lastActorCount)
        {
            if (currentActorCount <= 0)
            {
                return false;
            }

            if (lastActorCount == UnknownActorCount)
            {
                return true;
            }

            return currentActorCount != lastActorCount;
        }
    }
}
