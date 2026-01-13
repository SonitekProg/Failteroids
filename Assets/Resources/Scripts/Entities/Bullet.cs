using Unity.VisualScripting;
using UnityEngine;

namespace Failteroids
{
    public class Bullet : MonoBehaviour
    {
        private int damage;
        int speed;
        private string targeting;
        private Vector2 direction;

        void Move()
        {
            transform.Translate(speed * Time.deltaTime * direction);
        }

        public void SetBullet(int damage, string targeting, Vector2 direction, int speed = 30)
        {
            this.damage = damage;
            this.speed = speed;
            this.targeting = targeting;
            this.direction = direction;
        }

        void Damage(IDamageable target)
        {
            target.GetDamaged(damage);

            GameManager.getInstance().scoreManager.IncrementScore(target.GetScore());
            Destroy(gameObject);
        }

        public void Rotate(float angle)
        {
            transform.rotation = Quaternion.Euler(0, 0, transform.rotation.eulerAngles.z + angle);
        }

        private void Update()
        {
            Move();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.gameObject.CompareTag(targeting))
                return;

            Debug.Log("Has hit a targeted thing.");

            IDamageable damageable = other.gameObject.GetComponent<IDamageable>();

            if (damageable != null)
            {
                Damage(damageable);
            }
        }
    }
}