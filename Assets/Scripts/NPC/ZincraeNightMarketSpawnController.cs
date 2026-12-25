using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.NPC
{
    /// <summary>30% Zincrae spawn + Note prop fallback when Night Market opens (§HS11).</summary>
    public sealed class ZincraeNightMarketSpawnController : MonoBehaviour
    {
        private GameObject _zincraeInstance;
        private GameObject _noteInstance;
        private bool _marketWasOpen;
        private bool _visitSpawnResolved;
        private int _spawnRetryFrames;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<ZincraeNightMarketSpawnController>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(ZincraeNightMarketSpawnController));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<ZincraeNightMarketSpawnController>();
        }

        private void Update()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !NightMarketSceneScopeRules.IsNightMarketGameplayScene(scene.name))
            {
                DespawnAll();
                ZincraeBossHeartVisitRollBridge.EndZincraeVisit();
                _marketWasOpen = false;
                _visitSpawnResolved = false;
                return;
            }

            NightMarketController market = Object.FindFirstObjectByType<NightMarketController>(FindObjectsInactive.Include);
            bool open = market != null && market.IsNightMarketOpen;
            if (open && !_marketWasOpen)
            {
                _spawnRetryFrames = 45;
            }

            if (_spawnRetryFrames > 0 && open)
            {
                if (TryResolveVisitSpawn(scene))
                {
                    _spawnRetryFrames = 0;
                }
                else
                {
                    _spawnRetryFrames--;
                }
            }
            else if (!open && _marketWasOpen)
            {
                DespawnAll();
                ZincraeBossHeartVisitRollBridge.EndZincraeVisit();
                _visitSpawnResolved = false;
                _spawnRetryFrames = 0;
            }

            _marketWasOpen = open;
        }

        private bool TryResolveVisitSpawn(Scene scene)
        {
            if (_visitSpawnResolved)
            {
                return true;
            }

            if (!ZincraeSpawnHeartsBridge.HasFriendshipDataReady())
            {
                return false;
            }

            if (!ZincraeSpawnPointBridge.TryResolveSpawnPosition(scene, out Vector3 pos))
            {
                return false;
            }

            DespawnAll();

            int dayTick = ZincraeNightMarketVisitSaveBridge.ResolveDayTick();
            if (ZincraeNightMarketVisitSaveBridge.TryGetVisitForCurrentDay(
                    out ZincraeNightMarketVisitSaveBridge.VisitSpawnKind savedKind,
                    out int savedRolls))
            {
                ApplySavedSpawn(scene, pos, savedKind, savedRolls);
                _visitSpawnResolved = true;
                return true;
            }

            bool zincraeRoll = ZincraeSpawnRules.RollZincraeSpawnsThisVisit();
            int hearts = ZincraeSpawnHeartsBridge.ResolveCurrentHearts();

            if (zincraeRoll)
            {
                _zincraeInstance = ZincraeNpcVisualFactory.SpawnZincraeNpc(scene, pos);
                ZincraeNightMarketVisitSaveBridge.CaptureVisit(
                    dayTick,
                    ZincraeNightMarketVisitSaveBridge.VisitSpawnKind.Zincrae,
                    0);
                OnZincraeSpawned(0);
                _visitSpawnResolved = true;
                return true;
            }

            if (ZincraeSpawnRules.ShouldSpawnNoteInsteadOfZincrae(hearts, false))
            {
                _noteInstance = ZincraeNpcVisualFactory.SpawnNoteProp(scene, pos);
                ZincraeNightMarketVisitSaveBridge.CaptureVisit(
                    dayTick,
                    ZincraeNightMarketVisitSaveBridge.VisitSpawnKind.Note,
                    0);
                _visitSpawnResolved = true;
                return true;
            }

            // A miss with no note is still this night's result, even after leaving town.
            ZincraeNightMarketVisitSaveBridge.CaptureVisit(
                dayTick,
                ZincraeNightMarketVisitSaveBridge.VisitSpawnKind.Empty,
                0);
            _visitSpawnResolved = true;
            return true;
        }

        private void ApplySavedSpawn(
            Scene scene,
            Vector3 pos,
            ZincraeNightMarketVisitSaveBridge.VisitSpawnKind kind,
            int savedRolls)
        {
            if (kind == ZincraeNightMarketVisitSaveBridge.VisitSpawnKind.Zincrae)
            {
                _zincraeInstance = ZincraeNpcVisualFactory.SpawnZincraeNpc(scene, pos);
                OnZincraeSpawned(savedRolls);
                return;
            }

            if (kind == ZincraeNightMarketVisitSaveBridge.VisitSpawnKind.Note)
            {
                _noteInstance = ZincraeNpcVisualFactory.SpawnNoteProp(scene, pos);
            }
        }

        private static void OnZincraeSpawned(int savedRolls)
        {
            ZincraeBossHeartVisitRollBridge.RestoreZincraeVisit(savedRolls);
        }

        private void DespawnAll()
        {
            if (_zincraeInstance != null)
            {
                Object.Destroy(_zincraeInstance);
                _zincraeInstance = null;
            }

            if (_noteInstance != null)
            {
                Object.Destroy(_noteInstance);
                _noteInstance = null;
            }
        }
    }
}
