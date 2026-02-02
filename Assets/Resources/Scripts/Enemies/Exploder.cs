using UnityEngine;

namespace Failteroids
{
    public class Exploder : Enemy
    {
        [SerializeField] MeleeWeapon Weapon;
        [SerializeField] AudioClip Fuse;
        [SerializeField] AudioClip Explosion;
        [field: SerializeField] public float TimeToDetonate { get; private set; }

        float Timer { get; set; }
        bool isAttacking = false;
        bool explode = false;

        protected override void Start()
        {
            base.Start();
            health = new(1, 0, 1);
        }

        protected override void Update()
        {
            base.Update();

            if (Target == null)
                return;

            Weapon.UpdateCooldown();

            if (isAttacking)
            {
                Attack(Target);
            }
        }

        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && !isAttacking)
            {
                SoundSystem.clip = Fuse;
                SoundSystem.Play();
                isAttacking = true;
                Speed = 0;
            }
            if (other.CompareTag("Bullet"))
            {
                Die();
            }
        }

        public override void Attack(Transform dummy)
        {
            if (Timer < TimeToDetonate)
            {
                Timer += Time.deltaTime;
            }
            else
            {
                Weapon.Attack(this, Target);
                explode = true;
                AudioSource.PlayClipAtPoint(Explosion, transform.position);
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
    }
}