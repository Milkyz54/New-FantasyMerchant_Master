using System;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// Those who live in the harbor besides the ten the story is about: each has a trade, a corner of the island, and a name that was borrowed from some thing.
    /// What they say is in Resources/Data/Pawprint.txt under their name: two things by turns, and a third when the names have come back.
    /// </summary>
    public static class PawNeighbours
    {
        public readonly struct One
        {
            public readonly string Id, Name;
            public readonly float Voice, Roam;
            public readonly Vector2 At;
            public readonly PawPose Pose;
            public One(string id, string name, float voice, float x, float y, float roam = 0f, PawPose pose = PawPose.Stand) => (Id, Name, Voice, At, Roam, Pose) = ("r_" + id, name, voice, new Vector2(x, y), roam, pose);
        }

        public const int Sayings = 2;

        public static readonly One[] All =
        {
            new("fisher", "Minnow", .92f, -23f, -21.6f), new("yarner", "Twill", 1.12f, 2.6f, -29.9f), new("grocer", "Radish", .86f, 17.6f, 27.2f), new("post", "Quill", 1.18f, -22.9f, -11.6f, 3f),
            new("gran", "Grandma Custard", .94f, -25f, -8.9f, 0f, PawPose.Sit), new("watch", "Wick", .72f, -19.3f, -13.8f, 2.5f), new("garden", "Clover", 1.2f, 22.4f, -5f, 1.6f), new("fiddler", "Jig", 1.04f, -25.8f, -2.4f),
            new("miller", "Bran", .7f, -22.4f, 23f, 1.5f), new("painter", "Dabs", 1.1f, 17.6f, -5.2f), new("kid0", "Crumb", 1.56f, 14.2f, 6.2f, 2.2f), new("kid1", "Sprinkle", 1.66f, 15.4f, 6.6f, 2.2f),
        };

        public static One? Of(string id)
        {
            int at = Array.FindIndex(All, one => one.Id == id);
            return at < 0 ? null : All[at];
        }
    }
}
