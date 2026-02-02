using UnityEngine;

namespace Failteroids
{
    public abstract class Enemy : PlayableObject
    {
        [SerializeField] protected float Speed = 2;
        protected Transform Target;

        protected float Distance { get { return Vector2.Distance(transform.position, Target.position); } }

        protected virtual void Start()
        {
            if (GameManager.getInstance().player)
                Target = GameManager.getInstance().player.transform;
            SoundSystem = GetComponent<AudioSource>();
        }

        protected virtual void Update()
        {
            if (Target != null)
            {
                Move(Target.position);
            }
            else
            {
                Move((int)Speed);
            }
        }

        public override void Move(Vector2 direction, Vector2 target) {}

        public override void Move(Vector2 direction)
        {
            Rotate(direction);

            transform.Translate(Speed * Time.deltaTime * Vector2.right);
        }

        protected virtual void Rotate(Vector2 direction)
        {
            direction.x -= transform.position.x;
            direction.y -= transform.position.y;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        public override void Move(int speed)
        {
            transform.Translate(speed * Time.deltaTime * Vector2.right);
        }

        public override void Attack(Transform target)
        {
            
        }

        public override void Shoot()
        {

        }

        public override void Die()
        {
            GameManager.getInstance().NotifyDeath(this);
            Destroy(gameObject);
        }

        public override void GetDamaged(int damage)
        {
            this.health.Damage(damage);
            if (this.health.CurrentHealth <= 0)
                Die();
        }
    }
}