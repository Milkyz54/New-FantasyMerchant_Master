using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Sounds;
using FantasyMerchant.Tools.Editor;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The light of a new level: every picture, letter and sound it needs is there, whoever it is for (owner, 2026-12-26).</summary>
    public sealed class LevelUpRulesTests
    {
        private static readonly string[] Heroes = { "HR000", "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" };
        private static readonly LevelKind[] Kinds = { LevelKind.Hero, LevelKind.Merchant, LevelKind.Farming, LevelKind.Fishing };

        private static int Most(LevelKind kind) => kind switch
        {
            LevelKind.Hero => HeroProgressionDataCatalog.HeroProgression.maxLevel,
            LevelKind.Merchant => MerchantProgressionRules.GetMaxLevel(),
            LevelKind.Fishing => SkillProgressionRules.GetMaxLevel(SkillTrack.Fishing),
            _ => SkillProgressionRules.GetMaxLevel(SkillTrack.Farming),
        };

        [Test]
        public void EveryHeroAndSkill_HasAllPicturesInItsOwnColours()
        {
            var parts = new Dictionary<string, int> { ["seal"] = 30, ["pillar"] = 16, ["burst"] = 20, ["ray"] = 5, ["bead"] = 8, ["glint"] = 6 };
            var wrong = new List<string>();
            foreach (string dye in Heroes.Append("farm").Append("fish"))
            {
                foreach ((string part, int count) in parts)
                    if (WorldArt.Frames($"lv_{part}_{dye}").Length != count) wrong.Add($"lv_{part}_{dye}: {WorldArt.Frames($"lv_{part}_{dye}").Length} instead of {count}");
                if (!WorldArt.Has("lv_star_" + dye)) wrong.Add("lv_star_" + dye);
            }
            foreach ((string part, int count) in new[] { ("wave", 16), ("coin", 12), ("leaf", 8), ("drop", 8) }) if (WorldArt.Frames("lv_" + part).Length != count) wrong.Add("lv_" + part);
            foreach (string one in new[] { "lv_purse", "lv_halo" }) if (!WorldArt.Has(one)) wrong.Add(one);
            Assert.That(wrong, Is.Empty);
        }

        [Test]
        public void EveryLevelOfEverything_CanBeWritten()
        {
            var wrong = new HashSet<string>();
            foreach (LevelKind kind in Kinds)
                for (int level = 1; level <= Most(kind); level++)
                    foreach (char sign in LevelUpRules.Words(kind, level, Most(kind)))
                        if (sign != ' ' && !WorldArt.Has(LevelUpRules.Letter(sign, false))) wrong.Add(LevelUpRules.Letter(sign, false));
            foreach (char sign in LevelUpRules.Cheer.Where(c => c != ' '))
                foreach (string tail in new[] { "", "_w" })
                    if (!WorldArt.Has(LevelUpRules.Letter(sign, true) + tail)) wrong.Add(LevelUpRules.Letter(sign, true) + tail);
            Assert.That(wrong, Is.Empty);
        }

        [Test]
        public void TheWords_NameTheTradeAndTheLevel_AndTheHighestOne()
        {
            Assert.AreEqual("LV. 12", LevelUpRules.Words(LevelKind.Hero, 12, 20));
            Assert.AreEqual("MERCHANT LV. 3", LevelUpRules.Words(LevelKind.Merchant, 3, 10));
            Assert.AreEqual("FARMING LV. 4", LevelUpRules.Words(LevelKind.Farming, 4, 20));
            Assert.AreEqual("FISHING LV. 20 MAX", LevelUpRules.Words(LevelKind.Fishing, 20, 20));
        }

        [Test]
        public void EveryHeroShinesInTheirOwnColours_AndTradeInGold()
        {
            Assert.That(Heroes.Select(id => LevelUpRules.Dye(LevelKind.Hero, id)), Is.EqualTo(Heroes));
            Assert.That(Heroes.Append("farm").Append("fish").Select(LevelUpRules.Light).Distinct().Count(), Is.EqualTo(9));
            Assert.AreEqual("HR000", LevelUpRules.Dye(LevelKind.Hero, "somebody new"));
            Assert.AreEqual("HR000", LevelUpRules.Dye(LevelKind.Merchant, "HR003"));
            Assert.AreEqual("farm", LevelUpRules.Dye(LevelKind.Farming, "HR003"));
            Assert.AreEqual("fish", LevelUpRules.Dye(LevelKind.Fishing, null));
            Assert.That(Kinds.Select(LevelUpRules.Great), Is.EqualTo(new[] { true, true, false, false }));
        }

        [Test]
        public void TheRibbons_ClimbRoundTheHero_IntoTheStar()
        {
            for (int which = 0; which < 2; which++)
            {
                int behind = 0;
                for (int i = 0; i <= 60; i++)
                {
                    Vector2 at = LevelUpRules.Ribbon(which, i / 60f, out bool hidden);
                    Assert.LessOrEqual(Mathf.Abs(at.x), 21f, "It leaves the seal.");
                    if (i <= 20) Assert.Greater(LevelUpRules.Ribbon(which, (i + 40) / 60f, out _).y, at.y, "One turn later it is no higher.");
                    if (hidden) behind++;
                }
                Assert.That(behind, Is.InRange(20, 40), "Half of the way lies behind the hero.");
                Assert.Less((LevelUpRules.Ribbon(which, 1f, out _) - new Vector2(0f, LevelUpRules.StarHeart)).magnitude, .01f);
            }
        }

        [Test]
        public void TheWords_KeepClearOfTheMessage_AndGoUnderTheHeroWhereThereIsNoRoom()
        {
            const float Top = 93f, High = 26f;
            Assert.AreEqual(0f, LevelUpRules.Moved(Top, High, 200f, 100f), "Nothing is in their way.");
            Assert.AreEqual(-4f, LevelUpRules.Moved(Top, High, 89f, 100f), .001f, "A little lower is enough.");
            float under = Top + LevelUpRules.Moved(Top, High, 67f, 100f);
            Assert.That(under, Is.InRange(-24f, -16f), "They begin under the seal.");
            Assert.AreEqual(-26f, LevelUpRules.Moved(Top, High, 67f, 30f), .001f, "There is no room under the hero either: as high as can be.");
        }

        [Test]
        public void ItSpringsUp_AndSettlesAtItsFullSize()
        {
            Assert.AreEqual(0f, LevelUpRules.Pop(0f), .001f);
            Assert.AreEqual(1f, LevelUpRules.Pop(1f), .001f);
            Assert.AreEqual(1f, LevelUpRules.Pop(7f), .001f);
            float most = Enumerable.Range(0, 100).Max(i => LevelUpRules.Pop(i / 100f));
            Assert.That(most, Is.InRange(1.05f, 1.3f));
            Assert.GreaterOrEqual(Enumerable.Range(0, 100).Min(i => LevelUpRules.Pop(i / 100f)), -.001f);
        }

        [Test]
        public void ItsTunesAndNoises_AreInTheTable_AndTheLightLastsAsLongAsTheyDo()
        {
            foreach ((bool great, string tune, string noise) in new[] { (true, "levelup", "shine"), (false, "skillup", "twinkle") })
            {
                Assert.IsTrue(SoundTable.Find(tune) != null && SoundTable.Find(noise) != null, tune + " or " + noise + " is missing");
                Assert.That(Resources.Load<AudioClip>("Sound/Pieces/" + tune), Is.Not.Null);
                Assert.That(Resources.Load<AudioClip>("Sound/Noises/" + noise), Is.Not.Null);
                Assert.Less(LevelUpRules.Beat(great), LevelUpRules.Dims(great));
                Assert.Less(LevelUpRules.Dims(great), LevelUpRules.Lasts(great));
                Assert.That(LevelUpRules.Lasts(great), Is.GreaterThan(SoundTable.Find(tune).Seconds));
                Assert.IsTrue(SoundRules.GivesWay(tune, "victory") && !SoundRules.GivesWay(tune, null));
            }
        }

        [Test]
        public void OnlyAMessageOfALevel_LeavesItsTuneToTheLight()
        {
            Assert.IsTrue(LevelUpRules.IsOfALevel(HeroLevelUpToastUiRules.FormatHeroLevelUp("Merchant", 3)));
            Assert.IsTrue(LevelUpRules.IsOfALevel(HeroLevelUpToastUiRules.FormatMerchantLevelUp(5)));
            Assert.IsTrue(LevelUpRules.IsOfALevel(HeroLevelUpToastUiRules.FormatFarmingSkillLevelUp(4)));
            Assert.IsTrue(LevelUpRules.IsOfALevel(HeroLevelUpToastUiRules.FormatFishingSkillLevelUp(2)));
            Assert.IsFalse(LevelUpRules.IsOfALevel(NPCRelationshipMilestoneRules.FormatMarriageAccepted("Lily")));
            Assert.IsFalse(LevelUpRules.IsOfALevel(null));
        }

        [Test]
        public void TheMenuToLookAtIt_StillFindsTheLight()
        {
            Assert.IsNotNull(LevelUpManualTestEditorMenu.Teller);
            Assert.That(LevelUpManualTestEditorMenu.Teller.GetParameters().Select(one => one.ParameterType), Is.EqualTo(new[] { typeof(LevelKind), typeof(int), typeof(int), typeof(string) }));
        }
    }
}
