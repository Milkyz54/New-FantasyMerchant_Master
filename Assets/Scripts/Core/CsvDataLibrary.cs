using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Core
{
    public class CsvDataLibrary : MonoBehaviour
    {
        [SerializeField] private List<TextAsset> dataFiles = new List<TextAsset>();

        public IReadOnlyList<TextAsset> DataFiles => dataFiles;

        public void Initialize()
        {
            // Source-of-truth remains in CSV assets; this class is the bootstrap entry.
        }
    }
}
