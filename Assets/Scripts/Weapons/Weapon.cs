using System;

namespace CosmoBlast.Weapons
{
    public abstract class Weapon
    {
        public Action Depleted;

        private bool _isAttacking;

        public void Start() => _isAttacking = true;

        public void Stop() => _isAttacking = false;

        public virtual void Update()
        {
            if (!_isAttacking) return;
        }
    }
}
