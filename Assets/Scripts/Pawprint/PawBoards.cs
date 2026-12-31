using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// As long as somebody is in the harbor, the purse, the map, the weather and the three small buttons wear the harbor's own frames. The frames only lie over
    /// the wood and go away with the harbor; the boards themselves stay as they are.
    /// </summary>
    public sealed class PawBoards : MonoBehaviour
    {
        private static readonly (string Host, string Board, string Part, bool Ears)[] Boards =
        {
            ("RuntimeEconomyHudStrip", "GoldDayBoard", "hud", false), ("MiniMap", "MapBoard", "night", false), ("SeasonWeatherHUD", "Panel", "night", true),
            ("HudMenuButtons", UI.HudMenuButtons.MenuName, "hud", false), ("HudMenuButtons", UI.HudMenuButtons.BookName, "hud", false), ("HudMenuButtons", UI.HudMenuButtons.KeysName, "hud", false),
        };

        // Wood reaches a little beyond its board.
        private const float Beyond = 10f;

        private readonly Dictionary<int, GameObject> worn = new();
        private float next;

        public int Worn => worn.Count;

        public static void Dress(GameObject harbor) => harbor.AddComponent<PawBoards>();

        private void Update()
        {
            if (worn.Count == Boards.Length || Time.unscaledTime < next) return;
            next = Time.unscaledTime + .5f;
            for (int i = 0; i < Boards.Length; i++)
            {
                if (worn.TryGetValue(i, out var frame) && frame) continue;
                if (Find(Boards[i].Host, Boards[i].Board) is { } board) worn[i] = Over(board, Boards[i].Part, Boards[i].Ears);
            }
        }

        private static Transform Find(string host, string board)
        {
            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var at = canvas.transform.Find(board);
                if (at && (canvas.transform.parent ? canvas.transform.parent.name : canvas.name).StartsWith(host)) return at;
            }
            return null;
        }

        private static GameObject Over(Transform board, string part, bool ears)
        {
            var frame = PawSkin.Frame(board, "HarborFrame", part);
            frame.raycastTarget = false;
            frame.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.PixelUi.Stretch(frame.rectTransform, -Beyond, -Beyond, -Beyond, -Beyond);
            frame.transform.SetAsFirstSibling();
            if (!ears) return frame.gameObject;
            float wide = ((RectTransform)board).rect.width + 2f * Beyond;
            PawSkin.Piece(frame.transform, "brow_l", 24f, -36f).raycastTarget = false;
            PawSkin.Piece(frame.transform, "brow_r", wide - 76f, -36f).raycastTarget = false;
            return frame.gameObject;
        }

        private void OnDestroy()
        {
            foreach (var frame in worn.Values) if (frame) Destroy(frame);
        }
    }
}
