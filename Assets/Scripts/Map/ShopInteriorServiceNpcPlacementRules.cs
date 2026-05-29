using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Keeps wedding/construction NPCs at registry positions inside ShopInterior scenes.</summary>
    public static class ShopInteriorServiceNpcPlacementRules
    {
        public static void ApplyForScene(Scene scene)
        {
            if (!scene.IsValid() || !ShopInteriorRegistry.IsShopInteriorScene(scene.name))
            {
                return;
            }

            if (!ShopInteriorRegistry.TryGetBySceneName(scene.name, out ShopInteriorDef def)
                || def.Npcs == null)
            {
                return;
            }

            for (int i = 0; i < def.Npcs.Length; i++)
            {
                ShopNpcSpawnDef npc = def.Npcs[i];
                if (npc.Role != ShopNpcSpawnRole.ServiceWedding
                    && npc.Role != ShopNpcSpawnRole.ServiceConstruction)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(npc.ObjectName))
                {
                    continue;
                }

                GameObject go = GameObject.Find(npc.ObjectName);
                if (go == null)
                {
                    continue;
                }

                go.transform.position = npc.LocalPosition;
            }
        }
    }
}
