using UnityEngine;

namespace FantasyMerchant.Environment
{
    internal static class DayNightVisualsDefaults
    {
        public static Gradient CreateSunGradient()
        {
            var gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.12f, 0.14f, 0.28f), 0f),
                    new GradientColorKey(new Color(0.95f, 0.75f, 0.55f), 0.25f),
                    new GradientColorKey(new Color(1f, 0.98f, 0.9f), 0.5f),
                    new GradientColorKey(new Color(0.9f, 0.55f, 0.35f), 0.75f),
                    new GradientColorKey(new Color(0.15f, 0.18f, 0.35f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(1f, 1f)
                });
            return gradient;
        }

        public static AnimationCurve CreateSunIntensityCurve()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0.2f),
                new Keyframe(0.25f, 0.55f),
                new Keyframe(0.5f, 1f),
                new Keyframe(0.75f, 0.5f),
                new Keyframe(1f, 0.22f));
        }

        public static ZoneAmbientProfile[] CreateZoneProfiles()
        {
            return new[]
            {
                new ZoneAmbientProfile
                {
                    zoneId = "Dungeon",
                    ignoreGlobalLight = true,
                    fixedAmbientColor = new Color(0.08f, 0.08f, 0.15f),
                    fixedAmbientIntensity = 0.35f
                }
            };
        }
    }
}
