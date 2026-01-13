using UnityEngine;

namespace Failteroids
{
    public class Boss : Enemy
    {
        public override void Attack(float interval)
        {
            Debug.Log("Boss Attacking!");
        }
    }
}