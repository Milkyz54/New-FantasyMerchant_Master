using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WorldStrikeTests
    {
        private static readonly string[] Heroes = { "HR000", "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" };

        [Test]
        public void EveryHeroHasABlowOfTheirOwn_AWeaponToSwing_AndABurst()
        {
            foreach (string hero in Heroes)
            {
                // Sixty pictures a second, as many as the screen shows: the old twenty-two jerked (owner 2026-12-26).
                Assert.GreaterOrEqual(WorldArt.Frames("fx_" + hero).Length, 19, hero);
                Assert.AreEqual(18, WorldArt.Frames("fx_hit_" + hero).Length, hero);
                Assert.Greater(WorldArt.Lamps("fx_" + hero).Count, 0, hero + "'s blow gives no light");
                for (int level = 1; level <= 4; level++) Assert.IsTrue(WorldArt.Has($"i_WP-{WorldStrike.Craft(hero)}0{level}"), hero);
                Assert.AreEqual($"WP-{WorldStrike.Craft(hero)}03", WorldStrike.Weapon(hero, $"wp-{WorldStrike.Craft(hero).ToLowerInvariant()}03"));
                Assert.AreEqual($"WP-{WorldStrike.Craft(hero)}01", WorldStrike.Weapon(hero, null), "bare hands");
                Assert.AreEqual($"WP-{WorldStrike.Craft(hero)}01", WorldStrike.Weapon(hero, "WP-XX01"), "a weapon of somebody else's craft");
            }
            Assert.AreEqual(22, WorldArt.Frames("fx_arrow").Length);
        }

        [Test]
        public void AgainstABoss_EveryThirdBlowIsAGreatOne()
        {
            foreach (string hero in Heroes)
            {
                Assert.GreaterOrEqual(WorldArt.Frames("fx_big_" + hero).Length, 27, hero);
                Assert.Greater(WorldArt.Lamps("fx_big_" + hero).Count, 0, hero + "'s great blow gives no light");
            }
            for (int blow = 0; blow < 9; blow++)
            {
                Assert.AreEqual(blow % 3 == 2, WorldStrike.Great(blow, true), "blow " + blow);
                Assert.IsFalse(WorldStrike.Great(blow, false), "a plain monster is not worth it");
            }
        }

        [Test]
        public void ABlowPointsAtItsAim_AndNeverStandsOnItsHead()
        {
            foreach (var aim in new[] { new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1), new Vector2(1, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(1, -1) })
            {
                (float angle, bool mirrored) = WorldStrike.Towards(aim);
                Vector2 points = Quaternion.Euler(0f, 0f, angle) * (mirrored ? Vector3.left : Vector3.right);
                Assert.Less(Vector2.Angle(points, aim), 1f, aim.ToString());
                Assert.LessOrEqual(Mathf.Abs(angle), 90f, "upside down");
            }
        }
    }
}
