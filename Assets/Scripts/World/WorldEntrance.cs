using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// How a raid boss arrives: a rift opens on the ground, smoke bursts from it, and the boss steps out of the dark and roars.
    /// Only pictures: nothing here can be hit or walked into.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldEntrance : MonoBehaviour
    {
        /// <summary>From the opening of the rift until the boss may move.</summary>
        public const float Seconds = 2f;
        private const float BurstAt = .5f, RoarAt = .95f, GoneAt = 2.6f;
        private const float BurstFps = 7f, DustFps = 9f, RiftFps = 8f;

        private WorldArtSkin boss;
        private SpriteRenderer rift, burst, dust;
        private Sprite[] turning, bursting, flying;
        private float age;
        private bool roared;

        /// <summary>Lets a boss that wears a picture arrive. Returns how long it is busy doing so; 0 when there is nothing to show.</summary>
        public static float Begin(GameObject host)
        {
            WorldArtSkin skin = WorldArtSkin.Of(host);
            if (!Application.isPlaying || !skin || !WorldArt.Has("boss_rift-0") || !WorldArt.Has(skin.Id + "_roar")) return 0f;
            var stage = new GameObject("RaidEntrance").AddComponent<WorldEntrance>();
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(stage.gameObject, host.scene);
            stage.transform.position = skin.transform.position;
            stage.boss = skin;
            skin.Emerged = 0f;
            stage.turning = WorldArt.Frames("boss_rift");
            stage.bursting = WorldArt.Frames("boss_burst");
            stage.flying = WorldArt.Frames("boss_dust");
            stage.rift = stage.Layer("Rift", skin.Picture, WorldArt.Flat + 1);
            stage.dust = stage.Layer("Dust", skin.Picture, WorldArt.Flat + 2);
            stage.burst = stage.Layer("Burst", skin.Picture, WorldArt.Standing + 1);
            WorldGlow.On(stage.rift, "boss_rift-0");
            stage.Update();
            return Seconds;
        }

        private SpriteRenderer Layer(string objectName, SpriteRenderer like, int order)
        {
            var sr = new GameObject(objectName).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sortingLayerID = like.sortingLayerID;
            sr.sortingOrder = order;
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            return sr;
        }

        private void Update()
        {
            age += Time.deltaTime;
            float open = Mathf.Clamp01(age / BurstAt) * (1f - Mathf.Clamp01((age - 1.6f) / (GoneAt - 1.6f)));
            rift.sprite = turning[(int)(age * RiftFps) % turning.Length];
            rift.transform.localScale = new Vector3(1.6f, 1.6f) * Mathf.SmoothStep(0f, 1f, open);
            Play(burst, bursting, age - BurstAt, BurstFps, .94f);
            Play(dust, flying, age - RoarAt - .05f, DustFps, .9f);
            if (boss) boss.Emerged = Mathf.Clamp01((age - BurstAt - .1f) / .5f);
            if (boss && !roared && age >= RoarAt)
            {
                roared = true;
                WorldArtSkin.Perform(boss.transform.parent.gameObject, WorldAct.Roar, Seconds - RoarAt);
            }
            if (age >= GoneAt) Destroy(gameObject);
        }

        private static void Play(SpriteRenderer layer, Sprite[] frames, float at, float fps, float alpha)
        {
            int frame = Mathf.FloorToInt(at * fps);
            layer.enabled = frame >= 0 && frame < frames.Length;
            if (!layer.enabled) return;
            layer.sprite = frames[frame];
            layer.color = new Color(1f, 1f, 1f, alpha * (1f - .5f * frame / frames.Length));
        }

        private void OnDestroy()
        {
            if (boss) boss.Emerged = 1f;
        }
    }
}
