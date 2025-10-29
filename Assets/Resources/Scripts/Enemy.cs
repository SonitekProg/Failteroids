using UnityEngine;

namespace Failteroids
{
    public class Enemy
    {
        private string nickName;
        private float speed;

        private EnemyType enemyType;
        public EnemyType Type
        {
            get
            {
                return enemyType;
            }
            set
            {
                enemyType = value;
            }
        }

        public Health health = new(10);
        public Weapon weapon;

        public void Move(Transform target)
        {
            Debug.Log($"{nickName} moving towards {target.name}.");
        }

        public virtual void Attack()
        {
            Debug.Log("Enemy Attacking!");
        }

        public void Shoot(Vector3 direction, float speed)
        {
            Debug.Log($"Shoot bullet towards {direction} at the speed of {speed}.");
        }

        public void Die()
        {
            Debug.Log("*Play Final Fantasy fanfare... Boy that will get old fast.");
        }
    }
}