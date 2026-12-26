using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The wedding shop writes its goods in words only. Its own file stays closed, so the pictures are put into the finished window from
    /// outside: every row is called Row_ and the item's id.
    /// </summary>
    public static class WeddingShopRowPictures
    {
        public const string PictureName = "ItemPicture";

        private const string RowPrefix = "Row_";
        private const float Side = 40f;
        private const float Edge = 10f;

        /// <summary>How many rows were given a picture.</summary>
        public static int Add(Component shop)
        {
            int added = 0;
            if (!shop) return added;
            foreach (RectTransform row in shop.GetComponentsInChildren<RectTransform>(true))
            {
                if (!row.name.StartsWith(RowPrefix, System.StringComparison.Ordinal) || row.Find(PictureName)) continue;
                string drawn = WorldArtCatalog.Icon(row.name.Substring(RowPrefix.Length));
                if (drawn == null) continue;
                foreach (Text words in row.GetComponentsInChildren<Text>(true))
                    if (words.transform.parent == row) words.rectTransform.offsetMin += Vector2.right * (Side + Edge);

                var picture = new GameObject(PictureName, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                picture.transform.SetParent(row, false);
                RectTransform place = picture.rectTransform;
                place.anchorMin = place.anchorMax = place.pivot = new Vector2(0f, .5f);
                place.anchoredPosition = new Vector2(Edge, 0f);
                place.sizeDelta = new Vector2(Side, Side);
                picture.sprite = WorldArt.Get(drawn);
                picture.preserveAspect = true;
                picture.raycastTarget = false;
                added++;
            }
            return added;
        }
    }
}
