using UnityEngine;

namespace Failteroids
{
    public class Melee : Enemy
    {
        public float Radius { get; private set; }

        [SerializeField] float attackRange = 1;
        [SerializeField] float attackTime = 0;

        float Timer;
        float setSpeed = 0;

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

            if (Vector2.Distance(transform.position, Target.position) < attackRange)
            {
                Speed = 0;
                Attack(attackTime);
            }
            else
            {
                Speed = setSpeed;
            }
        }

        public override void Move (Vector2 direction, Vector2 target)
        {
            transform.Translate(direction);
        }

        public override void Attack(float interval)
        {
            if (Timer <= interval)
            {
                Timer += Time.deltaTime;
            }
            else
            {
                Timer = 0;
                Target.GetComponent<IDamageable>().GetDamaged(weapon.Damage);
            }
        }

        public void SetMeleeEnemy(float attackRange, float attackTime)
        {
            SetEnemyType(EnemyType.Melee);
            this.attackRange = attackRange;
            this.attackTime = attackTime;
        }
    }
}