using System;
using Unity.VisualScripting;
using UnityEngine;

namespace Failteroids
{
    public class Player : PlayableObject, IDamageable
    {
        [SerializeField] float speed;
        [SerializeField] Weapon weapon;
        [SerializeField] TemporaryWeapon tempWeapon;
        [SerializeField] AudioClip[] Sounds;

        public Action OnDeath;

        Camera cam;
        Rigidbody2D rb;

        public bool isAutofire
        {
            get
            {
                Weapon currentWeapon = weapon;
                if (tempWeapon)
                    currentWeapon = tempWeapon.weapon;
                
                if (currentWeapon is RangedWeapon Gun)
                {
                    return Gun.RapidFire;
                }
                else
                    return false;
            }
        }

        private void Awake()
        {
            health = new(200, 1);
        }

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            SoundSystem = GetComponent<AudioSource>();
            weapon = Instantiate(weapon);
            cam = Camera.main;
        }

        void Update()
        {
            weapon.UpdateCooldown();
            if (tempWeapon)
                tempWeapon.weapon.UpdateCooldown();
        }

        public override void Move(Vector2 direction, Vector2 target)
        {
            rb.linearVelocity = speed * Time.deltaTime * direction;

            // Have the ship look at mouse!

            Vector3 playerScreenPos = cam.WorldToScreenPoint(transform.position);
            target.x -= playerScreenPos.x;
            target.y -= playerScreenPos.y;

            float angle = Mathf.Atan2(target.y, target.x) * Mathf.Rad2Deg-90;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        public override void Shoot()
        {
            Weapon currentWeapon = weapon;
            if (tempWeapon)
                currentWeapon = tempWeapon.weapon;

            if (currentWeapon is RangedWeapon Gun)
            {
                if (Gun.Shoot(this, "Damageable", Vector2.up))
                {
                    SoundSystem.clip = Sounds[0];
                    SoundSystem.Play();
                }
            }
        }

        public override void Die()
        {
            Debug.Log("Womp womp, player ded.");
            AudioSource.PlayClipAtPoint(Sounds[2], transform.position);
            OnDeath.Invoke();
            Destroy(gameObject);
        }

        public override void Attack(Transform Target)
        {
            Weapon currentWeapon = weapon;
            if (tempWeapon)
                currentWeapon = tempWeapon.weapon;
            if (currentWeapon is MeleeWeapon Hit)
            {
                if(Hit.Attack(this, Target))
                {
                    SoundSystem.clip = Sounds[1];
                    SoundSystem.Play();
                }
            }
        }

        public override void GetDamaged(int damage)
        {
            health.DeductHealth(damage);

            // Actions for gaining health here

            if (health.CurrentHealth <= 0)
                Die();
        }

        public void GetTemporaryWeapon(Weapon temporaryWeapon, float duration, PowerUpMode mode)
        {
            if (tempWeapon != null)
            {
                Debug.Log("Buff was reset.");
                tempWeapon.Reset();
            }
            else
            {
                Debug.Log("Buff was added.");
                tempWeapon = gameObject.AddComponent<TemporaryWeapon>();
                tempWeapon.Initialize(temporaryWeapon, duration, mode);
            }
        }
    }
}