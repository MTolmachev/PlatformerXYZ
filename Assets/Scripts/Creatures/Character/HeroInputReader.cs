using UnityEngine;
using UnityEngine.InputSystem;

namespace Creatures.Character
{
   public class HeroInputReader : MonoBehaviour
   {
      private Hero hero;
      
      private void Awake()
      {
         hero = GetComponent<Hero>();
      }

      public void OnHorizontalMovement(InputAction.CallbackContext context)
      {
         var direction = context.ReadValue<Vector2>();
         hero.SetDirection(direction);
      }

      public void OnJump(InputAction.CallbackContext context)
      {
         if (context.performed && Time.timeScale > 0f)
            hero.Jump();
      }

      public void OnInteract(InputAction.CallbackContext context)
      {
         if (context.performed && Time.timeScale > 0f)
            hero.Interact();
      }

      public void OnAttackInput(InputAction.CallbackContext context)
      {
         if (context.performed && Time.timeScale > 0f)
            hero.Attack();
      }
      
      public void OnThrow(InputAction.CallbackContext context)
      {
         if (Time.timeScale == 0f) return;

         if (context.started)
            hero.StartThrowing();

         if (context.canceled)
            hero.UseInventory();
      }

      public void OnUsePotion(InputAction.CallbackContext context)
      {
         if (context.performed && Time.timeScale > 0f)
         {
            hero.UsePotion();
         }
      }
      
      public void OnMakePause(InputAction.CallbackContext context)
      {
         if (context.performed)
         {
            hero.MakePause();
         }
      }
      
      public void OnNextItem(InputAction.CallbackContext context)
      {
         if (context.performed && Time.timeScale > 0f)
         {
            hero.NextItem();
         }
      }

      public void OnUsePerk(InputAction.CallbackContext context)
      {
         if (context.performed && Time.timeScale > 0f)
            hero.UsePerk();
      }

      public void OnDash(InputAction.CallbackContext context)
      {
         if (context.performed && Time.timeScale > 0f)
            hero.Dash();
      }
   }
}
