using System.Collections.Generic;
using System.IO;
using System.Linq;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Everyone who can be married can be shown at the altar, however the player made the hero.</summary>
    public class WeddingTests
    {
        private readonly List<Texture2D> made = new();

        [TearDown]
        public void TearDown()
        {
            foreach (Texture2D picture in made) if (picture) Object.DestroyImmediate(picture);
            made.Clear();
        }

        private Texture2D Keep(Texture2D picture, string what)
        {
            Assert.IsTrue(picture, what);
            made.Add(picture);
            return picture;
        }

        private static IEnumerable<NPCData> People()
        {
            string file = Directory.GetFiles(Application.dataPath, "NPCData.json", SearchOption.AllDirectories).First();
            return JsonUtility.FromJson<NPCDataList>(File.ReadAllText(file)).npcs;
        }

        [System.Serializable]
        private class NPCDataList { public NPCData[] npcs; }

        [TestCase("rawin", "male", "Husband")]
        [TestCase("mawinie", "female", "Wife")]
        public void WeddingPartner_MatchesTheTownPortrait(string id, string gender, string bond)
        {
            NPCData partner = People().Single(p => p.id == id);
            Assert.IsTrue(partner.dateable);
            Assert.AreEqual(gender, partner.gender);
            Assert.AreEqual(gender == "female", WeddingLook.IsLady(id));
            Assert.AreEqual(bond, WeddingRules.BondWord(partner.gender));
        }

        [Test]
        public void EveryoneWhoCanSayYes_HasWeddingClothesAnAnswerAndAWalk()
        {
            NPCData[] dateable = People().Where(p => p.dateable).ToArray();
            Assert.AreEqual(9, dateable.Length);
            foreach (NPCData person in dateable)
            {
                Assert.IsTrue(WeddingLook.Knows(person.id), person.id);
                Assert.AreEqual(person.gender == "female", WeddingLook.IsLady(person.id), person.id + " wears the clothes of the other sex");
                foreach (WeddingLook.Pose pose in System.Enum.GetValues(typeof(WeddingLook.Pose)))
                {
                    Texture2D picture = Keep(WeddingLook.Spouse(person.id, pose), person.id + pose);
                    Assert.AreEqual(new Vector2Int(WeddingLook.StandWidth, WeddingLook.StandHeight), new Vector2Int(picture.width, picture.height));
                    Assert.Greater(picture.GetPixels32().Count(p => p.a == 255), 6000, person.id + pose);
                }
                CheckKiss(frame => WeddingLook.SpouseKiss(person.id, frame), person.id);
                foreach (int frame in new[] { 0, WeddingLook.HandFrames - 1, WeddingLook.HandFrames * 2 - 1 })
                {
                    Texture2D hand = Keep(WeddingLook.TakingHand(person.id, frame), person.id + " hand");
                    Assert.AreEqual(WeddingLook.Taking.size, new Vector2Int(hand.width, hand.height));
                    Assert.Greater(hand.GetPixels32().Count(p => p.a == 255), 9000, person.id + " hand " + frame);
                    Assert.AreEqual(IntroStoryRules.StageWidth, WeddingLook.Taking.xMax, "the sleeve ends before the edge of the stage");
                }
                for (int step = 0; step < 3; step++) Assert.AreEqual(34, Keep(WeddingLook.SpouseWalk(person.id, step), person.id + step).width);
                Assert.AreNotEqual(WeddingRules.Answer("nobody"), WeddingRules.Answer(person.id), person.id + " has no words of their own");
            }
            Assert.IsFalse(WeddingLook.Knows("niko"));
            Assert.IsFalse(WeddingLook.Knows(null));
        }

        /// <summary>Owner, 2026-12-26: the necks were too long. Counted where no hair or veil hangs beside them, in rows no wider than a neck.</summary>
        [Test]
        public void Necks_AreShort()
        {
            int seen = 0;
            foreach (Texture2D picture in People().Where(p => p.dateable).Select(p => Keep(WeddingLook.Spouse(p.id, WeddingLook.Pose.Stand), p.id))
                .Concat(Enumerable.Range(0, MerchantLook.Choices * 2).Select(n => Keep(WeddingLook.Hero(new MerchantChoice(0, n / 2, 0, 0, 0, 0, n % 2 == 1), WeddingLook.Pose.Stand), "hero " + n))).ToArray())
            {
                Color32[] now = picture.GetPixels32();
                int[] wide = Enumerable.Range(0, picture.height).Select(y => Enumerable.Range(0, picture.width).Count(x => now[y * picture.width + x].a != 0)).ToArray();
                int neck = Enumerable.Range(picture.height / 5, picture.height * 2 / 5).Count(y => wide[y] is > 0 and <= 30);     // above that some hair stands up as thin as a neck
                Assert.LessOrEqual(neck, 8, picture.name);
                if (neck > 0) seen++;
            }
            Assert.GreaterOrEqual(seen, 10, "no neck was found to measure");
        }

        /// <summary>The figure is there in every frame, moves on in each, and its lips stay over their column so that the two meet.</summary>
        private void CheckKiss(System.Func<int, Texture2D> frame, string who)
        {
            Color32[] before = null;
            for (int f = 0; f < WeddingLook.KissFrames; f += f == 0 ? WeddingLook.KissTouch - 1 : 1)
            {
                Texture2D picture = Keep(frame(f), who + " kiss " + f);
                Assert.AreEqual(new Vector2Int(WeddingLook.KissWidth, WeddingLook.KissHeight), new Vector2Int(picture.width, picture.height));
                Color32[] now = picture.GetPixels32();
                Assert.Greater(now.Count(p => p.a == 255), 9000, who + " kiss " + f);
                Assert.IsFalse(now.Any(p => p.a is 253 or 254), who + ": a number was left in kiss " + f);
                if (f >= WeddingLook.KissTouch && f <= WeddingLook.KissStays)
                    Assert.IsTrue(Enumerable.Range(80, picture.height - 160).Any(y => now[y * picture.width + (WeddingLook.LipsColumn - 2)].a == 255), who + " does not reach the other's lips in " + f);
                if (before != null && f != WeddingLook.KissFrames - 1) Assert.IsFalse(now.SequenceEqual(before), who + " stands still in kiss " + f);
                before = now;
            }
            foreach (Texture2D picture in made) if (picture) Object.DestroyImmediate(picture);
            made.Clear();
        }

        [Test]
        public void Hero_IsDyedInEveryChoice_AndKeepsNoNumbers()
        {
            for (int hair = 0; hair < MerchantLook.Choices; hair++)
                foreach (bool lady in new[] { false, true })
                {
                    var plain = new MerchantChoice(0, hair, 0, 0, 0, 0, lady);
                    var other = new MerchantChoice(9, hair, 9, 9, 9, 1, lady);
                    CheckKiss(frame => WeddingLook.HeroKiss(plain, frame), $"hero {hair} {lady}");
                    foreach (bool kiss in new[] { false, true })
                    {
                        Texture2D Picture(MerchantChoice look) => kiss ? WeddingLook.HeroKiss(look, WeddingLook.KissTouch) : WeddingLook.Hero(look, WeddingLook.Pose.Stand);
                        Color32[] a = Keep(Picture(plain), $"{hair} {lady}").GetPixels32(), b = Keep(Picture(other), $"{hair} {lady}").GetPixels32();
                        Assert.IsFalse(a.Any(p => p.a == 254 || p.r == 254 && p.g < 90 && p.b == 0), "a number was left in the picture");
                        Assert.Greater(a.Where((p, i) => !p.Equals(b[i])).Count(), 3000, "the choices do not show");
                    }
                    for (int step = 0; step < 3; step++) Assert.Greater(Keep(MerchantLook.WeddingWalk(plain, step), "walk").GetPixels32().Count(p => p.a == 255), 400);
                }
            foreach (bool lady in new[] { false, true })
                for (int frame = 0; frame < WeddingLook.HandFrames; frame++)
                {
                    Texture2D light = Keep(WeddingLook.GivingHand(new MerchantChoice(0, 0, 0, 0, 0, 0, lady), frame), "hand"), dark = Keep(WeddingLook.GivingHand(new MerchantChoice(9, 0, 0, 9, 0, 0, lady), frame), "hand");
                    Assert.AreEqual(WeddingLook.Giving.size, new Vector2Int(light.width, light.height));
                    Color32[] a = light.GetPixels32(), b = dark.GetPixels32();
                    Assert.IsFalse(a.Any(p => p.a is 253 or 254), "a number was left in the hand");
                    Assert.Greater(a.Where((p, i) => !p.Equals(b[i])).Count(), 4000, "the skin does not show");
                }
            WeddingLook.Forget();
        }

        [Test]
        public void Shots_HaveTheirPicturesAndTimeForTheWords()
        {
            WeddingShot[] shots = WeddingRules.Shots("puri");
            Assert.AreEqual(4, shots.Length);
            foreach (WeddingShot shot in shots)
            {
                foreach (StoryLayer layer in shot.Page.Layers.Where(l => l.Kind != StoryLayer.Move.Actor)) Assert.IsNotEmpty(IntroStoryStage.Load(layer.Picture), layer.Picture);
                for (int i = 0; i < shot.Words.Length; i++)
                {
                    string told = WeddingRules.Tell(shot.Words[i].line, "Milky", "Puri");
                    StringAssert.DoesNotContain("{", told);
                    float end = i + 1 < shot.Words.Length ? shot.Words[i + 1].at : shot.Seconds;
                    Assert.Less(shot.Words[i].at + told.Length / IntroStoryRules.LettersPerSecond + 1.8f, end, "no time to read: " + told);
                }
            }
            Assert.IsNotEmpty(IntroStoryStage.Load("wed_flash"));
            Assert.IsNotEmpty(IntroStoryStage.Load("wed_heart_a"));
            Assert.IsNotEmpty(IntroStoryStage.Load("wed_heart_b"));
            Assert.GreaterOrEqual(WeddingRules.GuestList.Count(g => g != "npc_puri" && WorldArt.Has(g + "-0")), WeddingRules.Guests.Length);
            foreach (string npc in WeddingLook.Everyone) Assert.Less(6.2f + (npc.Length + 2 + WeddingRules.Answer(npc).Length) / IntroStoryRules.LettersPerSecond + 1.8f, shots[WeddingRules.Vows].Seconds, npc);
        }

        [Test]
        public void Walk_EndsUnderTheArch_AndTheRingEndsOnTheFinger()
        {
            WeddingShot[] shots = WeddingRules.Shots("set");
            var (at, walking) = WeddingRules.Walk(shots[WeddingRules.Square].Seconds - 1f);
            Assert.IsFalse(walking);
            Assert.AreEqual(WeddingRules.ArchX, at.x, .01f);
            Assert.AreEqual(WeddingRules.ArchY, at.y, .01f);
            float last = WeddingRules.RingAt(WeddingRules.HandsMeet).ring.x;
            Assert.AreEqual(WeddingRules.RingAtTip.x, last, .01f);
            for (float t = WeddingRules.HandsMeet; t < shots[WeddingRules.Ring].Seconds; t += .05f)
            {
                float now = WeddingRules.RingAt(t).ring.x;
                Assert.GreaterOrEqual(now, last - .01f, "the ring slips off again");
                last = now;
            }
            Assert.AreEqual(WeddingRules.RingAtHome.x, last, .01f);
            Assert.Less(WeddingRules.RingAt(shots[WeddingRules.Ring].Seconds).giving.x + WeddingLook.Giving.xMax, 0f, "the giving hand never leaves");
        }

        [Test]
        public void Hands_MoveWithoutAJolt()
        {
            const float Tick = 1f / 60f;
            float end = WeddingRules.Shots("set")[WeddingRules.Ring].Seconds;
            var was = WeddingRules.RingAt(0f);
            var seen = WeddingRules.HandFrames(0f);
            Vector2 giving = Vector2.zero, taking = Vector2.zero;
            Assert.AreEqual((0, 0), seen);
            for (float t = Tick; t < end; t += Tick)
            {
                var now = WeddingRules.RingAt(t);
                Vector2 give = now.giving - was.giving, take = now.taking - was.taking;
                Assert.Less((give - giving).magnitude, .6f, "the giving hand jerks at " + t);
                Assert.Less((take - taking).magnitude, .6f, "the taking hand jerks at " + t);
                if (t < WeddingRules.HandOpens) Assert.Less((now.ring - WeddingRules.RingAtTip - now.giving).magnitude, .01f, "the ring slips out of the hand at " + t);
                var frame = WeddingRules.HandFrames(t);
                Assert.That(frame.giving - seen.giving, Is.InRange(0, 1), "the giving fingers jump at " + t);
                Assert.That(frame.taking - seen.taking, Is.InRange(0, 1), "the taking fingers jump at " + t);
                (was, seen, giving, taking) = (now, frame, give, take);
            }
            Assert.AreEqual((WeddingLook.HandFrames - 1, WeddingLook.HandFrames * 2 - 1), seen, "a movement is cut off");
        }

        [Test]
        public void Kiss_FlowsFromTheFirstLookToTheRest()
        {
            const float Tick = 1f / 60f;
            float end = WeddingRules.Shots("set")[WeddingRules.Kiss].Seconds, speed = 0f;
            var was = WeddingRules.KissAt(0f);
            var seen = new HashSet<int> { was.frame };
            Assert.AreEqual(0, was.frame);
            Assert.Greater(was.gap, 40f, "they start in each other's arms");
            for (float t = Tick; t < end; t += Tick)
            {
                var now = WeddingRules.KissAt(t);
                Assert.LessOrEqual(Mathf.Abs(now.frame - was.frame), 1, "a picture is skipped at " + t);
                Assert.Less(Mathf.Abs(now.gap - was.gap - speed), .12f, "they jerk at " + t);
                speed = now.gap - was.gap;
                if (Mathf.Abs(t - WeddingRules.LipsMeet) < Tick) Assert.AreEqual(WeddingLook.KissTouch, now.frame, 1, "the lips meet at another moment than the hearts");
                if (t > WeddingRules.LipsMeet && t < WeddingRules.PartFrom) Assert.Less(now.gap, 0f, "they part in the middle of the kiss at " + t);
                seen.Add(now.frame);
                was = now;
            }
            Assert.AreEqual(WeddingLook.KissParted + 1, seen.Count, "a picture is never shown");
            Assert.AreEqual(WeddingLook.KissParted, was.frame);
        }

        [Test]
        public void StoryAndWeddingPictures_StayCrisp()
        {
            foreach (string folder in new[] { "Story", "Wedding" })
                foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/PixelArt/" + folder }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                    Assert.AreEqual(FilterMode.Point, importer.filterMode, path);
                    Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression, path);
                    Assert.AreEqual(TextureImporterNPOTScale.None, importer.npotScale, path);
                    if (folder == "Wedding") Assert.IsTrue(importer.isReadable, path);
                }
        }

        [TestCase("male", "Husband")]
        [TestCase("Female", "Wife")]
        [TestCase("", "Married")]
        public void Bond_IsNamed(string gender, string word) => Assert.AreEqual(word, WeddingRules.BondWord(gender));
    }
}
