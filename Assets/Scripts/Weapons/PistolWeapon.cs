using System;
using UnityEngine;
using UnityEngine.Pool;

namespace CosmoBlast.Weapons
{
    public sealed class PistolWeapon : Weapon
    {
        private readonly Transform _firePoint;
        private readonly ObjectPool<GameObject> _projectilePool;
        private readonly int _projectileLayer;

        private float t;

        public PistolWeapon(Transform firePoint, ObjectPool<GameObject> projectilePool, int projectileLayer)
        {
            if (firePoint == null)
                throw new ArgumentNullException(nameof(firePoint));

            if (projectileLayer < 0 || projectileLayer > 31)
                throw new ArgumentOutOfRangeException(nameof(projectileLayer));

            if (string.IsNullOrEmpty(LayerMask.LayerToName(projectileLayer)))
                throw new ArgumentException(
                    $"Unity layer ID {projectileLayer} is not configured.",
                    nameof(projectileLayer)
                );

            _firePoint = firePoint;
            _projectilePool = projectilePool ?? throw new ArgumentNullException(nameof(projectilePool));
            _projectileLayer = projectileLayer;
        }

        public override void Update()
        {
            base.Update();

            t += Time.deltaTime;

            if (t >= 0.5f)
            {
                Debug.Log($"Pistol shooting {_firePoint.position} {_firePoint.gameObject.name}");

                GameObject projectile = _projectilePool.Get();

                projectile.transform.SetPositionAndRotation(_firePoint.position, _firePoint.rotation);

                projectile.layer = _projectileLayer;

                if (projectile.layer == Layers.EnemyProjectile)
                {
                    projectile.transform.rotation = Quaternion.Euler(0f, 0f, 180f);
                }

                t = 0;
            }
        }
    }
}
