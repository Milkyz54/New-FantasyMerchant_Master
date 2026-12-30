using System;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>Everything that is said and written in Plumhollow. English; the other languages stand in Languages/Plumhollow.csv.</summary>
    public static class PlumWords
    {
        public const string Town = "Plumhollow";

        private static readonly (string Id, string Name)[] Names =
        {
            ("bao", "Old Bao"), ("hua", "Auntie Hua"), ("dou", "Grandpa Dou"), ("yushan", "Yu Shan"), ("lian", "Lian"), ("gu", "Master Gu"), ("cha", "Madam Cha"), ("jun", "Jun"),
        };

        public static string Name(string id)
        {
            foreach (var (known, name) in Names) if (known == id) return name;
            return "";
        }

        public static string TalkTo(string id) => Name(id) is { Length: > 0 } name ? string.Format(Pearlmere.PearlWords.TalkTo, name) : Pearlmere.PearlWords.TalkToSomebody;

        public static string Hail(string cargo) => "Hail";
    }
}
