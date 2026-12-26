using System;
using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sounds
{
    /// <summary>
    /// What is done in the game, and how it sounds (owner 2026-12-26: blows on monsters, roars, and whatever else ought to be heard). The pictures
    /// tell it here at the moment they begin to show something; a blow and the cry over it are heard when it lands, not when the key is pressed.
    /// Only to be heard: nothing in the game depends on it.
    /// </summary>
    public static class SoundDeeds
    {
        /// <summary>A cry follows the blow after so many seconds.</summary>
        public const float CryAfter = .03f;
        private const float ReelEvery = .42f, FaintEvery = 6f;

        private sealed class Due
        {
            public string Id;
            public Vector2 At;
            public float When, Loud, Pitch;
            public int Told;
            public bool Piece, Cry, Work, Pick;
            public bool Now => Told == Time.frameCount;
        }

        private static readonly List<Due> due = new();
        private static readonly System.Random dice = new();
        private static float nextReel, nextFaint;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget()
        {
            due.Clear();
            nextReel = nextFaint = 0f;
        }

        /// <summary>How many noises still wait for their moment; for tests.</summary>
        public static int Waiting => due.Count;

        /// <summary>Lets a noise be heard at a place after so many seconds of the game, which stand still while the game does.</summary>
        public static void Soon(string id, Vector2 at, float after = 0f, float loud = 1f, float pitch = 1f) => Put(id, at, after, loud, pitch);

        private static Due Put(string id, Vector2 at, float after, float loud, float pitch)
        {
            var one = new Due { Id = id, At = at, When = Time.time + Mathf.Max(0f, after), Loud = loud, Pitch = pitch, Told = Time.frameCount };
            if (Application.isPlaying && id != null) due.Add(one);
            return one;
        }

        private static void Tune(string piece, float after) => Put(piece, default, after, 1f, 1f).Piece = true;

        /// <summary>A little higher or lower every time, so that the same blow twice is not the same noise twice.</summary>
        private static float About(float pitch, float by = .05f) => pitch * (1f + by * (2f * (float)dice.NextDouble() - 1f));

        internal static void Update()
        {
            while (Ripe() is { } one)
            {
                due.Remove(one);
                if (one.Piece) SoundHost.Piece(one.Id);
                else SoundHost.NoiseAt(one.Id, one.At, one.Loud, one.Pitch);
            }
        }

        // After a slow frame several are late at once. A cry is written down before the blow it belongs to, and still comes after it.
        private static Due Ripe()
        {
            Due first = null;
            foreach (Due one in due)
                if (Time.time >= one.When && (first == null || one.When < first.When)) first = one;
            return first;
        }

        // ---- fights ------------------------------------------------------------------------------------------------------------------------------
        /// <summary>A hero strikes: the weapon goes through the air when its light begins, and meets the foe when it lands.</summary>
        public static void Blow(string hero, bool great, Vector2 from, Vector2 foe, bool meets, float light, float lands)
        {
            Put("swing_" + hero, from, light - .03f, great ? 1f : .8f, About(great ? .9f : 1f));
            if (meets) Put("hit_" + hero, foe, lands, 1f, About(great ? .92f : 1f));
            if (meets && great) Put("great", foe, lands, 1f, 1f);
            // Whoever cried out in this frame was struck by this blow, and it has yet to land.
            foreach (Due one in due)
                if (one.Cry && one.Now) one.When = Time.time + lands + CryAfter;
        }

        /// <summary>Somebody shows their face of pain.</summary>
        public static void Struck(string picture, Vector2 at)
        {
            if (SoundNames.Pain(picture) is { } cry) Put(cry, at, 0f, .85f, About(1f, .07f)).Cry = true;
        }

        /// <summary>A monster or a boss is beaten.</summary>
        public static void Beaten(string picture, Vector2 at)
        {
            due.RemoveAll(one => one.Cry && one.Now && one.Id == SoundNames.Pain(picture));          // the last cry is enough
            foreach (string id in SoundNames.End(picture)) Put(id, at, 0f, 1f, SoundNames.IsBoss(picture) ? .84f : About(1f, .04f)).Cry = true;
            if (SoundNames.IsBoss(picture)) Tune("victory", .9f);
        }

        /// <summary>A boss or the lender roars, or brings its fist down.</summary>
        public static void Acts(string picture, WorldAct what, Vector2 at)
        {
            if (what == WorldAct.Roar) Put(SoundNames.Roar(picture), at, .05f, 1f, About(1f, .03f));
            else if (what == WorldAct.Strike) Put("slam", at, .08f, SoundNames.IsGiant(picture) ? 1f : .6f, About(SoundNames.IsGiant(picture) ? .92f : 1.15f));
        }

        /// <summary>The hero is hurt by a blow, a trap or a burning floor, or falls.</summary>
        public static void Hurt(Vector2 at, bool falls)
        {
            Put("hurt", at, .02f, 1f, About(1f));
            if (!falls || Time.unscaledTime < nextFaint) return;
            nextFaint = Time.unscaledTime + FaintEvery;
            Tune("faint", .35f);
        }

        // ---- work --------------------------------------------------------------------------------------------------------------------------------
        /// <summary>The hero's hands do something; it takes effect after so many seconds.</summary>
        public static void Works(WorldToil how, string thing, Vector2 at, float after)
        {
            switch (how)
            {
                case WorldToil.Feed:
                    for (int bite = 0; bite < 3; bite++) Put("eat", at, after + .3f * bite, .8f, About(1.05f));
                    Put(SoundCreatures.VoiceNear(at), at, after + 1.15f, .8f, 1f);
                    break;
                case WorldToil.Stroke:
                    Put(SoundCreatures.VoiceNear(at), at, after + .35f, .9f, 1f);
                    break;
                default:
                    if (SoundNames.Toil(how, thing, FarmTileAt(at)) is not { } id) break;
                    due.RemoveAll(one => one.Pick && one.Now);
                    Put(id, at, after, 1f, About(1f)).Work = true;
                    break;
            }
        }

        /// <summary>Something goes into a bag. Whoever has just worked for it has heard that already.</summary>
        public static void PicksUp()
        {
            if (!due.Exists(one => one.Work && one.Now)) Put("pickup", SoundHost.Ear, .04f, 1f, 1f).Pick = true;
        }

        // The same shovel breaks stones and fills up a bed.
        private static bool FarmTileAt(Vector2 at)
        {
            foreach (Farm.WorldFarmTile tile in UnityEngine.Object.FindObjectsByType<Farm.WorldFarmTile>(FindObjectsSortMode.None))
                if (((Vector2)tile.transform.position - at).sqrMagnitude < .36f) return true;
            return false;
        }

        /// <summary>The line is thrown, the float lands, something bites, gets away or is pulled out.</summary>
        public static void Fishes(string what, Vector2 at, float after = 0f) => Put(what, at, after, 1f, About(1f, .04f));

        /// <summary>The reel turns as long as the fish pulls. May be told every frame.</summary>
        public static void Reels(Vector2 at)
        {
            if (Time.time < nextReel && nextReel - Time.time <= ReelEvery) return;
            nextReel = Time.time + ReelEvery;
            Put("reel", at, 0f, .9f, About(1f, .08f));
        }

        // ---- things ------------------------------------------------------------------------------------------------------------------------------
        /// <summary>The lid of a chest goes up, and there is something in it.</summary>
        public static void Chest(Vector2 at)
        {
            Put("chest", at, .15f, 1f, 1f);
            Tune("found", .55f);
        }

        /// <summary>Something is eaten, or drunk out of a mug, a glass or a bottle.</summary>
        public static void Eats(string itemId)
        {
            if (SoundNames.IsDrink(itemId)) Put("drink", SoundHost.Ear, 0f, 1f, 1f);
            else
                for (int bite = 0; bite < 2; bite++) Put("eat", SoundHost.Ear, .26f * bite, 1f, About(1f));
        }

        /// <summary>Something new has been made at a workstation.</summary>
        public static void Makes(bool food)
        {
            if (food)
            {
                Put("bubbles", SoundHost.Ear, 0f, 1f, 1f);
                return;
            }
            for (int i = 0; i < 2; i++) Put("hammer", SoundHost.Ear, .16f * i, .9f, About(1f, .04f));
            Put("anvil", SoundHost.Ear, .34f, .9f, 1f);
        }

        /// <summary>Walls are struck and come down.</summary>
        public static void Crumbles(Vector2 at) => Put("crumble", at, 0f, .9f, About(1f));

        /// <summary>Something has been built.</summary>
        public static void Builds()
        {
            for (int i = 0; i < 3; i++) Put("hammer", SoundHost.Ear, .17f * i, .9f, About(1f, .04f));
            Put("set_down", SoundHost.Ear, .55f, 1f, .9f);
        }
    }
}
