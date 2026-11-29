using UnityEngine;
using UnityEngine.Pool;

namespace CosmoBlast.Weapons.Projectile
{
    public sealed class ProjectileLifetime : MonoBehaviour
    {
        private ObjectPool<GameObject> _pool;

        private void Update()
        {
            Vector3 viewport = Camera.main.WorldToViewportPoint(transform.position);

            if (viewport.z < 0f || !new Rect(0f, 0f, 1f, 1f).Contains(viewport))
                Despawn();
        }

        public void Initialize(ObjectPool<GameObject> pool) => _pool = pool;

        public void Despawn() => _pool.Release(gameObject);
    }
}