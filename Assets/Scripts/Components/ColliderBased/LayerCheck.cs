using UnityEngine;

namespace Components.ColliderBased
{
    public class LayerCheck : MonoBehaviour
    {
        [SerializeField] protected LayerMask layer;
        [SerializeField] private bool checkGround;
        [SerializeField] protected bool isTouchingLayer;
    
        private new Collider2D collider;

        private ContactFilter2D groundFilter;

        public bool IsTouchingLayer => checkGround
            ? collider.attachedRigidbody.IsTouching(groundFilter)
            : isTouchingLayer;

        protected virtual void Awake()
        {
            collider = GetComponent<Collider2D>();
            if (!checkGround) return;

            groundFilter.SetLayerMask(layer);
            // У пола нормаль направлена вверх (90 градусов), у стены — вбок.
            groundFilter.SetNormalAngle(45f, 135f);
        }

        private void CheckContact()
        {
            if (!checkGround)
                isTouchingLayer = collider.IsTouchingLayers(layer);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            CheckContact();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            CheckContact();
        }
    }
}
