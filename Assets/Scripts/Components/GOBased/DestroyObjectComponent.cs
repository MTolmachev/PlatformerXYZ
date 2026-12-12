using UnityEngine;
using Utils.ObjectPool;

namespace Components.GOBased
{
    public class DestroyObjectComponent : MonoBehaviour
    {
        [SerializeField] private GameObject destroyableObject;
        
        public void DestroyObject()
        {
            if (destroyableObject != null && destroyableObject.TryGetComponent<PoolItem>(out var item))
                item.Release();
            else
                Destroy(destroyableObject);
        }
    }
}
