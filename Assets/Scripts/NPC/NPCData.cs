using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>NPC gender enum used for romance/marriage rules (same-gender supported per design).</summary>
    public enum NPCGender
    {
        Male,
        Female,
        Other
    }

    /// <summary>
    /// Skeleton data class for a single NPC entry (see <c>NPCData.json</c> and
    /// <c>NPCRelationship_Design.md</c>). Holds basic profile, shop hours, gift preferences,
    /// dateable flag, and family link. Used by <see cref="NPCRelationshipSystem"/> and
    /// <see cref="GiftInteraction"/>.
    /// </summary>
    [Serializable]
    public class NPCData
    {
        public string id;
        public string nameEn;
        public string gender;
        public string role;
        public string lovedGiftId;
        public int shopOpenHour;
        public int shopCloseHour;
        public bool dateable;
        public string familyMemberId;
        public string location;
        public string personality;
        public List<string> dislikedGiftIds;
    }

    /// <summary>Skeleton root container matching <c>NPCData.json</c> top-level structure.</summary>
    [Serializable]
    public class NPCDataRoot
    {
        public int schemaVersion;
        public string source;
        public NPCData[] npcs;
    }

    /// <summary>
    /// Heart progression stages defined in the design doc (Friend → Close Friend → Romantic → Married).
    /// </summary>
    public enum NPCRelationshipStage
    {
        Friend = 0,
        CloseFriend = 1,
        Romantic = 2,
        Married = 3
    }

    /// <summary>
    /// Skeleton runtime relationship state per NPC (hearts, gift counter toward next heart,
    /// daily gift flag, marriage flag). Persisted by NPCRelationshipSaveBridge.
    /// </summary>
    [Serializable]
    public class NPCRelationshipState
    {
        public string npcId;
        public int redHearts;
        public int pinkHearts;
        public int giftsTowardNextHeart;
        public bool giftGivenToday;
        public bool talkedToday;
        public bool married;
        public int spouseGiftDay;
    }
}
