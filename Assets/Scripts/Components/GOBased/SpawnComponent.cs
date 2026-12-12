using UnityEngine;
using Utils.ObjectPool;

namespace Components.GOBased
{
    public class SpawnComponent : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private GameObject prefab;
        [SerializeField] private bool inParent = false;
        [SerializeField] private bool usePool;

        [ContextMenu("Spawn")]
        public void Spawn()
        {
            SpawnAndGet();
        }

        public GameObject SpawnAndGet()
        {
            if (usePool && !inParent && prefab.TryGetComponent<PoolItem>(out _))
                return Pool.Instance.Get(prefab, target.position, target.lossyScale);

            var instance = Instantiate(prefab, target.position, Quaternion.identity);
            instance.transform.localScale = target.lossyScale;
            if (inParent)
                instance.transform.SetParent(target);

            return instance;
        }

        public void SetPrefab(GameObject selectedPrefab)
        {
            prefab = selectedPrefab;
        }
    }
}
