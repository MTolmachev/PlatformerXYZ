using System.Collections.Generic;
using UnityEngine;

namespace Utils.ObjectPool
{
    public sealed class Pool : MonoBehaviour
    {
        private static Pool instance;
        private readonly Dictionary<int, Queue<PoolItem>> available = new Dictionary<int, Queue<PoolItem>>();

        public static Pool Instance
        {
            get
            {
                if (instance == null)
                    instance = new GameObject("###MAIN_POOL###").AddComponent<Pool>();
                return instance;
            }
        }

        public GameObject Get(GameObject prefab, Vector3 position, Vector3 scale)
        {
            var id = prefab.GetInstanceID();
            if (!available.TryGetValue(id, out var queue))
            {
                queue = new Queue<PoolItem>();
                available.Add(id, queue);
            }

            PoolItem item = null;
            while (queue.Count > 0 && item == null)
                item = queue.Dequeue();

            if (item == null)
            {
                var clone = Instantiate(prefab, position, Quaternion.identity, transform);
                item = clone.GetComponent<PoolItem>();
                item.Bind(this, id);
            }

            item.transform.SetPositionAndRotation(position, Quaternion.identity);
            item.transform.localScale = scale;
            item.Restart();
            return item.gameObject;
        }

        internal void Return(int id, PoolItem item)
        {
            item.gameObject.SetActive(false);
            available[id].Enqueue(item);
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }
    }
}
