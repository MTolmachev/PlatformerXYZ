using System.Collections;
using Components.Health;
using UnityEngine;

namespace Creatures.Mobs.Boss
{
    public class BossRock : MonoBehaviour
    {
        [SerializeField] private float warningDuration = 1.25f;
        [SerializeField] private int damage = 1;

        private IEnumerator Start()
        {
            var sprite = GetComponent<SpriteRenderer>();
            var body = GetComponent<Rigidbody2D>();
            Destroy(gameObject, 8f);

            for (var time = 0f; time < warningDuration; time += Time.deltaTime)
            {
                sprite.color = Color.Lerp(Color.red, Color.yellow, Mathf.PingPong(time * 6f, 1f));
                yield return null;
            }

            sprite.color = Color.white;
            body.gravityScale = 2.5f;
            body.velocity = Vector2.down * 2f;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
                other.GetComponentInParent<HealthComponent>().TakeDamage(damage);
            else if (other.usedByEffector || other.gameObject.layer != LayerMask.NameToLayer("Ground"))
                return;

            Destroy(gameObject);
        }
    }
}
