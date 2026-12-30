using System;
using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using UnityEngine;

namespace FantasyMerchant.UI
{
    // A visit to Plumhollow is spent in the town itself. Rooms, counters and story pages open over it and close back into it.
    public sealed partial class FarlightScene
    {
        /// <summary>In front of the house at home, for a visit that was loaded in the town and never left from a door.</summary>
        private static readonly Vector3 HomeDoor = new(-1.5f, -1.8f, 0f);

        /// <summary>Where the road story is met out of doors: the board in the square, the last lantern and the door of the records.</summary>
        internal static readonly Vector2 NoticeAt = new(-7.8f, -16f), LanternAt = new(44.4f, -7.2f), RecordsAt = new(20.6f, 23.2f);

        /// <summary>Tests of the painted street in the old window keep it. Players land in the town.</summary>
        internal static bool StreetForTests;

        private static bool homeward, firstSight;

        private static bool NewTown => !StreetForTests && PlayerPositionSaveBridge.IsSceneInBuildSettings(PlumTown.Scene);
        private static DebtJournal Journal => SeaSaveBridge.Owner ? DebtSaveBridge.Current(SeaSaveBridge.Owner) : null;

        /// <summary>The road is open and leads on: nobody comes round to the square again.</summary>
        internal static bool RoadOpen => Journal is { } book && book.Road.Open(SeaSaveBridge.Day);

        // From the wagon into the town. False when there is none to go to, and the painted street has to do.
        private bool IntoTown()
        {
            if (!NewTown) return false;
            if (clock.CurrentHour >= 23) Launch(true);
            else
            {
                Riverside();
                firstSight = crossing && Visit.Trips == 1;
                coach.gameObject.SetActive(crossing && elapsed > 0f);    // it flies on until the town is there
            }
            return crossing || flying;
        }

        private static void Settle(PlumTown town)
        {
            town.gameObject.AddComponent<DebtOpening>();    // the journal, the purse and the save of this visit
            void Put(string name, Vector2 at, string label, int weight, Func<DebtJournal, bool> open, Action<FarlightScene> use) =>
                SeaSpot.Put(town.transform, name, at, label, 2.1f, weight, () => Journal is { } book && book.HasPage(1) && open(book), () =>
                {
                    if (Over(town) is { } scene) use(scene);
                });
            Put("RoadBoard", NoticeAt, "Road Questions", 28, _ => true, scene => scene.Notebook());
            Put("AfterTheAccount", NoticeAt, "After the account", 29, book => book.Road.Available(book, PlumBeat.Epilogue), scene => scene.InspectRoad(PlumBeat.Epilogue));
            Put("LastLantern", LanternAt, "Last lantern", 28, book => book.Road.Available(book, PlumBeat.Lantern), scene => scene.InspectRoad(PlumBeat.Lantern));
            Put("Records", RecordsAt, "Records", 28, _ => true, scene => scene.Enter(Study));
            if (!firstSight) return;
            firstSight = false;
            town.StartCoroutine(FirstSight(town));
        }

        // The first time the eye goes up to the five governors before it comes down to the landing. Any key shortens it.
        private static IEnumerator FirstSight(PlumTown town)
        {
            while (SceneCurtain.Covers) yield return null;
            town.Eye.LookUp(true);
            float seen = 0f;
            while (seen < 1.6f && !SeaTalk.Pressed && !Input.GetKeyDown(KeyCode.Escape))
            {
                if (town.Eye.Arrived) seen += Mathf.Min(Time.unscaledDeltaTime, .05f);
                yield return null;
            }
            town.Eye.LookUp(false);
        }

        // An empty page over the town. The evening sky of the flight stays away: what lies behind it is the town.
        private static FarlightScene Over(PlumTown town)
        {
            var host = town ? town.GetComponent<DebtOpening>() : null;
            if (current || !host || town.Telling || SceneCurtain.Covers || !host.Book.Visit.AtMarket(host.Day) || host.Danger) return null;
            StartVisit(host, false);
            current.transform.Find("Night").gameObject.SetActive(false);
            foreach (Transform part in current.stage) part.gameObject.SetActive(false);
            return current;
        }

        // Whoever keeps a shop asks the hero in, Madam Cha to her tea while it waits. Jun has no shop and talks where he stands.
        private static void CallOn(PlumTown town, int seller)
        {
            if (Over(town) is not { } scene) return;
            if (seller == 7) scene.Talk(7);
            else if (seller == 6 && scene.Road.Available(scene.book, PlumBeat.Tea)) scene.Tea();
            else scene.Enter(seller);
        }

        private void Enter(int id)
        {
            room = id;
            inside = new Vector2(240, 209);
            SoundHost.Noise("plum_eaves", .66f);
            Explore();
        }

        /// <summary>Past the last lantern and in the west again: Madam Cha has a question, or the others wonder how quick it was.</summary>
        internal static void CameRound(PlumTown town)
        {
            if (Journal is not { } book) return;
            bool tea = book.Road.Available(book, PlumBeat.Tea);
            if (!tea && !book.Road.Available(book, PlumBeat.Loop) || Over(town) is not { } scene) return;
            if (tea) scene.Tea();
            else scene.Returned();
        }

        // Out of doors there is the town and no painted street, so the page closes. A room keeps the dark round it.
        private bool BackToTown()
        {
            if (!PlumTown.Live) return false;
            transform.Find("Night").gameObject.SetActive(room >= 0);
            if (room >= 0) return false;
            moving = false;
            StartCoroutine(CloseAfterThisPress());
            return true;
        }

        // A frame later, or the E that leaves a shop would open it again.
        private IEnumerator CloseAfterThisPress()
        {
            yield return null;
            CloseScene();
        }

        private void GoHome()
        {
            var town = PlumTown.Live;
            CloseScene();
            LeaveRiver(town);
        }
    }
}
