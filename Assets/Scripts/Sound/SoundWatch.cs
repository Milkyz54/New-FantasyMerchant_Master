using System;
using FantasyMerchant.City;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sounds
{
    /// <summary>
    /// Listens to what the game tells anyway, and looks at the scenes that are played over it: gold, messages, repairs, a change of hero, doors and
    /// stairs, bed and morning, the opening of a boss, the wedding and the summoning. It never changes anything.
    /// </summary>
    internal sealed class SoundWatch
    {
        private const float Settles = 1.5f, ByHand = 1.2f, Follow = 1f, Handful = 1000f, Patience = .07f, Spoken = .5f, HeartEvery = 1.15f; // as SummonScene draws it

        // A message that only says what has just been heard needs no tone of its own.
        private static readonly string[] Told = { "gift", "sold", "coins_in", "coins_out", "anvil", "hammer", "bubbles", "eat", "drink", "pickup", "set_down", "swap", "hoe", "sow", "pour", "harvest", "alarm", "shine", "twinkle" };

        private readonly SoundHands hands;
        private BuildingSystem lots;
        private HouseDecorationSystem rooms;
        private NightEventSystem nights;
        private string scene, boss;
        private SummonScene.Part? part;
        private float quiet, nextFollow, morningAt = -1f, tellAt = -1f;
        private string tell;
        private int gold = -1, floor, built, shot = -1, beats, tellFrame;
        private bool inHouse, abed, roared, rang, clapped, warned, danced, advanced, tellsLevel;

        public SoundWatch(SoundHands hands) => this.hands = hands;

        public void Begin()
        {
            LedgerSystem.OnBalanceChanged += Gold;
            ToastQueueManager.OnShowRequested += Tell;
            EquipmentUpgradeSystem.OnItemUpgraded += Bettered;
            DurabilityRepairSystem.OnItemRepaired += Repaired;
            HeroSwapSystem.OnSwapSuccess += Swapped;
        }

        public void End()
        {
            LedgerSystem.OnBalanceChanged -= Gold;
            ToastQueueManager.OnShowRequested -= Tell;
            EquipmentUpgradeSystem.OnItemUpgraded -= Bettered;
            DurabilityRepairSystem.OnItemRepaired -= Repaired;
            HeroSwapSystem.OnSwapSuccess -= Swapped;
            Leave();
        }

        private bool Settled => Time.unscaledTime >= quiet;

        /// <summary>Another scene: the noise of the way there. What it tells in its first moments has happened long ago.</summary>
        public void Arrive(string to)
        {
            if (scene != null && scene != to && SoundRules.Way(scene, to) is { } way) SoundHost.Noise(way);
            scene = to;
            quiet = Time.unscaledTime + Settles;
            floor = 0;
            inHouse = false;
            nextFollow = 0f;
            Leave();
        }

        public void Update(in SoundScene now)
        {
            if (now.Title) quiet = Time.unscaledTime + Settles;                 // a save that is put back from there: gold, buildings, the way home
            if (Time.unscaledTime >= nextFollow)
            {
                nextFollow = Time.unscaledTime + Follow;
                Join();
            }
            if (now.Dungeon && now.Floor > 0 && now.Floor != floor)
            {
                if (floor > 0) SoundHost.Noise("stairs");
                floor = now.Floor;
            }
            if (now.InHouse != inHouse)
            {
                inHouse = now.InHouse;
                if (Settled) SoundHost.Noise("door");
            }
            if (tellAt >= 0f && Time.unscaledTime >= tellAt && Time.frameCount > tellFrame)
            {
                tellAt = -1f;
                // The light has sung of a new level already, however long other messages kept this one: it has a tone only while the light must wait.
                if ((!tellsLevel || LevelUpShow.Waiting > 0) && !Array.Exists(Told, id => SoundHost.Since(id) < Spoken)) SoundHost.Noise(tell);
            }
            Bed();
            Raid();
            Dance();
            Advance();
            Opening();
            Wedding();
            Summoning();
        }

        // ---- what the game tells -------------------------------------------------------------------------------------------------------------------
        private void Join()
        {
            if (!lots && BuildingSystem.Instance is { } town && town)
            {
                lots = town;
                built = lots.GetPlacedBuildings().Count;
                lots.PlacementsChanged += Placed;
            }
            if (!rooms && HouseDecorationSystem.Instance is { } home && home)
            {
                rooms = home;
                rooms.OnFurniturePlaced += SetDown;
            }
            if (!nights && UnityEngine.Object.FindFirstObjectByType<NightEventSystem>(FindObjectsInactive.Include) is { } sky && sky)
            {
                nights = sky;
                nights.OnNightEventStarted += Night;
            }
        }

        private void Leave()
        {
            if (lots) lots.PlacementsChanged -= Placed;
            if (rooms) rooms.OnFurniturePlaced -= SetDown;
            if (nights) nights.OnNightEventStarted -= Night;
            (lots, rooms, nights) = (null, null, null);
        }

        // Gold that comes by itself, from buildings that earn, is only just heard.
        private void Gold(int now)
        {
            int change = gold < 0 ? 0 : now - gold;
            gold = now;
            if (change == 0 || !Settled || abed || SleepSequence.IsRunning) return;
            bool meant = Time.unscaledTime - hands.Pressed < ByHand;
            if (change > 0) SoundHost.Noise(change >= Handful ? "sold" : "coins_in", meant ? 1f : .45f);
            else SoundHost.Noise("coins_out", meant ? 1f : .5f);
        }

        private void Tell(ToastQueueEntry message)
        {
            // The tune of a new level belongs to the light the hero stands in, which waits until it can be seen.
            bool level = message.Style == ToastQueueStyle.LevelUp;
            if (level && !LevelUpShow.Sings(message.Message)) SoundHost.Piece("levelup");
            else (tell, tellAt, tellFrame, tellsLevel) = (message.Style == ToastQueueStyle.Failure || SoundNames.Refuses(message.Message) ? "deny" : "note", Time.unscaledTime + Patience, Time.frameCount + 1, level);
        }

        private static void Bettered(string item, int tier) => SoundHost.Noise("anvil", 1f, 1.08f);

        private static void Repaired(string item) => SoundHost.Noise("anvil");

        private void Swapped(string hero)
        {
            if (Settled) SoundHost.Noise("swap");
        }

        private void Placed()
        {
            int now = lots ? lots.GetPlacedBuildings().Count : built;
            if (now > built && Settled) SoundDeeds.Builds();
            built = now;
        }

        private void SetDown(FurnitureItem thing)
        {
            if (Settled) SoundHost.Noise("set_down");
        }

        private static void Night(NightEventType what)
        {
            if (what != NightEventType.None) SoundHost.Noise(what is NightEventType.MonsterRaid or NightEventType.BloodMoon ? "alarm" : "note");
        }

        // ---- bed and morning -----------------------------------------------------------------------------------------------------------------------
        private void Bed()
        {
            bool now = DailySummaryPanelVisibilityBridge.IsOpen;
            if (now && !abed) SoundHost.Piece("goodnight");
            if (!now && abed) morningAt = Time.unscaledTime + 1.6f;
            abed = now;
            if (morningAt < 0f || Time.unscaledTime < morningAt) return;
            morningAt = -1f;
            SoundHost.Noise("rooster", .8f);
            SoundHost.Piece("morning");
        }

        // ---- a boss on the way, and one that has left its heart ----------------------------------------------------------------------------------------
        private void Raid()
        {
            bool coming = BossRaidCommerceAlertPanel.SecondsLeft > 0;
            if (coming && !warned) SoundHost.Noise("alarm");
            warned = coming;
        }

        private void Dance()
        {
            bool now = HeartJoy.On;
            if (now && !danced) SoundHost.Piece("joy");
            danced = now;
        }

        // The game goes on to its next part: more shops, more floors.
        private void Advance()
        {
            bool now = PhaseUnlockPopup.IsVisible;
            if (now && !advanced) SoundHost.Piece("levelup");
            advanced = now;
        }

        // ---- scenes that are played over the game ----------------------------------------------------------------------------------------------------
        private void Opening()
        {
            string now = BossIntroScene.IsVisible ? BossIntroScene.BossId : null;
            if (now != boss)
            {
                if (now != null) SoundHost.Piece("opening");
                else if (SoundHost.PieceNow == "opening") SoundHost.EndPiece(.5f);
                (boss, roared) = (now, false);
            }
            if (boss == null) return;
            if (!roared && BossIntroScene.Age >= BossIntroRules.RoarAt)
            {
                roared = true;
                SoundHost.Noise(SoundNames.Roar("boss_" + boss));
            }
            if (BossIntroScene.Age > BossIntroRules.Seconds - BossIntroRules.Fade && SoundHost.PieceNow == "opening") SoundHost.EndPiece(BossIntroRules.Fade);
        }

        private void Wedding()
        {
            int now = WeddingScene.IsVisible ? WeddingScene.ShotIndex : -1;
            if (now != shot) (shot, rang, clapped) = (now, false, false);
            if (shot != WeddingRules.Kiss) return;
            if (!rang && WeddingScene.ShotAge >= WeddingRules.LipsMeet)
            {
                rang = true;
                SoundHost.Noise("wedding_bells");
            }
            if (clapped || WeddingScene.ShotAge < WeddingRules.TitleAt) return;
            clapped = true;
            SoundHost.Noise("applause");
        }

        private void Summoning()
        {
            SummonScene.Part? now = SummonScene.IsVisible ? SummonScene.Now : null;
            if (now == SummonScene.Part.Listen && SummonScene.Age >= beats * HeartEvery)
            {
                beats = (int)(SummonScene.Age / HeartEvery) + 1;
                SoundHost.Noise("heart");
            }
            if (now == part) return;
            part = now;
            if (now == null) beats = 0;
            string piece = now switch
            {
                SummonScene.Part.Call => "summon_call",
                SummonScene.Part.Eyes => "summon_eyes",
                SummonScene.Part.Answer => SummonScene.Hero != null ? "summon_come" : "summon_quiet",
                _ => null,
            };
            if (piece != null) SoundHost.Piece(piece);
            else if (now == null && SoundHost.PieceNow is { } heard && heard.StartsWith("summon", StringComparison.Ordinal)) SoundHost.EndPiece(1.2f);
        }
    }
}
