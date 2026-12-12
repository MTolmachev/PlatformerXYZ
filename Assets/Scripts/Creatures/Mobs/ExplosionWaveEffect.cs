using Utils.ObjectPool;
using UnityEngine;

namespace Creatures.Mobs
{
    public class ExplosionWaveEffect : MonoBehaviour
    {
        [SerializeField] private GameObject wavePrefab;

        [Header("Appearance")]
        [SerializeField] private Color color = new Color(1f, 0.05f, 0.05f, 0.45f);
        [SerializeField] private float lineWidth = 0.12f;
        [SerializeField] private int segments = 48;

        [Header("Animation")]
        [SerializeField] private float startRadius = 0.05f;
        [SerializeField] private float duration = 0.4f;

        public void Play(Vector3 center, float targetRadius)
        {
            if (targetRadius <= 0f || duration <= 0f)
                return;

            var sourceRenderer = GetComponent<SpriteRenderer>();
            var instance = Pool.Instance.Get(wavePrefab, center, Vector3.one);
            if (!instance.TryGetComponent<ExplosionWave>(out var wave))
                wave = instance.AddComponent<ExplosionWave>();

            wave.Show(sourceRenderer, color, lineWidth, segments, startRadius, targetRadius, duration);
        }

        private void OnValidate()
        {
            lineWidth = Mathf.Max(0.01f, lineWidth);
            segments = Mathf.Max(12, segments);
            startRadius = Mathf.Max(0f, startRadius);
            duration = Mathf.Max(0.01f, duration);
        }
    }
}
