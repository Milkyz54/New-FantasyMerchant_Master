using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Lets the hero fell, dig up and cut the trees, rocks, logs and grass a zone is planted with. One of these looks after a whole
    /// zone: it knows where everything stands and offers [E] for the nearest thing in reach, so the hundreds of plants stay plain
    /// pictures. A felled tree leaves its stump, which still blocks; the rest is gone until it grows back.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SceneryGather : MonoBehaviour
    {
        public const string StumpId = "stump";
        private const float CellSize = 3f;
        // The first row of trees around a zone stands this far outside, where the hero sees it close by and cannot go.
        private const float BeyondEdge = 1.9f;
        private const float LookSeconds = .1f;
        private const float GrowSeconds = .5f;
        private const float ShakeSeconds = .22f;

        public sealed class Thing
        {
            public SpriteRenderer Art;
            public Collider2D Solid;
            public WorldArtLoop Sway;
            public Sprite Whole;
            public string Id;
            public SceneryKind Kind;
            public Vector2 Foot;
            /// <summary>Where the hero reaches for it: its foot, or a place in front when it stands where nobody can go.</summary>
            public Vector2 Spot;
            public bool Across;
            public bool Gone;
            /// <summary>Under something the player built or dug: not even the stump shows.</summary>
            public bool Buried;

            public bool Stands => !Gone && Art && Art.gameObject.activeInHierarchy;

            /// <summary>From a place to the edge of the foot.</summary>
            public float Away(Vector2 from) => Vector2.Distance(from, !Across && Solid && Solid.enabled ? (Vector2)Solid.bounds.ClosestPoint(new Vector3(from.x, from.y, Solid.bounds.center.z)) : Spot);
        }

        private readonly List<Thing> things = new();
        private readonly Dictionary<Vector2Int, List<Thing>> cells = new();
        private Transform hand;
        private Thing near, shaken;
        private float nextLook, nextGrow, shakenAt;
        private int seenDay = int.MinValue, seenStore = -1, seenBuilt;
        private bool offered, hinted, spoke;

        public IReadOnlyList<Thing> Things => things;

        /// <summary>Takes charge of everything below <paramref name="root"/> that can be gathered and stands in the zone or in the first row around it.</summary>
        public static SceneryGather Tend(Transform root, Rect area)
        {
            if (!root) return null;
            var keeper = root.TryGetComponent<SceneryGather>(out var known) ? known : root.gameObject.AddComponent<SceneryGather>();
            keeper.Collect(area);
            return keeper;
        }

        private void Collect(Rect area)
        {
            things.Clear();
            cells.Clear();
            Rect wide = Rect.MinMaxRect(area.xMin - BeyondEdge, area.yMin - BeyondEdge, area.xMax + BeyondEdge, area.yMax + BeyondEdge);
            foreach (SpriteRenderer art in GetComponentsInChildren<SpriteRenderer>(true))
            {
                // A shadow wears the same picture, and a gather node's picture belongs to the node.
                if (!art.sprite || art.transform.parent && art.transform.parent.name == WorldShade.ChildName || art.name == WorldArt.ChildName) continue;
                if (!SceneryGatherRules.TryKind(art.sprite.name, out SceneryKind kind) || Landmark(art.name) || !wide.Contains(art.transform.position)) continue;
                string id = art.sprite.name;
                int dash = id.LastIndexOf('-');
                var thing = new Thing
                {
                    Art = art, Kind = kind, Whole = art.sprite, Id = dash > 0 ? id.Substring(0, dash) : id, Foot = art.transform.position,
                    Solid = art.GetComponent<Collider2D>(), Sway = art.GetComponent<WorldArtLoop>(),
                };
                thing.Spot = new Vector2(Mathf.Clamp(thing.Foot.x, area.xMin, area.xMax), Mathf.Clamp(thing.Foot.y, area.yMin, area.yMax));
                thing.Across = thing.Spot != thing.Foot;
                things.Add(thing);
                var cell = Vector2Int.FloorToInt(thing.Spot / CellSize);
                if (!cells.TryGetValue(cell, out List<Thing> list)) cells[cell] = list = new List<Thing>();
                list.Add(thing);
            }
            seenDay = int.MinValue;
            // Out of the way at once, and not only after the first look around: whoever comes back to where a rock was must not be set down in it.
            foreach (Thing thing in things)
                if (FarmGatherDepletionStore.TryGetDepletedDay(Book, Page(thing), out _)) Show(thing, false);
        }

        /// <summary>For what stands in a gap the hero does not fit into: it is reached for from <paramref name="spot"/>, a step in front.</summary>
        public void ReachFrom(Transform plant, Vector2 spot)
        {
            Thing thing = things.Find(t => t.Art && t.Art.transform == plant);
            if (thing == null) return;
            thing.Spot = spot;
            thing.Across = true;
        }

        private static bool Landmark(string name) => name.StartsWith("Shrine", System.StringComparison.Ordinal) || name.StartsWith("Spring", System.StringComparison.Ordinal);

        private void OnDisable() => Offer(null);

        private void Update()
        {
            if (shaken != null) Shake();
            if (Time.unscaledTime >= nextGrow)
            {
                nextGrow = Time.unscaledTime + GrowSeconds;
                Grow();
            }
            if (Time.unscaledTime < nextLook) return;
            nextLook = Time.unscaledTime + LookSeconds;
            Transform hero = PlayerStats.Instance ? PlayerStats.Instance.transform : null;
            Offer(hero ? Nearest(hero.position) : null);
        }

        // ------------------------------------------------------------------ what is in reach

        /// <summary>The thing the hero would work on here: what the tool in hand is for comes first, grass last.</summary>
        public Thing Nearest(Vector2 hero)
        {
            Thing best = null;
            float least = float.MaxValue;
            string tool = FarmToolSystem.ResolveEquippedToolId();
            Vector2Int middle = Vector2Int.FloorToInt(hero / CellSize);
            for (int x = -1; x <= 1; x++)
                for (int y = -1; y <= 1; y++)
                {
                    if (!cells.TryGetValue(middle + new Vector2Int(x, y), out List<Thing> list)) continue;
                    foreach (Thing thing in list)
                    {
                        if (!thing.Stands) continue;
                        float away = thing.Away(hero);
                        if (away > SceneryGatherRules.Reach) continue;
                        if (!Fits(tool, thing)) away += thing.Kind == SceneryKind.Grass ? 20f : 10f;
                        if (away >= least) continue;
                        least = away;
                        best = thing;
                    }
                }
            return best;
        }

        private static FarmGatherSpec Node(Thing thing) => FarmGatherRules.GetSpec(SceneryGatherRules.NodeKind(thing.Kind));

        private static bool Fits(string tool, Thing thing) => !string.IsNullOrWhiteSpace(tool) && FarmToolEquipRules.IsSameTool(tool, Node(thing).RequiredToolId);

        private void Offer(Thing thing)
        {
            bool fits = thing != null && Fits(FarmToolSystem.ResolveEquippedToolId(), thing);
            // Without the right tool grass says nothing at all: it is everywhere.
            if (thing != null && !fits && thing.Kind == SceneryKind.Grass) thing = null;
            InteractionManager hub = InteractionManager.Instance;
            if (thing == null)
            {
                near = null;
                if (offered && hub) hub.UnregisterCandidate(this);
                if (offered && spoke) UIManager.Instance?.ShowPrompt(string.Empty);
                offered = spoke = false;
                return;
            }
            if (!hub) return;
            if (near == thing && offered && fits == hinted) return;
            near = thing;
            hinted = fits;
            if (!hand)
            {
                hand = new GameObject("GatherHere").transform;
                hand.SetParent(transform, false);
            }
            hand.position = thing.Foot + Vector2.up * .5f;
            hub.RegisterCandidate(this, hand, CanWork, Work, SceneryGatherRules.Priority, "E", Node(thing).ActionVerb);
            // The sign with the key only shows with the tool in hand, or a walk through the woods would be full of them.
            if (!fits) InteractionHintRegistry.Unregister(this);
            offered = true;
        }

        private bool CanWork() => near != null && near.Stands;

        // ------------------------------------------------------------------ one stroke

        /// <summary>What [E] does: one stroke with the tool at the thing in reach.</summary>
        public void Work()
        {
            Thing thing = near;
            if (thing == null || !thing.Stands) return;
            FarmGatherSpec node = Node(thing);
            SceneryGatherSpec spec = SceneryGatherRules.Spec(thing.Kind);
            string toolName = ItemDatabase.GetItemDisplayName(node.RequiredToolId), verb = node.ActionVerb.ToLowerInvariant();
            switch (FarmToolSystem.ResolveEquippedGatherOutcome(node.RequiredToolId))
            {
                case FarmGatherOutcome.NoTool:
                    Say($"Equip {toolName} first (right-click it in bag)");
                    return;
                case FarmGatherOutcome.WrongTool:
                    Say($"Need {toolName} equipped to {verb}");
                    return;
                case FarmGatherOutcome.ToolBroken:
                    Say($"{toolName} is broken — repair it");
                    return;
            }
            if (!ActiveFarmStaminaBridge.CanAfford(spec.StaminaPerPress))
            {
                Say($"Too tired to {verb}");
                return;
            }

            string toolId = FarmToolSystem.ResolveEquippedToolId();
            int left = FarmGatherDepletionStore.Remaining(Book, Page(thing), spec.Presses) - 1;
            string gathered = null;
            int haul = 0;
            if (left <= 0)
            {
                int quantity = FarmGatherRareDropRules.ResolveQuantity(toolId, spec.Items, Random.value);
                if (!FarmPlotHeroBagBridge.AddHarvest(node.OutputItemId, quantity))
                {
                    Say("Bag is full");
                    return;
                }
                haul = quantity;
                gathered = $"Gathered {quantity} {ItemDatabase.GetItemDisplayName(node.OutputItemId)}";
                if (FarmGatherRareDropRules.TryRollBonus(toolId, Random.value, out string bonusId) && FarmPlotHeroBagBridge.AddHarvest(bonusId, 1))
                    gathered += $" and 1 {ItemDatabase.GetItemDisplayName(bonusId)}";
            }
            ActiveFarmStaminaBridge.Spend(spec.StaminaPerPress);
            FarmToolDurabilityWearBridge.ApplyWear(toolId, node.DurabilityCost);

            Vector2 hero = PlayerStats.Instance ? (Vector2)PlayerStats.Instance.transform.position : thing.Foot + Vector2.left;
            float side = thing.Foot.x >= hero.x ? 1f : -1f;
            float blow = HeroWork.With(toolId, thing.Foot);
            SceneryGatherEffect.Chips(transform, thing, side, blow);
            if (left > 0)
            {
                FarmGatherDepletionStore.RecordPartial(Book, Page(thing), left);
                Still();
                shaken = thing;
                shakenAt = Time.time + blow;
                return;
            }
            Still();
            if (thing.Kind == SceneryKind.Tree) SceneryGatherEffect.Topple(transform, thing, side, blow);
            else SceneryGatherEffect.Rest(transform, thing, blow);
            // A tree gives its wood where it comes down.
            SceneryGatherEffect.Haul(gameObject, node.OutputItemId, thing.Foot, side, haul, blow + (thing.Kind == SceneryKind.Tree ? SceneryGatherEffect.FallSeconds : 0f));
            FarmGatherDepletionStore.MarkDepleted(Book, Page(thing), Today());
            Show(thing, false);
            Say(gathered);
            nextLook = 0f;
        }

        private void Say(string words)
        {
            spoke = true;
            UIManager.Instance?.ShowPrompt(words);
        }

        private void Shake()
        {
            float since = Time.time - shakenAt;
            if (since < 0f) return;                                           // the tool is still on its way
            if (since >= ShakeSeconds || !shaken.Art) { Still(); return; }
            float push = Mathf.Sin(since * 60f) * .07f * (1f - since / ShakeSeconds);
            shaken.Art.transform.position = new Vector3(shaken.Foot.x + push, shaken.Foot.y, shaken.Art.transform.position.z);
        }

        private void Still()
        {
            if (shaken != null && shaken.Art) shaken.Art.transform.position = new Vector3(shaken.Foot.x, shaken.Foot.y, shaken.Art.transform.position.z);
            shaken = null;
        }

        // ------------------------------------------------------------------ gone and grown back

        // The store rounds places to whole units; plants stand closer than that, so theirs are written down ten times as large.
        private string Book => gameObject.scene.name + "~";

        private static Vector3 Page(Thing thing) => thing.Foot * 10f;

        private static int Today() => DailyCycleSystem.Instance ? DailyCycleSystem.Instance.TotalDaysElapsed : 0;

        /// <summary>
        /// After a night, once a save has been read, or when something was built, dug or cleared away: brings back what has had its days
        /// and takes away what is still felled. Nothing grows on ground in use; there the days only start once it is free again.
        /// </summary>
        private void Grow()
        {
            int day = Today();
            int mark = BuiltGround.Mark();
            if (day == seenDay && FarmGatherDepletionStore.Version == seenStore && mark == seenBuilt) return;
            Physics2D.SyncTransforms();
            bool waiting = false;
            List<Rect> built = BuiltGround.In(gameObject.scene);
            foreach (Thing thing in things)
            {
                bool gone = FarmGatherDepletionStore.TryGetDepletedDay(Book, Page(thing), out int felled);
                bool was = thing.Buried;
                thing.Buried = BuiltGround.Covers(built, thing.Foot, BuiltGround.MarginOf(thing.Kind, !gone));
                if (thing.Buried)
                {
                    if (!gone || felled != day) FarmGatherDepletionStore.MarkDepleted(Book, Page(thing), day);
                    gone = true;
                }
                else if (gone && day - felled >= SceneryGatherRules.Spec(thing.Kind).RespawnDays)
                {
                    // Nothing grows up through the hero.
                    if (thing.Gone && HeroStandsIn(thing)) { waiting = true; continue; }
                    FarmGatherDepletionStore.ClearDepleted(Book, Page(thing));
                    gone = false;
                }
                if (gone != thing.Gone || was != thing.Buried) Show(thing, !gone);
            }
            seenDay = waiting ? int.MinValue : day;
            seenStore = FarmGatherDepletionStore.Version;
            seenBuilt = mark;
        }

        /// <summary>True for what is left of a felled tree: in the hero's way, but not in the way of a hoe.</summary>
        public static bool IsStump(Collider2D solid)
        {
            foreach (SceneryGather keeper in FindObjectsByType<SceneryGather>(FindObjectsSortMode.None))
                foreach (Thing thing in keeper.things)
                    if (thing.Gone && thing.Solid == solid) return true;
            return false;
        }

        private static bool HeroStandsIn(Thing thing) =>
            thing.Solid && !thing.Solid.enabled && PlayerStats.Instance && ((Vector2)PlayerStats.Instance.transform.position - thing.Foot).sqrMagnitude < 2.6f;

        private static void Show(Thing thing, bool whole)
        {
            thing.Gone = !whole;
            if (!thing.Art) return;
            bool stump = !whole && !thing.Buried && thing.Kind == SceneryKind.Tree && WorldArt.Has(StumpId);
            if (thing.Sway) thing.Sway.enabled = whole;
            if (thing.Solid) thing.Solid.enabled = whole || stump;
            thing.Art.enabled = whole || stump;
            thing.Art.sprite = stump ? WorldArt.Get(StumpId) : thing.Whole;
            WorldShade.Under(thing.Art, stump ? StumpId : whole ? thing.Id : null);
        }
    }
}
