using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Running water on painted ground: banks nobody walks through, timber bridges over them, and falls over terrace walls.</summary>
    public static class WorldStream
    {
        /// <summary>How wide and deep a bridge's deck is.</summary>
        public static readonly Vector2 Deck = new(4.8f, 2.2f);

        public static bool OnDeck(Vector2 point, float margin, Vector2[] decks)
        {
            foreach (Vector2 deck in decks)
                if (Mathf.Abs(point.x - deck.x) < Deck.x * .5f + margin && Mathf.Abs(point.y - deck.y) < Deck.y * .5f + margin) return true;
            return false;
        }

        /// <summary>Makes a stream solid, open under its bridges, so the hero can cross there and nowhere else.</summary>
        public static void Bank(Transform layer, WorldPath stream, Vector2[] decks)
        {
            WorldCurrent.Run(layer, stream);
            for (int i = 0; i < stream.Line.Count; i++)
            {
                Vector2 p = stream.Line[i];
                if (!OnDeck(p, -.1f, decks)) Solid(layer, "Brook", p, new Vector2(1.5f, .7f));
                if (i % 5 == 2 && !OnDeck(p, .3f, decks))
                    WorldArtLoop.Play(WorldArt.Place(layer, "Eddy" + p, "ripple", p, WorldArt.Path + 3), "ripple", 4f, i * .7f);
            }
        }

        public static void Bridge(Transform layer, Vector2 centre)
        {
            SpriteRenderer deck = WorldArt.Place(layer, "Deck" + centre, "bridge", centre, WorldArt.Flat);
            if (deck)
            {
                deck.name = "TimberDeck";
                deck.gameObject.tag = WorldMovementTagDefinitions.Bridge;
            }
            // The near rail stands in front of whoever crosses.
            SpriteRenderer rail = WorldArt.Place(layer, "Rail" + centre, "bridge_rail", centre + Vector2.down * (Deck.y * .5f + .1f));
            if (rail) rail.name = "TimberRail";
            for (int side = -1; side <= 1; side += 2)
                Solid(layer, "RailBlock", centre + Vector2.up * side * (Deck.y * .5f + .1f), new Vector2(2.6f, .16f));
        }

        /// <summary>White water over a terrace wall.</summary>
        public static void Cascade(Transform layer, WorldTerraces land, int wall, float x)
        {
            var foot = new Vector2(x, land.RimAt(wall, x) - WorldTerraces.WallHeight - .1f);
            WorldFlow.Pour(WorldArt.Place(layer, "Cascade" + wall, "cascade", foot), 34f, 90f, 9f);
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
