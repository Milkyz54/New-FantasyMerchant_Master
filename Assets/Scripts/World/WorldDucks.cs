using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Ducks paddling round a pond, evenly spaced and at one pace.</summary>
    [DisallowMultipleComponent]
    public sealed class WorldDucks : MonoBehaviour
    {
        private const float Pace = .11f;
        private Vector2 middle, size;
        private SpriteRenderer[] ducks = System.Array.Empty<SpriteRenderer>();

        public static void Settle(GameObject host, Vector2 pondMiddle, Vector2 pondSize, int count = 4)
        {
            var flock = host.AddComponent<WorldDucks>();
            flock.middle = pondMiddle;
            flock.size = pondSize;
            flock.ducks = new SpriteRenderer[count];
            for (int i = 0; i < count; i++)
            {
                flock.ducks[i] = WorldArt.Place(host.transform, "Duck" + i, "duck-0", pondMiddle);
                WorldArtLoop.Play(flock.ducks[i], "duck", 1.4f + i * .2f, i * .3f);
            }
        }

        private void Update()
        {
            for (int i = 0; i < ducks.Length; i++)
            {
                if (!ducks[i]) continue;
                float phase = i * Mathf.PI * 2f / ducks.Length + i % 2 * .5f, t = Time.time * Pace + phase;
                Vector2 half = size * (.24f + .05f * (i % 4) + .03f * Mathf.Sin(Time.time * .21f + phase));
                ducks[i].transform.position = middle + new Vector2(Mathf.Cos(t) * half.x, Mathf.Sin(t) * half.y - .1f);
                ducks[i].flipX = Mathf.Sin(t) > 0f;
            }
        }
    }
}
