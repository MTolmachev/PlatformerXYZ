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
                    if (currentStar == null)
                        currentStar = Instantiate(star, starSpawn.position, Quaternion.identity, attacks);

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

        // Animation Events обычной ракушки.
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
