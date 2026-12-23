using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Plays a picture's frames over and over: falling water, ripples, waves.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class WorldArtLoop : MonoBehaviour
    {
        private SpriteRenderer picture;
        private Sprite[] frames;
        private float fps;
        private float start;
        private int first, count;

        public int Frame { get; private set; }

        public static WorldArtLoop Play(SpriteRenderer sr, string id, float framesPerSecond, float offset = 0f)
        {
            if (!sr) return null;
            WorldArtLoop loop = sr.TryGetComponent<WorldArtLoop>(out var known) ? known : sr.gameObject.AddComponent<WorldArtLoop>();
            loop.picture = sr;
            loop.frames = WorldArt.Frames(id);
            loop.fps = framesPerSecond;
            loop.start = offset;
            loop.first = 0;
            loop.count = loop.frames.Length;
            return loop;
        }

        /// <summary>Plays only some of the frames: an animal breathes with its first two and walks with the next two.</summary>
        public void Span(int from, int length, float framesPerSecond)
        {
            if (frames == null || from + length > frames.Length) return;
            first = from;
            count = length;
            fps = framesPerSecond;
        }

        private void Update()
        {
            if (frames == null || frames.Length < 2) return;
            Frame = first + (int)Mathf.Repeat(Time.time * fps + start, count) % count;
            picture.sprite = frames[Frame];
        }
    }
}
