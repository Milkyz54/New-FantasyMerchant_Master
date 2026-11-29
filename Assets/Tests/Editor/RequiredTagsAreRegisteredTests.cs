using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditorInternal;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// A tag the code assigns but Project Settings does not define costs one console error per object
    /// and leaves the object Untagged. "Hazard" was missing while the same dungeon layout registered
    /// SpawnZone, PlayerStart and BossSpawn, so floor 10 alone logged over a hundred errors — and
    /// nothing caught it, because the floors with hazard cells had never been reached.
    ///
    /// Both TrySetTag helpers wrap the assignment in catch (UnityException), which does not stop the
    /// error: Unity logs it rather than throwing. Swallowing it is not a substitute for the tag
    /// existing, so this checks the tag list instead.
    /// </summary>
    public class RequiredTagsAreRegisteredTests
    {
        [Test]
        public void EveryTagTheCodeAssigns_IsDefinedInProjectSettings()
        {
            var defined = new HashSet<string>(InternalEditorUtility.tags);

            foreach (string tag in new[]
                     {
                         // §NC tag-based collision
                         WorldMovementTagDefinitions.Solid,
                         WorldMovementTagDefinitions.Trigger,
                         WorldMovementTagDefinitions.FloorDeco,
                         WorldMovementTagDefinitions.Bridge,

                         // Dungeon floor layout markers
                         DungeonFloorLayoutPhysics.HazardTag,
                         "SpawnZone",
                         "PlayerStart",
                         "BossSpawn",

                         // SceneSetupTool tags the house with this; it was never defined either,
                         // which is the same omission Hazard was, just in an editor tool.
                         "Interactable"
                     })
            {
                Assert.IsTrue(
                    defined.Contains(tag),
                    $"'{tag}' is assigned in code but missing from Project Settings → Tags, " +
                    "so every object that wants it logs an error and stays Untagged.");
            }
        }
    }
}
