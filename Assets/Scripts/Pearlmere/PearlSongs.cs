using System;
using System.Collections.Generic;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>A song the city remembers: the tune of one of its places, or a piece that was heard once and is kept from then on.</summary>
    public sealed class PearlTrack
    {
        /// <summary>What Lune says of it.</summary>
        public readonly string Name, About;
        /// <summary>The place whose tune it is (see <see cref="PearlCity.Part"/>), or the short piece; one of the two.</summary>
        public readonly string Part, Piece;
        private readonly Func<PearlLog, bool> known;

        public PearlTrack(string name, string about, string part, string piece, Func<PearlLog, bool> known = null) => (Name, About, Part, Piece, this.known) = (name, about, part, piece, known);

        public bool Known(PearlLog log) => known == null || known(log);
    }

    public static class PearlSongs
    {
        private static readonly PearlTrack[] first =
        {
            new("The Song With a Hole in It", "That is the one you finished. It still has your fingerprints.", null, "pearl_song"),
            new("Lantern Square, Morning", "Everybody hums this one on the way to the noodles.", "day", null),
            new("Lantern Square, Night", "Slower. The lamps get tired as well.", "night", null),
            new("The First Street", "Nerissa dusted to this one for four hundred years.", "old", null),
            new("The Queen’s Hall", "It has nine pauses. She added two for dignity.", "hall", null, log => PearlStory.Past(log, "r3_door")),
            new("The Day Without Blue", "We keep it, so that we notice next time.", "grey", null, log => (log.paid & 1 << (int)PearlDebt.Blue) != 0),
            new("She Looked at You", "I have only ever sung this one with my eyes shut.", null, "pearl_eye", log => PearlStory.Past(log, "r3_pool")),
        };

        private static readonly PearlTrack home = new("Wake Gently", "The last line has no words. She took them with her.", null, "pearl_home", log => log.ending == 1);
        private static readonly PearlTrack lull = new("Ten More Years", "She agreed to this one. It is the best thing I ever sang.", null, "pearl_lull", log => log.ending == 2);

        /// <summary>The songs on the shelf: seven, and the one that ended the story, whichever it was.</summary>
        public static List<PearlTrack> Of(PearlLog log) => new(first) { log.ending == 2 ? lull : home };

        /// <summary>Every song there is, for the translations and their test.</summary>
        public static IEnumerable<PearlTrack> All => new List<PearlTrack>(first) { home, lull };
    }

    /// <summary>
    /// The Hall of Songs. Lune sits over the shelf; every song the city remembers can be heard again, with a word of hers, and the tune of the lights can be
    /// practised before it is needed.
    /// </summary>
    public sealed class PearlHall : PearlPanel
    {
        private static readonly int[] Lessons = { 3, 4, 5 };
        private PearlTrack plays;
        private float until, beat, rest;
        private string says;
        private readonly List<Image> notes = new();

        /// <summary>The place whose tune was asked for, while the window is open; null otherwise.</summary>
        public static string Choice => Now<PearlHall>() is { plays: { } track } ? track.Part : null;

        /// <summary>The song that sounds now, for whoever wants to know.</summary>
        public static PearlTrack Plays => Now<PearlHall>() is { } hall ? hall.plays : null;
        public static string Says => Now<PearlHall>() is { } hall ? hall.says : null;

        public static void Enter(string word = null)
        {
            var hall = Open<PearlHall>();
            hall.says = word ?? PearlWords.TouchOne;
            hall.Draw();
        }

        private void Draw()
        {
            Window(PearlWords.HallOfSongs, 1376f, 800f);
            notes.Clear();
            var log = SeaSaveBridge.Now.Pearl;
            var songs = PearlSongs.Of(log);
            PearlSkin.Piece(Card, "shelf", 48f, 46f);
            PearlSkin.Piece(Card, "medal", 62f, 46f);
            Picture(Card, PearlArt.Get(plays != null && PearlArt.Get("mer_lune_glad") ? "mer_lune_glad" : "mer_lune"), 76f, 60f, 140f, 140f, 2);
            At(PearlSkin.Frame(Card, "Say", "say"), 262f, 64f, 1054f, 130f);
            PearlSkin.Piece(Card, "tail", 232f, 150f);
            Put(says, 292f, 70f, 860f, 118f, HeadText, PearlSkin.Ink);
            for (int i = 0; i < 3; i++)
            {
                var note = Picture(Card, PearlArt.Get("i_note" + i), 1160f + i * 44f, 96f, 40f, 60f, 2);
                note.enabled = plays != null;
                rest = note.rectTransform.anchoredPosition.y;
                notes.Add(note);
            }
            Band(string.Format(PearlWords.Remembers, songs.FindAll(one => one.Known(log)).Count, songs.Count), 60f, 212f, 1256f, "head_sea");
            for (int i = 0; i < songs.Count; i++) Row(songs[i], songs[i].Known(log), i);
            var desk = PearlSkin.Frame(Card, "Lessons", "deep");
            At(desk, 60f, 652f, 1000f, 96f);
            At(Label(desk.transform, "Practise", PearlWords.Practise, HeadText, PearlSkin.Gold), 28f, 24f, 250f, 42f);
            for (int i = 0; i < Lessons.Length; i++)
            {
                int many = Lessons[i];
                var button = PearlSkin.Press(desk.transform, "Practise" + many, string.Format(PearlWords.Notes, many), "sea");
                At(button, 286f + i * 232f, 17f, 220f, 60f);
                button.onClick.AddListener(() => Practise(many));
            }
            Button(PearlWords.Back, 1096f, 670f, 220f, 60f, "shell", No);
        }

        private void Row(PearlTrack track, bool known, int i)
        {
            bool now = known && track == plays;
            var row = PearlSkin.Frame(Card, "Song" + i, now ? "card_on" : known ? "card" : "card_off");
            At(row, i % 2 == 0 ? 60f : 696f, 282f + i / 2 * 90f, 620f, 82f);
            PearlSkin.Piece(row.transform, "bubble", 12f, 9f);
            var sign = Picture(row.transform, PearlArt.Get("i_note" + i % 3), 20f, 17f, 48f, 48f, 2);
            sign.color = known ? Color.white : new Color(1f, 1f, 1f, .35f);
            At(Label(row.transform, "Name", known ? track.Name : PearlWords.NotSung, HeadText, known ? PearlSkin.Ink : PearlSkin.Soft), 90f, 8f, known ? 350f : 500f, 64f);
            if (!known) return;
            var button = PearlSkin.Press(row.transform, "Play", now ? PearlWords.StopSong : PearlWords.Listen, now ? "coral" : "sea");
            At(button, 446f, 11f, 160f, 60f);
            button.onClick.AddListener(() => Play(track));
        }

        /// <summary>Lets one of them be heard, or stops it when it is the one that sounds.</summary>
        public void Play(PearlTrack track)
        {
            bool same = plays == track;
            Quiet();
            if (!same && track.Known(SeaSaveBridge.Now.Pearl))
            {
                plays = track;
                says = track.About;
                until = float.MaxValue;
                if (track.Piece != null)
                {
                    SoundHost.Piece(track.Piece);
                    until = Time.unscaledTime + (SoundTable.Find(track.Piece)?.Seconds ?? 10f);
                }
            }
            Draw();
        }

        private void Quiet()
        {
            if (plays?.Piece != null) SoundHost.EndPiece();
            plays = null;
        }

        public void Practise(int many)
        {
            Quiet();
            Shut();
            PearlSong.Practise(many, (whole, missed) => Enter(!whole ? PearlWords.HalfSung : missed == 0 ? PearlWords.EveryNote : string.Format(PearlWords.SomeNotes, missed)));
        }

        protected override void Step()
        {
            if (plays == null) return;
            if (Time.unscaledTime >= until)
            {
                plays = null;
                Draw();
                return;
            }
            // The notes go up and down with it.
            beat += Mathf.Min(Time.unscaledDeltaTime, .05f);
            for (int i = 0; i < notes.Count; i++) notes[i].rectTransform.anchoredPosition = new Vector2(notes[i].rectTransform.anchoredPosition.x, rest + Mathf.Round(Mathf.Sin(beat * 4f + i * 1.3f) * 5f) * 2f);
        }

        protected override void No()
        {
            Quiet();
            Shut();
        }
    }
}
