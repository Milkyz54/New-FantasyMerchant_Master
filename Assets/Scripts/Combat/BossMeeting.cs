using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat
{
    /// <summary>
    /// Opens a boss's scene whenever the hero walks up to it, and never from farther away. Once met it is not shown again until the
    /// hero has left it for good. A floor boss stays in its room until it is met, and goes back there when the hero leaves.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BossMeeting : MonoBehaviour
    {
        /// <summary>How long the hero must stay away before coming back counts as a new meeting.</summary>
        public const float AwaySeconds = 2f;
        private const float AtArmsLength = 1.8f;
        private const float BarAbove = .5f;

        private string bossId, bossName;
        private float near, leave, away, tall;
        private EnemyChaseAI chase;

        /// <summary>The hero has come close and has not left since.</summary>
        public bool Met { get; private set; }

        public static BossMeeting Await(GameObject boss, string id, string name)
        {
            BossMeeting meeting = boss.TryGetComponent<BossMeeting>(out var known) ? known : boss.AddComponent<BossMeeting>();
            meeting.bossId = id;
            meeting.bossName = name;
            (meeting.near, meeting.leave) = BossIntroRules.Radii(id);
            meeting.chase = boss.TryGetComponent<SimpleEnemy>(out _) ? boss.GetComponent<EnemyChaseAI>() : null;
            meeting.Follow();
            return meeting;
        }

        private void Update()
        {
            if (Met) KeepInView();
            if (Time.timeScale <= 0f || bossId == null || OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys || World.WorldArtSkin.Of(gameObject) is { Emerged: < 1f }) return;
            PlayerStats hero = PlayerStats.Instance;
            if (!hero || hero.CurrentHp <= 0) return;
            float far = Vector2.Distance(hero.transform.position, transform.position);
            if (!Met)
            {
                if (far > near || far > AtArmsLength && Hidden(hero.transform.position)) return;
                Met = true;
                away = 0f;
                Follow();
                BossIntroScene.Show(bossId, bossName);
                return;
            }

            away = far > leave ? away + Time.deltaTime : 0f;
            if (away < AwaySeconds) return;
            Met = false;
            Follow();
        }

        /// <summary>A wall, a tree or the closed door stands between them.</summary>
        private bool Hidden(Vector2 hero)
        {
            foreach (RaycastHit2D hit in Physics2D.LinecastAll(hero, transform.position, 1 << DungeonFloorLayoutPhysics.GroundLayer))
                if (!hit.collider.isTrigger && !hit.collider.transform.IsChildOf(transform) && chase) return true;
            return false;
        }

        /// <summary>A boss is taller than the view above the hero: while they fight the view rises until its health bar is in it.</summary>
        private void KeepInView()
        {
            PlayerStats hero = PlayerStats.Instance;
            if (!hero || Vector2.Distance(hero.transform.position, transform.position) > leave) return;
            if (tall <= 0f && World.WorldArtSkin.Of(gameObject) is { } skin) tall = skin.Tallest + BarAbove;
            CameraFollow2D.AlsoShow(transform.position.y + tall);
        }

        private void Follow()
        {
            if (chase) chase.SetDetectionRadiusFromSpawner(Met ? leave : 0f);
        }
    }
}
