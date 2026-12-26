using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Running water on painted ground: banks nobody walks through, timber bridges over them, and falls over terrace walls.</summary>
    public static class WorldStream
    {
        /// <summary>How wide and deep a bridge's deck is.</summary>
        public static readonly Vector2 Deck = new(4.8f, 2.2f);

        /// <summary>
        /// Where what is solid begins above and below the middle of a deck. The hero is held by a circle round their middle (as wide as
        /// <see cref="WorldMovementBlockingRules.ResolveBodyRadius"/> says), half a unit above the feet one sees: so the feet, not the middle,
        /// have the whole breadth of the planks.
        /// </summary>
        public const float Over = 1f + Feet + Body, Under = 1f - Feet + Body;
        private const float Feet = .5f, Body = .5f;

        /// <summary>How far beside a bridge's opening somebody may walk and still be led onto it.</summary>
        private const float Led = .7f;

        private static readonly List<Transform> Crossings = new();

        /// <summary>How fast falls pour in the zones: half as fast as water would, which is restful to look at.</summary>
        public const float Gentle = .5f;

        public static bool OnDeck(Vector2 point, float margin, Vector2[] decks)
        {
            foreach (Vector2 deck in decks)
                if (Mathf.Abs(point.x - deck.x) < Deck.x * .5f + margin && Mathf.Abs(point.y - deck.y) < Deck.y * .5f + margin) return true;
            return false;
        }

        private static readonly Vector2 Water = new(1.5f, .7f);

        /// <summary>Makes a stream solid, open under its bridges, so the hero can cross there and nowhere else.</summary>
        public static void Bank(Transform layer, WorldPath stream, Vector2[] decks)
        {
            WorldCurrent.Run(layer, stream);
            for (int i = 0; i < stream.Line.Count; i++)
            {
                (float low, float high) = Beside(stream.Line[i], decks);
                if (high > low) Solid(layer, "Brook", new Vector2(stream.Line[i].x, (low + high) * .5f), new Vector2(Water.x, high - low));
            }
        }

        /// <summary>
        /// How far down and up the water at this point of a stream is solid. A piece that reached up onto a deck held whoever crossed there fast
        /// in the middle of nothing (owner 2026-12-26), so it ends where the bridge's rail stands.
        /// </summary>
        public static (float low, float high) Beside(Vector2 point, Vector2[] decks)
        {
            float low = point.y - Water.y * .5f, high = point.y + Water.y * .5f;
            foreach (Vector2 deck in decks)
            {
                if (Mathf.Abs(point.x - deck.x) >= (Deck.x + Water.x) * .5f) continue;
                if (point.y >= deck.y) low = Mathf.Max(low, deck.y + Over);
                else high = Mathf.Min(high, deck.y - Under);
            }
            return (low, high);
        }

        /// <summary>
        /// Whoever walks straight over a bridge a little too far to one side would stand still at the end of its rail, or where a wall beside it
        /// bends closer. They are led towards the middle of the planks instead, as fast as they walk, until the way is free. Anywhere else
        /// nothing changes.
        /// </summary>
        public static Vector2 Lead(Vector2 from, Vector2 to)
        {
            float step = Mathf.Abs(to.x - from.x);
            if (step <= Mathf.Abs(to.y - from.y)) return from;
            for (int i = Crossings.Count - 1; i >= 0; i--)
            {
                if (!Crossings[i])
                {
                    Crossings.RemoveAt(i);
                    continue;
                }
                Vector2 off = from - (Vector2)Crossings[i].position;
                if (Mathf.Abs(off.x) > Deck.x * .5f + Led) continue;
                float aside = Feet - off.y;
                if (Mathf.Abs(aside) <= 1f + Led) return from + Vector2.up * Mathf.Clamp(aside, -step, step);
            }
            return from;
        }

        public static void Bridge(Transform layer, Vector2 centre)
        {
            SpriteRenderer deck = WorldArt.Place(layer, "Deck" + centre, "bridge", centre, WorldArt.Flat);
            if (deck)
            {
                deck.name = "TimberDeck";
                deck.gameObject.tag = WorldMovementTagDefinitions.Bridge;
                if (!Crossings.Contains(deck.transform)) Crossings.Add(deck.transform);
            }
            // The near rail stands in front of whoever crosses.
            SpriteRenderer rail = WorldArt.Place(layer, "Rail" + centre, "bridge_rail", centre + Vector2.down * (Deck.y * .5f + .1f));
            if (rail) rail.name = "TimberRail";
            Solid(layer, "RailBlock", centre + Vector2.up * (Over + .08f), new Vector2(2.6f, .16f));
            Solid(layer, "RailBlock", centre + Vector2.down * (Under + .08f), new Vector2(2.6f, .16f));
        }

        /// <summary>White water over a terrace wall.</summary>
        public static void Cascade(Transform layer, WorldTerraces land, int wall, float x)
        {
            var foot = new Vector2(x, land.RimAt(wall, x) - WorldTerraces.WallHeight - .1f);
            WorldFlow.Pour(WorldArt.Place(layer, "Cascade" + wall, "cascade", foot), 34f, 90f, 9f, Gentle);
            WorldArtLoop.Play(WorldArt.Place(layer, "CascadeRing" + wall, "ripple", foot + Vector2.down * .3f, WorldArt.Path + 3), "ripple", 5f, x);
        }

        public static void Solid(Transform layer, string name, Vector2 centre, Vector2 size)
        {
            var node = new GameObject(name);
            node.transform.SetParent(layer, false);
            node.transform.position = centre;
            WorldArt.Block(node, size, Vector2.zero);
        }
    }
}
