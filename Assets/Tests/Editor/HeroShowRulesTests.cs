using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Hero;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The drawing of a hero, the hall of heroes and the joy over a boss's heart: their rules, words and pictures.</summary>
    public sealed class HeroShowRulesTests
    {
        private static HeroRosterEntryJson[] Roster => HeroProgressionDataCatalog.HeroRoster.heroes;

        [Test]
        public void Shapes_SlowDown_AndStopOnTheOneWhoAnswers()
        {
            for (int callers = 1; callers <= 6; callers++)
                for (int place = 0; place < callers; place++)
                {
                    int stays = SummonRules.Stays(callers, place);
                    Assert.GreaterOrEqual(stays, SummonRules.Least);
                    Assert.AreEqual(place, stays % callers);
                    float last = -1f, step = float.MaxValue;
                    for (float t = 0f; t <= SummonRules.Running + .01f; t += .1f)
                    {
                        float gone = SummonRules.Gone(t, stays);
                        Assert.GreaterOrEqual(gone, last);
                        if (last >= 0f) Assert.LessOrEqual(gone - last, step + .001f, "it must not get faster again");
                        if (last >= 0f) step = gone - last;
                        last = gone;
                    }

                    Assert.AreEqual(stays, SummonRules.Gone(SummonRules.Running, stays), .001f);
                }
        }

        [Test]
        public void Light_ClimbsToTheGrade_AndNeverPromisesMore()
        {
            for (int grade = 0; grade < SummonRules.Grades.Length; grade++)
            {
                Assert.AreEqual(0, SummonRules.Light(0f, grade), "every call begins alike");
                Assert.AreEqual(grade, SummonRules.Light(SummonRules.Running, grade));
                for (float t = 0f; t < SummonRules.CallSeconds; t += .1f) Assert.LessOrEqual(SummonRules.Light(t, grade), grade);
            }

            Assert.AreEqual(SummonRules.Grades.Length + 1, SummonRules.Lights.Length, "a light for each grade and one that goes out");
        }

        [Test]
        public void Callers_AreThoseNobodyHasMet_WithTheOneWhoCame_AndNeverTheMerchant()
        {
            var met = new HashSet<string> { "HR000", "HR001", "HR003" };
            CollectionAssert.AreEquivalent(new[] { "HR002", "HR003", "HR004", "HR005", "HR006" }, SummonRules.Callers(Roster, met.Contains, "HR003"), "the one who came is met by now");
            CollectionAssert.AreEquivalent(new[] { "HR002", "HR004", "HR005", "HR006" }, SummonRules.Callers(Roster, met.Contains, null));
            Assert.IsEmpty(SummonRules.Callers(null, met.Contains, null));
        }

        [Test]
        public void Grades_AreThoseOfTheRoster()
        {
            foreach (HeroRosterEntryJson hero in Roster) CollectionAssert.Contains(SummonRules.Grades, hero.grade, hero.id);
            Assert.AreEqual(3, SummonRules.GradeOf("Legendary"));
            Assert.AreEqual(0, SummonRules.GradeOf(null));
            StringAssert.Contains("no more calls", SummonRules.RollsLeft(0));
            StringAssert.Contains("1 more call ", SummonRules.RollsLeft(1));
            StringAssert.Contains("2 more calls", SummonRules.RollsLeft(2));
        }

        [Test]
        public void Everybody_HasALargePicture_AndAnOutline()
        {
            foreach (HeroRosterEntryJson hero in Roster)
            {
                Assert.IsTrue(HeroPortrait.Knows(hero.id), hero.id);
                (Texture2D open, Rect part) = HeroPortrait.Get(hero.id);
                (Texture2D shut, Rect other) = HeroPortrait.Get(hero.id, true);
                Assert.IsTrue(open && shut, hero.id);
                Assert.AreEqual(HeroPortrait.Width, open.width * part.width, .01f, hero.id);
                Assert.AreEqual(HeroPortrait.Height, open.height, hero.id);
                Assert.IsTrue(open != shut || part != other, hero.id + " cannot blink");
                if (hero.id != HeroPortrait.Merchant) Assert.IsTrue(HeroPortrait.Shade(hero.id), hero.id);
            }

            Assert.IsTrue(HeroPortrait.Knows(HeroPortrait.Zincrae));
            Assert.IsNull(HeroPortrait.Shade(HeroPortrait.Merchant), "the merchant is always known");
            Assert.IsFalse(HeroPortrait.Knows("HR999"));
            for (int hair = 0; hair < 10; hair++) foreach (char who in "gd") Assert.IsTrue(Resources.Load<Texture2D>($"{HeroPortrait.Folder}trip_{hair}{who}"), $"trip_{hair}{who}");
        }

        [Test]
        public void SceneAndHall_HaveAllTheirPictures()
        {
            foreach ((string name, int frames) in new[] { ("back", 1), ("front", 1), ("circle", 6), ("rays", 6), ("pillar", 4), ("heart", 3), ("star", 2) })
                Assert.AreEqual(frames, IntroStoryStage.Load("summon_" + name).Length, name);
            foreach (string name in new[] { "hall", "pick", "lock", "hp", "atk", "star-on", "star-off", "tag-out", "tag-new" }) Assert.IsTrue(MusterPictures.Has(name), name);
            for (int card = 0; card < 5; card++) Assert.IsTrue(MusterPictures.Has("card-" + card) && MusterPictures.Has("gem-" + card), "card " + card);
            for (int grade = 0; grade < 4; grade++) for (int f = 0; f < 4; f++) Assert.IsTrue(MusterPictures.Has($"burst-{grade}-{f}"));
        }

        [Test]
        public void Everybody_ComesWithALargePicture_EyesASkyAndSomethingInTheAir()
        {
            foreach (string id in Roster.Select(h => h.id).Where(id => id != HeroPortrait.Merchant).Append(HeroPortrait.Zincrae))
            {
                (Texture2D open, Rect part) = HeroPortrait.Large(id);
                (Texture2D shut, Rect other) = HeroPortrait.Large(id, true);
                Assert.IsTrue(open && shut, id);
                Assert.IsTrue(part != other, id + " cannot blink");
                Assert.Greater(open.height, HeroPortrait.Height, id);
                Texture2D shade = HeroPortrait.LargeShade(id);
                Assert.AreEqual(open.width / 2, shade.width, id + ": the outline must lie on the picture");
                Assert.AreEqual(open.height, shade.height, id);
                Assert.AreEqual(1, IntroStoryStage.Load("summon_mote_" + id).Length, id);
                if (id == HeroPortrait.Zincrae) continue;
                Texture2D eyes = IntroStoryStage.Load("summon_eyes_" + id).Single(), sky = IntroStoryStage.Load("summon_sky_" + id).Single();
                Assert.AreEqual(SummonRules.EyesHigh, eyes.height, id + ": the slit opens as far as the picture is high");
                Assert.AreEqual(sky.width, eyes.width, id);
                Assert.AreEqual(270, sky.height, id + ": the sky was scaled on its way in");
            }

            Assert.IsNull(HeroPortrait.Large(null).picture);
        }

        [Test]
        public void TheOneWhoComes_LandsAtTheRightSize()
        {
            Assert.Greater(SummonRules.Landing(0f), 1.5f, "far too near at first");
            Assert.Less(Enumerable.Range(0, 43).Min(i => SummonRules.Landing(i * .01f)), 1f, "then a little too small");
            Assert.AreEqual(1f, SummonRules.Landing(.42f), 1e-4f);
            Assert.AreEqual(1f, SummonRules.Landing(9f), 1e-4f);
            Assert.Less(SummonRules.EyesOpen, SummonRules.Eyes);
            string[] some = Roster.Select(h => h.id).Where(id => id != HeroPortrait.Merchant).ToArray();
            Assert.AreEqual(some.Length, some.Select(SummonRules.Drift).Distinct().Count(), "each brings an air of their own");
        }

        [Test]
        public void StreetLamps_AreSofterThanAFire_AndBrighterByNight()
        {
            foreach (bool fire in new[] { false, true })
            {
                Assert.Greater(WorldGlow.Strength(fire, 1f), WorldGlow.Strength(fire, 0f));
                Assert.Less(WorldGlow.Strength(fire, 1f), .5f, "the light is added to the picture: many side by side must not wash it out");
                Assert.GreaterOrEqual(WorldGlow.Reach(fire, 1f), WorldGlow.Reach(fire, 0f));
            }

            Assert.Less(WorldGlow.Strength(false, 1f), WorldGlow.Strength(true, 1f));
        }

        /// <summary>The words on the plate must stay what the fight and the shops really do.</summary>
        [Test]
        public void Gifts_SayWhatTheRulesDo()
        {
            foreach (HeroRosterEntryJson hero in Roster) Assert.IsNotEmpty(MusterRules.Gift(hero.id), hero.id);
            Assert.AreEqual(95, HeroStatsAndRingsRules.ShopPrice(100, "HR000"));
            StringAssert.Contains("5% less", MusterRules.Gift("HR000"));
            Assert.AreEqual(.8f, HeroSwing.Interval("HR002", 1f), .001f);
            StringAssert.Contains("20% less", MusterRules.Gift("HR002"));
            Assert.AreEqual(115f, HeroSwing.Damage("HR003", 100f, 1f), .01f);
            StringAssert.Contains("15% more", MusterRules.Gift("HR003"));
            Assert.AreEqual(150f, HeroSwing.Damage("HR005", 100f, .24f), .01f);
            Assert.AreEqual(100f, HeroSwing.Damage("HR005", 100f, .25f), .01f);
            StringAssert.Contains("1 hit in 4 deals 50% more", MusterRules.Gift("HR005"));
        }

        [Test]
        public void Button_SaysWhatCanBeDone()
        {
            Assert.AreEqual(MusterRules.Act.Locked, MusterRules.For(false, false, 0f));
            Assert.AreEqual(MusterRules.Act.Active, MusterRules.For(true, true, 90f));
            Assert.AreEqual(MusterRules.Act.Wait, MusterRules.For(true, false, 90f));
            Assert.AreEqual(MusterRules.Act.Swap, MusterRules.For(true, false, 0f));
            StringAssert.Contains(HeroSwapCooldownBridge.FormatRemainingMmSs(90f), MusterRules.Label(MusterRules.Act.Wait, 90f));
            Assert.AreEqual(130, MusterRules.Hp(100f, 30));
            Assert.AreEqual(12, MusterRules.Attack(2));
            StringAssert.Contains("nobody left", MusterRules.CallerWords(7, 7, 3, true));
            StringAssert.Contains("10 hearts", MusterRules.CallerWords(1, 7, 0, false));
            StringAssert.Contains("1 Boss Heart.", MusterRules.CallerWords(1, 7, 1, true));
        }

        [Test]
        public void EveryHero_HasLinesOfTheirOwn_ForABossHeart()
        {
            HeroSpeechPoolCatalog.ResetForTests();
            Assert.IsTrue(HeroSpeechPoolCatalog.TryGetLines(HeartJoy.Trigger, null, out string[] all) && all.Length > 0);
            foreach (HeroRosterEntryJson hero in Roster)
            {
                Assert.IsTrue(HeroSpeechPoolCatalog.TryGetLines(HeartJoy.Trigger, hero.name, out string[] own) && own.Length >= 3, hero.name);
                Assert.IsNotEmpty(own.Except(all).ToArray(), hero.name + " has nothing of their own to say");
                foreach (string line in own) Assert.LessOrEqual(line.Length, 60, line);
            }

            Assert.AreEqual(Roster.Length, Roster.Select(h => HeartJoy.Pitch(h.id)).Distinct().Count(), "every voice its own height");
            Assert.AreEqual("i_BossHeart", HeartJoy.Picture("no such heart"));
        }
    }
}
