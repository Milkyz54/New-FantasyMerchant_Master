using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>Words that stayed in the air beside whoever said them. E takes one of them into the bottle.</summary>
    public sealed class PawDrops : MonoBehaviour
    {
        /// <summary>Who says it, and from which chapter on. The first eight belong to the story and stay until they are taken.</summary>
        public static readonly (string Who, int From)[] Said =
        {
            (PawPeople.Biscuit, 1), (PawPeople.Kettle, 1), (PawPeople.Smudge, 2), (PawPeople.Purl, 2), (PawPeople.Sal, 3), (PawPeople.Pepper, 3), (PawPeople.Tansy, 4), (PawPeople.Thimble, 4),
            (PawPeople.Oar, 2), (PawPeople.Kettle, 2), (PawPeople.Kettle, 2), (PawPeople.Kitten, 2), (PawPeople.Purl, 3), (PawPeople.Smudge, 3), (PawPeople.Biscuit, 2), (PawPeople.Thimble, 2),
        };

        private sealed class Drop
        {
            public int Id;
            public string Who;
            public SpriteRenderer Picture;
            public SeaSpot Spot;
            public Vector2 At;
            public float Age;
        }

        private readonly List<Drop> all = new();

        public IEnumerable<int> InTheAir => all.Select(one => one.Id);

        /// <summary>The next word this cat has not given away yet, or 0. The story's own come first.</summary>
        public static int Next(PawLog log, string who)
        {
            for (int id = 1; id <= PawDew.Drops; id++)
                if (Said[id - 1].Who == who && log.chapter >= Said[id - 1].From && !PawDew.Had(log, id)) return id;
            return 0;
        }

        /// <summary>How many words the story still wants from this visit.</summary>
        public static int Wanted(PawLog log)
        {
            int count = 0;
            for (int id = 1; id <= PawDew.StoryDrops; id++) if (log.chapter == Said[id - 1].From && !PawDew.Had(log, id)) count++;
            return count;
        }

        /// <summary>What somebody just said stays in the air beside them.</summary>
        public void Say(string who)
        {
            var log = PawHarbor.Log;
            int id = Next(log, who);
            if (id == 0 || all.Exists(one => one.Id == id || one.Who == who)) return;
            var teller = PawHarbor.Live.Who(who);
            if (!teller) return;
            Vector2 at = teller.At + new Vector2(1.15f, -.1f);
            for (int i = 0; i < 8 && !PawGround.Open(at, .2f); i++) at = teller.At + new Vector2(Mathf.Cos(i * .8f), Mathf.Sin(i * .8f) * .7f) * 1.25f;
            var drop = new Drop { Id = id, Who = who, At = at };
            drop.Picture = PawArt.Put(transform, "Dew", PawArt.Get("pp_dew"), at, WorldArt.Standing);
            WorldGlow.With(drop.Picture, PawArt.Lamps("pp_dew"));
            drop.Spot = SeaSpot.Put(drop.Picture.transform, "PickUp", Vector2.zero, PawWords.PickDew, 1.5f, TownFolk.Weight, () => !PawHarbor.Live.Telling, () => Take(drop), .8f);
            all.Add(drop);
            SoundHost.Noise("paw_dew_born", .7f);
            PawHarbor.Live.Hud.Sound("“" + GameLanguage.Say(PawDew.Words(id)) + "”", 4f);
        }

        /// <summary>For the walk as a cat, where one hears it without being seen.</summary>
        public bool Overhear(int id)
        {
            var log = PawHarbor.Log;
            if (!PawDew.Take(log, id)) return false;
            Held(id);
            return true;
        }

        private static void Held(int id)
        {
            SoundHost.Noise("paw_dew_pick", .8f);
            PawHarbor.Live.Hud.Hold(PawWords.NewWord, "“" + GameLanguage.Say(PawDew.Words(id)) + "”", PawHarbor.Log.dew.Length + " / " + PawRules.BottleSize, PawArt.Get("pp_bottle"), 3.4f);
        }

        private void Take(Drop drop)
        {
            var log = PawHarbor.Log;
            if (!PawDew.Take(log, drop.Id, PawDew.OfStory(drop.Id) ? 0 : Wanted(log)))
            {
                SoundHost.Noise("paw_dew_bounce", .7f);
                PawHarbor.Live.Hud.Sound(PawWords.BottleFull);
                return;
            }
            Held(drop.Id);
            Remove(drop);
        }

        private void Remove(Drop drop)
        {
            all.Remove(drop);
            Destroy(drop.Picture.gameObject);
        }

        /// <summary>Whoever goes on takes their words along, except for those the story waits for.</summary>
        public void Clear()
        {
            foreach (var one in all.ToArray()) Remove(one);
        }

        private void Update()
        {
            var frames = PawArt.Frames("pp_dew");
            foreach (var one in all)
            {
                one.Age += PawHarbor.Step;
                float up = .5f + .12f * Mathf.Sin(one.Age * 2f);
                one.Picture.transform.localPosition = one.At + Vector2.up * up;
                if (frames.Length > 0) one.Picture.sprite = frames[(int)(one.Age * 4f) % frames.Length];
            }
            if (all.Count > 0 && all.Find(one => PawDew.Had(PawHarbor.Log, one.Id)) is { } gone) Remove(gone);
        }
    }
}
