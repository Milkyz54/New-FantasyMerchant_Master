using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// The great gates between the zones: a ruined castle over the dungeon, a water temple for the lake, an exhibition hall for the
    /// market and a tunnel of living trees for the forest. The building stands behind the spot where E is pressed, its water, fire
    /// and flags move, and the view steps back when the hero comes near so that all of it can be seen. The gate object keeps its
    /// own place, trigger and script; this only draws and blocks.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ZoneGate : MonoBehaviour
    {
        /// <summary>From the middle of the spot where it is used up to the building's foot.</summary>
        public const float StepUp = 1.15f;
        public const string PartName = "Moving", WallName = "LandmarkWalls";
        private const float PartFps = 7f, SeenAhead = 5.5f;

        private readonly struct Build
        {
            public readonly Vector2 Size, Walls;
            public Build(Vector2 size, Vector2 walls) { Size = size; Walls = walls; }
        }

        // Width and height of what is drawn, and the ground plan nobody can walk through; the way home is open between its posts.
        private static readonly Dictionary<string, Build> Builds = new(StringComparer.Ordinal)
        {
            ["gate_dungeon"] = new(new(13f, 9.8f), new(12.2f, 6f)),
            ["gate_forest"] = new(new(11.2f, 9.4f), new(10f, 5.6f)),
            ["gate_lake"] = new(new(11f, 7.6f), new(10.4f, 3.6f)),
            ["gate_market"] = new(new(11.4f, 9.2f), new(11.2f, 5.6f)),
            ["gate_home"] = new(new(5f, 5.4f), Vector2.zero),
        };

        /// <summary>The two stone posts of the arch home: their size, and how far their middle is from the middle of the way.</summary>
        public static readonly Vector2 Post = new(1.05f, .55f);
        public const float PostAside = 1.6f;

        private Build build;
        private Vector2 stands;
        private float half, foot, top;
        private Transform hero;
        private GameObject walls, otherPost;
        private float nextLook;

        public static Vector2 Solid(string art) => Builds.TryGetValue(art, out Build it) ? it.Walls : Vector2.zero;

        /// <summary>True where the building stands or hides the land behind it, and on the open ground before it.</summary>
        public static bool Covers(string art, Vector2 use, Vector2 point, float margin = .5f) => Builds.TryGetValue(art, out Build it)
            && Mathf.Abs(point.x - use.x) < it.Size.x * .5f + margin && point.y > use.y - ZoneReturnAnchorRules.GateClearance - .8f && point.y < use.y + StepUp + it.Size.y - .8f;

        /// <summary>Builds the gate behind this object. False when it is no gate, or its picture is missing and the square stays.</summary>
        public static bool Raise(GameObject host, string art)
        {
            if (!host || !Builds.TryGetValue(art, out Build it) || !WorldArt.Has(art)) return false;
            Vector2 at = (Vector2)host.transform.position + Vector2.up * StepUp;
            WorldArtSkin skin = WorldArt.StandAt(host, art, at);
            skin.Turns = false;
            for (int i = 0; WorldArt.Has("part_" + art + i); i++)
            {
                // A hair lower than the building, so that it is drawn over it and still behind whoever stands in front.
                SpriteRenderer part = WorldArt.Place(skin.transform, PartName + i, "part_" + art + i, at + Vector2.down * .002f);
                WorldArtLoop.Play(part, "part_" + art + i, PartFps);
            }
            ZoneGate gate = host.TryGetComponent<ZoneGate>(out var known) ? known : host.AddComponent<ZoneGate>();
            gate.build = it;
            gate.Settle();
            return true;
        }

        // Nothing that belongs to a warp may block the hero (WorldMovementWarpWalkableRules), so the walls stand beside it as an object
        // of their own and follow it when the zone puts the gate in its place.
        private void Settle()
        {
            stands = transform.position;
            half = build.Size.x * .5f;
            foot = stands.y + StepUp;
            top = foot + build.Size.y;
            bool arch = build.Walls == Vector2.zero;
            Vector2 size = arch ? Post : build.Walls;
            Stand(ref walls, size, arch ? -PostAside : 0f);
            if (arch) Stand(ref otherPost, size, PostAside);
        }

        private void Stand(ref GameObject wall, Vector2 size, float aside)
        {
            if (!wall)
            {
                wall = new GameObject(WallName);
                if (transform.parent) wall.transform.SetParent(transform.parent, false);
                else UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(wall, gameObject.scene);
            }
            wall.transform.position = new Vector3(stands.x, foot, 0f);
            WorldArt.Block(wall, size, new Vector2(aside, size.y * .5f));
        }

        private void OnDestroy()
        {
            if (walls) Destroy(walls);
            if (otherPost) Destroy(otherPost);
        }

        private void Update()
        {
            if (Time.unscaledTime >= nextLook || !hero)
            {
                nextLook = Time.unscaledTime + 1f;
                hero = null;
                foreach (GameObject one in GameObject.FindGameObjectsWithTag("Player"))
                    if (one.scene == gameObject.scene) hero = one.transform;
            }
            if (((Vector2)transform.position - stands).sqrMagnitude > 1e-4f || walls && ((Vector2)walls.transform.position - new Vector2(stands.x, foot)).sqrMagnitude > 1e-4f) Settle();
            if (!hero || top <= foot) return;
            Vector2 at = hero.position;
            if (Mathf.Abs(at.x - transform.position.x) < half + .6f && at.y < foot + .4f && at.y > foot - SeenAhead) CameraFollow2D.StepBack(top);
        }
    }
}
