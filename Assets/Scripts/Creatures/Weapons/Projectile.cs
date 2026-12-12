using UnityEngine;

namespace Creatures.Weapons
{
    public class Projectile : BaseProjectile
    {
        protected override void Start()
        {
            if (Rb == null) Launch();
        }

        public void Launch()
        {
            PrepareLaunch();
            Rb.velocity = Vector2.zero;
            Rb.angularVelocity = 0f;
            var force = new Vector2(Direction * speed, 0);
            Rb.AddForce(force, ForceMode2D.Impulse);
        }
    }
}