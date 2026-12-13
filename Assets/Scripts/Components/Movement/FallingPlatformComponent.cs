using System.Collections;
using UnityEngine;

namespace Components.Movement
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class FallingPlatformComponent : MonoBehaviour
    {
        [SerializeField] private Transform planks;
        [SerializeField] private float warningTime = 0.85f;
        [SerializeField] private float restoreDelay = 2f;

        private BoxCollider2D surface;
        private bool falling;

        private void Awake()
        {
            surface = GetComponent<BoxCollider2D>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (falling || !collision.gameObject.CompareTag("Player")) return;
            if (collision.GetContact(0).normal.y > -0.5f) return;
            StartCoroutine(Fall());
        }

        private IEnumerator Fall()
        {
            falling = true;
            var start = planks.localPosition;
            for (float time = 0; time < warningTime; time += Time.deltaTime)
            {
                planks.localPosition = start + Vector3.right * (Mathf.Sin(time * 48f) * 0.055f);
                yield return null;
            }

            var bounds = surface.bounds;
            surface.enabled = false;
            for (float time = 0; time < 0.36f; time += Time.deltaTime)
            {
                planks.localPosition = start + Vector3.down * (12f * time * time);
                yield return null;
            }

            planks.gameObject.SetActive(false);
            yield return new WaitForSeconds(restoreDelay);
            
            var heroLayer = LayerMask.GetMask("Hero");
            while (Physics2D.OverlapBox(bounds.center, bounds.size, 0f, heroLayer))
                yield return new WaitForFixedUpdate();

            planks.localPosition = start;
            planks.gameObject.SetActive(true);
            surface.enabled = true;
            falling = false;
        }
    }
}
