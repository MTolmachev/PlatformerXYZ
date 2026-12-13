using Components;
using Components.Audio;
using Components.ColliderBased;
using Components.GOBased;
using UnityEngine;

namespace Creatures
{
    public class Creature : MonoBehaviour
    {
        [Header("Params")] [SerializeField] private bool invertScale;
        [SerializeField] private float speed;
        [SerializeField] protected float jumpForce;
        [SerializeField] protected float damageJumpForce;
/*
        [SerializeField] private int damage;
*/
        
        [Header("Checkers")]
        [SerializeField] private LayerCheck layerCheck;
        [SerializeField] protected CheckCircleOverlap attackRange;
        
        [Header("Particles")]
        [SerializeField] protected SpawnListComponent particles;

        private Vector2 direction;
        protected float FacingDirection { get; private set; } = 1f;
        private float speedMultiplier = 1f;
        protected Rigidbody2D Rb;
        protected Animator Animator;
        protected PlaySoundsComponent Sounds;

        private static readonly int IsRunning = Animator.StringToHash("isRunning");
        private static readonly int VerticalVelocity = Animator.StringToHash("verticalVelocity");
        private static readonly int Grounded = Animator.StringToHash("isGrounded");
        private static readonly int Hit = Animator.StringToHash("isHit");
        private static readonly int Attacking = Animator.StringToHash("attack");

        protected virtual void Awake()
        {
            Rb = GetComponent<Rigidbody2D>();
            Animator = GetComponent<Animator>(); 
            Sounds = GetComponent<PlaySoundsComponent>();
        }
        
        public void SetDirection(Vector2 dir)
        {
            this.direction = dir;
            if (dir.x != 0f)
                FacingDirection = Mathf.Sign(dir.x);
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            speedMultiplier = Mathf.Max(0f, multiplier);
        }
        
        protected bool IsGrounded()
        {
            return layerCheck.IsTouchingLayer;
        }
        
        private void FixedUpdate()
        {
            var movement = GetMovementDirection(direction);
            Rb.velocity = new Vector2(movement.x * CalculateSpeed(), Rb.velocity.y);

            UpdateSpriteDirection(movement);
            
            Animator.SetBool(Grounded, IsGrounded());
            Animator.SetFloat(VerticalVelocity, Rb.velocity.y);
            Animator.SetBool(IsRunning, movement.x != 0);
        }

        protected virtual Vector2 GetMovementDirection(Vector2 inputDirection)
        {
            return inputDirection;
        }

        protected virtual float CalculateSpeed()
        {
            return speed * speedMultiplier;
        }
        
        public void UpdateSpriteDirection(Vector2 dir)
        {
            var multiplier = invertScale ? -1 : 1;
            if(dir.x > 0)
                transform.localScale = new Vector3(multiplier, 1, 1);
            else if(dir.x < 0)
                transform.localScale = new Vector3(-1 * multiplier, 1, 1);
        }
        
        public virtual void TakeDamage()
        {
            Animator.SetTrigger(Hit);
            Rb.velocity = new Vector2(Rb.velocity.x, damageJumpForce);
            
        }
        
        public virtual void Attack()
        {
            Animator.SetTrigger(Attacking);
            Sounds.Play("Melee");
        }
        
        public void OnAttack()
        {
            attackRange.Check();
        }
    }
}
