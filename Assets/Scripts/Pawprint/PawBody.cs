using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// The pictures of one of the cats: from the side when it goes along the street, from behind when it goes up, sitting down when nothing happens, asleep
    /// where it sleeps, and with the face a talk has given it. <see cref="TownFolk"/> moves it; this one only draws, after it.
    /// </summary>
    [DefaultExecutionOrder(520)]
    public sealed class PawBody : MonoBehaviour
    {
        private const float SitsAfter = 5f;
        private TownFolk folk;
        private SpriteRenderer picture;
        private Sprite[] side, back, sit, sleep;
        private Vector2 before;
        private float still, step, phase, moodUntil, hop;
        private Sprite mood;
        private bool up, along;

        public PawPose Pose { get; set; }
        /// <summary>Not in the harbor now, or in a room of its own.</summary>
        public bool Away { get; set; }

        public static PawBody On(TownFolk one)
        {
            var body = one.gameObject.AddComponent<PawBody>();
            string id = "pc_" + one.Art;
            (body.folk, body.picture) = (one, one.Picture);
            (body.side, body.back, body.sit, body.sleep) = (PawArt.Frames(id + "_side"), PawArt.Frames(id + "_back"), PawArt.Frames(id + "_sit"), PawArt.Frames(id + "_sleep"));
            body.before = one.At;
            body.phase = Mathf.Repeat(TownFolk.StableHash(one.Id) * .13f, 7f);
            return body;
        }

        /// <summary>A face for a moment: glad, sad or scared; scared ones jump.</summary>
        public void Feel(string what, float seconds = 1.6f)
        {
            mood = PawArt.Get("pc_" + folk.Art + "_" + what);
            moodUntil = Time.unscaledTime + seconds;
            if (what == "scared") hop = .35f;
        }

        private static Sprite Of(Sprite[] all, float beat) => all.Length > 0 ? all[(int)Mathf.Repeat(beat, all.Length) % all.Length] : null;

        private void LateUpdate()
        {
            float dt = PawHarbor.Step;
            Vector2 at = folk.At, way = at - before;
            before = at;
            step += dt;
            still = way.sqrMagnitude > 1e-6f ? 0f : still + dt;
            if (way.sqrMagnitude > 1e-6f) (along, up) = (Mathf.Abs(way.x) > Mathf.Abs(way.y) * .8f, way.y > 0f);
            Sprite now = null;
            if (Time.unscaledTime < moodUntil && still > 0f) now = mood;
            else if (still < .12f && way.sqrMagnitude > 0f || still < .08f) now = along ? Of(side, step * 7f) : up ? Of(back, step * 6f) : null;
            else if (Pose == PawPose.Sleep) now = Of(sleep, step * .7f + phase);
            else if (Pose == PawPose.Sit || still > SitsAfter + phase) now = Of(sit, step * .5f + phase);
            if (now) picture.sprite = now;
            if (hop > 0f) hop -= Time.unscaledDeltaTime;
        }
    }
}
