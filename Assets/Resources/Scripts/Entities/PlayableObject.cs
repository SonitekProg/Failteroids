using UnityEngine;

namespace Failteroids
{
    public abstract class PlayableObject : MonoBehaviour, IDamageable
    {
        public Health health;
        public Weapon weapon;
        [SerializeField] int Score = 1;

        public string Nickname { get; protected set; }

        public abstract void Die();

        public abstract void Shoot();

        public abstract void Move(Vector2 direction, Vector2 target);

        public virtual void Move(Vector2 direction)
        {

        }

        public virtual void Move(int speed)
        {

        }

        public abstract void Attack(float interval);

        public abstract void GetDamaged(int damage);

        public int GetScore()
        {   
            return Score;
        }
    }
}