using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-A — loads Resources/Data/SystemDialogData.json (Design §19.3 + marriage §19.4).</summary>
    public static class SystemDialogDataCatalog
    {
        private const string ResourcePath = "Data/SystemDialogData";

        private static bool loaded;
        private static SystemDialogDataRootJson root;
        private static readonly Dictionary<string, SystemConfirmDialogJson> confirmById =
            new Dictionary<string, SystemConfirmDialogJson>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, SystemInfoDialogJson> infoById =
            new Dictionary<string, SystemInfoDialogJson>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, MarriageResultDialogJson> marriageByNpcId =
            new Dictionary<string, MarriageResultDialogJson>(StringComparer.OrdinalIgnoreCase);

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            confirmById.Clear();
            infoById.Clear();
            marriageByNpcId.Clear();
            root = null;

            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                Debug.LogWarning("[SystemDialogDataCatalog] Missing Resources/" + ResourcePath);
                return;
            }

            try
            {
                root = JsonUtility.FromJson<SystemDialogDataRootJson>(ta.text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[SystemDialogDataCatalog] Parse failed: " + ex.Message);
                return;
            }

            if (root?.confirmDialogs != null)
            {
                for (int i = 0; i < root.confirmDialogs.Length; i++)
                {
                    SystemConfirmDialogJson row = root.confirmDialogs[i];
                    if (row == null || string.IsNullOrWhiteSpace(row.id))
                    {
                        continue;
                    }

                    confirmById[row.id.Trim()] = row;
                }
            }

            if (root?.infoDialogs != null)
            {
                for (int i = 0; i < root.infoDialogs.Length; i++)
                {
                    SystemInfoDialogJson row = root.infoDialogs[i];
                    if (row == null || string.IsNullOrWhiteSpace(row.id))
                    {
                        continue;
                    }

                    infoById[row.id.Trim()] = row;
                }
            }

            if (root?.marriageResults != null)
            {
                for (int i = 0; i < root.marriageResults.Length; i++)
                {
                    MarriageResultDialogJson row = root.marriageResults[i];
                    if (row == null || string.IsNullOrWhiteSpace(row.npcId))
                    {
                        continue;
                    }

                    marriageByNpcId[row.npcId.Trim()] = row;
                }
            }
        }

        public static void ResetForTests()
        {
            loaded = false;
            root = null;
            confirmById.Clear();
            infoById.Clear();
            marriageByNpcId.Clear();
        }

        public static int Version
        {
            get
            {
                EnsureLoaded();
                return root != null ? root.version : 0;
            }
        }

        public static int ConfirmDialogCount
        {
            get
            {
                EnsureLoaded();
                return confirmById.Count;
            }
        }

        public static int InfoDialogCount
        {
            get
            {
                EnsureLoaded();
                return infoById.Count;
            }
        }

        public static int MarriageDialogCount
        {
            get
            {
                EnsureLoaded();
                return marriageByNpcId.Count;
            }
        }

        public static bool TryGetConfirmDialog(string id, out SystemConfirmDialogJson dialog)
        {
            EnsureLoaded();
            dialog = null;
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            return confirmById.TryGetValue(id.Trim(), out dialog) && dialog != null;
        }

        public static bool TryGetInfoDialog(string id, out SystemInfoDialogJson dialog)
        {
            EnsureLoaded();
            dialog = null;
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            return infoById.TryGetValue(id.Trim(), out dialog) && dialog != null;
        }

        public static bool TryGetMarriageDialog(string npcId, out MarriageResultDialogJson dialog)
        {
            EnsureLoaded();
            dialog = null;
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return false;
            }

            return marriageByNpcId.TryGetValue(npcId.Trim(), out dialog) && dialog != null;
        }
    }
}
