using UnityEngine;
using UnityEngine.Events;

namespace Utils.ObjectPool
{
    [DisallowMultipleComponent]
    public sealed class PoolItem : MonoBehaviour
    {
        [SerializeField] private UnityEvent onRestart;
        [SerializeField, Min(0)] private float lifetime;
        private Pool owner;
        private int id;
        private bool inUse;

        internal void Bind(Pool pool, int prefabId)
        {
            owner = pool;
            id = prefabId;
        }

        internal void Restart()
        {
            inUse = true;
            gameObject.SetActive(true);
            // Off-screen animations may pause, and a projectile may miss every collider.
            if (lifetime > 0f) Invoke(nameof(Release), lifetime);
            onRestart?.Invoke();
        }

        public void Release()
        {
            if (owner == null)
            {
                Destroy(gameObject);
                return;
            }

            if (!inUse) return;
            inUse = false;
            CancelInvoke(nameof(Release));
            owner.Return(id, this);
        }
    }
}
