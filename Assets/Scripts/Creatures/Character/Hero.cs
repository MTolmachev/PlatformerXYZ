using System;
using System.Collections;
using Components;
using Components.ColliderBased;
using Components.GOBased;
using Components.Health;
using Effects.CameraRelated;
using Model;
using Model.Data;
using Model.Definitions;
using Model.Definitions.Repositories;
using Model.Definitions.Repositories.Items;
using TMPro;
using UnityEditor.Animations;
using UnityEngine;
using Utils;

namespace Creatures.Character
{
    public class Hero : Creature, ICanAddInInventory
    {
        private static readonly int ThrowKey = Animator.StringToHash("throw");

        [SerializeField] private ParticleSystem hitParticles;
        [SerializeField] private CheckCircleOverlap interactionCheck;
        
        [Header("Animation")]
        [SerializeField] private AnimatorController armed;
        [SerializeField] private AnimatorController unarmed;
        
        [Header("Swords")]
        [SerializeField] private Cooldown throwCooldown;

        [Header("Triple Throw")]
        [SerializeField] private Cooldown tripleThrowHoldCooldown;
        [SerializeField] private int tripleThrowCount;
        [SerializeField] private float tripleThrowDelay;

        [SerializeField] private SpawnComponent throwSpawner;

        [Header("Dash")]
        [SerializeField, Min(0f)] private float dashSpeed = 16f;
        [SerializeField, Min(0f)] private float dashDuration = 0.16f;
        private int dashSteps;
        private float dashDirection;
        private bool isDashing;

        [Header("Invisibility")]
        [SerializeField, Min(0f)] private float invisibilityDuration = 5f;
        [SerializeField, Range(0f, 1f)] private float invisibilityAlpha = 0.5f;

        private SpriteRenderer spriteRenderer;
        private float visibleAlpha;
        private float invisibilityEndsAt;
        private bool invisibilityActive;

        public bool IsInvisible => invisibilityActive && Time.time < invisibilityEndsAt;
        
        private bool canDoubleJump;
        private bool isLastSwordThrowing;
        private bool isTripleThrow;

        private readonly Cooldown speedUpCooldown = new Cooldown();
        private float additionalSpeed;
        
        private GameSession session;
        private HealthComponent healthComponent;
        private CameraShakeEffect cameraShake;

        private const string SwordId = "Sword";
        
        private int SwordCount => session.Data.Inventory.Count(SwordId);
        private int CoinsCount => session.Data.Inventory.Count("Coin");

        private bool CanThrow
        {
            get
            {
                if (!session.QuickInventory.TryGetSelectedItem(out var selectedItem))
                    return false;

                if (selectedItem.Id == SwordId)
                    return SwordCount > 1;

                var def = DefsFacade.I.Items.Get(selectedItem.Id);
                return def.HasTag(ItemTag.Throwable);
            }
        }
        
        private void Start()
        {
            cameraShake = FindObjectOfType<CameraShakeEffect>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            session = FindObjectOfType<GameSession>();
            session.Data.Inventory.OnChanged += OnInventoryChanged;
            session.StatsModel.OnUpgraded += OnHeroUpgraded;
            healthComponent = GetComponent<HealthComponent>();
            var maxHealth = (int) session.StatsModel.GetValue(StatId.Hp);
            healthComponent.SetMaxHealth(maxHealth);
            healthComponent.SetHealth(session.Data.Hp.Value);
            
            UpdateHeroWeapon();
        }

        public void UsePerk()
        {
            if (session == null || IsInvisible || invisibilityDuration <= 0f ||
                !session.PerksModel.TryUse("invisibility")) return;

            EndInvisibility();
            visibleAlpha = spriteRenderer.color.a;
            invisibilityEndsAt = Time.time + invisibilityDuration;
            invisibilityActive = true;
            SetSpriteAlpha(invisibilityAlpha);
        }

        public void Dash()
        {
            if (session == null || healthComponent.CurrentHealth <= 0 ||
                dashSpeed <= 0f || dashDuration <= 0f ||
                !session.PerksModel.TryUse("dash")) return;

            dashDirection = FacingDirection;
            dashSteps = Mathf.Max(1, Mathf.RoundToInt(dashDuration / Time.fixedDeltaTime));
        }

        protected override Vector2 GetMovementDirection(Vector2 inputDirection)
        {
            var wasDashing = isDashing;
            isDashing = dashSteps > 0;
            if (isDashing != wasDashing)
                healthComponent.BlockDamageDuringDash = isDashing;

            if (!isDashing) return inputDirection;

            dashSteps--;
            return new Vector2(dashDirection, 0f);
        }

        private void Update()
        {
            if (invisibilityActive && !IsInvisible)
                EndInvisibility();
        }

        private void OnDisable()
        {
            EndInvisibility();
            dashSteps = 0;
            if (isDashing)
            {
                isDashing = false;
                healthComponent.BlockDamageDuringDash = false;
            }
        }

        private void EndInvisibility()
        {
            if (!invisibilityActive) return;

            invisibilityActive = false;
            SetSpriteAlpha(visibleAlpha);
        }

        private void SetSpriteAlpha(float alpha)
        {
            var color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }

        private void OnDestroy()
        {
            if (session == null) return;

            session.Data.Inventory.OnChanged -= OnInventoryChanged;
            session.StatsModel.OnUpgraded -= OnHeroUpgraded;
        }

        private void OnHeroUpgraded(StatId statId)
        {
            if (statId != StatId.Hp) return;

            var health = (int) session.StatsModel.GetValue(statId);
            session.Data.Hp.Value = health;
            healthComponent.SetMaxHealth(health);
            healthComponent.SetHealth(health);
        }

        private void OnInventoryChanged(string id, int value)
        {
            if(id == SwordId)
                UpdateHeroWeapon();
        }
        

        public bool TryAddInInventory(string id, int value)
        {
            return session.Data.Inventory.Add(id, value);
        }

        public int GetCoinsValue()
        {
            return CoinsCount;
        }

        public void CollectGold(int amount)
        {
            session.Data.Inventory.Add("Coin", amount);
        }
        
        public void OnHealthChanged(int health)
        {
            session.Data.Hp.Value = health;
        }

        public void Jump()
        {
            if (IsGrounded())
            {
                MakeJump();
                canDoubleJump = true;
            }
            else if (canDoubleJump && session.PerksModel.IsDoubleJumpSupported)
            {
                MakeJump();
                canDoubleJump = false;
            }
        }

        private void MakeJump()
        {
            Rb.velocity = new Vector2(Rb.velocity.x, 0f);
            Rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            SpawnJumpAir();
        }

        public override void TakeDamage()
        {
            base.TakeDamage();
            cameraShake?.Shake();
            if(CoinsCount > 0)
                SpawnCoins();
        }

        public void Interact()
        {
            if (session.CanUpgrade)
            {
                Utils.WindowUtils.CreateWindow("UI/PlayerStatsWindow");
                return;
            }

            interactionCheck.Check();
        }

        public void SpawnFootDust()
        {
            particles.Spawn("Run");
        }
        
        public void SpawnJumpAir()
        {
            Sounds.Play("Jump");
            particles.Spawn("Jump");
        }

        private void SpawnCoins()
        {
            var numCoinsToDispose = Mathf.Min(CoinsCount, 5);
            session.Data.Inventory.Remove("Coin", numCoinsToDispose);

            var burst = hitParticles.emission.GetBurst(0);
            burst.count = numCoinsToDispose;
            hitParticles.emission.SetBurst(0, burst);
            
            hitParticles.gameObject.SetActive(true);
            hitParticles.Play();
        }
        

        
        
        public override void Attack()
        {
            if(SwordCount <= 0) return;
            base.Attack();
            
        }

        private void UpdateHeroWeapon()
        {
            var numSwords = session.Data.Inventory.Count(SwordId);
            if(isLastSwordThrowing) return;
            Animator.runtimeAnimatorController = SwordCount > 0 ? armed : unarmed;
        }

        public void OnDoThrow()
        {
            if (!session.QuickInventory.TryGetSelectedItem(out var selectedItem)) return;

            var throwableId = selectedItem.Id;
            if (isTripleThrow && session.PerksModel.TryUse("super-throw"))
            {
                var throwableCount = session.Data.Inventory.Count(throwableId);
                var availableToThrow = throwableId == SwordId ? throwableCount - 1 : throwableCount;
                var throwsCount = Mathf.Min(tripleThrowCount, availableToThrow);

                StartCoroutine(DoTripleThrow(throwableId, throwsCount));
            }
            else
            {
                ThrowAndRemoveFromInventory(throwableId);
            }

            isTripleThrow = false;
        }

        
        private IEnumerator DoTripleThrow(string throwableId, int throwsCount)
        {
            for (var i = 0; i < throwsCount; i++)
            {
                ThrowAndRemoveFromInventory(throwableId);
                yield return new WaitForSeconds(tripleThrowDelay);
            }
        }

        private void ThrowAndRemoveFromInventory(string throwableId)
        {
            Sounds.Play("Range");
            var throwableDef = DefsFacade.I.Throwable.Get(throwableId);
            
            throwSpawner.SetPrefab(throwableDef.Projectile);
            var projectile = throwSpawner.SpawnAndGet();
            var damageComponent = projectile.GetComponent<ModifyHealthComponent>();
            if (damageComponent != null)
            {
                var rangeDamage = Mathf.RoundToInt(session.StatsModel.GetValue(StatId.RangeDamage));
                damageComponent.SetAmount(rangeDamage);
            }
            
            session.Data.Inventory.Remove(throwableId, 1);
            
            isLastSwordThrowing = false;
            UpdateHeroWeapon();
        }

        public void StartThrowing()
        {
            tripleThrowHoldCooldown.Reset();
        }

        public void Throw()
        {
            if (!throwCooldown.IsReady || !CanThrow) return;

            isTripleThrow = tripleThrowHoldCooldown.IsReady;
            Animator.SetTrigger(ThrowKey);
                
            throwCooldown.Reset();
        }

        public void UseInventory()
        {
            if (IsSelectedItem(ItemTag.Throwable))
                Throw();
            else if (IsSelectedItem(ItemTag.Potion))
                UsePotion();
        }

        public void UsePotion()
        {
            if (!session.QuickInventory.TryGetSelectedItem(out var selectedItem)) return;

            var potion = DefsFacade.I.Potions.Get(selectedItem.Id);
            if (potion.IsVoid) return;

            switch (potion.Effect)
            {
                case Effect.AddHp:
                    if (!healthComponent.TryHeal((int) potion.Value))
                        return;
                    break;
                case Effect.SpeedUp:
                    if (potion.Value <= 0f || potion.Time <= 0f)
                        return;

                    speedUpCooldown.Value = speedUpCooldown.TimeLasts + potion.Time;
                    additionalSpeed = Mathf.Max(potion.Value, additionalSpeed);
                    speedUpCooldown.Reset();
                    break;
                default:
                    return;
            }

            session.Data.Inventory.Remove(potion.Id, 1);
        }

        protected override float CalculateSpeed()
        {
            if (isDashing) return dashSpeed;

            if (speedUpCooldown.IsReady)
                additionalSpeed = 0f;

            return session.StatsModel.GetValue(StatId.Speed) + additionalSpeed;
        }

        private bool IsSelectedItem(ItemTag tag)
        {
            return session != null && session.QuickInventory.SelectedDef.HasTag(tag);
        }

        public void MakePause()
        {
            PauseComponent.Pause();
        }

        public void NextItem()
        {
            session.QuickInventory.SetNextItem();
        }
    }
}
