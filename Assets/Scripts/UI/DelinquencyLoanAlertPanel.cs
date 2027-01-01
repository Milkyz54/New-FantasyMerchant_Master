using System;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The money lender's letter, nailed to the screen when a loan is overdue: in the morning, and at bedtime while the coming morning is one on
    /// which he comes. He reads it out, a row of hammers counts the days, and the player pays or answers back. The words are in
    /// <see cref="ApeLetterRules"/>. Once he is on his way, a board at the top of the screen shows how far he has come. The game stands
    /// still behind the letter, not behind the board.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DelinquencyLoanAlertPanel : MonoBehaviour
    {
        private const int Order = short.MaxValue - 5;                                            // over the bed's window and the summary, under the story scenes

        // Places in drawn dots, as in Doc/Dev/PixelArt/letter.py.
        private const float Wide = 442f, High = 238f, PaperLeft = 114f, PaperTop = 12f, NailAt = 214f, TextLeft = 192f, TextWide = 230f;
        private const float WordsAt = 43f, WordsHigh = 76f, OwedAt = 153f, ButtonsAt = 172f, StampAir = 3f;
        private static readonly Vector2 StampAt = new(374f, 138f);
        private const float DropFor = .16f, ShakeFor = .22f, WalkInFor = .28f, LettersPerSecond = 46f, StampFor = .12f;
        private const float BoardWide = 276f, BoardHigh = 40f, BoardTop = 74f, StartAt = 30f, HouseAt = 238f;

        private static DelinquencyLoanAlertPanel s_instance;

        private Canvas letterCanvas, boardCanvas;
        private RectTransform page, paper, ape, stampSpot, walker, house;
        private PixelUiDrag hand;
        private Image apeFace, poof, stamp, walkerFace;
        private Text words, owed, boardWords, boardSeconds;
        private Button pay, answer;
        private readonly Image[] days = new Image[4];
        private GameObject daysRow;
        private AudioSource voice;
        private float dot, age, stampedAt;
        private string line = "", when = "", mood = "sweet";
        private int shown, overdue, debt;
        private bool open, onHisWay;
        private Action afterPaying, afterAnswer;
        private float roadLong = LoanSharkApeSabotageCountdownBridge.DefaultCountdownSeconds;

        public static bool IsOpen => s_instance && s_instance.open;
        public static bool IsApeOnTheRoad => s_instance && s_instance.boardCanvas.gameObject.activeSelf;

        // ---- what the rest of the game asks for --------------------------------------------------------------------------------------------

        /// <summary>The morning's letter. On a day he comes, answering back sends him on his way.</summary>
        public static void ShowLoanDelinquencyAlert(int delinquentDays, int outstandingDebt, bool withApeCountdown = false)
        {
            if (delinquentDays < 1) return;
            DelinquencyLoanAlertPanel panel = EnsureInstance();
            string occasion = !withApeCountdown ? ApeLetterRules.Morning : Victim() == null ? ApeLetterRules.Empty : ApeLetterRules.Hammer;
            panel.Present(occasion, delinquentDays, outstandingDebt, null, withApeCountdown ? DelinquencyLoanAlertChoiceBridge.ConfirmDeclineAndStartApeCountdown : null);
            Debug.Log($"[DelinquencyLoan] Letter shown: {delinquentDays} day(s), debt {outstandingDebt}G.");
        }

        /// <summary>The evening's letter: whoever goes to sleep now without the gold wakes up to him.</summary>
        public static void ShowBedtimeWarning(int delinquentDays, int outstandingDebt, Action paid, Action answered) =>
            EnsureInstance().Present(ApeLetterRules.Bedtime, delinquentDays, outstandingDebt, paid, answered);

        public static void HidePanel()
        {
            if (s_instance) s_instance.Hide();
        }

        public static void SetApeArrivalCountdown(int secondsRemaining)
        {
            DelinquencyLoanAlertPanel panel = EnsureInstance();
            if (!panel.boardCanvas.gameObject.activeSelf)
            {
                if (!panel.open && !Mathf.Approximately(panel.dot, PixelUi.Dot(panel.letterCanvas))) panel.Build();
                panel.roadLong = Mathf.Max(1, secondsRemaining);
                panel.boardCanvas.gameObject.SetActive(true);
                panel.walker.anchoredPosition = new Vector2(StartAt * panel.dot, panel.walker.anchoredPosition.y);
            }
            panel.boardSeconds.text = Mathf.Max(0, secondsRemaining).ToString();
            panel.boardWords.text = ApeLetterRules.Pick(ApeLetterRules.Road, secondsRemaining, 0).Words;
        }

        public static void ClearApeArrivalCountdown()
        {
            if (s_instance) s_instance.boardCanvas.gameObject.SetActive(false);
        }

        /// <summary>The building he broke this morning; null when there was none left.</summary>
        private static string Victim() => LoanApeSabotageExecutor.Latest.HasEffect
            ? LoanSharkApeVisit.BrokenName(BuildingSystem.Instance ? BuildingSystem.Instance : FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include)) : null;

        // ---- building ----------------------------------------------------------------------------------------------------------------------

        private static DelinquencyLoanAlertPanel EnsureInstance()
        {
            if (s_instance) return s_instance;
            var host = new GameObject("DelinquencyLoanAlertPanel_Runtime");
            if (Application.isPlaying) DontDestroyOnLoad(host);
            s_instance = host.AddComponent<DelinquencyLoanAlertPanel>();
            s_instance.voice = host.AddComponent<AudioSource>();
            s_instance.voice.playOnAwake = false;
            s_instance.voice.ignoreListenerPause = true;
            s_instance.letterCanvas = PixelUi.Overlay(host.transform, "Letter", Order);
            s_instance.boardCanvas = PixelUi.Overlay(host.transform, "Board", Order - 20);
            s_instance.Build();
            s_instance.letterCanvas.gameObject.SetActive(false);
            s_instance.boardCanvas.gameObject.SetActive(false);
            return s_instance;
        }

        private static Image Drawn(Transform parent, string name, string picture, float x, float y, float dot)
        {
            Sprite sprite = ApePictures.Get(picture);
            Image image = PixelUi.Icon(parent, name, sprite);
            if (sprite) PixelUi.At(image, x * dot, y * dot, sprite.rect.width * dot, sprite.rect.height * dot);
            return image;
        }

        private static void Change(Image image, string picture)
        {
            Sprite sprite = ApePictures.Get(picture);
            image.sprite = sprite;
            image.enabled = sprite;
        }

        private Text Say(Transform parent, string name, float x, float y, float w, float h, int size, Color ink, TextAnchor align = TextAnchor.UpperLeft)
        {
            Text text = PixelUi.Label(parent, name, "", size, ink, align);
            PixelUi.At(text, x * dot, y * dot, w * dot, h * dot);
            return text;
        }

        private void Build()
        {
            foreach (Canvas canvas in new[] { letterCanvas, boardCanvas })
                for (int i = canvas.transform.childCount - 1; i >= 0; i--)
                {
                    Transform old = canvas.transform.GetChild(i);
                    old.gameObject.SetActive(false);
                    if (Application.isPlaying) Destroy(old.gameObject);
                    else DestroyImmediate(old.gameObject);
                }
            dot = PixelUi.Dot(boardCanvas.gameObject.activeSelf && !open ? boardCanvas : letterCanvas);

            PixelUi.Stretch(PixelUi.Box(letterCanvas.transform, "Dim", PixelUi.Dim).rectTransform);
            page = PixelUi.Node(letterCanvas.transform, "Page");
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f, .5f);
            page.sizeDelta = new Vector2(Wide, High) * dot;

            Image letter = Drawn(page, "Paper", "paper", PaperLeft, PaperTop, dot);
            hand = PixelUiDrag.Hang(letter, page, fits: true);
            paper = letter.rectTransform;
            Transform sheet = PixelUi.Node(page, "Sheet");
            PixelUi.Stretch((RectTransform)sheet);
            Say(sheet, "From", TextLeft, 26f, 150f, 12f, PixelUi.SmallText, PixelUi.InkSoft).text = "From the desk of APE";
            words = Say(sheet, "Words", TextLeft, WordsAt, TextWide, WordsHigh, PixelUi.HeadText, PixelUi.Ink);
            daysRow = PixelUi.Node(sheet, "Days").gameObject;
            PixelUi.Stretch((RectTransform)daysRow.transform);
            for (int i = 0; i < days.Length; i++) days[i] = Drawn(daysRow.transform, "Day" + (i + 1), i < 3 ? "day-0" : "smash-0", TextLeft - 2f + i * 26f, i < 3 ? 124f : 122f, dot);
            owed = Say(sheet, "Owed", TextLeft, OwedAt, TextWide, 14f, PixelUi.BodyText, PixelUi.InkRed);
            pay = PixelUi.Press(sheet, "PayDebtButton", "", PixelUi.Skin.Green);
            PixelUi.At(pay, TextLeft * dot, ButtonsAt * dot, 112f * dot, 30f * dot);
            pay.onClick.AddListener(PayUp);
            answer = PixelUi.Press(sheet, "DeclinePayButton", "", PixelUi.Skin.Red);
            answer.onClick.AddListener(AnswerBack);

            stamp = Drawn(sheet, "Stamp", "stamp-tiny", 0f, 0f, dot);
            stampSpot = stamp.rectTransform;
            stampSpot.pivot = new Vector2(.5f, .5f);
            apeFace = Drawn(page, "Ape", "ape-sweet-0", 0f, High - 194f, dot);
            ape = apeFace.rectTransform;
            poof = Drawn(page, "Poof", "poof-0", PaperLeft + NailAt - 32f, 0f, dot);

            RectTransform road = PixelUi.Node(boardCanvas.transform, "Road");
            road.anchorMin = road.anchorMax = road.pivot = new Vector2(.5f, 1f);
            road.sizeDelta = new Vector2(BoardWide, BoardTop + BoardHigh) * dot;
            road.anchoredPosition = new Vector2(0f, -6f * dot);
            house = Drawn(road, "House", "smash-1", HouseAt, BoardTop - 25f, dot).rectTransform;
            walkerFace = PixelUi.Icon(road, "Ape", WorldArt.Get("ape_wreck"));
            walker = walkerFace.rectTransform;
            PixelUi.At(walkerFace, StartAt * dot, 0f, 100f * dot, 78f * dot);
            walker.pivot = new Vector2(.46f, 1f - 76f / 78f);
            walker.anchoredPosition = new Vector2(StartAt * dot, -(BoardTop + 1f) * dot);
            Drawn(road, "Plank", "board", 0f, BoardTop, dot);
            boardWords = Say(road, "Words", 18f, BoardTop + 4f, 206f, BoardHigh - 8f, PixelUi.BodyText, PixelUi.Cream, TextAnchor.MiddleLeft);
            boardSeconds = Say(road, "Seconds", 222f, BoardTop + 2f, 36f, BoardHigh - 4f, PixelUi.TitleText, new Color(1f, .82f, .42f), TextAnchor.MiddleRight);
        }

        // ---- the letter --------------------------------------------------------------------------------------------------------------------

        private static int Today => DailyCycleSystem.Instance ? DailyCycleSystem.Instance.TotalDaysElapsed : 0;

        private static int Purse()
        {
            var ledger = FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            return ledger ? ledger.Gold : 0;
        }

        private void Present(string occasion, int daysLate, int outstanding, Action paid, Action answered)
        {
            if (!Mathf.Approximately(dot, PixelUi.Dot(letterCanvas))) Build();
            overdue = daysLate;
            debt = outstanding;
            afterPaying = paid;
            afterAnswer = answered;
            onHisWay = occasion == ApeLetterRules.Hammer;
            if (!open)
            {
                open = true;
                MenuPause.Hold();
                letterCanvas.gameObject.SetActive(true);
                age = 0f;
            }
            Write(occasion);
            Move(0f);
        }

        private void Write(string occasion)
        {
            when = occasion;
            ApeLetterRules.Letter letter = ApeLetterRules.Pick(occasion, overdue, Today);
            line = ApeLetterRules.Fill(letter.Words, debt, Purse(), Victim());
            words.text = "";
            FitWords();
            shown = 0;
            stampedAt = -1f;
            mood = ApeLetterRules.Mood(occasion, overdue);
            bool settled = occasion is ApeLetterRules.Paid or ApeLetterRules.Late;
            daysRow.SetActive(!settled);
            for (int i = 0; i < days.Length; i++) Change(days[i], (i < 3 ? "day-" : "smash-") + (overdue > i || i == 3 && occasion == ApeLetterRules.Bedtime ? 1 : 0));
            owed.text = settled ? "" : $"{ApeLetterRules.DaysLate(overdue)}: {ApeLetterRules.Number(debt)} G";
            pay.gameObject.SetActive(!settled);
            pay.GetComponentInChildren<Text>().text = $"Pay {ApeLetterRules.Number(debt)} G";
            answer.GetComponentInChildren<Text>().text = letter.Answer;
            PixelUi.At(answer, (settled ? TextLeft : TextLeft + 118f) * dot, ButtonsAt * dot, 112f * dot, 30f * dot);
            Change(stamp, "stamp-" + letter.Stamp);
            stamp.enabled = false;
        }

        /// <summary>In a low, wide window the letters are large for the paper; they must not run down into the hammers and the stamp.</summary>
        private void FitWords()
        {
            words.fontSize = PixelUi.HeadText;
            while (words.fontSize > (GameLanguage.Plain ? PixelUi.BodyText : 14) && Tall(line) > WordsHigh * dot) words.fontSize--;

            float Tall(string text) => words.cachedTextGeneratorForLayout.GetPreferredHeight(LanguageText.Laid(words, text, TextWide * dot, out TextGenerationSettings set), set) / words.pixelsPerUnit;
        }

        /// <summary>
        /// The stamp goes where the paper is empty: beside the hammers and the sum, above the buttons, and under every line of the letter that
        /// reaches that far to the right (owner 2026-12-26: it lay on the words). Where a small window leaves less room it is a little smaller.
        /// </summary>
        private void PlaceStamp()
        {
            Vector2 size = stamp.sprite.rect.size;
            float left = StampAt.x - size.x * .5f - StampAir, top = 0f, foot = ButtonsAt - 2f, per = words.pixelsPerUnit * dot;
            if (TextLeft + LanguageText.Wide(owed) / dot > left) foot = OwedAt - 1f;
            TextGenerator said = words.cachedTextGeneratorForLayout;
            string line = LanguageText.Laid(words, this.line, words.rectTransform.rect.size.x, out TextGenerationSettings set);
            set.generationExtents = words.rectTransform.rect.size;
            said.Populate(line, set);
            for (int i = 0; i < said.lineCount; i++)
            {
                UILineInfo row = said.lines[i];
                int last = Mathf.Min(line.Length, i + 1 < said.lineCount ? said.lines[i + 1].startCharIdx : line.Length) - 1;
                while (last > row.startCharIdx && char.IsWhiteSpace(line[last])) last--;
                float ends = (said.characters[last].cursorPos.x + said.characters[last].charWidth - said.characters[row.startCharIdx].cursorPos.x) / per;
                if (TextLeft + ends > left) top = WordsAt + (said.lines[0].topY - row.topY + row.height) / per + StampAir;
            }
            float small = Mathf.Min(1f, (foot - top) / size.y), half = size.y * small * .5f;
            stampSpot.sizeDelta = size * small * dot;
            stampSpot.anchoredPosition = new Vector2(StampAt.x, -Mathf.Clamp(StampAt.y, top + half, foot - half)) * dot;
        }

        private void PayUp()
        {
            if (!open) return;
            string broken = onHisWay ? Victim() : null;
            bool paid = DelinquencyLoanAlertChoiceBridge.TryPayFullOutstandingDebt();
            if (paid) afterAnswer = afterPaying;
            Write(!paid ? ApeLetterRules.Short : broken != null ? ApeLetterRules.Late : ApeLetterRules.Paid);
        }

        private void AnswerBack()
        {
            if (!open) return;
            Action then = afterAnswer;
            Hide();
            then?.Invoke();
        }

        private void Hide()
        {
            if (!open) return;
            open = false;
            afterPaying = afterAnswer = null;
            letterCanvas.gameObject.SetActive(false);
            MenuPause.Release();
        }

        private void OnDestroy()
        {
            if (open) MenuPause.Release();
            if (s_instance == this) s_instance = null;
        }

        private void Update()
        {
            bool onTheRoad = boardCanvas.gameObject.activeSelf;
            if ((open || onTheRoad) && !Mathf.Approximately(dot, PixelUi.Dot(open ? letterCanvas : boardCanvas))) Rebuild();
            if (onTheRoad) Walk();
            if (!open) return;
            Move(Mathf.Min(.05f, Time.unscaledDeltaTime));
            if (ShortcutKeys.Down(KeyCode.Space) || Input.GetMouseButtonDown(0)) shown = line.Length;
        }

        /// <summary>Another window size, another dot. What has been read and counted stays.</summary>
        private void Rebuild()
        {
            int told = shown;
            bool pressed = stampedAt >= 0f;
            string seconds = boardSeconds.text, news = boardWords.text;
            Build();
            boardSeconds.text = seconds;
            boardWords.text = news;
            if (!open) return;
            Write(when);
            shown = Mathf.Min(told, line.Length);
            if (pressed) stampedAt = age - 1f;
        }

        // After everyone's Update, so that the window under the letter does not hear the key as well.
        private void LateUpdate()
        {
            if (open && Input.GetKeyDown(KeyCode.Escape)) AnswerBack();
        }

        /// <summary>Everything where it comes to rest, without the show.</summary>
        internal void Settle()
        {
            shown = line.Length;
            for (int i = 0; i < 40; i++) Move(.05f);
        }

        private void Move(float step)
        {
            bool landed = age >= DropFor;
            age += step;
            if (!landed && age >= DropFor) Thump(.42f);
            float drop = Mathf.Clamp01(age / DropFor), since = age - DropFor;
            paper.localScale = Vector3.one * Mathf.Lerp(1.5f, 1f, drop);
            float shake = since is > 0f and < ShakeFor ? 1f - since / ShakeFor : 0f;
            if (stampedAt >= 0f && age - stampedAt - StampFor is > 0f and < .16f) shake = .7f;
            shake *= ReduceMotion.Shaking;
            page.anchoredPosition = hand.Place + new Vector2(Mathf.Round(Mathf.Sin(age * 91f) * 3f * shake), Mathf.Round(Mathf.Cos(age * 73f) * 3f * shake)) * dot;
            int puff = since < 0f ? -1 : Mathf.FloorToInt(since / .07f);
            poof.enabled = puff is >= 0 and < 4;
            if (poof.enabled) Change(poof, "poof-" + puff);

            float walked = Mathf.Clamp01((age - DropFor) / WalkInFor);
            walked = 1f - Mathf.Pow(1f - walked, 3f);
            ape.anchoredPosition = new Vector2(Mathf.Round(-90f * (1f - walked)), -(High - 194f)) * dot;
            apeFace.color = new Color(1f, 1f, 1f, walked);

            int before = shown;
            if (walked >= 1f && shown < line.Length) shown = Mathf.Min(line.Length, shown + Mathf.Max(step > 0f ? 1 : 0, Mathf.FloorToInt(LettersPerSecond * step)));
            if (shown != before && shown % 2 == 0) RetroTextBlip.Speak(voice, line[shown - 1], .62f);
            // the whole text is always there, so that no word jumps to the next line while it is being written
            words.text = shown >= line.Length ? line : line.Substring(0, shown) + "<color=#00000000>" + line.Substring(shown) + "</color>";
            bool talks = shown < line.Length && walked >= 1f && Mathf.FloorToInt(age / .11f) % 2 == 0;
            Change(apeFace, $"ape-{mood}-{(talks || mood == "laugh" && shown >= line.Length ? 1 : 0)}");

            if (shown < line.Length) return;
            if (stampedAt < 0f) stampedAt = age;
            float press = Mathf.Clamp01((age - stampedAt) / StampFor);
            if (!stamp.enabled && stamp.sprite)
            {
                PlaceStamp();
                stamp.enabled = true;
            }
            else if (press >= 1f && stampSpot.localScale.x > 1f) Thump(.36f);
            stampSpot.localScale = Vector3.one * Mathf.Lerp(2.2f, 1f, press);
        }

        private void Thump(float pitch) => Sounds.SoundHost.Noise("stamp", 1f, pitch / .36f);

        // ---- the board ---------------------------------------------------------------------------------------------------------------------

        private void Walk()
        {
            float left = LoanSharkApeSabotageCountdownBridge.SecondsLeft, way = 1f - Mathf.Clamp01(left / roadLong);
            Sprite[] steps = WorldArt.Frames("ape_wreck");
            if (steps.Length > 0) walkerFace.sprite = steps[Mathf.FloorToInt(Time.time * 7f) % steps.Length];
            walker.anchoredPosition = new Vector2(Mathf.Round(Mathf.Lerp(StartAt, HouseAt - 34f, way)) * dot, walker.anchoredPosition.y);
            float fear = Mathf.Clamp01(way * 1.6f - .6f);                                         // the house trembles as he comes near
            house.anchoredPosition = new Vector2(HouseAt + Mathf.Round(Mathf.Sin(Time.time * 47f) * 1.4f * fear), house.anchoredPosition.y / dot) * dot;
        }
    }
}
