using System.Collections;
using Components.Health;
using Creatures.Character;
using UnityEngine;

namespace Creatures.Mobs.Boss
{
    public class SeashellBoss : MonoBehaviour
    {
        [SerializeField] private GameObject pearl;
        [SerializeField] private GameObject star;
        [SerializeField] private GameObject rock;
        [SerializeField] private Transform muzzle;
        [SerializeField] private Transform ceiling;
        [SerializeField] private Transform starSpawn;
        [SerializeField] private Transform attacks;
        [SerializeField] private int burstCount = 3;
        [SerializeField] private float counterDelay = 2f;

        private Animator animator;
        private SpriteRenderer sprite;
        private Hero hero;
        private HealthComponent health;
        private GameObject currentStar;
        private int phase;
        private float nextCounterTime;

        private void Start()
        {
            // Entering the arena commits the purchases and perk selected in the room.
            var session = FindObjectOfType<Model.GameSession>();
            if (session != null) session.Save();
            animator = GetComponent<Animator>();
            sprite = GetComponent<SpriteRenderer>();
            hero = FindObjectOfType<Hero>();
            health = GetComponent<HealthComponent>();
            health.OnChange.AddListener(OnHealthChanged);
            ChangePhase(health.CurrentHealth);
        }

        private void OnHealthChanged(int hp)
        {
            if (hp == 0)
            {
                StopAllCoroutines();
                attacks.gameObject.SetActive(false);
                Destroy(gameObject);
                return;
            }

            ChangePhase(hp);
            StartCoroutine(HitFlash());
            CounterAttack();
        }

        private IEnumerator HitFlash()
        {
            sprite.color = new Color(1f, 0.2f, 0.2f);
            yield return new WaitForSeconds(0.16f);
            sprite.color = Color.white;
        }

        private void CounterAttack()
        {
            if (hero == null || hero.IsInvisible || Time.time < nextCounterTime) return;
            if (Vector2.Distance(hero.transform.position, transform.position) > 3f) return;

            var position = ceiling.position;
            position.x = hero.transform.position.x;
            Instantiate(rock, position, Quaternion.identity, attacks);
            nextCounterTime = Time.time + counterDelay;
        }

        private void ChangePhase(int hp)
        {
            var third = health.GetMaxHealth() / 3;
            var nextPhase = 1;
            if (hp <= third * 2) nextPhase = 2;
            if (hp <= third) nextPhase = 3;
            if (phase == nextPhase) return;

            phase = nextPhase;
            StopAllCoroutines();
            if (phase > 1) animator.SetTrigger("hit");
            if (phase == 3) GetComponent<ChangeLightsComponent>().SetColor();
            StartCoroutine(Fight());
        }

        private IEnumerator Fight()
        {
            yield return new WaitForSeconds(1f);
            while (true)
            {
                if (phase == 3)
                {
                    if (currentStar == null && hero != null)
                        SummonStar();

                    animator.SetTrigger("melee");
                    yield return new WaitForSeconds(4.5f);
                }

                if (phase >= 2)
                {
                    for (var i = 0; i < 3; i++)
                    {
                        var position = ceiling.position + Vector3.right * Random.Range(-1f, 1f);
                        position.x += (i - 1) * 3f;
                        Instantiate(rock, position, Quaternion.identity, attacks);
                        yield return new WaitForSeconds(0.35f);
                    }
                    yield return new WaitForSeconds(1.5f);
                }

                animator.SetTrigger("range");
                yield return new WaitForSeconds(2.2f);
            }
        }

        private void SummonStar()
        {
            var player = hero.GetComponent<Collider2D>().bounds;
            var position = starSpawn.position;
            position.y = player.min.y + 0.45f;
            position.x += player.center.x < position.x ? 2.5f : -2.5f;

            // На верхних ярусах выбираем дальнюю площадку на высоте ног героя.
            var feet = new Vector2(starSpawn.position.x, player.min.y);
            var platforms = Physics2D.OverlapBoxAll(feet, new Vector2(12f, 0.2f), 0f, LayerMask.GetMask("Ground"));
            var distance = 1.5f;
            foreach (var platform in platforms)
            {
                if (!platform.usedByEffector) continue;
                var x = platform.bounds.center.x;
                var gap = Mathf.Abs(x - player.center.x);
                if (gap <= distance) continue;
                position.x = x;
                distance = gap;
            }

            currentStar = Instantiate(star, position, Quaternion.identity, attacks);
            currentStar.GetComponent<ExplosiveMobAI>().ChaseOnArena(hero, GetComponent<Collider2D>());
        }

        public void OnRangeAttack()
        {
            StartCoroutine(Shoot(phase == 1 ? 1 : burstCount));
        }

        private IEnumerator Shoot(int count)
        {
            for (var i = 0; i < count; i++)
            {
                Instantiate(pearl, muzzle.position, Quaternion.identity, attacks);
                yield return new WaitForSeconds(0.32f);
            }
        }

        public void OnMeleeAttack()
        {
            GetComponent<FloodController>().StartFlooding();
        }
    }
}
