using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.Sounds
{
    /// <summary>Tunes and airs go on for as long as they are wanted, pieces and noises are heard once.</summary>
    public enum SoundKind { Tune, Air, Piece, Noise }

    /// <summary>One row of Data/Sounds.csv.</summary>
    public sealed class SoundRow
    {
        public string Id;
        public SoundKind Kind;
        /// <summary>0 to 1. Tune it in the table; the files themselves are all about equally loud.</summary>
        public float Loud;
        /// <summary>How long the body is. The file goes on a little: a tune rings out, an air runs into its own beginning.</summary>
        public float Seconds;

        public string Path => $"Sound/{Kind}s/{Id}";
    }

    /// <summary>
    /// Every sound of the game (owner 2026-12-26). All of them are written and made by the programs in Doc/Dev/Sound: nothing is
    /// recorded, bought or taken from anywhere.
    /// </summary>
    public static class SoundTable
    {
        public const string CsvPath = "Data/Sounds";
        private static Dictionary<string, SoundRow> all;
        private static readonly Dictionary<string, AudioClip> clips = new();

        public static IReadOnlyDictionary<string, SoundRow> All => all ??= Parse(Resources.Load<TextAsset>(CsvPath) is { } csv ? csv.text : null);

        /// <summary>The row of a sound, or null when there is none of that name.</summary>
        public static SoundRow Find(string id) => id != null && All.TryGetValue(id, out SoundRow row) ? row : null;

        public static AudioClip Clip(SoundRow row)
        {
            if (row == null) return null;
            if (!clips.TryGetValue(row.Id, out AudioClip clip) || !clip) clips[row.Id] = clip = Resources.Load<AudioClip>(row.Path);
            return clip;
        }

        /// <summary>Reads the table. A broken row costs that one sound, not the others.</summary>
        public static Dictionary<string, SoundRow> Parse(string csv)
        {
            var rows = new Dictionary<string, SoundRow>(StringComparer.Ordinal);
            string[] lines = (csv ?? string.Empty).Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string[] c = lines[i].Trim().Split(',');
                if (c.Length < 4 || c[0].Trim().Length == 0 || !Enum.TryParse(c[1].Trim(), true, out SoundKind kind)
                    || !Number(c[2], out float loud) || !Number(c[3], out float seconds) || seconds <= 0f) continue;
                rows[c[0].Trim()] = new SoundRow { Id = c[0].Trim(), Kind = kind, Loud = Mathf.Clamp01(loud), Seconds = seconds };
            }

            return rows;
        }

        private static bool Number(string cell, out float value) => float.TryParse(cell.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}
