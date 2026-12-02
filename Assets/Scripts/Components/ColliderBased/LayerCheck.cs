using UnityEngine;

namespace Components.ColliderBased
{
    public class LayerCheck : MonoBehaviour
    {
        [SerializeField] protected LayerMask layer;
        [SerializeField] protected bool isTouchingLayer;
    
        private new Collider2D collider;

        public bool IsTouchingLayer => isTouchingLayer;

        protected virtual void Awake()
        {
            collider = GetComponent<Collider2D>();
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            isTouchingLayer = collider.IsTouchingLayers(layer);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            isTouchingLayer = collider.IsTouchingLayers(layer);
        }
    }
}
