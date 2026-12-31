using System.Linq;
using FantasyMerchant.Environment;
using FantasyMerchant.Pawprint;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The isle of the fish and the sky over the harbor: every part is painted, one gets to every ride, and season and air can be seen.</summary>
    public sealed class PawFairTests
    {
        [Test]
        public void EveryPartThatTurns_IsPainted()
        {
            var parts = new[] { "pw_backlegs", "pw_legs", "pw_floor", "pw_pillar", "pw_stage", "pw_note0", "pw_note1", "pw_note2" }.Concat(Enumerable.Range(0, PawFair.Steps).Select(i => "pw_rim-" + i)).Concat(Enumerable.Range(0, PawFair.Cups).Select(i => "pw_cup" + i))
                .Concat(Enumerable.Range(0, PawFair.Mounts).Select(i => "pw_mount" + i)).Concat(Enumerable.Range(0, 4).Select(i => "pw_roof-" + i)).Concat(Enumerable.Range(0, 3).Select(i => "pt_rail" + i));
            foreach (string part in parts) Assert.NotNull(PawArt.Get(part), part);
            for (int i = 0; i < 3; i++) Assert.AreEqual(4, PawArt.Frames("pw_petal" + i).Length);
            Assert.AreEqual(2, PawArt.Frames("pw_ash").Length);
            Assert.AreEqual(8, PawArt.Frames("pp_fountain").Length, "the milk runs in eight pictures");
            Assert.IsNotEmpty(PawArt.Lamps("pw_legs"));
            Assert.IsNotEmpty(PawArt.Lamps("pw_roof-0"));
        }

        [Test]
        public void TheWheelAndTheCarousel_StandInTheWay_AndHaveRoomInFront()
        {
            foreach (var (art, at) in new[] { ("pw_legs", PawMap.Wheel), ("pw_floor", PawMap.Carousel) })
            {
                Assert.IsNotEmpty(PawGround.Of(art), art);
                Assert.IsFalse(PawGround.Open(at + Vector2.up * .3f, .1f), art + " cannot be walked through");
            }
            foreach (var at in new[] { PawMap.Wheel + new Vector2(.2f, -.9f), PawMap.Carousel + new Vector2(0f, -2.1f), PawMap.Plaza + new Vector2(0f, .3f), PawMap.Stage + new Vector2(0f, -.6f) }) Assert.IsTrue(PawGround.Open(at, .25f), at.ToString());
            for (int i = 0; i < 24; i++) Assert.IsTrue(PawGround.Open(PawMap.Plaza + new Vector2(Mathf.Cos(i * .262f) * 2.9f, Mathf.Sin(i * .262f) * 1.55f), .1f), "the ring of the dance, " + i);
        }

        [Test]
        public void EveryEveningOfTheWeekHasItsOwnShow_AndThenItBeginsAgain()
        {
            Assert.AreEqual(7, PawShow.Evenings);
            foreach (int first in new[] { 0, 1, 10, 363 })
            {
                var week = Enumerable.Range(first, 7).Select(day => PawShow.ActOf(day, PawAir.Plain)).ToList();
                CollectionAssert.AllItemsAreUnique(week, "from day " + first);
                CollectionAssert.DoesNotContain(week, PawAct.None);
                for (int i = 0; i < 7; i++) Assert.AreEqual(week[i], PawShow.ActOf(first + i + 7, PawAir.Plain), "a week later");
            }
            // In soot nobody has to stay without a show either: the shadows play, and the board says why.
            for (int day = 0; day < 9; day++)
            {
                Assert.AreEqual(PawAct.Shadows, PawShow.ActOf(day, PawAir.Soot));
                Assert.AreEqual("act_0", PawShow.Board(day, PawAir.Soot));
                Assert.AreEqual("act_" + (int)PawShow.ActOf(day, PawAir.Grey), PawShow.Board(day, PawAir.Grey));
            }
            for (int act = 0; act < 8; act++) Assert.IsNotEmpty(PawWords.Told("act_" + act), "act " + act);
            Assert.IsNotEmpty(PawWords.Told("act_week"));
            Assert.IsNotEmpty(PawWords.Told("show_begins"));
            Assert.IsFalse(PawShow.Plays(17.9f));
            Assert.IsTrue(PawShow.Plays(18f) && PawShow.Plays(21.9f));
            Assert.IsFalse(PawShow.Plays(22f));
            Assert.AreEqual(0f, PawFair.Pace(PawAir.Soot));
            Assert.Less(PawFair.Pace(PawAir.Grey), PawFair.Pace(PawAir.Silver));
        }

        [Test]
        public void WhatTheShowsNeed_IsPainted()
        {
            foreach (string part in new[] { "hoop0", "hoop1", "toss0", "toss1", "toss2", "toss3", "jar0", "jar1", "sheet", "moon", "boat", "fish", "waves" }) Assert.NotNull(PawArt.Get("pw_show_" + part), part);
            for (int i = 0; i < 2; i++) Assert.AreEqual(6, PawArt.Frames("pw_show_ball" + i).Length);
            Assert.AreEqual(5, PawArt.Frames("pw_show_puff").Length);
            foreach (string who in new[] { "s1", "s2", "s4", "s16" }) Assert.NotNull(PawArt.Get("pc_" + who + "_jump"), who + " in the air");
            foreach (string who in new[] { "s1", "s4", "s15", "s16" }) Assert.NotNull(PawArt.Get("pc_" + who + "_peek"), who + " in the jar");
        }

        [Test]
        public void TheSkyOfTheHarbor_FollowsTheSeason()
        {
            for (int day = 0; day < 6; day++)
            {
                var summer = PawSky.Of(SeasonType.Summer, day, PawAir.Plain);
                var rainy = PawSky.Of(SeasonType.Rainy, day, PawAir.Plain);
                var winter = PawSky.Of(SeasonType.Winter, day, PawAir.Plain);
                Assert.Greater(summer.wind, 0f, "there is always a little air in the trees");
                Assert.AreEqual(0f, summer.snow + summer.rain + summer.winter);
                Assert.Greater(rainy.wet, 0f);
                Assert.AreEqual(0f, rainy.snow);
                Assert.AreEqual(1f, winter.winter);
                Assert.Greater(winter.snow, 0f);
                Assert.GreaterOrEqual(winter.white, WorldWeather.WinterCover);
            }
            Assert.AreEqual(1, PawSky.Carried(SeasonType.Summer, PawAir.Plain), "petals");
            Assert.AreEqual(0, PawSky.Carried(SeasonType.Winter, PawAir.Plain));
        }

        [Test]
        public void ABadAir_CanBeSeen()
        {
            foreach (SeasonType season in new[] { SeasonType.Summer, SeasonType.Rainy, SeasonType.Winter })
            {
                var clean = PawSky.Of(season, 1, PawAir.Silver);
                var grey = PawSky.Of(season, 1, PawAir.Grey);
                var soot = PawSky.Of(season, 1, PawAir.Soot);
                Assert.Greater(clean.tint.grayscale, grey.tint.grayscale);
                Assert.Greater(grey.tint.grayscale, soot.tint.grayscale);
                Assert.Greater(soot.fog, grey.fog);
                Assert.Greater(soot.dark, clean.dark);
                Assert.AreEqual(2, PawSky.Carried(season, PawAir.Soot), "ashes");
            }
            Assert.Greater(PawSky.Leaves(PawAir.Plain).grayscale, PawSky.Leaves(PawAir.Grey).grayscale);
            Assert.Greater(PawSky.Leaves(PawAir.Grey).grayscale, PawSky.Leaves(PawAir.Soot).grayscale);
            Assert.Greater(PawSky.Water(PawAir.Grey).grayscale, PawSky.Water(PawAir.Soot).grayscale);
        }

        [Test]
        public void TreesAndFlowers_MoveInTheWind_AndHousesDoNot()
        {
            foreach (var one in PawMap.Laid)
            {
                bool plant = one.Art.StartsWith("pt_tree") || one.Art.StartsWith("pt_willow") || one.Art.StartsWith("pt_birch") || one.Art.StartsWith("pt_pine") || one.Art.StartsWith("pt_bush") || one.Art.StartsWith("pp_hydra") || one.Art.StartsWith("pt_flatbloom");
                if (plant) Assert.IsTrue(PawArt.Weathered(one.Art) is { } known && WorldWeather.Sways(known), one.Art);
            }
            foreach (var one in PawMap.Houses)
            {
                Assert.IsTrue(PawArt.Weathered(one.Art) is { } known && WorldWeather.Catches(known) && !WorldWeather.Sways(known), one.Art);
            }
            foreach (string id in new[] { "pc_oar", "pt_teapot", "pp_boat", "pp_moonwater0", "pt_float", "Paw", "pp_heart" }) Assert.IsNull(PawArt.Weathered(id), id);
        }
    }
}
