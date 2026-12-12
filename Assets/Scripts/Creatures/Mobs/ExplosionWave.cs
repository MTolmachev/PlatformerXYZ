using UnityEngine;
using Utils.ObjectPool;

namespace Creatures.Mobs
{
    [RequireComponent(typeof(LineRenderer), typeof(PoolItem))]
    public sealed class ExplosionWave : MonoBehaviour
    {
        private PoolItem item;
        private LineRenderer line;
        private Material material;
        private Vector3[] circle;
        private Color color;
        private float startRadius;
        private float targetRadius;
        private float duration;
        private float elapsed;

        private void Awake()
        {
            item = GetComponent<PoolItem>();
            line = GetComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.numCornerVertices = 2;
            var shader = Shader.Find("Sprites/Default");
            if (shader == null) return;
            material = new Material(shader);
            line.sharedMaterial = material;
        }

        public void Show(SpriteRenderer source, Color tint, float width, int segments,
            float from, float to, float seconds)
        {
            if (material == null)
            {
                item.Release();
                return;
            }

            line.sortingLayerID = source != null ? source.sortingLayerID : 0;
            line.sortingOrder = source != null ? source.sortingOrder + 1 : 1;
            line.widthMultiplier = width;
            if (circle == null || circle.Length != segments)
            {
                circle = new Vector3[segments];
                line.positionCount = segments;
                for (var i = 0; i < segments; i++)
                {
                    var angle = i * 2f * Mathf.PI / segments;
                    circle[i] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle));
                }
            }

            color = tint;
            startRadius = from;
            targetRadius = to;
            duration = seconds;
            elapsed = 0f;
            Draw(0f);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            if (elapsed >= duration)
            {
                item.Release();
                return;
            }

            Draw(elapsed / duration);
        }

        private void Draw(float progress)
        {
            var remaining = 1f - progress;
            var radius = Mathf.Lerp(targetRadius, startRadius, remaining * remaining * remaining);
            var tint = color;
            tint.a *= remaining;
            line.startColor = line.endColor = tint;
            for (var i = 0; i < circle.Length; i++)
                line.SetPosition(i, circle[i] * radius);
        }

        private void OnDestroy()
        {
            if (material != null) Destroy(material);
        }
    }
}
