using UnityEngine;

namespace Failteroids
{
    public class Shooter : Enemy
    {
        public float ShootRange { get; private set; }

        [SerializeField] float attackTime = 1;
        [SerializeField] Bullet BulletPrefab;

        float orbitalSpeed;
        float Timer;
        float setSpeed = 0;

        LineRenderer lr;
        Color red = Color.red;

        bool clockwise = false;

        protected override void Start()
        {
            base.Start();
            health = new(1, 0, 1);
            setSpeed = Speed;
            clockwise = (Random.Range(0.0f, 1.0f) < 0.5f);
            lr = GetComponent<LineRenderer>();
            lr.startColor = red;
            lr.endColor = red;
        }

        protected override void Update()
        {
            base.Update();

            if (Target == null)
                return;

            if (Distance < ShootRange)
            {
                Speed = 0.0f;
                lr.SetPosition(0, transform.position);
                lr.SetPosition(1, Target.position);
                Attack(attackTime);
            }
            else
            {
                lr.SetPosition(1, lr.GetPosition(0));
                Speed = setSpeed;
            }
        }

        public override void Move(Vector2 direction)
        {
            Rotate(direction);
            
            if (Distance <= ShootRange)
            {
                if (clockwise)
                    transform.Translate(Time.deltaTime * orbitalSpeed * Vector2.up);
                else
                    transform.Translate(Time.deltaTime * orbitalSpeed * Vector2.down);
            }
            else
            {
                transform.Translate(Time.deltaTime * Speed * Vector2.right);            
            }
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
                weapon.Shoot(BulletPrefab, this, "Player", Vector2.right);
            }
        }

        protected override void Rotate(Vector2 direction)
        {
            direction.x -= transform.position.x;
            direction.y -= transform.position.y;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        public void SetShooterEnemy(float orbitalRange, float attackInterval, float orbitalSpeed = 2.0f)
        {
            ShootRange = orbitalRange;
            attackTime = attackInterval;
            this.orbitalSpeed = orbitalSpeed;
        }
    }
}