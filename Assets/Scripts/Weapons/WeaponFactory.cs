using System;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

namespace CosmoBlast.Weapons
{
    public sealed class WeaponFactory
    {
        private readonly ObjectPool<GameObject> _defaultProjectilePool;

        public WeaponFactory(ObjectPool<GameObject> defaultProjectilePool)
        {
            _defaultProjectilePool = defaultProjectilePool
                ?? throw new ArgumentNullException(nameof(defaultProjectilePool));
        }

        public PistolWeapon CreateDefaultWeapon(Transform firePoint, int layer = Layers.PlayerProjectile) => new(firePoint, _defaultProjectilePool, layer);

        public PistolWeapon CreatePistolWeapon(Transform firePoint, int layer = Layers.PlayerProjectile) => new(firePoint, _defaultProjectilePool, layer);

        public AssaultRifleWeapon CreateAssaultRifleWeapon(Transform firePoint) => new(firePoint, null);

        public Weapon CreateRandomWeapon(Transform firePoint, int layer = Layers.PlayerProjectile)
        {
            int index = Random.Range(0, 2);

            return index switch
            {
                0 => CreatePistolWeapon(firePoint, layer),
                1 => CreateAssaultRifleWeapon(firePoint),
                _ => throw new ArgumentOutOfRangeException(nameof(index))
            };
        }
    }
}
