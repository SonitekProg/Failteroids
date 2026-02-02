using UnityEngine;

namespace Failteroids
{
    public class Shotgun : Enemy
    {
        [SerializeField] RangedWeapon Weapon;
        [SerializeField] float ShootRange = 4f;
        [SerializeField] float Recoil = -3f;
        [SerializeField] float RecoilDuration = 0.5f;

        float setSpeed = 0;

        bool isRecoiled;
        float RecoilTimer;
        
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
                Attack();
            }
            else
            {
                if (isRecoiled)
                    RecoilTimer += Time.deltaTime;

                if (RecoilTimer >= RecoilDuration)
                {
                    Speed = setSpeed;
                    isRecoiled = false;
                }
                else
                {
                    Speed -= (Recoil/RecoilDuration) * Time.deltaTime;
                }
            }
        }

        public void Attack()
        {
            if (Weapon.Shoot(this, "Player", Vector2.right))
            {
                Speed = Recoil;
                isRecoiled = true;
                SoundSystem.Play();
            }
        }
    }
}