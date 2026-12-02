using UnityEngine;
using UnityEngine.InputSystem;

namespace Creatures.Character
{
    public class InputEnableComponent : MonoBehaviour
    {
        private PlayerInput _input;

        private void Start()
        {
            _input = FindObjectOfType<PlayerInput>();
        }

        public void SetInput(bool isEnabled)
        {
            if (_input == null) _input = FindObjectOfType<PlayerInput>();
            var hero = FindObjectOfType<Hero>();
            if (hero != null) hero.SetDirection(Vector2.zero);
            if (_input != null) _input.enabled = isEnabled;
        }
    }
}