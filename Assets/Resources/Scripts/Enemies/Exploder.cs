using UnityEngine;

namespace Failteroids
{
    public class Exploder : Enemy
    {
        public float TimeToDetonate { get; private set; }
        public float BlastRadius { get; private set; }

        float Timer { get; set; }
        float setSpeed = 0;
        bool isAttacking = false;
        bool explode = false;

        protected override void Start()
        {
            base.Start();
            health = new(1, 0, 1);
            setSpeed = Speed;
        }

        protected override void Update()
        {
            base.Update();

            if (Target == null)
                return;

            if (isAttacking)
            {
                Attack(TimeToDetonate);
            }
        }

        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                isAttacking = true;
                Speed = 0;
            }
        }

        public override void Attack(float interval)
        {
            if (Timer < TimeToDetonate)
            {
                Timer += Time.deltaTime;
            }
            else
            {
                if (Vector2.Distance(Target.transform.position, transform.position) <= BlastRadius)
                {
                    Target.GetComponent<IDamageable>().GetDamaged(weapon.Damage);
                }

                explode = true;
                Die();
            }
        }
        
        public override void Die()
        {
            if (!explode)
            {
                GameManager.getInstance().NotifyDeath(this);
            }

            Destroy(gameObject);
        }

        public void SetExploderEnemy(float fuse, float radius)
        {
            SetEnemyType(EnemyType.Exploder);
            TimeToDetonate = fuse;
            BlastRadius = radius;
        }
    }
}