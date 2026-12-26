using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>The goods: five to a shelf in the order of their names, and the slip from which they are taken one by one.</summary>
    public sealed partial class WarehousePage
    {
        private const int Columns = 5, LeastShelves = 4;
        private const float ShelfHigh = 86f, Cell = 92f, Post = 8f, Board = 55f, GoodTimes = 2f, LargeTimes = 3f;
        private static readonly Rect Shelves = new(24f, 78f, 476f, 344f), Slip = new(520f, 84f, 192f, 250f);

        private readonly List<(string id, int count)> goods = new();
        private readonly List<(RectTransform cell, Text count)> places = new();
        private ScrollRect shelfList;
        private RectTransform shelves;
        private Image pick, large, lantern, lanternGlow;
        private Text stock, goodName, inStore, inBag, inStoreLabel, inBagLabel, slipNote;
        private Button take;
        private string chosen;

        private void BuildStore(RectTransform on)
        {
            goods.Clear();
            places.Clear();
            (shelfList, shelves) = List(on, Shelves, ShelfHigh * .5f);
            stock = Words(on, "Stock", 296f, 58f, 200f, 14f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleRight);

            lanternGlow = PixelUi.Icon(on, "Glow", PixelUi.Picture("glow"));
            At(lanternGlow, 510f - 90f, 90f - 90f, 180f, 180f);
            lantern = Picture(on, "Lantern", "lantern-0", 499f, 49f);

            RectTransform slip = At(PixelUi.Node(on, "Slip"), Slip.x, Slip.y, Slip.width, Slip.height);
            Image under = Picture(slip, "Under", "under", 52f, 95f);
            under.rectTransform.sizeDelta = new Vector2(88f, 9f) * dot;
            large = Standing(slip, "Large", 96f, 101f, LargeTimes, 82f, 82f);
            goodName = Words(slip, "GoodName", 10f, 121f, 172f, 34f, 15f, PixelUi.Ink, TextAnchor.MiddleCenter, true);
            inStoreLabel = Words(slip, "InStoreLabel", 16f, 160f, 110f, 14f, 10f, PixelUi.InkSoft, TextAnchor.MiddleLeft, true);
            inStoreLabel.text = WarehouseRules.InStore;
            inStore = Words(slip, "InStore", 116f, 160f, 60f, 14f, 10f, PixelUi.Ink, TextAnchor.MiddleRight, true);
            inBagLabel = Words(slip, "InBagLabel", 16f, 175f, 120f, 14f, 10f, PixelUi.InkSoft, TextAnchor.MiddleLeft, true);
            inBagLabel.text = WarehouseRules.InBag;
            inBag = Words(slip, "InBag", 116f, 175f, 60f, 14f, 10f, PixelUi.Ink, TextAnchor.MiddleRight, true);
            slipNote = Words(slip, "Note", 10f, 196f, 172f, 23f, 10f, PixelUi.InkGreen, TextAnchor.MiddleCenter, true);
            take = Press(slip, "Take", WarehouseRules.Take, PixelUi.Skin.Green, 36f, 220f, 120f, 26f, 15f, TakeOne);
        }

        private void Stock()
        {
            InventoryItemSnapshot[] kept = InventorySystem.Instance ? InventorySystem.Instance.CaptureInventoryForSave() : Array.Empty<InventoryItemSnapshot>();
            List<(string id, int count)> now = kept.Where(g => g != null && g.quantity > 0 && !string.IsNullOrWhiteSpace(g.itemId))
                .OrderBy(g => ItemDetailPanelDisplayResolver.ResolveTitle(g.itemId), StringComparer.OrdinalIgnoreCase).Select(g => (g.itemId, g.quantity)).ToList();
            bool sameThings = shelves.childCount > 0 && now.Select(g => g.id).SequenceEqual(goods.Select(g => g.id));
            int stood = goods.FindIndex(g => g.id == chosen);
            goods.Clear();
            goods.AddRange(now);
            if (!sameThings) LayOut();
            for (int i = 0; i < goods.Count; i++) places[i].count.text = goods[i].count.ToString();
            stock.text = WarehouseRules.Stock(goods.Count);

            // When the last piece of something is taken, its neighbour is looked at next.
            if (goods.All(g => g.id != chosen)) chosen = goods.Count == 0 ? null : goods[Mathf.Clamp(stood, 0, goods.Count - 1)].id;
            Look();
        }

        private void LayOut()
        {
            Clear(shelves);
            places.Clear();
            int rows = Mathf.Max(LeastShelves, (goods.Count + Columns - 1) / Columns);
            shelves.sizeDelta = new Vector2(Shelves.width, rows * ShelfHigh) * dot;
            pick = null;
            for (int r = 0; r < rows; r++)
            {
                RectTransform shelf = At(PixelUi.Node(shelves, "Shelf_" + r), 0f, r * ShelfHigh, Shelves.width, ShelfHigh);
                Picture(shelf, "Boards", "shelf-" + r % 2, 0f, 0f);
                for (int c = 0; c < Columns && r * Columns + c < goods.Count; c++) Put(shelf, c, goods[r * Columns + c].id);
            }

            pick = Picture(shelves, "Pick", "pick", 0f, 0f);
        }

        private void Put(RectTransform shelf, int column, string id)
        {
            Image cell = PixelUi.Box(shelf, "Good_" + id, Color.clear);
            RectTransform on = At(cell, Post + column * Cell, 0f, Cell, ShelfHigh);
            var press = cell.gameObject.AddComponent<Button>();
            press.transition = Selectable.Transition.None;
            press.onClick.AddListener(() => { LetGo(); Choose(id); });

            Picture(on, "Under", "under", (Cell - 44f) / 2f, Board - 4f);
            Image thing = Standing(on, "Thing", Cell / 2f, Board + 1f, GoodTimes, 76f, 48f);
            Dress(thing, ShopPlaceholderSprites.GetOrCreate(id), GoodTimes, 76f, 48f);
            Vector2 home = thing.rectTransform.anchoredPosition;
            HonourPointer.On(cell.gameObject, over => thing.rectTransform.anchoredPosition = home + (over ? new Vector2(0f, 2f * dot) : Vector2.zero));
            Picture(on, "Label", "label", 3f, 57f);
            Words(on, "Name", 7f, 57f, 78f, 24f, 10f, PixelUi.Ink, TextAnchor.MiddleCenter, true).text = ItemDetailPanelDisplayResolver.ResolveTitle(id);
            Picture(on, "Tag", "tag", 59f, 41f);
            places.Add((on, Words(on, "Count", 59f, 41f, 30f, 13f, 10f, PixelUi.Cream, TextAnchor.MiddleCenter)));
        }

        /// <summary>Writes the slip for this thing. It stays on its shelf until Take is pressed.</summary>
        public void Choose(string id)
        {
            if (chosen != id) Say(null);
            chosen = id;
            Look();
        }

        private void Look()
        {
            int at = goods.FindIndex(g => g.id == chosen);
            bool any = at >= 0;
            foreach (Graphic part in new Graphic[] { inStore, inBag, inStoreLabel, inBagLabel }) part.enabled = any;
            take.gameObject.SetActive(any);
            if (pick) pick.enabled = any;
            Dress(large, any ? ShopPlaceholderSprites.GetOrCreate(chosen) : null, LargeTimes, 82f, 82f);
            goodName.text = any ? ItemDetailPanelDisplayResolver.ResolveTitle(chosen) : WarehouseRules.Empty;
            if (!any) return;
            pick.rectTransform.anchoredPosition = new Vector2(Post + at % Columns * Cell, -(at / Columns) * ShelfHigh) * dot;
            inStore.text = goods[at].count.ToString();
            inBag.text = FarmPlotHeroBagBridge.CountItem(chosen).ToString();
        }

        private void TakeOne()
        {
            if (chosen == null) return;
            bool moved = WarehouseStorageTransferBridge.TryWithdrawOneToHeroBag(chosen, out string words);
            Say(words, moved);
            UIManager.Instance?.ShowPrompt(words);
            Stock();
        }

        private void MoveStore()
        {
            int breath = (int)(age * 7f) % 4;
            lantern.sprite = WarehousePictures.Get("lantern-" + (breath == 3 ? 1 : breath));
            lanternGlow.color = new Color(1f, 1f, 1f, .30f + .05f * Mathf.Sin(age * 5.3f) + .03f * Mathf.Sin(age * 12.7f));
            slipNote.text = Speaks ? said : string.Empty;
            slipNote.color = saidWell ? PixelUi.InkGreen : PixelUi.InkRed;
        }
    }
}
