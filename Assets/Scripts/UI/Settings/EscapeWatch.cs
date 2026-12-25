using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Farm;
using FantasyMerchant.Fishing;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Escape closes whatever lies open, in some thirty places, each on its own. The menu may only come up when there was nothing to
    /// close. So this notes, before anything else hears the key, what is on the screen, and tells a frame later whether something went away.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-32000)]
    internal sealed class EscapeWatch : MonoBehaviour
    {
        private const int Window = 4;                      // a panel is at least a frame, a title, a button and its label; a hint is less

        private readonly List<Graphic> before = new();
        private int noted = -1;
        private bool taken;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) Note();
        }

        internal void Note()
        {
            noted = Time.frameCount;
            before.Clear();
            foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!canvas.isActiveAndEnabled || canvas.rootCanvas.renderMode == RenderMode.WorldSpace) continue;
                IList<Graphic> drawn = GraphicRegistry.GetGraphicsForCanvas(canvas);
                for (int i = 0; i < drawn.Count; i++) before.Add(drawn[i]);                     // one by one: Unity's set counts only what is shown but copies the hidden ones too, so AddRange breaks
            }
            taken = OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys || StudioLogoScene.IsVisible || FishingLakePlaySession.IsActive || BuildingPlacementMode.IsActive
                || SceneManager.GetActiveScene().name == BarnNavContext.BarnSceneName;
        }

        /// <summary>True once, in the frame after the key, if nobody else had a use for it.</summary>
        internal bool Free()
        {
            if (noted < 0 || Time.frameCount <= noted) return false;
            noted = -1;
            int gone = 0;
            foreach (Graphic g in before) if (!g || !g.IsActive() || !g.canvas || !g.canvas.isActiveAndEnabled) gone++;
            before.Clear();
            return !taken && gone < Window;
        }
    }
}
