using System;
using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>The animals: a row of stalls for every pen that stands on the land, and the board on which a new one is chosen.</summary>
    public sealed partial class WarehousePage
    {
        private const float PenHigh = 114f, Stall = 170f, KindWide = 70f, KindGap = 6f, ChooserWide = 338f, ChooserHigh = 178f;
        private static readonly Rect Barn = new(24f, 78f, 688f, 344f);

        private readonly List<(Image image, Sprite[] frames, float phase)> beasts = new();
        private readonly List<(RectTransform node, Vector2 home, float phase)> gifts = new();
        private ScrollRect penList;
        private RectTransform pens;
        private GameObject noPen, chooser;
        private Text barnNote;
        private string day, chooserPen;
        private int chooserSlot;

        private void BuildBarn(RectTransform on)
        {
            (penList, pens) = List(on, Barn, PenHigh * .5f);
            barnNote = Words(on, "Day", 296f, 58f, 408f, 14f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleRight);

            Image board = Picture(on, "NoPen", "notice", 198f, 96f);
            noPen = board.gameObject;
            Words(board.rectTransform, "Words", 14f, 29f, 312f, 16f, 15f, PixelUi.Ink, TextAnchor.MiddleCenter, true).text = WarehouseRules.NoPen;
            Words(board.rectTransform, "More", 14f, 46f, 312f, 26f, 10f, PixelUi.InkSoft, TextAnchor.MiddleCenter, true).text = WarehouseRules.BuyPen;
        }

        private void Muster()
        {
            CloseChooser();
            Clear(pens);
            beasts.Clear();
            gifts.Clear();
            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            int number = 0;
            if (farm && BuildingSystem.Instance)
            {
                foreach (BuildingSystem.PlacedBuilding built in BuildingSystem.Instance.GetPlacedBuildings())
                {
                    if (built == null || !string.Equals(built.buildingId, AnimalFarmSystem.LivestockPenBuildingId, StringComparison.OrdinalIgnoreCase)) continue;
                    farm.TryRegisterPen(built.instanceGuid, built.buildingId);
                    if (farm.TryGetPen(built.instanceGuid, out AnimalPenState pen) && pen?.slots != null) Pen(farm, pen, built.instanceGuid, number++);
                }
            }

            pens.sizeDelta = new Vector2(Barn.width, Mathf.Max(1f, number * PenHigh)) * dot;
            noPen.SetActive(number == 0);
            day = number == 0 ? string.Empty : WarehouseRules.Day((farm ? farm.GetCurrentGameDayIndex() : 0) + 1);
        }

        private void Pen(AnimalFarmSystem farm, AnimalPenState pen, string guid, int number)
        {
            Image row = Picture(pens, "Pen_" + (number + 1), "pen", 0f, number * PenHigh);
            Words(row.rectTransform, "Header", 15f, 1f, 112f, 13f, 10f, PixelUi.Cream).text = FarmAnimalsTabUiFormatRules.FormatPenHeader(number + 1, pen);
            for (int i = 0; i < pen.slots.Count; i++)
            {
                RectTransform stall = At(PixelUi.Node(row.transform, "Stall_" + (i + 1)), i * Stall, 0f, Stall, PenHigh);
                if (farm && ItemDatabase.TryGetAnimalDefinition(pen.slots[i]?.animalDefId, out AnimalFarmDefJson kind) && kind != null && pen.slots[i].phase != AnimalFarmSlotPhase.Empty) House(farm, stall, guid, i, pen.slots[i], kind, number * 4 + i);
                else Leave(stall, guid, i);
            }
        }

        private void Leave(RectTransform stall, string guid, int slot)
        {
            Words(stall, "Free", 8f, 36f, 162f, 14f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleCenter).text = WarehouseRules.Free;
            Press(stall, "Add", WarehouseRules.Add, PixelUi.Skin.Green, 38f, 88f, 102f, 22f, 10f, () => OpenChooser(guid, slot));
        }

        private void House(AnimalFarmSystem farm, RectTransform stall, string guid, int slot, AnimalFarmSlotState state, AnimalFarmDefJson kind, int nth)
        {
            string name = ItemDatabase.GetAnimalDisplayName(kind);
            int need = ItemDatabase.GetAnimalProductionGameDays(kind);
            bool ready = state.phase == AnimalFarmSlotPhase.ReadyToCollect, hungry = state.phase == AnimalFarmSlotPhase.IdleNeedsFeed;

            Sprite[] frames = WorldArt.Frames(WorldArtCatalog.Animal(kind.id));
            Image beast = PixelUi.Icon(stall, "Animal", frames is { Length: > 0 } ? frames[0] : null);
            beast.preserveAspect = false;
            if (beast.sprite)
            {
                Rect drawn = beast.sprite.rect;                                                     // it stands on its feet, wherever its picture ends
                At(beast, 44f, 83f, drawn.width, drawn.height).pivot = new Vector2(beast.sprite.pivot.x / drawn.width, beast.sprite.pivot.y / drawn.height);
                beasts.Add((beast, frames, nth * .37f));
            }

            if (hungry || ready)
            {
                Image thought = Picture(stall, ready ? "Gift" : "Wish", ready ? "gift" : "wish", 66f, 16f);
                Dress(Standing(thought.rectTransform, "Thing", 16f, 27f, 1f, 24f, 24f), ShopPlaceholderSprites.GetOrCreate(ready ? kind.productItemId : kind.feedItemId), 1f, 24f, 24f);
                gifts.Add((thought.rectTransform, thought.rectTransform.anchoredPosition, nth * .9f));
            }

            Words(stall, "Name", 101f, 17f, 66f, 13f, 10f, PixelUi.Cream).text = name;
            for (int i = 0; i < 3; i++) Picture(stall, "Heart_" + i, i < WarehouseRules.Hearts(state.affection) ? "heart-on" : "heart-off", 101f + i * 12f, 32f);
            Words(stall, "Bond", 140f, 31f, 29f, 12f, 10f, PixelUi.CreamSoft).text = WarehouseRules.Bond(state.affection);
            Words(stall, "State", 101f, 44f, 66f, 13f, 10f, ready ? new Color(1f, .85f, .48f) : hungry ? new Color(1f, .70f, .52f) : new Color(.74f, .95f, .60f)).text = WarehouseRules.State(state.phase, state.productionDaysAccumulated, need);
            for (int i = 0; i < need; i++) Picture(stall, "Pip_" + i, ready || i < state.productionDaysAccumulated ? "pip-on" : "pip-off", 101f + i * 11f, 57f);

            Press(stall, "Collect", WarehouseRules.Collect, ready ? PixelUi.Skin.Green : PixelUi.Skin.Grey, 12f, 88f, 74f, 22f, 10f, () =>
            {
                bool got = farm.TryCollectSlot(guid, slot, out int count);
                Tell(got ? WarehouseRules.Collected(ItemDatabase.GetItemDisplayName(kind.productItemId), count) : ready ? WarehouseRules.BagFull : WarehouseRules.NotReady, got);
            });
            Press(stall, "Remove", WarehouseRules.Remove, ready ? PixelUi.Skin.Grey : PixelUi.Skin.Wood, 90f, 88f, 74f, 22f, 10f, () =>
            {
                bool gone = farm.TryRemoveAnimalFromSlot(guid, slot);
                Tell(gone ? WarehouseRules.Left(name) : ready ? WarehouseRules.CollectFirst : WarehouseRules.BagFull, gone);
            });
        }

        private void Tell(string words, bool well)
        {
            Say(words, well);
            UIManager.Instance?.ShowPrompt(words);
            Muster();
        }

        // ---- a new animal ------------------------------------------------------------------------------------------------------------------

        private void OpenChooser(string guid, int slot)
        {
            CloseChooser();
            List<FarmAnimalsTabLivestockCandidateRules.LivestockCandidate> kinds = FarmAnimalsTabLivestockCandidateRules.CollectHeroBagLivestockCandidates();
            if (kinds.Count == 0)
            {
                Tell(WarehouseRules.NoAnimal, false);
                return;
            }

            Say(null);
            chooserPen = guid;
            chooserSlot = slot;
            Image dim = PixelUi.Box(page, "Chooser", PixelUi.Dim);
            At(dim, 23f, 41f, Wide - 46f, High - 64f);
            chooser = dim.gameObject;
            var beside = chooser.AddComponent<Button>();
            beside.transition = Selectable.Transition.None;
            beside.onClick.AddListener(() => { LetGo(); CloseChooser(); });

            Image board = Picture(dim.rectTransform, "Board", "choose", (Wide - 46f - ChooserWide) / 2f, 92f);
            board.raycastTarget = true;
            Words(board.rectTransform, "Title", 14f, 17f, ChooserWide - 28f, 16f, 15f, PixelUi.Ink, TextAnchor.MiddleCenter, true).text = WarehouseRules.Choose;
            Words(board.rectTransform, "From", 14f, 32f, ChooserWide - 28f, 12f, 10f, PixelUi.InkSoft, TextAnchor.MiddleCenter, true).text = WarehouseRules.FromBag;
            float left = (ChooserWide - kinds.Count * KindWide - (kinds.Count - 1) * KindGap) / 2f;
            for (int i = 0; i < kinds.Count; i++) Kind(board.rectTransform, kinds[i], left + i * (KindWide + KindGap), guid, slot);
            Press(board.rectTransform, "Cancel", WarehouseRules.Cancel, PixelUi.Skin.Wood, (ChooserWide - 90f) / 2f, 141f, 90f, 22f, 10f, CloseChooser);
        }

        private void Kind(RectTransform board, FarmAnimalsTabLivestockCandidateRules.LivestockCandidate kind, float x, string guid, int slot)
        {
            Image card = Picture(board, "Kind_" + kind.AnimalDefId, "kind", x, 46f);
            card.raycastTarget = true;
            var press = card.gameObject.AddComponent<Button>();
            press.targetGraphic = card;
            press.transition = Selectable.Transition.SpriteSwap;
            press.spriteState = new SpriteState { highlightedSprite = WarehousePictures.Get("kind-on"), pressedSprite = WarehousePictures.Get("kind-on") };
            press.onClick.AddListener(() =>
            {
                LetGo();
                bool moved = FarmAnimalsTabLivestockCandidateRules.TryAssignToSlot(guid, slot, kind.AnimalDefId, out string name);
                bool full = !moved && AnimalFarmSystem.Instance && AnimalFarmSystem.Instance.TryGetPen(guid, out AnimalPenState pen) && LivestockPenCapacityRules.IsPenFull(pen);
                Tell(moved ? WarehouseRules.Moved(name) : full ? WarehouseRules.PenFull : WarehouseRules.NoAnimal, moved);
            });

            Sprite[] frames = WorldArt.Frames(WorldArtCatalog.Animal(kind.AnimalDefId));
            Dress(Standing(card.rectTransform, "Animal", KindWide / 2f, 59f, 1f, 62f, 50f), frames is { Length: > 0 } ? frames[0] : null, 1f, 62f, 50f);
            Words(card.rectTransform, "Name", 3f, 63f, KindWide - 6f, 13f, 10f, PixelUi.Cream, TextAnchor.MiddleCenter).text = kind.DisplayName;
            Words(card.rectTransform, "Count", 3f, 75f, KindWide - 6f, 13f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleCenter).text = "x" + kind.BagCount;
        }

        private void CloseChooser()
        {
            if (!chooser) return;
            chooser.SetActive(false);
            Destroy(chooser);
            chooser = null;
        }

        private void MoveBarn()
        {
            foreach ((Image image, Sprite[] frames, float phase) in beasts) image.sprite = frames[(int)((age + phase) * 2.2f) % Mathf.Min(2, frames.Length)];
            foreach ((RectTransform node, Vector2 home, float phase) in gifts) node.anchoredPosition = home + new Vector2(0f, Mathf.Round(1.4f * Mathf.Sin(age * 3f + phase)) * dot);
            barnNote.text = Speaks ? said : day;
            barnNote.color = !Speaks ? PixelUi.CreamSoft : saidWell ? new Color(.74f, .95f, .60f) : new Color(1f, .70f, .52f);
        }
    }
}
