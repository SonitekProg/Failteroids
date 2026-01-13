using UnityEngine;

namespace Failteroids
{
    public class MachineGun : Enemy
    {
        public float ShootRange { get; private set; }

        [SerializeField] float attackSpeed;
        [SerializeField] float attackSpread; // AttackSpread in Degrees
        [SerializeField] Bullet BulletPrefab;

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

            if (Distance < ShootRange)
            {
                Speed = 0.0f;
            }
            else
            {
                Speed = setSpeed;
            }

            Attack(attackSpeed);
        }

        public override void Attack(float speed)
        {
            if (Timer <= 1 / attackSpeed)
            {
                Timer += Time.deltaTime;
            }
            else
            {
                Timer = 0;
                Vector2 shootDirection = Vector2.right;
                float angle = Random.Range((-1.0f * attackSpread), attackSpread);
                
                weapon.Shoot(BulletPrefab, this, "Player", shootDirection, angle);
            }
        }

        public void SetMachineGunEnemy(float attackSpeed, float shootRange)
        {
            this.attackSpeed = attackSpeed;
            this.ShootRange = shootRange;
        }
    }
}