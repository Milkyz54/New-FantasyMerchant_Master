using FantasyMerchant.Map;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-2b: scatters gather nodes across a scene's play rect, skipping any spot already occupied by
    /// a collider (house, warp gate, building, NPC, or an already-placed node) so nodes never overlap
    /// obstacles. Runs a couple of frames after scene load so other AfterSceneLoad bootstraps (warps,
    /// house) have registered their colliders. New system only — does not touch existing scene objects.
    /// </summary>
    public sealed class FarmGatherRuntimeSpawner : MonoBehaviour
    {
        public Bounds Area;
        public int TargetCount = 12;
        public float Spacing = 2.4f;

        // A node is rejected if any collider sits within this radius of the candidate spot.
        private const float BlockRadius = 1.1f;

        // Colliders larger than this are treated as ground / zone / lake (not obstacles).
        private const float ObstacleMaxSize = 12f;

        private bool spawned;

        private void Start()
        {
            StartCoroutine(SpawnAfterColliders());
        }

        private IEnumerator SpawnAfterColliders()
        {
            // Let warp / house / building bootstraps register their colliders first.
            yield return null;
            yield return null;
            Spawn();
        }

        private void Spawn()
        {
            if (spawned)
            {
                return;
            }

            spawned = true;

            bool forest = gameObject.scene.name == ForestNavContext.ForestSceneName;
            bool lake = gameObject.scene.name == LakeNavContext.LakeSceneName;
            if (forest || lake) Physics2D.SyncTransforms();
            List<Vector3> candidates = BuildScatter();
            int placed = 0;
            for (int i = 0; i < candidates.Count && placed < TargetCount; i++)
            {
                Vector3 pos = candidates[i];
                if (lake && (pos.x > 5.8f && pos.y < .1f || pos.x > 1 && pos.y < -1.8f
                    || Mathf.Abs(pos.y - 1.5f) < 1.15f
                    || pos.x < -8.3f && Mathf.Abs(pos.y - 1.7f) < 3.7f)) continue; // Noland's shopfront
                if ((forest && ForestScenery.KeepClear(pos)) || IsBlocked(pos))
                {
                    continue;
                }

                CreateNode(ResolveKind(gameObject.scene.name, placed), pos);
                placed++;
            }
        }

        // Keep existing positions and node types except for every other forest rock.
        public static FarmGatherKind ResolveKind(string scene, int index)
        {
            if (scene == "ForestZone" && index % 8 == 5) return FarmGatherKind.IronDeposit;
            return (FarmGatherKind)(index % 4);
        }

        private List<Vector3> BuildScatter()
        {
            var grid = new List<Vector3>();
            const float pad = 1.0f;
            float minX = Area.min.x + pad;
            float maxX = Area.max.x - pad;
            float minY = Area.min.y + pad;
            float maxY = Area.max.y - pad;

            int idx = 0;
            for (float y = maxY; y >= minY; y -= Spacing)
            {
                for (float x = minX; x <= maxX; x += Spacing)
                {
                    float jx = (Mathf.PerlinNoise(idx * 0.37f, 1.3f) - 0.5f) * (Spacing * 0.6f);
                    float jy = (Mathf.PerlinNoise(2.1f, idx * 0.41f) - 0.5f) * (Spacing * 0.6f);
                    grid.Add(new Vector3(
                        Mathf.Clamp(x + jx, minX, maxX),
                        Mathf.Clamp(y + jy, minY, maxY),
                        0f));
                    idx++;
                }
            }

            return Interleave(grid);
        }

        // Spread picks across the whole map first (instead of filling row-by-row) when capped by count.
        private static List<Vector3> Interleave(List<Vector3> src)
        {
            var outList = new List<Vector3>(src.Count);
            int step = Mathf.Max(1, src.Count / 12);
            for (int offset = 0; offset < step; offset++)
            {
                for (int i = offset; i < src.Count; i += step)
                {
                    outList.Add(src[i]);
                }
            }

            return outList;
        }

        private bool IsBlocked(Vector3 worldPos)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, BlockRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D h = hits[i];
                if (h == null)
                {
                    continue;
                }

                // Ignore the player so node positions stay deterministic regardless of where the hero
                // spawns / stands (keeps depletion keys stable across re-entries).
                if (h.CompareTag("Player") || h.transform.CompareTag("Player"))
                {
                    continue;
                }

                Vector3 size = h.bounds.size;
                if (size.x < ObstacleMaxSize && size.y < ObstacleMaxSize)
                {
                    return true;
                }
            }

            return false;
        }

        private void CreateNode(FarmGatherKind kind, Vector3 worldPos)
        {
            GameObject go = new GameObject("GatherNode_" + kind);
            go.transform.SetParent(transform, false);
            go.transform.position = worldPos;
            FarmGatherNode node = go.AddComponent<FarmGatherNode>();
            node.Configure(kind, 3, ColorFor(kind), ScaleFor(kind));
        }

        private static Color ColorFor(FarmGatherKind kind)
        {
            switch (kind)
            {
                case FarmGatherKind.IronDeposit:
                    return new Color(0.78f, 0.38f, 0.2f, 1f);
                case FarmGatherKind.Tree:
                    return new Color(0.22f, 0.55f, 0.22f, 1f);
                case FarmGatherKind.Rock:
                    return new Color(0.52f, 0.52f, 0.58f, 1f);
                case FarmGatherKind.GrassBush:
                    return new Color(0.42f, 0.8f, 0.35f, 1f);
                default:
                    return new Color(0.62f, 0.42f, 0.26f, 1f);
            }
        }

        private static Vector3 ScaleFor(FarmGatherKind kind)
        {
            switch (kind)
            {
                case FarmGatherKind.Tree:
                    return new Vector3(0.9f, 1.4f, 1f);
                case FarmGatherKind.Rock:
                    return new Vector3(0.9f, 0.8f, 1f);
                case FarmGatherKind.GrassBush:
                    return new Vector3(0.85f, 0.6f, 1f);
                default:
                    return new Vector3(0.85f, 0.7f, 1f);
            }
        }
    }
}
