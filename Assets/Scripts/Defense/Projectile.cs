using UnityEngine;
using ClashGame.Troops;

namespace ClashGame.Defense
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 15f;
        [SerializeField] private float maxLifetime = 3f;

        private Troop _target;
        private float _damage;
        private float _lifetime;

        public void Initialize(Troop target, float damage)
        {
            _target = target;
            _damage = damage;
            _lifetime = 0;
        }

        private void Update()
        {
            _lifetime += Time.deltaTime;
            if (_lifetime >= maxLifetime)
            {
                Destroy(gameObject);
                return;
            }

            if (_target == null || _target.IsDead)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 direction = (_target.transform.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;
            transform.LookAt(_target.transform.position);

            float distance = Vector3.Distance(transform.position, _target.transform.position);
            if (distance < 0.3f)
            {
                _target.TakeDamage(_damage);
                Destroy(gameObject);
            }
        }
    }
}
