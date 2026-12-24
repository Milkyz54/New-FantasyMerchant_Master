using FantasyMerchant.Map;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>
    /// The word that a boss is on its way to the market: a dark board under the top edge of the screen with the boss looking out of
    /// its window, its name, what to do and the seconds left (owner, 2026-12-25: a prettier warning). It shows in every scene, takes no
    /// key and stops nothing, and goes away by itself or with its button.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BossRaidCommerceAlertPanel : MonoBehaviour
    {
        private enum Word { None, Coming, Here, Away }

        public const string PanelName = "BossRaidCommerceAlertPanel_Runtime";
        public const float NewsSeconds = 5f;
        private const int Order = 4700;                                              // over the bars and the map, under every window
        private const float Wide = 1010f, High = 236f, Down = 92f, ComeSeconds = .45f, GoSeconds = .3f;
        // The window shows a part of the close-up, a drawn dot to two units like everything else.
        private static readonly Vector2Int View = new(112, 88);
        private const float Dot = 2f, Breath = 5.5f;
        private static readonly Color Gold = new(1f, .84f, .42f), Alarm = new(1f, .52f, .36f);

        private static BossRaidCommerceAlertPanel live;

        private RectTransform board;
        private CanvasGroup fade;
        private RawImage figure;
        private Image glow, timeFill, seal;
        private Text heading, nameText, titleText, bodyText, tipText, secondsText, unitText;
        private Texture2D picture;
        private string shownBoss;
        private BossLook.Cell cell;
        private Word word;
        private bool told;
        private float left, whole, age, going;

        public static bool IsVisible => live && live.word != Word.None;

        /// <summary>The seconds still on the board; 0 when it counts nothing.</summary>
        public static int SecondsLeft => IsVisible && live.word == Word.Coming ? Mathf.CeilToInt(live.left) : 0;

        /// <summary>Everything that is written on it now, for tests.</summary>
        public static string Words => IsVisible ? string.Join("\n", live.heading.text, live.nameText.text, live.titleText.text, live.bodyText.text, live.tipText.text, live.secondsText.text) : string.Empty;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => live = null;

        /// <summary>A boss comes in so many seconds.</summary>
        public static void Warn(string bossId, float seconds)
        {
            if (seconds > 0f && Ready() is { } board) board.Say(Word.Coming, bossId, seconds);
        }

        /// <summary>It has come: to the market if the hero is there, otherwise the hero is called there.</summary>
        public static void Arrive(string bossId)
        {
            if (Ready() is { } board) board.Say(Word.Here, bossId, NewsSeconds);
        }

        /// <summary>It turned round: nothing attacks today.</summary>
        public static void CallOff()
        {
            if (Ready() is { } board) board.Say(Word.Away, board.shownBoss, NewsSeconds);
        }

        /// <summary>The raid waits in the market while the hero is somewhere else.</summary>
        public static void ShowRaidCommerceDefenseAlert()
        {
            Arrive(live ? live.shownBoss : null);
            UIManager.Instance?.ShowGlobalStatus("Boss raid on Commerce Zone — defend the city!");
        }

        public static void Close()
        {
            if (live) live.Leave();
        }

        private static BossRaidCommerceAlertPanel Ready()
        {
            if (!Application.isPlaying) return null;
            if (live) return live;
            var host = new GameObject(PanelName);
            DontDestroyOnLoad(host);
            live = host.AddComponent<BossRaidCommerceAlertPanel>();
            live.Build();
            return live;
        }

        private void Build()
        {
            Canvas canvas = PixelUi.Overlay(transform, "RaidBoard", Order);
            fade = canvas.gameObject.AddComponent<CanvasGroup>();
            Image back = PixelUi.Frame(canvas.transform, "Board", PixelUi.Skin.Night);
            back.raycastTarget = false;
            board = back.rectTransform;
            board.anchorMin = board.anchorMax = board.pivot = new Vector2(.5f, 1f);
            board.sizeDelta = new Vector2(Wide, High);

            Image window = PixelUi.Frame(board, "Window", PixelUi.Skin.Slot);
            window.raycastTarget = false;
            float wide = View.x * Dot, high = View.y * Dot, rim = 12f;
            PixelUi.At(window, 22f, (High - high - rim * 2f) * .5f + 6f, wide + rim * 2f, high + rim * 2f);
            RectTransform pane = PixelUi.Node(window.transform, "Pane");
            PixelUi.At(pane, rim, rim, wide, high);
            pane.gameObject.AddComponent<RectMask2D>();
            glow = PixelUi.Box(pane, "Dusk", new Color(.30f, .08f, .10f));
            glow.raycastTarget = false;
            PixelUi.Stretch(glow.rectTransform);
            figure = PixelUi.Node(pane, "Boss").gameObject.AddComponent<RawImage>();
            figure.raycastTarget = false;

            float x = 22f + wide + rim * 2f + 26f, room = Wide - x - 210f;
            heading = Line("Heading", PixelUi.BodyText, Alarm, 26f, room);
            nameText = Line("Name", PixelUi.TitleText, Gold, 50f, room);
            titleText = Line("Title", PixelUi.BodyText, PixelUi.CreamSoft, 94f, room);
            bodyText = Line("Body", PixelUi.BodyText, PixelUi.Cream, 126f, room);
            tipText = Line("Tip", PixelUi.BodyText, PixelUi.CreamSoft, 176f, room);

            seal = PixelUi.Frame(board, "Seal", PixelUi.Skin.Plaque);
            seal.raycastTarget = false;
            PixelUi.At(seal, Wide - 182f, 28f, 156f, 118f);
            secondsText = PixelUi.Label(seal.transform, "Seconds", string.Empty, PixelUi.TitleText * 2, Gold, TextAnchor.MiddleCenter);
            PixelUi.Stretch(secondsText.rectTransform, 4f, 0f, 4f, 24f);
            unitText = PixelUi.Label(seal.transform, "Unit", "SECONDS", PixelUi.BodyText, PixelUi.Cream, TextAnchor.LowerCenter);
            PixelUi.Stretch(unitText.rectTransform, 4f, 0f, 4f, 16f);
            Button close = PixelUi.Press(board, "OkButton", "OK", PixelUi.Skin.Wood);
            PixelUi.At(close, Wide - 182f, 156f, 156f, 48f);
            close.onClick.AddListener(Leave);

            Image groove = PixelUi.Box(board, "Time", new Color(.05f, .03f, .06f, .9f));
            groove.raycastTarget = false;
            PixelUi.At(groove, x, High - 24f, Wide - x - 26f, 6f);
            timeFill = PixelUi.Box(groove.transform, "Left", Alarm);
            timeFill.raycastTarget = false;
            PixelUi.Stretch(timeFill.rectTransform);
            canvas.gameObject.SetActive(false);

            Text Line(string name, int size, Color color, float y, float width)
            {
                Text text = PixelUi.Label(board, name, string.Empty, size, color, TextAnchor.UpperLeft);
                PixelUi.At(text, x, y, width, size * 1.4f);
                return text;
            }
        }

        private void Say(Word what, string bossId, float seconds)
        {
            Look(string.IsNullOrWhiteSpace(bossId) ? shownBoss : bossId);
            bool fresh = word == Word.None || going > 0f;
            word = what;
            left = whole = seconds;
            going = 0f;
            if (fresh) age = 0f;
            nameText.text = WorldArtCatalog.RaidBossName(shownBoss);
            titleText.text = BossIntroRules.Title(BossIntroRules.RaidId(shownBoss));
            seal.gameObject.SetActive(what == Word.Coming);
            timeFill.transform.parent.gameObject.SetActive(what == Word.Coming);
            Write(InMarket);
            fade.gameObject.SetActive(true);
            Draw();
        }

        private static bool InMarket => SceneManager.GetActiveScene().name == CityNavContext.CityIndoorSceneName;

        // What to do depends on where the hero is, who may go to the market while the seconds run.
        private void Write(bool there)
        {
            told = there;
            Word what = word;
            heading.text = what == Word.Coming ? "BOSS RAID INCOMING" : what == Word.Here ? "THE RAID HAS BEGUN" : "ONLY SCOUTS THIS TIME";
            bodyText.text = what == Word.Coming ? "Marches on the Commerce Zone in the city.\n" + (there ? "Stand ready and defend the shops!" : "Go there and defend the shops!")
                : what == Word.Here ? there ? "Is in the Commerce Zone.\nStop it before the shops fall!" : "Is in the Commerce Zone in the city.\nHurry, before the shops fall!"
                : "Turned back before the city.\nIt will return: prepare your defences.";
            tipText.text = what == Word.Coming ? "Food, weapon and stamina ready?" : string.Empty;
        }

        // The close-up of the boss; it is let go again when the board closes.
        private void Look(string bossId)
        {
            if (picture && bossId == shownBoss) return;
            shownBoss = bossId;
            if (picture) Destroy(picture);
            string id = BossIntroRules.RaidId(bossId);
            picture = BossLook.Figure(id);
            figure.enabled = picture;
            if (!picture) return;
            figure.texture = picture;
            cell = BossLook.CellOf(id);
            Vector2Int from = Corner(id);
            PixelUi.At(figure, -from.x * Dot, -from.y * Dot, cell.Size.x * Dot, cell.Size.y * Dot);
        }

        /// <summary>The top left corner of the part of a close-up that shows the face.</summary>
        public static Vector2Int Corner(string id) => id switch
        {
            "BS001" => new Vector2Int(87, 4),
            "BS002" => new Vector2Int(89, 46),
            "BS003" => new Vector2Int(96, 5),
            "BS004" => new Vector2Int(82, 2),
            _ => new Vector2Int(76, 2),
        };

        private void Leave()
        {
            if (word != Word.None && going <= 0f) going = .0001f;
        }

        private void Update()
        {
            if (word == Word.None) return;
            if (told != InMarket) Write(!told);
            left -= Time.deltaTime;                                                  // with the game: a pause or a boss scene holds it
            age += Time.unscaledDeltaTime;
            if (going > 0f) going += Time.unscaledDeltaTime;
            else if (left <= 0f) Leave();
            if (going >= GoSeconds)
            {
                word = Word.None;
                going = 0f;
                fade.gameObject.SetActive(false);
                if (picture) Destroy(picture);
                picture = null;
                return;
            }

            Draw();
        }

        private void Draw()
        {
            // It swings down from the edge, a little too far and back, and goes up again.
            float come = Mathf.Clamp01(age / ComeSeconds), s = come - 1f, settle = 1f + 2.2f * s * s * s + 1.2f * s * s, up = going / GoSeconds;
            board.anchoredPosition = new Vector2(0f, Mathf.Round(Mathf.Lerp(High + 20f, -Down, settle) + up * up * (High + Down)));
            fade.alpha = Mathf.Clamp01(come * 3f) * (1f - up);
            int now = Mathf.Max(0, Mathf.CeilToInt(left));
            secondsText.text = now.ToString();
            // The last three seconds glow with every beat; until then only the dusk behind the boss smoulders.
            float beat = 1f - Mathf.Repeat(-left, 1f), last = word == Word.Coming && now <= 3 ? beat : 0f;
            secondsText.color = Color.Lerp(Gold, Alarm, last);
            glow.color = Color.Lerp(new Color(.17f, .07f, .12f), new Color(.52f, .13f, .10f), word == Word.Here ? .8f : .35f + .25f * Mathf.Sin(age * 2.2f) + .4f * last);
            timeFill.rectTransform.anchorMax = new Vector2(whole > 0f ? Mathf.Clamp01(left / whole) : 0f, 1f);
            if (!picture) return;
            int frame = word == Word.Here && age % 3f < 1f ? BossLook.Roar + (int)(age * 12f) % 2
                : word == Word.Coming && now <= 1 ? BossLook.Ready + Mathf.Min(2, (int)((1f - left) * 3f)) : (int)(age * Breath) % BossLook.Breaths;
            figure.uvRect = BossLook.Cut(Mathf.Max(0, frame));
        }

        private void OnDestroy()
        {
            if (picture) Destroy(picture);
            if (live == this) live = null;
        }
    }
}
