using FantasyMerchant.Core;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Auto lamps: ON when sleep fade completes, OFF when morning fade completes (no real-time clock).
    /// Player can still press <c>E</c> nearby to toggle manually.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class LampAutoController : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";

        private bool usesSleepSchedule;
        private bool isOn = true;
        private SpriteRenderer spriteRenderer;
        private Color litColor;
        private bool dressed;
        private bool playerNearby;

        private void Awake()
        {
            Collider2D c = GetComponent<Collider2D>();
            c.isTrigger = true;
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer) litColor = spriteRenderer.color;
        }

        public void Configure(string id)
        {
            ClearSleepSubs();
            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            usesSleepSchedule = sys != null
                && sys.TryGetDefinition(id, out FurnitureDefinition def)
                && def != null
                && def.autoLamp;

            if (usesSleepSchedule)
            {
                SleepSequence.OnSleepFadeToBlackComplete += HandleSleepOn;
                SleepSequence.OnWakeFadeToClearComplete += HandleWakeOff;
            }

            TurnOff();
        }

        private void OnDisable()
        {
            ClearSleepSubs();
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void ClearSleepSubs()
        {
            SleepSequence.OnSleepFadeToBlackComplete -= HandleSleepOn;
            SleepSequence.OnWakeFadeToClearComplete -= HandleWakeOff;
        }

        private void HandleSleepOn()
        {
            if (usesSleepSchedule)
            {
                TurnOn();
            }
        }

        private void HandleWakeOff()
        {
            if (usesSleepSchedule)
            {
                TurnOff();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                () => playerNearby || IsPlayerInRange(),
                ToggleManual,
                priority: 48);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private bool IsPlayerInRange()
        {
            GameObject p = GameObject.FindGameObjectWithTag(playerTag);
            if (p == null)
            {
                return false;
            }

            return Vector2.Distance(p.transform.position, transform.position) <= 2.5f;
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null
                && (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }

        // Configure runs before WorldArtDresser attaches the visible furniture.
        private void Start()
        {
            dressed = true;
            ShowLamp();
        }

        private void ShowLamp()
        {
            if (!dressed || !spriteRenderer) return;
            spriteRenderer.color = isOn ? litColor : new Color(.58f, .59f, .68f, litColor.a);
            var skin = WorldArtSkin.Of(gameObject);
            if (!skin || !skin.Picture) return;
            if (!isOn)
                WorldGlow.With(skin.Picture, System.Array.Empty<WorldGlow.Lamp>());
            else if (WorldArt.Lamps(skin.Id).Count > 0)
                WorldGlow.On(skin.Picture, skin.Id);
            else if (skin.Picture.sprite)
                WorldGlow.With(skin.Picture, new[] { new WorldGlow.Lamp(
                    (Vector2)skin.Picture.sprite.bounds.center, 1.6f, 'l') });
        }

        public void TurnOn()
        {
            if (isOn) return;
            isOn = true;
            ShowLamp();
        }

        public void TurnOff()
        {
            if (!isOn) return;
            isOn = false;
            ShowLamp();
        }

        public void ToggleManual()
        {
            if (isOn)
            {
                TurnOff();
            }
            else
            {
                TurnOn();
            }
        }

        public void OnHourChanged(int hour)
        {
        }
    }
}
