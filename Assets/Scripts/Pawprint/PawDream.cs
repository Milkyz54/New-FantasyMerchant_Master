using System;
using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// Tansy's dream: a pier without fog where everything is as large as it is for a kitten, the names that she keeps so that nobody else has to, and the
    /// ninth bell. Nothing in it can go wrong, only take longer; and whoever wakes up in between comes back into the same room.
    /// </summary>
    public static class PawDream
    {
        /// <summary>The cats on the stair of names, in the order in which their names stand there.</summary>
        public static readonly string[] Stair = { PawPeople.Purl, PawPeople.Thimble, PawPeople.Biscuit, PawPeople.Kitten, PawPeople.Oar, PawPeople.Kettle, PawPeople.Smudge, PawPeople.Sal };

        /// <summary>How each of them stands on the stair, so that a shadow is enough to know them.</summary>
        public static string Pose(string who) => who switch { PawPeople.Purl or PawPeople.Kettle => "_back", PawPeople.Thimble => "_sleep", PawPeople.Biscuit or PawPeople.Smudge => "_sit", PawPeople.Kitten => "_glad", PawPeople.Oar => "_side", _ => "" };

        /// <summary>Where the three boxes begin and where they belong, from the middle of the room; the bell hangs over the last one.</summary>
        public static readonly Vector2[] Boxes = { new(-4.6f, -1.2f), new(-.6f, -2.2f), new(-2.8f, -2.4f) }, Marks = { new(2.6f, -1.1f), new(3.9f, -1.1f), new(5.2f, -1.1f) };
        // Boxes stand a little closer than they are wide, so that one next to its mark is not stopped by the box on the mark beside it.
        private const float Half = .62f, Beside = .84f;

        private static PawHarbor Town => PawHarbor.Live;

        public static IEnumerator Go()
        {
            var log = PawHarbor.Log;
            PawWalker walker = null;
            bool there = false;
            Town.Strays.Hidden = true;
            Town.Through(() => walker = PawWalker.Begin(Enter(log.dreamRoom), true), () => there = true);
            while (!there) yield return null;
            Town.Hud.Sound(PawWords.DreamLeave, 4f);
            while (log.dreamRoom < 3)
            {
                bool passed = false;
                int room = log.dreamRoom;
                yield return room == 0 ? First(walker, () => passed = true) : room == 1 ? Second(walker, () => passed = true) : Third(walker, () => passed = true);
                if (!passed) break;
                log.dreamRoom = room + 1;
                if (log.dreamRoom >= 3) { log.dreamDone = true; break; }
                there = false;
                Town.Through(() => walker.Bring(Enter(log.dreamRoom)), () => there = true);
                while (!there) yield return null;
            }
            there = false;
            Town.Through(() =>
            {
                PawWalker.End();
                Town.Eye.Enter(null);
                Town.Strays.Hidden = false;
            }, () => there = true);
            while (!there) yield return null;
        }

        private static Vector2 Enter(int room)
        {
            var one = PawRooms.Dream[Mathf.Clamp(room, 0, 2)];
            one.Open(PawHarbor.Live.transform);
            Town.Eye.Enter(one.View);
            Town.Hud.Tell(room == 0 ? PawWords.DreamPush : room == 1 ? PawWords.DreamNames : PawWords.DreamSit, room + 1, 3);
            return one.Middle + (room == 0 ? new Vector2(-6f, -2f) : room == 1 ? new Vector2(0f, -3.2f) : new Vector2(-6f, -1.6f));
        }

        // ---- three boxes under the bell ---------------------------------------------------------------------------------------------------

        /// <summary>Whether a box at a place covers one of the marks; the number of the mark, or -1.</summary>
        public static int MarkOf(Vector2 box)
        {
            for (int i = 0; i < Marks.Length; i++) if (Mathf.Abs(box.x - Marks[i].x) < .45f && Mathf.Abs(box.y - Marks[i].y) < .45f) return i;
            return -1;
        }

        /// <summary>
        /// Moves the walker from one place to the next and pushes the box that stands there along. A box keeps so far from the walls that one can always get behind
        /// it, and it settles on a mark by itself.
        /// </summary>
        public static Vector2 Push(Vector2[] boxes, bool[] settled, Vector2 from, Vector2 to, Rect floor)
        {
            var room = Rect.MinMaxRect(floor.xMin + 1.5f, floor.yMin + 1f, floor.xMax - 1.5f, floor.yMax - 1f);
            for (int i = 0; i < boxes.Length; i++)
            {
                Vector2 gap = to - boxes[i];
                if (Mathf.Abs(gap.x) >= Half + .3f || Mathf.Abs(gap.y) >= Half + .15f) continue;
                if (settled[i]) return from;
                Vector2 by = to - from, pushed = boxes[i] + (Mathf.Abs(by.x) > Mathf.Abs(by.y) ? new Vector2(by.x, 0f) : new Vector2(0f, by.y));
                if (!room.Contains(pushed)) return from;
                for (int k = 0; k < boxes.Length; k++) if (k != i && Mathf.Abs(pushed.x - boxes[k].x) < Beside && Mathf.Abs(pushed.y - boxes[k].y) < Half * 1.6f) return from;
                boxes[i] = pushed;
                if (MarkOf(pushed) is >= 0 and var mark && !Taken(boxes, settled, mark)) (boxes[i], settled[i]) = (Marks[mark], true);
                return Mathf.Abs(by.x) > Mathf.Abs(by.y) ? new Vector2(to.x, from.y) : new Vector2(from.x, to.y);
            }
            return to;
        }

        private static bool Taken(Vector2[] boxes, bool[] settled, int mark)
        {
            for (int i = 0; i < boxes.Length; i++) if (settled[i] && MarkOf(boxes[i]) == mark) return true;
            return false;
        }

        private static IEnumerator First(PawWalker walker, Action passed)
        {
            var room = PawRooms.Dream[0];
            var stage = new GameObject("DreamOne").transform;
            stage.SetParent(Town.transform, false);
            var boxes = (Vector2[])Boxes.Clone();
            var settled = new bool[3];
            var pictures = new SpriteRenderer[3];
            for (int i = 0; i < 3; i++)
            {
                PawArt.Put(stage, "Mark", PawArt.Get("pp_mark"), room.Middle + Marks[i], WorldArt.Path);
                pictures[i] = PawArt.Put(stage, "Box", PawArt.Get("pp_dreambox"), room.Middle + boxes[i], WorldArt.Standing);
            }
            var small = PawArt.Put(stage, "Small", PawArt.Get("pc_small"), room.Middle + new Vector2(6.3f, -.6f), WorldArt.Standing);
            small.flipX = true;
            int done = 0;
            walker.Meets = (from, to) => room.Middle + Push(boxes, settled, from - room.Middle, to - room.Middle, new Rect(room.Ground.min - room.Middle, room.Ground.size));
            bool up = false;
            var spot = walker.Put(room.Middle + new Vector2(2.1f, -1.9f), PawWords.DreamClimb, () => up = true, 0f, 2.4f, () => done == 3);
            while (!up && !walker.Leaves)
            {
                int now = 0;
                for (int i = 0; i < 3; i++)
                {
                    // Together they become a stair: the second box stands higher than the first, and the third one higher still.
                    pictures[i].transform.localPosition = room.Middle + boxes[i] + (settled[i] ? Vector2.up * (.55f * MarkOf(boxes[i])) : Vector2.zero);
                    if (settled[i]) now++;
                }
                if (now != done)
                {
                    done = now;
                    SoundHost.Noise("paw_box", .7f, 1f + done * .12f);
                    Town.Hud.Tell(done == 3 ? PawWords.DreamClimb : PawWords.DreamPush, 1, 3);
                }
                yield return null;
            }
            walker.Remove(spot);
            walker.Meets = null;
            if (up)
            {
                walker.Waits = true;
                foreach (int i in new[] { 0, 1, 2 })
                {
                    bool there = false;
                    walker.Jump(room.Middle + Marks[i] + Vector2.up * (.9f + .55f * i), () => there = true);
                    while (!there) yield return null;
                }
                SoundHost.Noise("paw_bell_1", .8f);
                Town.Hud.Sound(PawWords.BellAhead);
                yield return PawTale.Wait(1f);
                yield return PawTale.Talk("dream_1");
                walker.Waits = false;
                passed();
            }
            UnityEngine.Object.Destroy(stage.gameObject);
        }

        // ---- the stair of names --------------------------------------------------------------------------------------------------------------

        private static IEnumerator Second(PawWalker walker, Action passed)
        {
            var room = PawRooms.Dream[1];
            var stage = new GameObject("DreamTwo").transform;
            stage.SetParent(Town.transform, false);
            int step = 0, chosen = -1;
            var steps = new SpriteRenderer[Stair.Length];
            for (int i = 0; i < Stair.Length; i++) steps[i] = PawArt.Put(stage, "Name", PawArt.Get("pp_name"), room.Middle + Name(i), WorldArt.Path);
            var shape = PawArt.Put(stage, "Shape", null, Vector2.zero, WorldArt.Standing);
            shape.color = new Color(.16f, .12f, .26f, .9f);
            // They stand in another order than their names.
            var spots = new List<PawWalker.Spot>();
            var cats = new SpriteRenderer[Stair.Length];
            for (int i = 0; i < Stair.Length; i++)
            {
                int who = i, place = i * 3 % 8;
                Vector2 at = room.Middle + new Vector2(place < 4 ? -6.3f + place * .4f : 6.3f - (place - 4) * .4f, 1.6f - place % 4 * 1.55f);
                cats[i] = PawArt.Put(stage, Stair[i], Still(Stair[i]), at, WorldArt.Standing);
                spots.Add(walker.Put(at, PawWords.DreamNames, () => chosen = who, 0f, 1.25f, () => cats[who].color.a > .9f, false));
            }
            void Show()
            {
                for (int i = 0; i < steps.Length; i++) steps[i].sprite = PawArt.Get(i < step ? "pp_namelit" : "pp_name");
                for (int i = 0; i < cats.Length; i++) cats[i].color = new Color(1f, 1f, 1f, i < step ? .35f : 1f);
                shape.enabled = step < Stair.Length;
                if (!shape.enabled) return;
                shape.sprite = Still(Stair[step]);
                shape.transform.localPosition = room.Middle + Name(step) + Vector2.up * .15f;
            }
            Show();
            while (step < Stair.Length && !walker.Leaves)
            {
                if (chosen >= 0)
                {
                    if (chosen == step)
                    {
                        step++;
                        SoundHost.Noise("paw_bell_" + step, .7f);
                    }
                    else
                    {
                        // One step back, softly. The name has only slipped away once more.
                        step = Mathf.Max(0, step - 1);
                        SoundHost.Noise("paw_dew_bounce", .7f);
                    }
                    chosen = -1;
                    Show();
                }
                yield return null;
            }
            foreach (var one in spots) walker.Remove(one);
            if (step >= Stair.Length)
            {
                yield return PawTale.Wait(.8f);
                yield return PawTale.Talk("dream_2");
                passed();
            }
            UnityEngine.Object.Destroy(stage.gameObject);
        }

        /// <summary>The eight steps go up from the lower left to the upper right.</summary>
        public static Vector2 Name(int step) => new(-3.85f + step * 1.1f, -1.9f + step * .55f);

        private static Sprite Still(string who)
        {
            string id = "pc_" + who + Pose(who);
            var frames = PawArt.Frames(id);
            return frames.Length > 0 ? frames[0] : PawArt.Get(id);
        }

        // ---- the ninth bell -----------------------------------------------------------------------------------------------------------------

        private static IEnumerator Third(PawWalker walker, Action passed)
        {
            var room = PawRooms.Dream[2];
            var stage = new GameObject("DreamThree").transform;
            stage.SetParent(Town.transform, false);
            var small = PawArt.Put(stage, "Small", PawArt.Get("pc_small_sit-0") ?? PawArt.Get("pc_small"), room.Middle + new Vector2(2.4f, -.55f), WorldArt.Standing);
            bool near = false;
            var spot = walker.Put(room.Middle + new Vector2(1.2f, -1.3f), PawWords.DreamSit, () => near = true, 0f, 1.8f);
            while (!near && !walker.Leaves) yield return null;
            walker.Remove(spot);
            if (near)
            {
                walker.Waits = true;
                yield return PawTale.Talk("dream_3");
                if (Pearlmere.PearlTalk.Chosen == 1) SoundHost.Noise("paw_bell_9", .9f);
                yield return PawTale.Stage(PawSeat.Crate);
                if (PawHarbor.Log.Is(PawSeen.SatDown)) yield return PawTale.Talk("dream_3_paid");
                // Three quiet seconds, and it is morning somewhere.
                if (small) small.sprite = PawArt.Get("pc_small_glad") ?? small.sprite;
                yield return PawTale.Wait(3f);
                walker.Waits = false;
                passed();
            }
            UnityEngine.Object.Destroy(stage.gameObject);
        }
    }
}
