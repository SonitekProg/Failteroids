using UnityEngine;

namespace Failteroids
{
    public class MachineGun : Enemy
    {
        [SerializeField] RangedWeapon Weapon;
        [SerializeField] float ShootRange;
        [SerializeField] float attackSpeed;

        float setSpeed = 0;

        protected override void Start()
        {
            base.Start();
            health = new(1, 0, 1);
            setSpeed = Speed;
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
                Attack();
            }
            else
            {
                Speed = setSpeed;
            }
        }

        public void Attack()
        {
            if (Weapon.Shoot(this, "Player", Vector2.right))
                SoundSystem.Play();
        }
    }
}