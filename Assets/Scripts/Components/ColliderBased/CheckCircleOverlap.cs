using System;
using UnityEngine;
using UnityEngine.Events;
using Utils;

namespace Components.ColliderBased
{
    public class CheckCircleOverlap : MonoBehaviour
    {
        [SerializeField] private float radius = 1f;
        [SerializeField] private LayerMask layer;
        [SerializeField] private string[] tags; 
        [SerializeField] private OnOverlapEvent onOverlap;
        
        private readonly Collider2D[] interactionResult = new Collider2D[10];

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            UnityEditor.Handles.color = HandlesUtils.TransparentRed;
            UnityEditor.Handles.DrawSolidDisc(transform.position, Vector3.forward, radius);
        }

#endif
        public void Check()
        {
            var size = Physics2D.OverlapCircleNonAlloc(
                transform.position, 
                radius, 
                interactionResult,
                layer);

            for (var i = 0; i < size; i++)
            {
                var overlapResult = interactionResult[i];
                foreach (var tagToCheck in tags)
                {
                    if (!overlapResult.CompareTag(tagToCheck)) continue;
                    onOverlap?.Invoke(overlapResult.gameObject);
                    break;
                }
            }
            
        }
    }
    [Serializable]
    public class OnOverlapEvent : UnityEvent<GameObject>
    {
    
    }
}