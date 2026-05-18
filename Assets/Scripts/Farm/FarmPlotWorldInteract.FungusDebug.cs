#if UNITY_EDITOR
namespace FantasyMerchant.Farm
{
    public partial class FarmPlotWorldInteract
    {
        /// <summary>Editor smoke test: force Initial fungus on a planted plot.</summary>
        public void DebugForceFungusInitial()
        {
            if (!HasPlantedCrop)
            {
                return;
            }

            fungusDaysSinceInfection = 1;
            fungusSeverity = FungusSeverity.Initial;
            RefreshVisual();
        }
    }
}
#endif
