#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Every place has a tune and an air of its own, and every sound that is spoken of exists (owner, 2026-12-26).</summary>
    public sealed class SoundRulesTests
    {
        private const string Folder = "Assets/Resources/Sound";

        private static SoundScene At(string scene, float hour = 12f, int floor = 0, bool house = false) => new() { Name = scene, Hour = hour, Floor = floor, InHouse = house };

        // ---- the files -----------------------------------------------------------------------------------------------------------------------
        [Test]
        public void EveryRowHasItsFile_AndEveryFileItsRow()
        {
            Assert.Greater(SoundTable.All.Count, 160, "the table was not read");
            foreach (SoundRow row in SoundTable.All.Values)
            {
                AudioClip clip = Resources.Load<AudioClip>(row.Path);
                Assert.IsTrue(clip, $"{row.Path} is missing");
                Assert.Greater(row.Loud, 0f, $"{row.Id} is silent");
                bool rings = row.Kind != SoundKind.Noise;
                Assert.GreaterOrEqual(clip.length, row.Seconds - .001f, $"{row.Id} is shorter than the table says");
                Assert.Less(clip.length, row.Seconds + (rings ? 3.3f : .01f), $"{row.Id} is longer than the table says");
                if (row.Kind is SoundKind.Tune or SoundKind.Air) Assert.Greater(clip.length, row.Seconds + 1.5f, $"{row.Id} has nothing left to ring out with");
            }

            var files = Directory.GetFiles(Folder, "*.*", SearchOption.AllDirectories).Where(f => !f.EndsWith(".meta")).Select(f => (Kind: Path.GetFileName(Path.GetDirectoryName(f)), Id: Path.GetFileNameWithoutExtension(f))).ToList();
            foreach (var (kind, id) in files) Assert.AreEqual(kind, SoundTable.Find(id) is { } row ? row.Kind + "s" : null, $"{id} is in no row, or in the wrong folder");
            Assert.AreEqual(SoundTable.All.Count, files.Count);
        }

        [Test]
        public void MusicStaysSmall_AndBlowsAreReadyAtOnce()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { Folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var how = (AudioImporter)AssetImporter.GetAtPath(path);
                AudioImporterSampleSettings set = how.defaultSampleSettings;
                bool noise = path.Contains("/Noises/");
                Assert.IsTrue(how.loadInBackground, $"{path} would hold the game up while it is read");
                Assert.AreEqual(noise ? AudioClipLoadType.DecompressOnLoad : AudioClipLoadType.CompressedInMemory, set.loadType, path);
                Assert.AreEqual(noise, set.preloadAudioData, path);
            }
        }

        [Test]
        public void ABrokenRowCostsThatOneSound()
        {
            Dictionary<string, SoundRow> rows = SoundTable.Parse("Id,Kind,Loud,Seconds,What\r\nhum,tune,0.5,12.5,A tune\r\n,tune,1,1,no name\r\nodd,melody,1,1,no such kind\r\nshort,noise,1,0,no length\r\nword,noise,loud,1,no number\r\nblow,noise,3,0.4,too loud\r\n");
            CollectionAssert.AreEquivalent(new[] { "hum", "blow" }, rows.Keys);
            Assert.AreEqual("Sound/Tunes/hum", rows["hum"].Path);
            Assert.AreEqual(12.5f, rows["hum"].Seconds);
            Assert.AreEqual(1f, rows["blow"].Loud, "never louder than it was made");
            Assert.IsEmpty(SoundTable.Parse(null));
        }

        // ---- the tunes -----------------------------------------------------------------------------------------------------------------------
        [Test]
        public void EverySceneOfTheGameHasATune()
        {
            var scenes = EditorBuildSettings.scenes.Select(s => Path.GetFileNameWithoutExtension(s.path)).ToList();
            Assert.Greater(scenes.Count, 15);
            foreach (string scene in scenes)
                foreach (float hour in new[] { 3f, 6f, 12f, 21f })
                {
                    string tune = SoundRules.Tune(At(scene, hour, 1));
                    Assert.IsNotNull(tune, $"{scene} at {hour} is silent");
                    Assert.AreEqual(SoundKind.Tune, SoundTable.Find(tune)?.Kind, $"{scene} wants {tune}");
                }
        }

        [TestCase("Main", 9f, false, "home_day")]
        [TestCase("Main", 18.9f, false, "home_day")]
        [TestCase("Main", 19f, false, "home_night")]
        [TestCase("Main", 2f, false, "home_night")]
        [TestCase("Main", 6f, false, "home_day")]
        [TestCase("Main", 9f, true, "house")]
        [TestCase("Main", 22f, true, "home_night")]
        [TestCase("CityIndoor", 9f, false, "market_day")]
        [TestCase("CityIndoor", 20f, false, "market_night")]
        [TestCase("ForestZone", 9f, false, "forest")]
        [TestCase("LakeZone", 9f, false, "lake")]
        [TestCase("Barn", 9f, false, "barn")]
        [TestCase("ShopInterior_Seed", 9f, false, "shop")]
        [TestCase("ShopInterior_Cake", 9f, false, "kitchen")]
        [TestCase("ShopInterior_Construction", 9f, false, "workshop")]
        [TestCase("ShopInterior_Fortune", 9f, false, "fortune")]
        [TestCase("ShopInterior_Wedding", 9f, false, "boutique")]
        [TestCase("ShopInterior_ApeLoan", 9f, false, "ape")]
        [TestCase("SomeTestScene", 9f, false, null)]
        public void APlaceIsKnownByItsTune(string scene, float hour, bool house, string tune) => Assert.AreEqual(tune, SoundRules.Tune(At(scene, hour, 0, house)));

        [Test]
        public void TheDungeonDarkensOnTheWayDown()
        {
            string[] floors = Enumerable.Range(1, 10).Select(f => SoundRules.Tune(At("Dungeon", 12f, f))).ToArray();
            CollectionAssert.AreEqual(new[] { "dungeon_1", "dungeon_1", "dungeon_1", "dungeon_2", "dungeon_3", "dungeon_3", "dungeon_2", "dungeon_2", "dungeon_2", "dungeon_4" }, floors);
        }

        [Test]
        public void WhatIsPlayedOverTheGameComesFirst()
        {
            SoundScene now = At("CityIndoor");
            now.RaidBoss = true;
            Assert.AreEqual("raid", SoundRules.Tune(now), "somebody is at the walls");
            now.BossMet = true;
            Assert.AreEqual("boss", SoundRules.Tune(now), "the hero stands before it");
            now.BossShown = true;
            Assert.IsNull(SoundRules.Tune(now), "the opening has a piece of its own");
            SoundScene wedding = At("Main", 22f), title = At("Main"), story = At("Main"), logo = At("Main"), summon = At("Main");
            (wedding.Wedding, title.Title, story.Story, logo.Logo, logo.Title, summon.Summon) = (true, true, true, true, true, true);
            Assert.AreEqual("wedding", SoundRules.Tune(wedding));
            Assert.AreEqual("title", SoundRules.Tune(title));
            Assert.AreEqual("story", SoundRules.Tune(story));
            Assert.IsNull(SoundRules.Tune(logo), "the studio's name has a piece of its own");
            Assert.IsNull(SoundRules.Tune(summon));
            foreach (SoundScene told in new[] { wedding, title, story, logo, summon })
            {
                foreach (string air in SoundRules.Airs) Assert.Zero(SoundRules.Air(air, told, new SoundAround { Rain = 1f, Wind = 1f, Falls = 1f }), air);
                Assert.IsEmpty(SoundRules.Calls(told, default));
            }
        }

        [Test]
        public void ABossesTuneFollowsItsOpeningAtOnce_AndDuskIsSlow()
        {
            Assert.Less(SoundTurn.Between(null, "boss").Wait + SoundTurn.Between(null, "boss").In, .1f);
            Assert.Greater(SoundTurn.Between("home_day", "home_night").Out, SoundTurn.Between("home_day", "forest").Out * 3f);
            Assert.IsTrue(SoundTurn.GoesOn("market_day"));
            Assert.IsFalse(SoundTurn.GoesOn("boss"));
        }

        // ---- the air ---------------------------------------------------------------------------------------------------------------------------
        [Test]
        public void TheForestHasWindLeavesFallsAndBirds()
        {
            SoundScene forest = At("ForestZone");
            var beside = new SoundAround { Falls = 1f, Brook = 1f, Fire = 1f };
            foreach (string air in new[] { "wind", "leaves", "falls", "brook", "fire" }) Assert.Greater(SoundRules.Air(air, forest, beside), .5f, air);
            Assert.Zero(SoundRules.Air("fire", forest, new SoundAround()), "nothing burns here");
            Assert.Less(SoundRules.Air("fire", forest, new SoundAround { Fire = 1f, Rain = 1f }), .5f, "the rain puts it down");
            Assert.Zero(SoundRules.Air("falls", forest, default), "the falls are heard only near them");
            Assert.Zero(SoundRules.Air("waves", forest, beside));
            Assert.IsTrue(SoundRules.Calls(forest, default).SelectMany(c => c.Ids).Any(id => id.StartsWith("bird")));
            Assert.IsTrue(SoundRules.Calls(At("ForestZone", 23f), default).SelectMany(c => c.Ids).Contains("owl"));
            Assert.IsEmpty(SoundRules.Calls(forest, new SoundAround { Rain = 1f }), "birds keep still in the rain");
        }

        [Test]
        public void TheLakeHasWindWavesGullsAndSeals()
        {
            SoundScene lake = At("LakeZone");
            Assert.Greater(SoundRules.Air("wind", lake, default), .5f);
            Assert.Greater(SoundRules.Air("waves", lake, new SoundAround { Shore = 1f }), .9f);
            Assert.That(SoundRules.Air("waves", lake, default), Is.InRange(.2f, .5f), "far up the hill the sea is only just there");
            string[] voices = SoundRules.Calls(lake, default).SelectMany(c => c.Ids).ToArray();
            CollectionAssert.Contains(voices, "gull");
            CollectionAssert.Contains(voices, "seal");
        }

        [Test]
        public void RainIsHeardIndoorsToo_OnlyLess()
        {
            var wet = new SoundAround { Rain = .62f };
            Assert.Greater(SoundRules.Air("rain", At("Main"), wet), .8f);
            Assert.That(SoundRules.Air("rain", At("Main", 12f, 0, true), wet), Is.InRange(.1f, .4f));
            Assert.That(SoundRules.Air("rain", At("ShopInterior_Seed"), wet), Is.InRange(.1f, .4f));
            Assert.Zero(SoundRules.Air("rain", At("Dungeon", 12f, 1), wet), "no rain falls under the ground");
            var storm = new SoundAround { Rain = 1f, Storm = 1f, Wind = .7f };
            Assert.Zero(SoundRules.Air("rain", At("Main"), storm));
            Assert.Greater(SoundRules.Air("rain_hard", At("Main"), storm), .9f);
            Assert.Greater(SoundRules.Air("storm", At("Main"), storm), .9f);
        }

        [Test]
        public void CricketsSingOnWarmDryNights()
        {
            Assert.Zero(SoundRules.Air("crickets", At("Main", 12f), default));
            Assert.Greater(SoundRules.Air("crickets", At("Main", 22f), default), .9f);
            Assert.Zero(SoundRules.Air("crickets", At("Main", 22f), new SoundAround { Rain = 1f }));
            Assert.Zero(SoundRules.Air("crickets", At("Main", 22f), new SoundAround { Winter = 1f }));
        }

        [Test]
        public void NothingIsEverLouderThanItWasMade([Values("Main", "CityIndoor", "ForestZone", "LakeZone", "Dungeon", "Barn", "ShopInterior_Pet")] string scene, [Values(1, 6, 8, 10)] int floor, [Values(0f, 1f)] float all, [Values(3f, 12f)] float hour)
        {
            var near = new SoundAround { Rain = all, Snow = all, Storm = all, Wind = all, Winter = all, Falls = all, Brook = all, Shore = all, Fire = all };
            foreach (string air in SoundRules.Airs) Assert.That(SoundRules.Air(air, At(scene, hour, floor), near), Is.InRange(0f, 1f), $"{air} in {scene}");
        }

        [Test]
        public void EveryAnimalAndEveryFire_IsFoundByAPictureThatExists()
        {
            const BindingFlags Own = BindingFlags.NonPublic | BindingFlags.Static;
            System.Type creatures = typeof(SoundRules).Assembly.GetType("FantasyMerchant.Sounds.SoundCreatures");
            var pictures = new List<string>((string[])creatures.GetField("Burning", Own).GetValue(null));
            foreach (object known in (System.Array)creatures.GetField("Known", Own).GetValue(null)) pictures.Add((string)known.GetType().GetField("Item1").GetValue(known));
            Assert.Greater(pictures.Count, 15);
            foreach (string picture in pictures) Assert.IsTrue(WorldArt.Frames(picture).Any(frame => frame), picture);
        }

        [Test]
        public void EveryAirAndEveryCallExists()
        {
            foreach (string air in SoundRules.Airs) Assert.AreEqual(SoundKind.Air, SoundTable.Find(air)?.Kind, air);
            foreach (string scene in new[] { "Main", "CityIndoor", "ForestZone", "LakeZone", "Dungeon", "OpenSea", "Pearlmere", Pawprint.PawHarbor.Scene })
                foreach (float hour in new[] { 12f, 23f })
                    foreach (SoundCall call in SoundRules.Calls(At(scene, hour, 1), default))
                    {
                        Assert.Greater(call.Every, 2f, "a call must not become a noise");
                        foreach (string id in call.Ids) Assert.AreEqual(SoundKind.Noise, SoundTable.Find(id)?.Kind, id);
                    }
        }

        [Test]
        public void FarThingsAreSofter()
        {
            Assert.AreEqual(1f, SoundRules.Reach(1f, 2f, 10f));
            Assert.AreEqual(0f, SoundRules.Reach(10f, 2f, 10f));
            Assert.Less(SoundRules.Reach(7f, 2f, 10f), SoundRules.Reach(4f, 2f, 10f));
        }

        [Test]
        public void EveryBossHasARoar()
        {
            foreach (DungeonFloorBoss boss in DungeonFloorBosses.All) Assert.IsNotNull(SoundTable.Find("roar_" + boss.Id), $"{boss.Name} ({boss.Id}) has no voice");
            for (int i = 1; i <= 5; i++) Assert.IsNotNull(SoundTable.Find("roar_BS00" + i));
        }
    }
}
#endif
