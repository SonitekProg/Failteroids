using UnityEngine;

namespace Failteroids
{
    public class Player
    {
        public Health health = new(200);
        private float speed;
        private string nickName;
        public Weapon weapon;

        public void Move(Vector3 direction)
        {
            Debug.Log($"Moving towards {direction}.");
        }

        public void Shoot(Transform target)
        {
            Debug.Log($"Player is shooting.");
        }

        public void Die()
        {
            Debug.Log("Womp womp.");
        }
    }
}