using UnityEngine;
using UnityEngine.Pool;

namespace CosmoBlast.Weapons.Projectile
{
    public sealed class ProjectileDamage : MonoBehaviour
    {
        [SerializeField] private int _damage;

        private ProjectileLifetime _projectileLifetime;

        private void Awake() => _projectileLifetime = GetComponent<ProjectileLifetime>();

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent<Health>(out var health))
            {
                health.TakeDamage(_damage);
                _projectileLifetime.Despawn();
            }
        }
    }
}
