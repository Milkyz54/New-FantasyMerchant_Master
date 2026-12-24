#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class StudioLogoTests
    {
        private const string Folder = "Assets/Resources/Studio/";

        [Test]
        public void OnlyTheFirstSceneOfARealStart_ShowsTheLogo()
        {
            Assert.IsTrue(StudioLogoRules.ShownAtLaunch("Main", false));
            Assert.IsFalse(StudioLogoRules.ShownAtLaunch("Main", true), "Coming back to the farm is not a start of the game.");
            Assert.IsFalse(StudioLogoRules.ShownAtLaunch("CityIndoor", false));
            Assert.IsTrue(EditorBuildSettings.scenes.First(s => s.enabled).path.EndsWith("/" + StudioLogoRules.LaunchScene + ".unity"));
        }

        [Test]
        public void ThePictureScript_TellsTheSameTimes()
        {
            string script = File.ReadAllText("Doc/Dev/StudioLogo/logo.py");
            Match line = Regex.Match(script, @"^STAR, CIRCLE, MOONRISE, POUR, LIGHTS, STREAM, WRITE, PACE, GAMES, MOTTO, WORLD, LAST = (.+)$", RegexOptions.Multiline);
            Assert.IsTrue(line.Success);
            float[] there = line.Groups[1].Value.Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            float[] here =
            {
                StudioLogoRules.Star, StudioLogoRules.Circle, StudioLogoRules.Moonrise, StudioLogoRules.Pour, StudioLogoRules.Lights, StudioLogoRules.Stream,
                StudioLogoRules.Write, StudioLogoRules.Pace, StudioLogoRules.Games, StudioLogoRules.Motto, StudioLogoRules.World, StudioLogoRules.Last,
            };
            for (int i = 0; i < here.Length; i++) Assert.AreEqual(here[i], there[i], .0001f, "time " + i);
        }

        [Test]
        public void EveryPointHasArrived_WhileTheLogoStands()
        {
            Texture2D born = Read("Born.png", true);
            Texture2D logo = Read("Logo.png", false);
            Assert.AreEqual((int)StudioLogoRules.Width, born.width);
            Assert.AreEqual((int)StudioLogoRules.Height, logo.height);
            Color32[] when = born.GetPixels32();
            Color32[] what = logo.GetPixels32();
            float last = 0f;
            int seen = 0, never = 0;
            for (int i = 0; i < when.Length; i++)
            {
                if (what[i].a < 128) continue;
                seen++;
                float t = (when[i].r * 256 + when[i].g) / 2000f;
                last = Mathf.Max(last, t);
                if (t < StudioLogoRules.Star - .001f) never++;
            }
            Assert.Greater(seen, 200000, "The logo is there.");
            Assert.Less(never, 400, "Hardly a point of the picture is without a time of its own.");
            Assert.Less(last, StudioLogoRules.Settled, "All of it stands before the eye moves on.");
            Assert.Greater(StudioLogoRules.Leaves - StudioLogoRules.Settled, 1.5f, "There is time to look at it.");
            Object.DestroyImmediate(born);
            Object.DestroyImmediate(logo);
        }

        [Test]
        public void Pictures_KeepTheirNumbers_WhenTheyAreImported()
        {
            foreach (string name in new[] { "Logo", "Born", "Slope", "Halo", "Fairies" })
            {
                var importer = AssetImporter.GetAtPath(Folder + name + ".png") as TextureImporter;
                Assert.IsNotNull(importer, name);
                Assert.AreEqual(TextureImporterNPOTScale.None, importer.npotScale, name);
                Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression, name);
                Assert.AreEqual(name == "Logo" || name == "Fairies", importer.sRGBTexture, name);
                Assert.IsNotNull(Resources.Load<Texture2D>("Studio/" + name), name);
            }
            Assert.IsTrue(((TextureImporter)AssetImporter.GetAtPath(Folder + "Born.png")).isReadable);
            foreach (string name in new[] { "StudioNight", "StudioLogo", "StudioSpark" })
            {
                Shader shader = Resources.Load<Shader>("Studio/" + name);
                Assert.IsNotNull(shader, name);
                Assert.IsFalse(ShaderUtil.ShaderHasError(shader), name);
            }
        }

        [Test]
        public void Fairies_WriteTheName_AndComeToTheirPlaces()
        {
            foreach (int side in new[] { -1, 1 })
            {
                Vector2 home = side < 0 ? StudioLogoRules.LeftHome : StudioLogoRules.RightHome, before = StudioLogoRules.Fairy(StudioLogoRules.Born, side);
                Assert.Less(Vector2.Distance(before, StudioLogoRules.LowGem), 2f);
                for (float t = StudioLogoRules.Born; t < StudioLogoRules.Leaves; t += .01f)
                {
                    Vector2 at = StudioLogoRules.Fairy(t, side);
                    Assert.Less(Vector2.Distance(at, before), 12f, "She flies and does not jump, at " + t);
                    before = at;
                }
                Assert.Less(Vector2.Distance(before, home), 6f);
                Assert.Greater(Mathf.Abs(StudioLogoRules.Fairy(StudioLogoRules.Write + 1.6f, side).x - 490f), 385f, "The whole name lies between the two.");
            }
            Assert.AreEqual(1f, StudioLogoRules.Facing(StudioLogoRules.Settled), .001f);
            Assert.AreEqual(1f, StudioLogoRules.FairySize(StudioLogoRules.Settled), .001f);
        }

        [Test]
        public void Eye_ShowsTheWholeLogo_ThenGoesThroughTheGate()
        {
            for (float t = StudioLogoRules.Games; t < StudioLogoRules.Leaves; t += .1f)
            {
                Vector3 eye = StudioLogoRules.Eye(t);
                float half = 540f / (StudioLogoRules.Unit * eye.z);
                Assert.Less(eye.y - half, 28f, "Nothing of the star is cut off at " + t);
                Assert.Greater(eye.y + half, 885f, "Nothing of the last ornament is cut off at " + t);
            }
            Vector3 from = StudioLogoRules.Eye(StudioLogoRules.Leaves), start = StudioLogoRules.Through(from, 0f), end = StudioLogoRules.Through(from, 1f);
            Assert.Less(Vector3.Distance(from, start), .01f);
            Assert.Less(Vector2.Distance(end, StudioLogoRules.Gate), .01f);
            Assert.Greater(end.z, 12f);
            Assert.AreEqual(0f, StudioLogoRules.Flood(0f));
            Assert.AreEqual(1f, StudioLogoRules.Flood(1f));
        }

        [Test]
        public void SlowFrame_DoesNotEatTheStory()
        {
            Assert.AreEqual(StudioLogoRules.LongestStep, StudioLogoRules.Step(3f));
            Assert.AreEqual(0f, StudioLogoRules.Step(-1f));
        }

        [Test]
        public void UnitysOwnSplash_DoesNotStandBeforeTheStudio()
        {
            Assert.IsFalse(PlayerSettings.SplashScreen.show);
        }

        private static Texture2D Read(string name, bool linear)
        {
            var it = new Texture2D(2, 2, TextureFormat.RGBA32, false, linear);
            it.LoadImage(File.ReadAllBytes(Folder + name));
            return it;
        }
    }
}
#endif
