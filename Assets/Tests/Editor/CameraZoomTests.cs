using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The view comes closer and goes further away in steps, with the usual distance in between (owner 2026-12-24).</summary>
    public class CameraZoomTests
    {
        private bool had;
        private int before;

        [SetUp]
        public void Keep()
        {
            had = PlayerPrefs.HasKey(CameraZoom.StoreKey);
            before = PlayerPrefs.GetInt(CameraZoom.StoreKey, 0);
            PlayerPrefs.DeleteKey(CameraZoom.StoreKey);
            CameraZoom.ForgetForTests();
        }

        [TearDown]
        public void PutBack()
        {
            if (had) PlayerPrefs.SetInt(CameraZoom.StoreKey, before);
            else PlayerPrefs.DeleteKey(CameraZoom.StoreKey);
            CameraZoom.ForgetForTests();
        }

        [Test]
        public void ViewStaysOverTheLand_AndLooksAtItsMiddle_WhenItIsWiderThanTheLand()
        {
            var land = new Rect(-50f, -30f, 100f, 60f);
            var half = new Vector2(32f, 18f);
            Assert.AreEqual(new Vector2(3f, -4f), CameraFollow2D.Within(new Vector2(3f, -4f), half, land), "in the middle nothing changes");
            Assert.AreEqual(new Vector2(-18f, 12f), CameraFollow2D.Within(new Vector2(-49f, 29f), half, land), "at a corner it stops at both edges");
            Assert.AreEqual(new Vector2(0f, 0f), CameraFollow2D.Within(new Vector2(40f, -20f), new Vector2(60f, 34f), land), "too wide: the middle of the land");
        }

        [Test]
        public void TheUsualDistance_IsInTheMiddle_WithNearerAndFurtherSteps()
        {
            Assert.AreEqual(1f, CameraZoom.Factor, "a new player sees the usual view");
            Assert.AreEqual(1f, CameraZoom.Steps[CameraZoom.Usual]);
            Assert.Greater(CameraZoom.Usual, 1);
            Assert.Less(CameraZoom.Usual, CameraZoom.Steps.Length - 1);
            Assert.That(CameraZoom.Steps, Is.Ordered);
            Assert.LessOrEqual(CameraZoom.Steps[^1], CameraFollow2D.MostWide, "never further than the land was laid out for");
        }

        [Test]
        public void Steps_StopAtBothEnds_AndAreRemembered()
        {
            for (int i = 0; i < 20; i++) CameraZoom.Step--;
            Assert.AreEqual(CameraZoom.Steps[0], CameraZoom.Factor);
            CameraZoom.ForgetForTests();
            Assert.AreEqual(0, CameraZoom.Step, "the choice is still there after a restart");
            for (int i = 0; i < 20; i++) CameraZoom.Step++;
            Assert.AreEqual(CameraZoom.Steps[^1], CameraZoom.Factor);
            PlayerPrefs.SetInt(CameraZoom.StoreKey, 99);
            CameraZoom.ForgetForTests();
            Assert.AreEqual(CameraZoom.Steps.Length - 1, CameraZoom.Step);
        }

        [Test]
        public void TheWheel_GoesNearerUpwards_AndASlowTrackpadAddsUp()
        {
            float soFar = 0f;
            Assert.AreEqual(-1, CameraZoom.Turn(1f, ref soFar));
            Assert.AreEqual(1, CameraZoom.Turn(-3f, ref soFar));
            Assert.AreEqual(0, CameraZoom.Turn(.4f, ref soFar));
            Assert.AreEqual(0, CameraZoom.Turn(.4f, ref soFar));
            Assert.AreEqual(-1, CameraZoom.Turn(.4f, ref soFar));
            Assert.AreEqual(0, CameraZoom.Turn(.9f, ref soFar));
            Assert.AreEqual(0, CameraZoom.Turn(-.9f, ref soFar), "turning back starts anew");
        }

        [Test]
        public void TheCamera_KeepsTheSceneSize_WhateverThePlayerChose()
        {
            var hero = new GameObject("Hero");
            var eye = new GameObject("Eye", typeof(Camera), typeof(CameraFollow2D));
            try
            {
                var view = eye.GetComponent<Camera>();
                var follow = eye.GetComponent<CameraFollow2D>();
                view.orthographic = true;
                view.orthographicSize = 6f;
                CameraZoom.Step = 0;
                follow.Initialize(hero.transform);
                Assert.AreEqual(6f, follow.Usual, 1e-4f);
                Assert.AreEqual(6f * CameraZoom.Steps[0], view.orthographicSize, 1e-4f);
                follow.Initialize(hero.transform);
                Assert.AreEqual(6f, follow.Usual, 1e-4f, "its own zoom is not taken for a new size");
                view.orthographicSize = 8f;
                follow.Initialize(hero.transform);
                Assert.AreEqual(8f, follow.Usual, 1e-4f);
            }
            finally
            {
                Object.DestroyImmediate(eye);
                Object.DestroyImmediate(hero);
            }
        }
    }
}
