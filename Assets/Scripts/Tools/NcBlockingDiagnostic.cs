#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using FantasyMerchant.Core;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// Editor-only Phase NC diagnostic. Logs the live state of the open-world movement-blocking chain
    /// (gate · player bridges · Solid colliders · play-area bounds) automatically: one full dump a few
    /// seconds after load, then a compact sample line whenever the hero moves or its blocked state
    /// flips. Hotkey F6 forces an extra full dump (function keys such as F10 are swallowed by the
    /// editor/OS menu handling, so the sampling loop is the reliable path). Not in player builds.
    /// </summary>
    internal sealed class NcBlockingDiagnostic : MonoBehaviour
    {
        private const float SampleInterval = 1f;
        private const float FullDumpDelay = 2.5f;
        private const float MoveEpsilon = 0.05f;
        private const float VisibleReportRange = 18f;
        private const int VisibleReportMaxLines = 40;

        [SerializeField] private KeyCode hotKey = KeyCode.F6;

        private float nextSampleTime;
        private bool didFullDump;
        private bool hasLastSample;
        private Vector2 lastSampledPosition;
        private bool lastSampledBlocked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<NcBlockingDiagnostic>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(NcBlockingDiagnostic));
            DontDestroyOnLoad(go);
            go.AddComponent<NcBlockingDiagnostic>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(hotKey))
            {
                Dump();
                return;
            }

            if (Time.unscaledTime < nextSampleTime)
            {
                return;
            }

            nextSampleTime = Time.unscaledTime + SampleInterval;

            if (!didFullDump)
            {
                if (Time.timeSinceLevelLoad < FullDumpDelay)
                {
                    return;
                }

                didFullDump = true;
                Dump();
                return;
            }

            SampleCompact();
        }

        /// <summary>One short line per meaningful change — enough to spot why a step was (not) blocked
        /// without needing a hotkey that the editor may swallow.</summary>
        private void SampleCompact()
        {
            PlayerController pc = FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
            if (pc == null)
            {
                return;
            }

            var rb = pc.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                return;
            }

            Collider2D selfCol = pc.GetComponent<Collider2D>();
            float radius = WorldMovementBlockingRules.ResolveBodyRadius(rb, selfCol);
            Vector2 pos = rb.position;
            bool blocked = WorldMovementBlockingRules.WouldBlockPosition(
                pos, radius, pc.gameObject.GetInstanceID(), selfCol);

            bool moved = !hasLastSample || (pos - lastSampledPosition).sqrMagnitude > MoveEpsilon * MoveEpsilon;
            bool flipped = !hasLastSample || blocked != lastSampledBlocked;
            if (!moved && !flipped)
            {
                return;
            }

            hasLastSample = true;
            lastSampledPosition = pos;
            lastSampledBlocked = blocked;

            L($"sample pos={pos} r={radius:0.##} blocked={blocked}"
                + $" | area={WorldMovementPlayAreaBoundsRules.IsOutsidePlayArea(pos, radius)}"
                + $" lake={LakeBridgeWalkableRules.BlocksHeroMovement(pos)}"
                + $" solid={WorldMovementTagBlockingRules.OverlapsSolid(pos, radius, selfCol)}"
                + $" | near: {DescribeNearbySolids(pos, radius + 1f, selfCol)}");
        }

        private static string DescribeNearbySolids(Vector2 pos, float radius, Collider2D selfCol)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(pos, radius);
            if (hits == null || hits.Length == 0)
            {
                return "<none>";
            }

            var sb = new StringBuilder();
            int listed = 0;
            for (int i = 0; i < hits.Length && listed < 6; i++)
            {
                Collider2D h = hits[i];
                if (h == null || h.isTrigger || WorldMovementActorRootRules.SharesMovementBody(h, selfCol))
                {
                    continue;
                }

                sb.Append($"[{h.name} tag='{h.tag}' solid={HasSolidTag(h.transform)} d={Vector2.Distance(pos, h.bounds.ClosestPoint(pos)):0.##}] ");
                listed++;
            }

            return listed == 0 ? "<no non-trigger>" : sb.ToString();
        }

        private static void L(string line)
        {
            Debug.Log("[NC] " + line);
            s_dumpFile?.AppendLine(line);
        }

        /// <summary>Full dumps are also written next to the test results so long lines are readable in
        /// full (the console truncates them).</summary>
        private static StringBuilder s_dumpFile;

        private static void FlushDumpFile()
        {
            if (s_dumpFile == null)
            {
                return;
            }

            try
            {
                string path = System.IO.Path.Combine(Application.dataPath, "..", "NcDiagnostic.txt");
                System.IO.File.WriteAllText(System.IO.Path.GetFullPath(path), s_dumpFile.ToString());
            }
            catch (System.IO.IOException)
            {
                // Diagnostics must never break a play session.
            }

            s_dumpFile = null;
        }

        private void Dump()
        {
            s_dumpFile = new StringBuilder();
            Scene scene = SceneManager.GetActiveScene();
            L("===== DIAGNOSTIC =====");
            L($"scene='{scene.name}' ShouldApply={WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking()}"
                + $" DisableNc={WorldMovementBlockingScenePolicyRules.TemporarilyDisableNc}"
                + $" SuppressTests={WorldMovementBlockingScenePolicyRules.SuppressForTests}");

            // Enumerate every PlayerController (the object that owns the movement hook)
            PlayerController[] controllers = FindObjectsByType<PlayerController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            L($"PlayerControllers found: {controllers.Length}");
            for (int i = 0; i < controllers.Length; i++)
            {
                PlayerController pc = controllers[i];
                GameObject go = pc.gameObject;
                var rb = go.GetComponent<Rigidbody2D>();
                L($"  PC[{i}] '{go.name}' tag='{go.tag}' active={go.activeInHierarchy} enabled={pc.enabled}"
                    + $" rb={(rb != null ? rb.bodyType.ToString() : "NULL")} pos={(Vector2)go.transform.position}");
                L($"    bridges Shape={Has<WorldMovementPlayerColliderShapeBridge>(go)}"
                    + $" RbPolicy={Has<WorldMovementPlayerRigidbodyPolicyBridge>(go)}"
                    + $" FixedClamp={Has<WorldMovementPlayerFixedClampBridge>(go)}"
                    + $" LateClamp={Has<WorldMovementPlayerLateClampBridge>(go)}");

                L($"    GATE CanMove={pc.CanMove} sitting={(HeroSitRestSystem.Instance != null ? HeroSitRestSystem.Instance.IsSitting.ToString() : "noSystem")}"
                    + $" pendingRestore={PlayerPositionMainLateApplyBridge.HasPendingRestore}");

                if (rb != null)
                {
                    L($"    rb simulated={rb.simulated} vel={rb.linearVelocity} damping={rb.linearDamping} interp={rb.interpolation}");
                    Collider2D selfCol = go.GetComponent<Collider2D>();
                    float radius = WorldMovementBlockingRules.ResolveBodyRadius(rb, selfCol);
                    L($"    selfCol={(selfCol != null ? selfCol.GetType().Name + (selfCol.enabled ? "" : "(disabled)") : "NULL")} radius={radius:0.###}");
                    L($"    WouldBlockPosition(here)={WorldMovementBlockingRules.WouldBlockPosition(rb.position, radius, go.GetInstanceID(), selfCol)}"
                        + $" | why: outsidePlayArea={WorldMovementPlayAreaBoundsRules.IsOutsidePlayArea(rb.position, radius)}"
                        + $" lake={LakeBridgeWalkableRules.BlocksHeroMovement(rb.position)}"
                        + $" overlapsSolid={WorldMovementTagBlockingRules.OverlapsSolid(rb.position, radius, selfCol)}");
                    DumpOwnColliders(go);
                    // probe 1 unit each direction: would the blocking rules stop a move there?
                    L($"    probe blocked U={Probe(rb, radius, selfCol, Vector2.up)}"
                        + $" D={Probe(rb, radius, selfCol, Vector2.down)}"
                        + $" L={Probe(rb, radius, selfCol, Vector2.left)}"
                        + $" R={Probe(rb, radius, selfCol, Vector2.right)}");
                    DumpOverlaps(rb, radius, selfCol);
                }
            }

            PlayerStats[] statsList = FindObjectsByType<PlayerStats>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            L($"PlayerStats found: {statsList.Length}");
            for (int i = 0; i < statsList.Length; i++)
            {
                GameObject go = statsList[i].gameObject;
                L($"  PS[{i}] '{go.name}' tag='{go.tag}' rb={(go.GetComponent<Rigidbody2D>() != null)} hasPC={(go.GetComponent<PlayerController>() != null)}");
            }

            // Play-area perimeter
            if (WorldMovementPlayAreaBoundsRules.TryGetPlayAreaBounds(out Bounds bounds))
            {
                L($"PLAY-AREA center={bounds.center} size={bounds.size} boundaryRoot={WorldMovementPlayAreaBoundsRules.HasBoundaryRoot()}");
            }
            else
            {
                L("PLAY-AREA bounds: <none> (no perimeter clamp)");
            }

            // Solid colliders in scene
            int total = 0, nonTrigger = 0, solidNonTrigger = 0, markers = 0, inactiveSkipped = 0;
            var solidNames = new StringBuilder();
            int listed = 0;
            Collider2D[] cols = FindObjectsByType<Collider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < cols.Length; i++)
            {
                Collider2D c = cols[i];
                if (c == null)
                {
                    continue;
                }

                // V9 NC-DIAG-1: MainSceneContentCleanup disables 13 legacy objects on Main
                // (the shop merchants, WaterZone, the old DungeonGate, CityZone...). They are not
                // in play, so counting their colliders inflated this census and described geometry
                // the player can never touch. Reported separately rather than dropped silently.
                if (!c.gameObject.activeInHierarchy)
                {
                    inactiveSkipped++;
                    continue;
                }

                total++;
                if (!c.isTrigger)
                {
                    nonTrigger++;
                }

                if (c.GetComponent<WorldMovementBlockingColliderMarker>() != null)
                {
                    markers++;
                }

                if (!c.isTrigger && HasSolidTag(c.transform))
                {
                    solidNonTrigger++;
                    if (listed < 12)
                    {
                        Bounds b = c.bounds;
                        solidNames.Append($"[{c.name} c={(Vector2)b.center} s={(Vector2)b.size}] ");
                        listed++;
                    }
                }
            }

            L($"COLLIDERS total={total} nonTrigger={nonTrigger} Solid(nonTrigger)={solidNonTrigger}"
                + $" BlockMarkers={markers} inactiveSkipped={inactiveSkipped} (active objects only)");
            L($"  Solid geom: {solidNames}");

            DumpVisibleObstacleCoverage();

            // Scene root layout (to see what the obstacles actually are)
            GameObject[] roots = scene.GetRootGameObjects();
            var rootNames = new StringBuilder();
            for (int i = 0; i < roots.Length && i < 30; i++)
            {
                rootNames.Append(roots[i].name).Append(", ");
            }

            L($"SCENE ROOTS ({roots.Length}): {rootNames}");
            L("===== END =====");
            FlushDumpFile();
        }

        /// <summary>
        /// Names every visible sprite around the hero and whether it actually blocks. A walk-through
        /// report: "vis" is what the player sees, "block" is the Solid geometry backing it. Entries
        /// with block=&lt;none&gt; are the objects the hero can walk straight through.
        /// </summary>
        private static void DumpVisibleObstacleCoverage()
        {
            PlayerController pc = FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
            Vector2 heroPos = pc != null ? (Vector2)pc.transform.position : Vector2.zero;

            SpriteRenderer[] renderers = FindObjectsByType<SpriteRenderer>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            var visible = new List<SpriteRenderer>();
            int inactiveHidden = 0;
            for (int i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr == null || sr.sprite == null)
                {
                    continue;
                }

                // V9 NC-DIAG-1: this list means "things the hero can walk straight through", and a
                // disabled object is not one - it is absent. Listing the objects
                // MainSceneContentCleanup turned off made them read as walk-through holes, which is
                // what left the C05/C06 trace inconclusive.
                if (!sr.gameObject.activeInHierarchy)
                {
                    inactiveHidden++;
                    continue;
                }

                if (pc != null && sr.transform.IsChildOf(pc.transform))
                {
                    continue;
                }

                if (Vector2.Distance(heroPos, sr.bounds.center) > VisibleReportRange)
                {
                    continue;
                }

                visible.Add(sr);
            }

            visible.Sort((a, b) =>
                Vector2.Distance(heroPos, a.bounds.center).CompareTo(
                    Vector2.Distance(heroPos, b.bounds.center)));

            L($"VISIBLE within {VisibleReportRange}u of hero: {visible.Count} (block=<none> means walk-through)"
                + $" | {inactiveHidden} disabled object(s) skipped - not in play, not walk-through");
            for (int i = 0; i < visible.Count && i < VisibleReportMaxLines; i++)
            {
                SpriteRenderer sr = visible[i];
                Bounds vis = sr.bounds;
                L($"  {DescribePath(sr.transform)} c={(Vector2)vis.center} vis={(Vector2)vis.size}"
                    + $" tag='{sr.tag}' block={DescribeSolidCoverage(sr.transform)}"
                    + $" add={WorldMovementObstacleColliderRules.ShouldAddSolidCollider(sr.transform)}");
            }
        }

        private static string DescribeSolidCoverage(Transform t)
        {
            Collider2D[] cols = t.GetComponentsInChildren<Collider2D>(true);
            bool any = false;
            Bounds union = new Bounds();
            for (int i = 0; i < cols.Length; i++)
            {
                Collider2D c = cols[i];
                if (c == null || c.isTrigger || !c.enabled || !HasSolidTag(c.transform))
                {
                    continue;
                }

                if (!any)
                {
                    union = c.bounds;
                    any = true;
                    continue;
                }

                union.Encapsulate(c.bounds);
            }

            return any ? $"{(Vector2)union.size}" : "<none>";
        }

        private static string DescribePath(Transform t)
        {
            Transform parent = t.parent;
            return parent != null ? $"{parent.name}/{t.name}" : t.name;
        }

        private static void DumpOwnColliders(GameObject player)
        {
            Collider2D[] own = player.GetComponentsInChildren<Collider2D>(true);
            var sb = new StringBuilder();
            for (int i = 0; i < own.Length; i++)
            {
                Collider2D c = own[i];
                if (c == null)
                {
                    continue;
                }

                sb.Append($"[{c.name} {c.GetType().Name} tag='{c.tag}' trig={c.isTrigger} on={c.enabled} solid={HasSolidTag(c.transform)}] ");
            }

            L($"    own colliders: {sb}");
        }

        private static void DumpOverlaps(Rigidbody2D rb, float radius, Collider2D selfCol)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(rb.position, radius);
            if (hits == null || hits.Length == 0)
            {
                L("    overlaps here: <none>");
                return;
            }

            var sb = new StringBuilder();
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D h = hits[i];
                if (h == null)
                {
                    continue;
                }

                bool ignored = WorldMovementActorRootRules.SharesMovementBody(h, selfCol);
                sb.Append($"[{h.name} tag='{h.tag}' trig={h.isTrigger} solid={HasSolidTag(h.transform)} ignored={ignored}] ");
            }

            L($"    overlaps here: {sb}");
        }

        private static bool Probe(Rigidbody2D rb, float radius, Collider2D selfCol, Vector2 dir)
        {
            Vector2 from = rb.position;
            Vector2 to = from + dir;
            Vector2 resolved = WorldMovementBlockingRules.ResolveMovement(
                from, to, radius, rb.gameObject.GetInstanceID(), selfCol);
            return (resolved - to).sqrMagnitude > 0.0001f;
        }

        private static bool Has<T>(GameObject go) where T : Component
        {
            return go.GetComponent<T>() != null;
        }

        private static bool HasSolidTag(Transform t)
        {
            while (t != null)
            {
                try
                {
                    if (t.CompareTag(WorldMovementTagDefinitions.Solid))
                    {
                        return true;
                    }
                }
                catch (UnityException)
                {
                    return false;
                }

                t = t.parent;
            }

            return false;
        }
    }
}
#endif
