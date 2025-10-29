using UnityEngine;

namespace Failteroids
{
    public class Bullet
    {
        private int damage;

        void Move(Transform target)
        {
            Debug.Log($"Bullet moving towards {target.name} to damage of {damage}.");
        }

        void Damage()
        {
            Debug.Log("Damaged Something!");
        }
    }
}