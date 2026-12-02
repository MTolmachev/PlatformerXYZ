using UnityEngine;

namespace Creatures.Weapons
{
    public class DirectionalProjectile : BaseProjectile
    {
        public void Launch(Vector2 direction)
        {
            Rb = GetComponent<Rigidbody2D>();
            Rb.AddForce(direction * speed, ForceMode2D.Impulse);
        }
    }
}