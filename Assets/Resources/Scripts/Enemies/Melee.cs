using UnityEngine;

namespace Failteroids
{
    public class Melee : Enemy
    {
        public float Radius { get; private set; }
        public MeleeWeapon Weapon;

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
            
            Weapon.UpdateCooldown();

            if (Vector2.Distance(transform.position, Target.position) < Weapon.MeleeRadius)
            {
                Speed = 0;
                Attack();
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

        public void Attack()
        {
            if (Weapon.Attack(this, Target))
                SoundSystem.Play();
        }
    }
}