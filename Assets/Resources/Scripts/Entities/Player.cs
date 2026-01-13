using System;
using Unity.VisualScripting;
using UnityEngine;

namespace Failteroids
{
    public class Player : PlayableObject, IDamageable
    {
        [SerializeField] float speed;
        [SerializeField] int weaponDamage = 1;
        [SerializeField] int bulletSpeed = 10;
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] float AttackDelay = 0f;

        public Action OnDeath;
        private float attackTimer = 0f;
        private TemporaryWeapon tempWeapon;

        Camera cam;
        Rigidbody2D rb;

        public bool isAutofire
        {
            get
            {
                if (tempWeapon != null)
                    return tempWeapon.weapon.isAutofire;
                else
                    return weapon.isAutofire;
            }
        }

        private void Awake()
        {
            health = new(200, 1);
        }

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            weapon = new Weapon("Player Weapon", weaponDamage, bulletSpeed);
            cam = Camera.main;
        }

        void Update()
        {
            attackTimer += Time.deltaTime;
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
            if (attackTimer > AttackDelay)
            {
                if (tempWeapon != null)
                {
                    attackTimer = 0f;
                    tempWeapon.weapon.Shoot(bulletPrefab, this, "Damageable", Vector2.up);
                }
                else
                {
                    attackTimer = 0f;
                    weapon.Shoot(bulletPrefab, this, "Damageable", Vector2.up);
                }
            }
        }

        public override void Die()
        {
            Debug.Log("Womp womp, player ded.");
            OnDeath.Invoke();
            Destroy(gameObject);
        }

        public override void Attack(float interval)
        {
            // Do literally NOTHING.
        }

        public override void GetDamaged(int damage)
        {
            health.DeductHealth(damage);

            // Actions for gaining health here

            if (health.CurrentHealth <= 0)
                Die();
        }

        public void GetTemporaryWeapon(Weapon temporaryWeapon, float duration)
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
                tempWeapon.Initialize(temporaryWeapon, duration);
            }
        }
    }
}