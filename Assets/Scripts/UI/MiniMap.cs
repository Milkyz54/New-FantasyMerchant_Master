using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The small map in the upper right corner, under the purse: home, the market, the forest, the lake and every floor of the dungeon,
    /// with the hero, the gates and whatever means harm. It is not shown in rooms, lies under every window, and pales
    /// while the hero stands behind it. Look only: it changes nothing in the game.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MiniMap : MonoBehaviour
    {
        public const string CanvasName = "MiniMapCanvas";
        private const float Dot = 2f, Width = 348f, Edge = 12f, Foot = 32f, UnderPurse = 78f, Alone = 14f;
        private const float LookAgain = .25f, FindAgain = 1f, Behind = .3f;

        private readonly Dictionary<string, RectTransform> gates = new();
        private readonly List<RectTransform> foes = new();
        private readonly List<RectTransform> landmarks = new();
        private RectTransform board, sheet, hero;
        private RawImage picture;
        private CanvasGroup fade;
        private Text title;
        private Texture2D plan;
        private string scene;
        private int floor;
        private Rect land;
        private MiniMapRules.Zone zone;
        private bool mapped;
        private Transform player;
        private DungeonSystem dungeon;
        private float nextLook, nextFind;

        /// <summary>True while the map is on the screen.</summary>
        public bool Shown => board && board.gameObject.activeSelf;

        /// <summary>The marks that lie on the map now, by the name of their picture.</summary>
        public IEnumerable<string> Marks => sheet ? sheet.GetComponentsInChildren<Image>().Where(i => i.enabled).Select(i => i.sprite ? i.sprite.name : string.Empty) : Enumerable.Empty<string>();

        public Vector2 HeroOnMap => hero ? hero.anchorMin : Vector2.zero;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<MiniMap>(FindObjectsInactive.Include)) return;
            var host = new GameObject(nameof(MiniMap));
            DontDestroyOnLoad(host);
            host.AddComponent<MiniMap>();
        }

        private void Awake()
        {
            Canvas canvas = PixelUi.Overlay(transform, CanvasName, 30480);
            Destroy(canvas.GetComponent<GraphicRaycaster>());
            Image wood = PixelUi.Frame(canvas.transform, "MapBoard", PixelUi.Skin.Plaque);
            wood.raycastTarget = false;
            board = wood.rectTransform;
            board.anchorMin = board.anchorMax = board.pivot = Vector2.one;
            fade = board.gameObject.AddComponent<CanvasGroup>();
            fade.blocksRaycasts = fade.interactable = false;
            Image rim = PixelUi.Box(board, "Rim", new Color(.09f, .055f, .08f));
            rim.raycastTarget = false;
            sheet = PixelUi.Node(rim.transform, "Sheet");
            picture = sheet.gameObject.AddComponent<RawImage>();
            picture.raycastTarget = false;
            title = PixelUi.Label(board, "Zone", string.Empty, PixelUi.SmallText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUiInk.Shade(title);
            hero = Mark("Hero", "map_hero");
            board.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (plan) Destroy(plan);
        }

        private void Update()
        {
            string now = SceneManager.GetActiveScene().name;
            if (now != scene) Enter(now);
            if (!mapped) return;
            if (Time.unscaledTime >= nextFind)
            {
                nextFind = Time.unscaledTime + FindAgain;
                Find();
            }
            if (dungeon && dungeon.CurrentFloor != floor) Descend(dungeon.CurrentFloor);
            bool seen = GameSettings.MiniMap && player && MiniMapRules.Shows(land, player.position);
            if (board.gameObject.activeSelf != seen) board.gameObject.SetActive(seen);
            if (!seen) return;

            Move(hero, player.position);
            hero.localScale = Vector3.one * (Mathf.Repeat(Time.unscaledTime, 1.1f) < .55f ? 1f : 1.25f);
            fade.alpha = Mathf.MoveTowards(fade.alpha, HeroIsBehind() ? Behind : 1f, Time.unscaledDeltaTime * 3f);
            if (Time.unscaledTime < nextLook) return;
            nextLook = Time.unscaledTime + LookAgain;
            Foes();
        }

        private void Enter(string name)
        {
            scene = name;
            player = null;
            dungeon = null;
            floor = 0;
            nextFind = 0f;
            foreach (RectTransform mark in gates.Values.Concat(landmarks)) Destroy(mark.gameObject);
            gates.Clear();
            landmarks.Clear();
            foreach (RectTransform foe in foes) foe.gameObject.SetActive(false);
            mapped = MiniMapRules.HasMap(name);
            board.gameObject.SetActive(false);
            if (!mapped || !MiniMapRules.TryZone(name, out zone)) return;
            var drawn = Resources.Load<Texture2D>(zone.Picture);
            mapped = drawn;
            if (!drawn) return;
            land = zone.Land;
            Spread(drawn, zone.Title, UnderPurse);
        }

        // The scene's own hero, not one that waits in a scene beside it.
        private void Find()
        {
            Scene here = SceneManager.GetActiveScene();
            if (!player || !player.gameObject.activeInHierarchy)
            {
                player = null;
                foreach (GameObject one in GameObject.FindGameObjectsWithTag("Player"))
                    if (!player || one.scene == here) player = one.transform;
            }
            if (scene == MiniMapRules.DungeonScene)
            {
                if (!dungeon) dungeon = FindFirstObjectByType<DungeonSystem>();
                if (!dungeon) player = null;
                return;
            }
            foreach (var (name, mark) in zone.Gates)
            {
                GameObject gate = GameObject.Find(name);
                if (!gate) continue;
                if (!gates.TryGetValue(name, out RectTransform at)) gates[name] = at = Mark(name, mark);
                Move(at, gate.transform.position);
            }
            hero.SetAsLastSibling();
        }

        private void Descend(int to)
        {
            floor = to;
            foreach (RectTransform mark in landmarks) Destroy(mark.gameObject);
            landmarks.Clear();
            if (!DungeonFloorAsciiLayoutRules.TryGetGrid(to, out string[] rows))
            {
                player = null;
                return;
            }
            land = MiniMapRules.FloorLand(rows);
            Color32[] dots = MiniMapRules.Plan(rows, out int width, out int height);
            if (plan) Destroy(plan);
            plan = new Texture2D(width, height, TextureFormat.RGBA32, false) { name = "Floor" + to, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            plan.SetPixels32(dots);
            plan.Apply(false, true);
            Spread(plan, "Dungeon - Floor " + to, Alone);
            for (int row = 0; row < rows.Length; row++)
                for (int col = 0; col < rows[row].Length; col++)
                    if (MiniMapRules.MarkOf(DungeonFloorAsciiLayoutRules.ParseCell(rows[row][col])) is { } id)
                    {
                        RectTransform mark = Mark(id + col, id);
                        Move(mark, DungeonFloorAsciiLayoutRules.CellToWorld(rows, col, row));
                        // The boss waits right before the stairs; side by side both can be read.
                        if (id == "map_boss") mark.anchoredPosition = Vector2.left * (6f * Dot);
                        landmarks.Add(mark);
                    }
            hero.SetAsLastSibling();
        }

        private void Spread(Texture2D drawn, string words, float down)
        {
            var size = new Vector2(drawn.width, drawn.height) * Dot;
            board.anchoredPosition = new Vector2(-16f, -down);
            board.sizeDelta = new Vector2(Width, size.y + Edge * 2f + Foot);
            var rim = (RectTransform)sheet.parent;
            PixelUi.At(rim, (Width - size.x) * .5f - Dot, Edge - Dot, size.x + Dot * 2f, size.y + Dot * 2f);
            PixelUi.At(sheet, Dot, Dot, size.x, size.y);
            picture.texture = drawn;
            title.text = words;
            PixelUi.At(title, Edge, Edge + size.y + 3f, Width - Edge * 2f, Foot);
        }

        private RectTransform Mark(string name, string id)
        {
            Sprite sprite = WorldArt.Get(id);
            Image image = PixelUi.Icon(sheet, name, sprite);
            if (sprite) image.rectTransform.sizeDelta = sprite.rect.size * Dot;
            return image.rectTransform;
        }

        private void Move(RectTransform mark, Vector2 world) => mark.anchorMin = mark.anchorMax = MiniMapRules.OnMap(land, world);

        private void Foes()
        {
            int n = 0;
            foreach (SimpleEnemy enemy in FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None))
            {
                Vector2 at = enemy.transform.position;
                if (!land.Contains(at)) continue;
                if (n == foes.Count) foes.Add(Mark("Foe" + n, "map_foe"));
                foes[n].gameObject.SetActive(true);
                Move(foes[n++], at);
            }
            for (; n < foes.Count; n++) foes[n].gameObject.SetActive(false);
            hero.SetAsLastSibling();
        }

        private bool HeroIsBehind()
        {
            Camera view = Camera.main;
            return view && RectTransformUtility.RectangleContainsScreenPoint(board, view.WorldToScreenPoint(player.position + Vector3.up * .8f), null);
        }
    }
}
