using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.Ambient
{
    public sealed class MarketWalkerArt : MonoBehaviour
    {
        private readonly Sprite[] frames = new Sprite[3];
        private SpriteRenderer body;
        private Vector3 last;
        private float stride;
        private bool cat;
        private float left, right, speed, rest;
        private int direction = 1;

        public void Setup(SpriteRenderer sr, int style, bool isCat = false)
        {
            body = sr;
            cat = isCat;
            for (int i = 0; i < frames.Length; i++)
                frames[i] = cat ? CoastMarketArt.Cut((style * 3 + i) * 30,978,28,20)
                    : CoastMarketArt.Cut((style % 12 * 3 + i) * 26,948,24,24);
            body.sprite = frames[0];
            body.sortingOrder = 8;
            last = transform.position;
            if (!cat) return;
            left = last.x - 3.9f;
            right = last.x + 3.9f;
            speed = .72f + .13f * style;
            direction = style == 1 ? -1 : 1;
        }

        private void LateUpdate()
        {
            if (!body || Time.deltaTime <= 0) return;
            if (cat && Time.time >= rest)
            {
                Vector3 p = transform.position;
                float end = direction > 0 ? right : left;
                p.x = Mathf.MoveTowards(p.x, end, speed * Time.deltaTime);
                transform.position = p;
                if (Mathf.Abs(p.x - end) < .001f)
                {
                    direction *= -1;
                    rest = Time.time + 2.4f;
                }
            }
            Vector3 delta = transform.position - last;
            last = transform.position;
            if (Mathf.Abs(delta.x) > .00001f) body.flipX = delta.x < 0;
            stride += delta.magnitude * (cat ? 5 : 4);
            body.sprite = delta.sqrMagnitude < 1e-10f ? frames[0] : frames[1 + ((int)stride % 2)];
        }
    }
}
