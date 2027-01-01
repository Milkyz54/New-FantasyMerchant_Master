using FantasyMerchant.Map;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// What is seen on the way: Nightpaw gallops over a sea of clouds with the lantern coach behind it, and at the end the clouds open over a town. Drawn in dots of three
    /// units, 640 by 360 of them, in layers that move past each other. The way home is the same picture seen in a mirror, with another town in it. Everything here
    /// follows from the seconds that have gone by, so it can be left at any moment.
    /// </summary>
    public sealed partial class FarlightScene
    {
        private const float Dot = 3f;
        // Where the seat and its board are, in dots from the middle of the picture of both of them.
        private static readonly Vector2 Seat = new(-5f, 22f), Board_ = new(42f, 0f);
        private static readonly TownArt Painted = new(() => Time.unscaledTime, null, ("v_", "PixelArt/Voyage"));

        private RectTransform heavens, near;
        private Image moon, peaks, rocks, clouds, deck, goal, branch, ride, driver, board, veil;
        private readonly Image[] lights = new Image[14], cranes = new Image[4], carp = new Image[3], prints = new Image[14], stars = new Image[10], puffs = new Image[5];
        private RectTransform silk, silkCloth;
        private RectTransform[] rollers;

        private static Image Piece(Transform parent, string name, string picture)
        {
            var image = Icon(parent, name, null);
            image.preserveAspect = false;
            Face(image, picture == null ? null : Painted.Get(picture));
            return image;
        }

        /// <summary>A picture at its own size, held by its own pivot.</summary>
        private static void Face(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.enabled = sprite;
            if (!sprite) return;
            var rect = image.rectTransform;
            rect.sizeDelta = sprite.rect.size * Dot;
            rect.pivot = new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);
        }

        /// <summary>To a place in dots, counted from the top left; whole units, so that no dot trembles.</summary>
        private static void Lay(Component piece, float x, float y)
        {
            var rect = (RectTransform)piece.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(Mathf.Round(x * Dot), -Mathf.Round(y * Dot));
        }

        private static RectTransform Whole(Transform parent, string name)
        {
            var node = Node(parent, name);
            node.anchorMin = node.anchorMax = node.pivot = new Vector2(.5f, .5f);
            node.sizeDelta = new Vector2(1920f, 1080f);
            return node;
        }

        private void Scenery()
        {
            heavens = Whole(stage, "Voyage");
            Lay(Piece(heavens, "Dusk", "v_sky"), 320f, 360f);
            moon = Piece(heavens, "Moon", "v_moon");
            peaks = Piece(heavens, "Peaks", "v_far");
            for (int i = 0; i < lights.Length; i++) lights[i] = Piece(heavens, "Lantern", "v_lamp" + i % 3);
            rocks = Piece(heavens, "Rocks", "v_mid");
            for (int i = 0; i < cranes.Length; i++) cranes[i] = Piece(heavens, "Crane", "v_crane");
            goal = Piece(heavens, "Goal", null);
            clouds = Piece(heavens, "Clouds", "v_sea");
            for (int i = 0; i < carp.Length; i++) carp[i] = Piece(heavens, "Carp", i == 1 ? "v_koib" : "v_koi");
            deck = Piece(heavens, "Deck", "v_deck");

            coach = Whole(stage, "Wagon");
            for (int i = 0; i < prints.Length; i++) prints[i] = Piece(coach, "Print", "v_paw");
            for (int i = 0; i < stars.Length; i++) stars[i] = Piece(coach, "Star", "v_spark");
            var team = Node(coach, "Nightpaw");
            ride = Icon(team, "Ride", null);
            driver = Icon(team, "Rider", rider);
            board = Icon(team, "Board", null);
            foreach (var one in new[] { ride, driver, board }) one.preserveAspect = false;
            Face(driver, rider);
            Face(board, NightpawWagon.Picture("n_rail"));

            near = Whole(stage, "Near");
            branch = Piece(near, "Branch", "v_branch");
            for (int i = 0; i < puffs.Length; i++) puffs[i] = Piece(near, "Cloud", "v_puff");
            petals = new RectTransform[36];
            for (int i = 0; i < petals.Length; i++)
            {
                petals[i] = At(Piece(stage, "Petal", "v_petal"), 0f, 0f, 27f, 27f);
                petals[i].localScale = Vector3.one * (i % 3 == 0 ? 1.5f : 1f);
            }
            veil = Box(stage, "Veil", new Color(1f, .93f, .91f, 0f));
            veil.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), Vector2.zero);         // with a picture of its own it is not taken for a window
            veil.raycastTarget = false;
            Stretch(veil.rectTransform);
        }

        private static float Ease(float from, float to, float t) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, t));

        /// <summary>The coach in the frame that belongs to this moment, with whoever sits in it.</summary>
        private void Gallop(float seconds, Vector2 at, float size, float turn)
        {
            var frames = NightpawWagon.Frames("n_ride");
            int frame = Mathf.FloorToInt(Mathf.Repeat(seconds * 13f, 8f));
            if (frames.Length > frame) Face(ride, frames[frame]);
            // The body of the coach hops a moment after the cat does; so do the board and the one behind it.
            float hop = Mathf.Round(2.2f * Mathf.Max(0f, Mathf.Sin(frame / 8f * Mathf.PI * 2f - .9f)));
            driver.rectTransform.anchoredPosition = (Seat + Vector2.up * hop) * Dot;
            board.rectTransform.anchoredPosition = (Board_ + Vector2.up * hop) * Dot;
            var team = (RectTransform)ride.transform.parent;
            Lay(team, at.x, at.y);
            team.localScale = new Vector3(size, size, 1f);
            team.localEulerAngles = Vector3.forward * turn;
        }

        // In from the right, a stretch at one place in the picture, then on and down between the lights.
        private static Vector3 Way(float t)
        {
            float into = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / 1.9f), 3f), off = Ease(4.9f, 6.9f, t);
            float x = Mathf.Lerp(860f, 338f, into) - 26f * Ease(1.9f, 4.9f, t);
            float y = 322f + 5f * Mathf.Sin(t * 2.1f) - 14f * Mathf.Sin(Mathf.Clamp01(t / 1.9f) * Mathf.PI);
            return new Vector3(Mathf.Lerp(x, 322f, off), Mathf.Lerp(y, 326f, off) - 46f * Mathf.Sin(off * Mathf.PI), Mathf.Lerp(1f, .16f, off));
        }

        private void Voyage(float t)
        {
            var way = new Vector3(returning ? -1f : 1f, 1f, 1f);
            heavens.localScale = coach.localScale = near.localScale = way;
            float open = Ease(3.5f, 5.3f, t), by = t * ReduceMotion.Passing;             // by: how far the sky has gone past

            Lay(moon, 470f + t * 1.5f, 96f + open * 6f);
            Lay(peaks, 360f + by * 13f, 300f + open * 40f);
            Lay(rocks, 330f + by * 34f, 338f + open * 60f);
            Lay(clouds, 120f + by * 62f, 342f + open * 104f + apart * 20f);
            Lay(deck, 12f + by * 88f, 382f + open * 34f + apart * 67f);
            if (!goal.sprite)
            {
                Face(goal, Painted.Get(returning ? "v_home" : "v_town"));
                goal.transform.localScale = way;                  // the town itself is never seen in the mirror
            }
            Lay(goal, 320f, 352f + 350f * (1f - open));
            goal.enabled = open > 0f;

            for (int i = 0; i < lights.Length; i++)
            {
                int kind = i % 3;
                float speed = 9f + kind * 12f;
                Face(lights[i], Painted.Get("v_lamp" + kind + "-" + (int)(t * 5f + i) % 2));
                Lay(lights[i], Mathf.Repeat(i * 151f + t * speed, 700f) - 30f, Mathf.Repeat(i * 83f - t * (5f + kind * 4f) + 3f * Mathf.Sin(t + i), 250f) + 6f);
            }
            for (int i = 0; i < cranes.Length; i++)
            {
                Face(cranes[i], Painted.Get("v_crane-" + (int)(t * 8f + i * 1.7f) % 6));
                Lay(cranes[i], 640f - t * 62f + i * 34f, 70f + (i % 2 * 2 - 1) * (i + 1) / 2 * 17f + 4f * Mathf.Sin(t * 1.6f + i));
            }
            for (int i = 0; i < carp.Length; i++)
            {
                Face(carp[i], Painted.Get((i == 1 ? "v_koib-" : "v_koi-") + (int)(t * 7f + i) % 4));
                Lay(carp[i], new[] { 60f, 560f, 700f }[i] + t * (i == 0 ? 34f : -22f - i * 16f), new[] { 214f, 176f, 236f }[i] + 7f * Mathf.Sin(t * 1.8f + i * 2f));
            }

            var here = Way(t);
            Gallop(t + Mathf.Max(0f, gaze), here, here.z, -4f * Mathf.Cos(Mathf.Clamp01(t / 1.9f) * Mathf.PI) * (t < 1.9f ? 1f : 0f) + 5f * Mathf.Sin(Ease(4.9f, 6.9f, t) * Mathf.PI));
            Trail(t, Way, 88f * ReduceMotion.Passing);

            Lay(branch, 640f + Mathf.Max(0f, t - .5f) * 150f * ReduceMotion.Passing, -4f + 2f * Mathf.Sin(t * 1.4f));
            // Clouds close by: three fly past, two open the view and close it again.
            float shut = Ease(6.1f, 7f, t);
            Lay(puffs[0], -260f + by * 300f, 436f);
            Lay(puffs[1], -900f + by * 330f, 444f);
            Lay(puffs[2], -1500f + by * 380f, 440f);
            Lay(puffs[3], Mathf.Lerp(-130f - 200f * apart, 120f, shut), Mathf.Lerp(470f - 40f * open + 60f * apart, 420f, shut));
            Lay(puffs[4], Mathf.Lerp(770f + 200f * apart, 520f, shut), Mathf.Lerp(470f - 40f * open + 60f * apart, 420f, shut));
            puffs[3].transform.localScale = puffs[4].transform.localScale = Vector3.one * (1f + 1.6f * shut);
            veil.color = new Color(1f, .93f, .91f, ReduceMotion.Light * Mathf.Max(1f - t / .7f, Ease(6.3f, 7f, t)));
            Unroll(Ease(3.9f, 4.7f, t) - Ease(6.2f, 6.6f, t));
            Turn();
        }

        /// <summary>Prints of light where the paws have been, and stars behind the wheels. drift: how fast the clouds go by.</summary>
        private void Trail(float t, System.Func<float, Vector3> path, float drift)
        {
            const float step = .17f;
            for (int i = 0; i < prints.Length; i++)
            {
                int no = Mathf.FloorToInt(t / step) - i;
                float then = no * step, age = t - then;
                Vector3 was = path(then);
                prints[i].enabled = no > 0 && age < 2f && was.z > .3f;
                if (!prints[i].enabled) continue;
                Lay(prints[i], was.x + (no % 2 == 0 ? -120f : -92f) * was.z + age * drift, was.y + (no % 2 == 0 ? 3f : 9f) + 3f * age);
                prints[i].transform.localScale = Vector3.one * (was.z * (1f - .25f * age));
                prints[i].color = new Color(1f, 1f, 1f, Mathf.Clamp01(1.25f - age * .7f));
            }
            for (int i = 0; i < stars.Length; i++)
            {
                float age = Mathf.Repeat(t * .9f + i * .137f, 1f), then = t - age * .8f;
                Vector3 was = path(then);
                stars[i].enabled = then > 0f && was.z > .12f;
                if (!stars[i].enabled) continue;
                Face(stars[i], Painted.Get("v_spark-" + (int)(age * 4f) % 4));
                Lay(stars[i], was.x + (70f + i * 11f % 50f) * was.z + age * drift, was.y - (10f + i * 23f % 74f) * was.z);
                stars[i].color = new Color(1f, 1f, 1f, 1f - age * age);
            }
        }

        /// <summary>The petals turn as they fall.</summary>
        private void Turn()
        {
            for (int i = 0; i < petals.Length; i++) petals[i].GetComponent<Image>().sprite = Painted.Get("v_petal-" + (int)(travel * 7f + i) % 4);
        }

        // ---- the name on red silk ------------------------------------------------------------------------------------------------------

        /// <summary>A strip of silk between two rollers; x and y are its middle, in units.</summary>
        private void Silk(string name, float x, float y)
        {
            silk = Node(overlay, name);
            At(silk, x - 495f, y - 123f, 990f, 246f);
            silkCloth = Node(silk, "Cloth");
            silkCloth.anchorMin = silkCloth.anchorMax = silkCloth.pivot = new Vector2(.5f, .5f);
            silkCloth.sizeDelta = new Vector2(0f, 246f);
            silkCloth.gameObject.AddComponent<RectMask2D>();
            Piece(silkCloth, "Weave", "v_silk");
            rollers = new[] { Piece(silk, "RollerLeft", "v_roller").rectTransform, Piece(silk, "RollerRight", "v_roller").rectTransform };
        }

        /// <summary>A line on the silk; it is there from the first moment and the cloth uncovers it.</summary>
        private void Stitch(string name, string words, int size, Color colour, float y, float h)
        {
            var line = Label(silkCloth, name, words, size, colour, TextAnchor.MiddleCenter);
            var rect = line.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(900f, h);
            rect.anchoredPosition = new Vector2(0f, y);
        }

        private void Unroll(float open)
        {
            if (!silk) return;
            silk.gameObject.SetActive(open > .001f);
            float half = Mathf.Round(489f * Mathf.Clamp01(open));
            silkCloth.sizeDelta = new Vector2(half * 2f, 246f);
            rollers[0].anchoredPosition = new Vector2(-half, 0f);
            rollers[1].anchoredPosition = new Vector2(half, 0f);
        }

        // ---- over the roofs of the town ------------------------------------------------------------------------------------------------

        /// <summary>Where the coach will stand, in dots of the picture, and how large a dot of the town is there.</summary>
        private Vector3 Berth()
        {
            var lens = Camera.main;
            if (!lens) return new Vector3(360f, 300f, .667f);
            Vector3 seen = lens.WorldToViewportPoint(PlumMap.Wagon + NightpawWagon.Behind - new Vector2(Board_.x / WorldArt.PixelsPerUnit, 0f));
            var canvas = ((RectTransform)transform).rect;
            float x = (seen.x - .5f) * canvas.width + 960f, y = 540f - (seen.y - .5f) * canvas.height;
            return new Vector3(x / Dot, y / Dot, canvas.height / (2f * lens.orthographicSize * WorldArt.PixelsPerUnit) / Dot);
        }

        private const int Here = 30500;             // the order of this stage: what lies below it could not be reached anyway
        private readonly System.Collections.Generic.List<Canvas> asleep = new();

        /// <summary>Bars, map and clock step aside while the town is looked at from above, and come back when the wheels are on the ground.</summary>
        private void Hud(bool shown)
        {
            foreach (var one in asleep) if (one) one.enabled = true;
            asleep.Clear();
            if (shown) return;
            foreach (var one in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!one.isRootCanvas || !one.enabled || one.renderMode != RenderMode.ScreenSpaceOverlay || one.sortingOrder >= Here || one.transform == transform) continue;
                one.enabled = false;
                asleep.Add(one);
            }
        }

        /// <summary>From the right past the faces in the rock, small and far, then down to the landing.</summary>
        private Vector3 Descent(float t)
        {
            var end = Berth();
            float past = Mathf.Clamp01(t / 3f), down = Ease(2.5f, Flyover * .89f, t);
            // While the eye is still at the rock the landing lies far below the picture; the coach waits for it at the lower edge.
            end.y = Mathf.Min(end.y, 300f);
            // It never goes backwards, so it stays on the right of its berth until it is there.
            var far = new Vector3(Mathf.Lerp(780f, Mathf.Max(end.x, 300f) + 90f, Mathf.Sin(past * Mathf.PI * .5f)), 276f - 60f * Mathf.Sin(past * Mathf.PI) + 4f * Mathf.Sin(t * 2.6f), .5f);
            var at = Vector3.Lerp(far, end, down);
            at.y -= 30f * Mathf.Sin(down * Mathf.PI);
            return at;
        }
    }
}
