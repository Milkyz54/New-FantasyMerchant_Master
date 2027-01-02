#if UNITY_EDITOR
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The trial scene of the trophies (Assets/Achievements/Trial/AchievementTrial.unity; it is in no build): both leaves and the notices with an invented player,
    /// and a column of buttons to try them. It is the only thing that opens the trophy hall until it is joined to the game.
    /// </summary>
    public sealed class TrophyTrial : MonoBehaviour
    {
        private bool calm;
        private RectTransform column;
        private int next;

        public TrophyMemory Player { get; private set; }
        public TrophyPage Page { get; private set; }
        public TrophyToast Toast { get; private set; }
        public TrophyProgressMock Progress { get; private set; }

        private void Awake()
        {
            if (!Camera.main)
            {
                var eye = new GameObject("TrialCamera", typeof(Camera)) { tag = "MainCamera" }.GetComponent<Camera>();
                eye.transform.SetParent(transform, false);
                eye.clearFlags = CameraClearFlags.SolidColor;
                eye.backgroundColor = new Color(.20f, .27f, .24f);
                eye.orthographic = true;
            }

            if (!FindFirstObjectByType<EventSystem>()) new GameObject("TrialEvents", typeof(EventSystem), typeof(StandaloneInputModule)).transform.SetParent(transform, false);
            Player = new TrophyMemory();
            Player.Some(40);
            Page = TrophyPage.Make(transform, Player);
            Toast = TrophyToast.Make(transform);
            Progress = TrophyProgressMock.Make(transform);
            Page.ProgressAsked += () =>
            {
                Page.Close();
                Progress.Show(true);
                TrophySounds.Play(TrophySounds.Group);
            };
            Progress.TrophiesAsked += () =>
            {
                Progress.Show(false);
                Page.Open(true);
            };
            TrophyInputs.LessMotion = () => calm;
            Buttons();
        }

        /// <summary>As the game will do it: the record learns of it first, and the notice follows.</summary>
        public void Earn(params int[] numbers)
        {
            foreach (int number in numbers) if (Player.Earn(number)) Toast.Tell(number);
        }

        public void Calm(bool on) => calm = on;

        private void Buttons()
        {
            Canvas canvas = PixelUi.Overlay(transform, "TrialCanvas", short.MaxValue);
            column = PixelUi.Node(canvas.transform, "Column");
            column.anchorMin = column.anchorMax = column.pivot = new Vector2(0f, .5f);
            column.sizeDelta = new Vector2(170f, 720f);
            column.anchoredPosition = new Vector2(8f, 0f);
            Put("Open", () => { Progress.Show(false); Page.Open(); });
            foreach (int many in new[] { 0, 1, 40, 79, 80 }) Put(many + " of 80", () => { Toast.Forget(); if (many == 40) Player.Some(40); else Player.First(many); });
            Put("Earn 1", () => Earn(Missing(1)));
            Put("Earn 3", () => Earn(Missing(3)));
            Put("Earn 12", () => Earn(Missing(12)));
            Put("Special", () => { Toast.Forget(); Player.First(0); Earn(24); });
            Put("Last", () => { Toast.Forget(); Player.First(79); Earn(80); });
            Put("Language", () => GameLanguage.Speak((GameLanguage.Now + 1) % GameLanguage.All.Length));
            Put("Less motion", () => calm = !calm);
        }

        public int[] Missing(int many)
        {
            var some = new int[many];
            int found = 0;
            for (int n = 1; n <= 80 && found < many; n++) if (!Player.Has(n)) some[found++] = n;
            Array.Resize(ref some, found);
            return some;
        }

        private void Put(string words, Action press)
        {
            Button button = PixelUi.Press(column, words, words, PixelUi.Skin.Wood);
            PixelUi.At(button, 0f, next++ * 54f, 160f, 48f);
            button.onClick.AddListener(() => press());
        }

        /// <summary>Out of the way, for the pictures.</summary>
        public void HideButtons() => column.parent.gameObject.SetActive(false);
    }
}
#endif
