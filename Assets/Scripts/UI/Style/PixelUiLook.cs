using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Draws an Image as a piece of the pixel kit. It leaves the Image's own colour and sprite alone and reads the colour as a meaning: a
    /// green button stays the green button when code turns it grey and back. As soon as code gives the Image a picture, the look steps aside.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PixelUiLook : BaseMeshEffect
    {
        internal const float FrameOutside = 9f;

        [SerializeField] private PixelUi.Skin skin;
        private Image image;
        private Selectable control;
        private bool usable = true, byColour;
        private float drawnDot;

        public PixelUi.Skin Skin
        {
            get => skin;
            set
            {
                if (skin == value) return;
                skin = value;
                if (graphic) graphic.SetVerticesDirty();
            }
        }

        /// <summary>What is drawn now, with the colour's meaning worked in.</summary>
        public PixelUi.Skin Shown
        {
            get
            {
                if (control && !control.IsInteractable()) return PixelUi.Skin.Grey;
                return byColour && image ? PixelUi.ButtonFor(image.color) : skin;
            }
        }

        public static PixelUiLook Put(Image target, PixelUi.Skin skin, bool byColour = false)
        {
            if (!target.TryGetComponent(out PixelUiLook look)) look = target.gameObject.AddComponent<PixelUiLook>();
            look.image = target;
            look.control = target.GetComponent<Button>();
            look.byColour = byColour;
            look.skin = skin;
            target.overrideSprite = PixelUi.Seed;
            target.SetVerticesDirty();
            return look;
        }

        protected override void OnEnable()
        {
            if (!image) image = GetComponent<Image>();
            base.OnEnable();
        }

        /// <summary>Called every frame by the dresser: notices a picture or a button that was switched off.</summary>
        internal bool Check()
        {
            if (!image) return false;
            if (image.sprite)
            {
                if (image.overrideSprite == PixelUi.Seed) image.overrideSprite = null;
                Destroy(this);
                return false;
            }
            if (!image.overrideSprite) image.overrideSprite = PixelUi.Seed;                     // the editor clears it when a Button is added later
            bool now = !control || control.IsInteractable();
            float dot = PixelUi.Dot(image.canvas);                                              // another window size, another dot
            if (now == usable && Mathf.Approximately(dot, drawnDot)) return true;
            usable = now;
            drawnDot = dot;
            image.SetVerticesDirty();
            return true;
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || !image || image.sprite) return;
            PixelUi.Skin now = Shown;
            vh.Clear();
            if (now == PixelUi.Skin.None || !PixelUi.TryPatch(now, out PixelUi.Patch patch)) return;
            Rect r = image.rectTransform.rect;
            if (now == PixelUi.Skin.Fill && image.type == Image.Type.Filled && image.fillMethod == Image.FillMethod.Horizontal)
            {
                float part = r.width * image.fillAmount;
                if (part < .5f) return;
                if (image.fillOrigin == (int)Image.OriginHorizontal.Right) r.x += r.width - part;
                r.width = part;
            }

            float dot = PixelUi.Dot(image.canvas), out_ = now is PixelUi.Skin.Window or PixelUi.Skin.Night or PixelUi.Skin.Tome ? FrameOutside * dot : 0f;       // the frame lies around the sheet, not on the words
            Draw(vh, new Rect(r.x - out_, r.y - out_, r.width + 2f * out_, r.height + 2f * out_), patch, TintFor(now, image.color), dot);
        }

        private Color TintFor(PixelUi.Skin now, Color c)
        {
            if (c.a < .02f) return Color.clear;
            if (now == PixelUi.Skin.Fill) return c;
            if (now == PixelUi.Skin.Card)
            {
                Color.RGBToHSV(c, out float h, out float s, out float v);
                return s < .34f || v < .3f || h is > .45f and < .75f ? Color.white : Color.Lerp(Color.white, Color.HSVToRGB(h, .42f, 1f), .6f);
            }
            return Color.white;
        }

        /// <summary>Corners as they are, edges and middle laid side by side as often as they fit.</summary>
        private static void Draw(VertexHelper vh, Rect r, PixelUi.Patch patch, Color tint, float dot)
        {
            Rect a = patch.Area;
            float edge = Mathf.Min(patch.Edge * dot, r.width * .5f, r.height * .5f), cut = edge / dot;
            if (patch.Edge == 0 || cut < .5f) { Quad(vh, r, a, tint); return; }
            float midW = a.width - 2f * patch.Edge, midH = a.height - 2f * patch.Edge;
            float w = r.width - 2f * edge, h = r.height - 2f * edge, stepX = midW * dot, stepY = midH * dot;
            int nx = Mathf.Max(1, Mathf.CeilToInt(w / stepX - .001f)), ny = Mathf.Max(1, Mathf.CeilToInt(h / stepY - .001f));
            if (nx * ny > 1600) { nx = Mathf.Min(nx, 40); ny = Mathf.Min(ny, 40); stepX = w / nx; stepY = h / ny; }
            Quad(vh, new Rect(r.xMin, r.yMin, edge, edge), new Rect(a.xMin, a.yMin, cut, cut), tint);
            Quad(vh, new Rect(r.xMax - edge, r.yMin, edge, edge), new Rect(a.xMax - cut, a.yMin, cut, cut), tint);
            Quad(vh, new Rect(r.xMin, r.yMax - edge, edge, edge), new Rect(a.xMin, a.yMax - cut, cut, cut), tint);
            Quad(vh, new Rect(r.xMax - edge, r.yMax - edge, edge, edge), new Rect(a.xMax - cut, a.yMax - cut, cut, cut), tint);
            for (int i = 0; i < nx && w > .01f; i++)
            {
                float x = r.xMin + edge + i * stepX, part = Mathf.Min(stepX, r.xMax - edge - x), of = midW * part / stepX;
                Quad(vh, new Rect(x, r.yMin, part, edge), new Rect(a.xMin + patch.Edge, a.yMin, of, cut), tint);
                Quad(vh, new Rect(x, r.yMax - edge, part, edge), new Rect(a.xMin + patch.Edge, a.yMax - cut, of, cut), tint);
                for (int j = 0; j < ny && h > .01f; j++)
                {
                    float y = r.yMin + edge + j * stepY, tall = Mathf.Min(stepY, r.yMax - edge - y);
                    Quad(vh, new Rect(x, y, part, tall), new Rect(a.xMin + patch.Edge, a.yMin + patch.Edge, of, midH * tall / stepY), tint);
                }
            }
            for (int j = 0; j < ny && h > .01f; j++)
            {
                float y = r.yMin + edge + j * stepY, tall = Mathf.Min(stepY, r.yMax - edge - y), of = midH * tall / stepY;
                Quad(vh, new Rect(r.xMin, y, edge, tall), new Rect(a.xMin, a.yMin + patch.Edge, cut, of), tint);
                Quad(vh, new Rect(r.xMax - edge, y, edge, tall), new Rect(a.xMax - cut, a.yMin + patch.Edge, cut, of), tint);
            }
        }

        private static void Quad(VertexHelper vh, Rect at, Rect from, Color tint)
        {
            float size = PixelUi.Sheet.width, high = PixelUi.Sheet.height;
            const float In = .02f;                                                             // stays off the neighbouring dot
            float u0 = (from.xMin + In) / size, u1 = (from.xMax - In) / size, v0 = (from.yMin + In) / high, v1 = (from.yMax - In) / high;
            int n = vh.currentVertCount;
            vh.AddVert(new Vector3(at.xMin, at.yMin), tint, new Vector2(u0, v0));
            vh.AddVert(new Vector3(at.xMin, at.yMax), tint, new Vector2(u0, v1));
            vh.AddVert(new Vector3(at.xMax, at.yMax), tint, new Vector2(u1, v1));
            vh.AddVert(new Vector3(at.xMax, at.yMin), tint, new Vector2(u1, v0));
            vh.AddTriangle(n, n + 1, n + 2);
            vh.AddTriangle(n + 2, n + 3, n);
        }
    }
}
