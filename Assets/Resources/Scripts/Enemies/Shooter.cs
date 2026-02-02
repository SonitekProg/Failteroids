using UnityEngine;

namespace Failteroids
{
    public class Shooter : Enemy
    {
        [SerializeField] RangedWeapon Weapon;
        [SerializeField] float ShootRange = 4f;
        [SerializeField] float orbitalSpeed = 2f;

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
            Weapon = Instantiate(Weapon);
        }

        protected override void Update()
        {
            base.Update();

            if (Target == null)
                return;

            Weapon.UpdateCooldown();

            if (Distance < ShootRange)
            {
                Speed = 0.0f;
                lr.SetPosition(0, transform.position);
                lr.SetPosition(1, Target.position);
                Attack();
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

        public void Attack()
        {
            if (Weapon.Shoot(this, "Player", Vector2.right))
                SoundSystem.Play();
        }
    }
}